# GORRILA GORE

GORRILA GORE is being migrated to Godot 4 so Android APKs can be exported by GitHub Actions without Unity licensing.

## Build in GitHub

The workflow at `.github/workflows/build-android.yml` runs on pushes to `main` or manually from **Actions → Build Godot Quest APK → Run workflow**. It installs Godot 4.4.1 export templates and Android SDK/NDK tools, exports an ARM64 APK, and uploads it as the `GorrilaGore-Quest-APK` artifact. It does not require Unity credentials.

After a successful run, open the workflow run and download the APK from **Artifacts**. The APK is an unsigned-for-store development build suitable for sideloading after enabling app installs from the chosen source on the Quest.

## Local development

Install Godot 4.4.1 Standard, open this folder, and run `scenes/Main.tscn`. To export locally, install Android export templates and configure Android SDK/Java under **Editor Settings → Export → Android**.

## Current implementation

The project now contains a Godot XR lobby scene, an OpenXR player rig with hand-contact locomotion, keyboard movement for desktop testing, original procedural lobby/portal geometry, and a clear offline status when online services are not configured.

This is an early playable foundation, not the complete game specification. Multiplayer rooms/voice, verified Meta identity, server-authoritative owners and rewards, persistent progression, remaining maps, monster abilities, and production art/audio still need real provider setup and implementation. The game deliberately does not claim online play or account saving until those services are connected.
