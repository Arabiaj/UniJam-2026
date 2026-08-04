Cutscene wiring instructions

1) Create a UI Canvas (Screen Space - Overlay) and add a full-screen Image as a child.
   - Set the Image color to black (RGBA 0,0,0,0) so it's initially transparent.
   - Assign that Image to CutsceneController.fadeImage in the Inspector.

2) Add an empty GameObject to the scene and attach the CutsceneController script.
   - Assign the fade Image, an AudioSource (optional) and the rumble clip.
   - Set the respawnPoint to a Transform where you want the player placed after the cutscene.
   - Add any floor GameObjects to the floors array so they are toggled during the cutscene.

3) Ensure your Artifact GameObject has a Collider with "Is Trigger" checked and the Artifact script attached.
   - Assign the CutsceneController reference on the Artifact (or leave blank to auto-find).

4) Player requirements:
   - The player GameObject should be tagged "Player".
   - If using CharacterController, the cutscene teleports correctly (script disables/enables controller during teleport).

5) Camera notes:
   - CameraShake moves Camera.main.localPosition briefly. If your camera is controlled by Cinemachine or other systems, integrate a proper shake instead.

6) Test flow:
   - Start scene, walk the player into the artifact trigger. On pickup the rumble plays, screen shakes, fades to black, floors are toggled, player teleports to respawn, and the screen fades back.
