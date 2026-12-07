# Unity setup

## Install from Git

Use Unity Package Manager:

1. Open **Window → Package Manager**.
2. Select **+ → Add package from git URL**.
3. Paste `https://github.com/sofbflt-cloud/Engin.git#main`.

The repository root contains `package.json`, so the repository URL can be used directly as a UPM Git package.

## Configure engine audio

Add an `EngineAudioController` component to a GameObject.

- **Base Loop**: recommended; assign a seamless engine loop that can cover the full RPM range.
- **Idle Layer**: optional recording focused on idle/low RPM.
- **Mid Layer**: optional recording for mid-range RPM.
- **High Layer**: optional recording for high RPM.
- Set the RPM thresholds to match the engine simulation.
- Set `Master Volume`, `RPM Smoothing`, and the base pitch range to taste.

The source clips should be set to loop in the AudioSource. The component also enforces AudioSource.loop at runtime. For best results, edit the audio so the loop boundary is clean and does not click.

Call `SetEngineState(rpm, load01)` whenever your engine simulation updates. RPM is clamped to the configured range and load is clamped to 0..1.

## Import the GLB models

Use a compatible glTF importer (for example, glTFast) in the Unity version used by your project. The repository includes a ZIP archive of glTFast source, but that archive is not automatically installed as a package dependency.

Extract any ZIP asset collection before importing its contents. Inspect each extracted folder and its license file before using the models in a shipped build.

## FBX-named text files

The repository preserves the original names `car-engine.fbx.txt` and `v8-engine.fbx.txt`. Unity will not automatically treat these as FBX files. Do not simply remove `.txt`; first verify that the contents are a valid FBX file (ASCII or binary) and that the file is complete.
