# Останній рубіж — Unity prototype foundation

This folder starts the migration away from the old Java/OpenGL blockout.

## Included
- Third-person character motor with walk, sprint, jump and crouch input.
- Shoulder camera with mouse look and collision avoidance.
- Procedural island terrain bootstrap for the original Greystone map.

## Not included yet
This is **not a playable APK** and not a PUBG-quality demo. Character meshes, rigged animations, clothing/armor assets, weapons, buildings, vegetation, mobile touch controls, audio, optimization, Android build settings and multiplayer backend still need to be added and tested.

## Unity setup
Create a Unity 2022.3 LTS or newer 3D project, copy `Assets/Scripts` into its Assets folder, add a TerrainBootstrap object with GreystoneTerrainBootstrap, create a humanoid player with CharacterController and Animator, and assign the camera target. The controller currently uses Unity's legacy Input Manager; configure it in Player Settings.

All art and the Greystone map must be original assets; PUBG is a gameplay/visual reference only.