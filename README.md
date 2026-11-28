# GTA64A

A Unity open-world fan prototype.

## Loading screen

`MenuLoadingScreen.cs` provides an animated loading panel for the menu-to-game scene transition. Add it to the Menu scene, assign the loading `CanvasGroup`, `Slider`, and `TMP_Text` fields, and ensure `MainScene` is enabled in Build Settings. The old `Menu.cs` remains for compatibility, but prefer calling `MenuLoadingScreen.OnStartClick()`.

## Direct-IP peer-to-peer play

`DirectIpPeer.cs` is an optional direct TCP prototype. It has no dedicated server or relay and synchronizes only player position and rotation.

1. Add the component to an active scene object.
2. Assign the local player and remote-player prefab.
3. Host the session, share the reachable IP and TCP port, or join it directly.
4. Internet play may require host firewall/router TCP port forwarding.

## NEXTNOX Unity guard

`NextnoxUnityGuard.cs` is opt-in Unity error feedback support. It logs a crash report locally and opens a prefilled email draft only for an exception. It asks no hidden questions and has no shipped credentials or automatic network submission.

Use the contextual action **Reset one-time feedback prompt** in the Inspector to test the feedback flow again. The report is created in `Application.persistentDataPath/NEXTNOX`.

## Branding

The interface includes an original text-based `SK` monogram and **BY SKIPGAMES** credit. Rockstar, GTA, and related marks belong to their respective owners; this project is not affiliated with or endorsed by Rockstar Games or Take-Two.

<a href="https://www.freelogovectors.net/rockstar-games-logo-eps-pdf-files/"><img src="https://www.freelogovectors.net/wp-content/uploads/2023/11/rockstar-games-logo_freelogovectors.net_.png" alt="Rockstar Games Logo"></a>
