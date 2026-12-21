# GORRILA GORE

Unity project foundation for a Meta Quest VR game. This repository currently contains Phase 1 foundations only; gameplay, connected multiplayer, persistent accounts, and a release APK are not implemented yet.

## Requirements

- Unity `2022.3.62f1` with Android Build Support, Android SDK & NDK Tools, and OpenJDK installed
- A Meta Quest headset for device testing
- Git and Git LFS if large binary assets are added later

The Unity Package Manager manifest includes Input System, XR Plug-in Management, XR Core Utilities, and OpenXR. In Unity, open **Edit > Project Settings > XR Plug-in Management**, install/enable the OpenXR provider for Android, and configure the Meta Quest feature group supported by the installed OpenXR package. Confirm the provider is enabled before building; package installation alone does not configure a runtime or prove headset compatibility.

## Local Android build

1. Open this folder in Unity `2022.3.62f1` and allow Package Manager to resolve packages.
2. Add/enable Android OpenXR in XR Plug-in Management and install Android build modules if missing.
3. Build from **File > Build Settings > Android** with ARM64/IL2CPP selected, or invoke `GorrilaGore.Editor.QuestAndroidBuild.Build` from a Unity batch build.
4. The build entry point creates a minimal bootstrap scene when needed and writes `Artifacts/GorrilaGore-Quest.apk`.

The bootstrap scene is scaffolding, not a playable game. A successful Unity build still requires a valid Android toolchain and an OpenXR configuration compatible with the target Quest device.

## GitHub Actions APK build

The workflow `.github/workflows/build-android.yml` runs on pushes to `main` and manually through **Actions > Build Quest Android APK > Run workflow**. Add these repository Actions secrets before running it:

- `UNITY_LICENSE`: Unity license contents in the format supported by GameCI
- `UNITY_EMAIL`: Unity account email
- `UNITY_PASSWORD`: Unity account password

The workflow fails early with an actionable error if any Unity licensing secret is absent. It uploads the generated APK as the `GorrilaGore-Quest-APK` artifact. No service credentials are currently required; multiplayer, identity, voice, and persistence providers have not been selected or connected.

## Current implementation boundary

Implemented: Unity project/package foundation, Android manifest, ARM64/IL2CPP build entry point, bootstrap/map scene generation, VR arm locomotion, hand animation hooks, comfort settings, room/network interfaces, server-profile/progression contracts, cosmetic and monster definitions, owner/moderator authorization models, event state, VR menus, lobby safe-zone hooks, and GitHub Actions build workflow.

External setup still required: a real Meta identity/provider integration, dedicated or hosted multiplayer transport and voice chat, server authority endpoints, persistent database/backend credentials, and production licensed art/audio assets. The repository intentionally does not contain placeholder credentials or fake online behavior. The Unity editor can regenerate all original scaffold scenes from `QuestAndroidBuild.Build`; no Unity map assets or APK can be produced on this host because Unity is absent.
