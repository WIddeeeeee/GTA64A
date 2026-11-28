using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Optional direct-IP, host-peer transform synchronization.
/// Assign the local player and remote-player prefab in the Inspector.
/// </summary>
public sealed class DirectIpPeer : MonoBehaviour
{
    [Header("Player setup")]
    [SerializeField] private Transform localPlayer;
    [SerializeField] private GameObject remotePlayerPrefab;
    [SerializeField] private int port = 7777;
    [SerializeField] private float sendInterval = 0.05f;

    private readonly ConcurrentQueue<string> incoming = new ConcurrentQueue<string>();
    private readonly object sendLock = new object();
    private TcpListener listener;
    private TcpClient client;
    private StreamWriter writer;
    private GameObject remotePlayer;
    private string address = "127.0.0.1";
    private string status = "Offline — host or join by IP";
    private float nextSend;
    private volatile bool connected;
    private volatile bool shuttingDown;

    [Serializable]
    private sealed class PlayerPose
    {
        public Vector3 position;
        public Quaternion rotation;
    }

    private void Update()
    {
        while (incoming.TryDequeue(out string json))
        {
            try
            {
                PlayerPose pose = JsonUtility.FromJson<PlayerPose>(json);
                if (pose == null) continue;

                if (remotePlayer == null && remotePlayerPrefab != null)
                    remotePlayer = Instantiate(remotePlayerPrefab, pose.position, pose.rotation);

                if (remotePlayer != null)
                    remotePlayer.transform.SetPositionAndRotation(pose.position, pose.rotation);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Ignored invalid peer update: " + exception.Message);
            }
        }

        if (!connected || localPlayer == null || writer == null || Time.unscaledTime < nextSend)
            return;

        nextSend = Time.unscaledTime + Mathf.Max(0.02f, sendInterval);
        string json = JsonUtility.ToJson(new PlayerPose
        {
            position = localPlayer.position,
            rotation = localPlayer.rotation
        });

        try
        {
            lock (sendLock)
            {
                if (connected && writer != null)
                    writer.WriteLine(json);
            }
        }
        catch (Exception exception)
        {
            status = "Connection lost: " + exception.Message;
            Disconnect();
        }
    }

    public void Host()
    {
        if (!ValidateSetup()) return;
        Disconnect();
        shuttingDown = false;

        try
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start(1);
            status = "Hosting on port " + port + " — waiting for one player";
            TcpListener hostListener = listener;
            Task.Run(() => AcceptPeer(hostListener));
        }
        catch (Exception exception)
        {
            status = "Could not host: " + exception.Message;
            Disconnect();
        }
    }

    public void Join()
    {
        if (!ValidateSetup()) return;
        Disconnect();
        shuttingDown = false;

        string targetAddress = address.Trim();
        status = "Connecting to " + targetAddress + ":" + port + "…";
        Task.Run(() => ConnectPeer(targetAddress, port));
    }

    private bool ValidateSetup()
    {
        if (localPlayer == null || remotePlayerPrefab == null)
        {
            status = "Assign Local Player and Remote Player Prefab in the Inspector";
            return false;
        }

        if (port < 1 || port > 65535)
        {
            status = "Port must be between 1 and 65535";
            return false;
        }

        return true;
    }

    private void AcceptPeer(TcpListener hostListener)
    {
        try
        {
            TcpClient accepted = hostListener.AcceptTcpClient();
            if (shuttingDown)
            {
                accepted.Close();
                return;
            }

            RunPeer(accepted);
        }
        catch (Exception exception)
        {
            if (!shuttingDown)
                status = "Host stopped: " + exception.Message;
        }
    }

    private void ConnectPeer(string targetAddress, int targetPort)
    {
        TcpClient newClient = new TcpClient();
        try
        {
            newClient.Connect(targetAddress, targetPort);
            if (shuttingDown)
            {
                newClient.Close();
                return;
            }

            RunPeer(newClient);
        }
        catch (Exception exception)
        {
            newClient.Close();
            if (!shuttingDown)
                status = "Could not connect: " + exception.Message;
        }
    }

    private void RunPeer(TcpClient peer)
    {
        try
        {
            peer.NoDelay = true;
            StreamReader reader = new StreamReader(peer.GetStream());
            StreamWriter peerWriter = new StreamWriter(peer.GetStream()) { AutoFlush = true };

            client = peer;
            writer = peerWriter;
            connected = true;
            status = "Connected directly — P2P";

            string line;
            while (!shuttingDown && (line = reader.ReadLine()) != null)
                incoming.Enqueue(line);

            if (!shuttingDown)
                status = "Peer disconnected";
        }
        catch (Exception exception)
        {
            if (!shuttingDown)
                status = "Connection ended: " + exception.Message;
        }
        finally
        {
            connected = false;
            try { peer.Close(); } catch { }
        }
    }

    public void Disconnect()
    {
        connected = false;
        shuttingDown = true;

        lock (sendLock)
        {
            try { writer?.Close(); } catch { }
            writer = null;
        }

        try { client?.Close(); } catch { }
        client = null;

        try { listener?.Stop(); } catch { }
        listener = null;

        if (remotePlayer != null)
            Destroy(remotePlayer);

        remotePlayer = null;
        while (incoming.TryDequeue(out _)) { }
    }

    private void OnDestroy()
    {
        Disconnect();
    }

    private void OnGUI()
    {
        const int panelWidth = 390;
        GUILayout.BeginArea(new Rect(16, 16, panelWidth, 238), GUI.skin.box);
        GUILayout.Label("GTA64A  •  DIRECT PLAY");
        GUILayout.Label("┌────┐  BY SKIPGAMES\n│ SK │  Player-hosted peer-to-peer\n└────┘");
        GUILayout.Space(4);
        GUILayout.Label(status);

        GUILayout.BeginHorizontal();
        GUILayout.Label("Host IP", GUILayout.Width(58));
        address = GUILayout.TextField(address);
        GUILayout.Label("Port", GUILayout.Width(34));
        string portText = GUILayout.TextField(port.ToString(), GUILayout.Width(64));
        if (int.TryParse(portText, out int parsedPort)) port = parsedPort;
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Host game")) Host();
        if (GUILayout.Button("Join IP")) Join();
        if (GUILayout.Button("Disconnect"))
        {
            Disconnect();
            status = "Offline";
        }
        GUILayout.EndHorizontal();

        if (GUILayout.Button("Rockstar Games logo / source"))
            Application.OpenURL("https://www.freelogovectors.net/rockstar-games-logo-eps-pdf-files/");

        GUILayout.EndArea();
    }
}
