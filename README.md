# GTA64A

A Unity open-world prototype.

## Direct-IP peer-to-peer play

`Assets/Scripts/DirectIpPeer.cs` adds an optional two-player connection panel. Put the component on an active scene object, assign the scene's local player `Transform` and a remote-player prefab in the Inspector, and ensure both players use the same build and scene.

- The host clicks **Host game** and shares their reachable IP address and configured TCP port (default `7777`).
- The other player enters that address and clicks **Join IP**.
- This is player-hosted direct TCP: there is no dedicated game server, matchmaking service, or relay. The host's game listens for one peer. For internet play, the host usually needs to allow/forward the TCP port through their firewall/router. Same-network play can use the host's local IP.
- NAT/firewall restrictions can prevent direct connections. This implementation does not provide NAT traversal.
- The prototype synchronizes only player position and rotation. Vehicles, NPCs, missions, combat, and world state are not synchronized.

## Branding

The connection panel shows an `SK` monogram and **BY SKIPGAMES** credit. It also includes a button linking to the Rockstar Games logo source. The logo is not bundled as a game asset. Any in-game logo copy should be appropriately licensed and added to Unity as a UI texture.

Rockstar Games and its marks belong to their respective owners. This fan project is not affiliated with or endorsed by Rockstar Games.

<a href="https://www.freelogovectors.net/rockstar-games-logo-eps-pdf-files/"><img src="https://www.freelogovectors.net/wp-content/uploads/2023/11/rockstar-games-logo_freelogovectors.net_.png" alt="Rockstar Games Logo"></a>
