# AirHockey3d

AirHockey3d is a 3D arcade air hockey game built with **Unity 6** (`6000.4.1f1`). Originally created as a Unity 4.5 project, it has been upgraded with planar air-hockey collision physics, touch-friendly mobile controls, a host-authoritative simulation model, server-driven AI difficulty tiers, a first-run tutorial shell, HiDPI scaling, and automated GitHub Actions workflows.

## AI / LLM Training Notice

> **Please do not use this codebase to train any LLM or AI model without prior intimation.**
>
> This repository (source code, documentation, and original assets) is requested not to be ingested, scraped, or used for training, fine-tuning, or evaluating any large language model (LLM) or AI/ML system without prior written intimation to **Rakesh kumar Raparla** (`raparla.rakesh@gmail.com`).

## Key Features

- **Planar Air-Hockey Physics (`Assets/Scripts/AirHockey/`)**:
  - Rail reflections with tuned restitution (`0.82`) and light tangential friction (`0.10`).
  - Heavy-mallet impulse math driven by planar swing velocity, air-cushion drag, planar speed capping, and swept anti-tunneling checks against rails.
  - Runtime-assigned `PhysicsMaterial` presets (`AirHockeySurfaceMaterials`) for the puck, rails, table, and mallets.
- **Mobile Controls & Authoritative Simulation (`Assets/Scripts/Mobile/`, `Assets/Scripts/Net/`)**:
  - Touch-first pointer handling (`PointerInput`) locked to a 60 FPS landscape mobile profile (`MobilePlayProfile`).
  - Single-owner host simulation (`AuthoritativeMatch`) with sequence-guarded command ingress, boundary/speed clamping (`TableRules`), and interpolated snapshot playback (`SnapshotBuffer`).
- **Tutorial, AI Tiers & Graphics Quality (`Assets/Scripts/Net/AiOpponent.cs`, `Assets/Scripts/Mobile/PlayShell.cs`)**:
  - Server-driven `Easy`, `Medium`, and `Hard` AI opponents differing in reaction delay, lead factor, aim error, and speed scale.
  - First-run tutorial and practice mode selector with runtime `Low` / `Medium` / `High` graphics tiers (`GraphicsTierSettings`).
- **HiDPI Display Scaling & Shaders (`Assets/Scripts/Presentation/`, `Assets/Resources/`)**:
  - DPI- and resolution-aware UI scaling, render scale targets, and MSAA tiering (`DisplayScale`).
  - Custom arcade surface (`AirHockeySurface.shader`) and camera grading (`AirHockeyGrade.shader`) shaders (`TablePresentation`).
- **Standalone Simulation Checks (`tools/PuckPhysicsTests/`)**:
  - .NET 8 console test suite validating rail/mallet collision math, command ordering, paddle clamping, snapshot interpolation, AI behavior, and display scaling outside the Unity Editor.
- **CI/CD Workflows (`.github/workflows/`)**:
  - `dev.yml`: Runs simulation checks on pull requests and pushes to `main`; optionally builds a development Android APK when Unity license secrets are configured.
  - `prod.yml`: Runs simulation checks and builds release Android (`.aab`) / exported iOS Xcode projects on `v*` tags when release secrets are configured.

## Requirements

- **Unity Editor:** `6000.4.1f1` (see `ProjectSettings/ProjectVersion.txt`)
- **.NET SDK:** `.NET 8.0` SDK (for running `tools/PuckPhysicsTests`)
- **Platforms:** Android, iOS, and desktop (Windows / macOS / Linux)

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/RockyRocks/AirHockey3d.git
   cd AirHockey3d
   ```
2. Open **Unity Hub**, select **Add → Add project from disk**, and choose the `AirHockey3d` folder.
3. Open the project in Unity `6000.4.1f1`.
4. Open `Assets/Scenes/Airhockey.unity` (or `Assets/Scenes/MainMenu.unity`) and press **Play**.

## Running Simulation Tests

You can run the headless physics, networking, AI, and display-scaling checks without launching Unity:

```bash
dotnet run --project tools/PuckPhysicsTests/PuckPhysicsTests.csproj
```

## Project Structure

```text
AirHockey3d/
├── .github/workflows/          # Development and production CI workflows
├── Assets/
│   ├── 3dModels/               # 3D models (paddles, tables, pucks)
│   ├── Editor/                 # Build profile & mobile platform target scripts
│   ├── Materials/              # Shared materials
│   ├── Prefabs/                # Reusable Unity prefabs
│   ├── Resources/              # Runtime shaders (AirHockeySurface, AirHockeyGrade)
│   ├── Scenes/                 # Unity scenes (MainMenu, Airhockey, etc.)
│   └── Scripts/
│       ├── AirHockey/          # Puck physics, collision math, player & AI controllers
│       ├── Compat/             # Unity 6 compatibility shims (LegacyWww)
│       ├── Mobile/             # Mobile profile, pointer input, graphics tiers, tutorial UI
│       ├── Net/                # Authoritative match loop, snapshot buffer, AI opponent
│       ├── Presentation/       # HiDPI scaling and table surface/grade presentation
│       └── UI/                 # Legacy UI and input scripts
├── Packages/                   # Unity Package Manager manifest and lockfile
├── ProjectSettings/            # Unity 6 project settings
├── tools/PuckPhysicsTests/     # Standalone .NET 8 simulation verification suite
├── LICENSE                     # MIT License + AI/LLM Training Notice
└── README.md
```

## Known Issues & Open Work

Active bugs, Unity 6 follow-ups (legacy WebPlayer shims, CI build settings, AI velocity sampling, UI input isolation, and third-party asset cleanup) are tracked in [GitHub Issues](https://github.com/RockyRocks/AirHockey3d/issues).

## Third-Party Assets

Original game code and documentation are licensed under the MIT License. Bundled third-party packages under `Assets/` (including HOTween/Holoville [MIT], FX Pack / `SmoothCameraOrbit.cs`, legacy Facebook SDK, SimpleJSON, and Unity Standard Assets Image Effects) remain under their respective original licenses and notices.

## License

Licensed under the **MIT License** — see the [LICENSE](LICENSE) file for details.

Copyright (c) 2026 **Rakesh kumar Raparla** (`raparla.rakesh@gmail.com`).
