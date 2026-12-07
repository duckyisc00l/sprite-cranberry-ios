# sprite-cranberry-ios

Private iPhone port of *Thirstiest Time Of The Year Reimagined* (Wanna Sprite Cranberry fan game, Unity 2021.3.6f1, Mono, HDRP) by 5to55. All rights in the game belong to its creator. **Keep this repo private.**

Route (apk-to-ipa skill, step U7): recover the Unity project with AssetRipper, move HDRP to URP for iPhone, build with Unity on GitHub Actions.

- `recover` workflow: game archive (branch `data`, in parts) -> recovered project on branch `project-sprite`, reports on `r-recover`.
- `unity-build` workflow: project branch -> compile check, Simulator run or unsigned IPA.
