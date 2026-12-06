# AGENTS.md — Context for AI Coding Tools

AI tools should read this file before modifying the project. Keep it accurate and up to date.

## The Game

Swipemata is a hybrid-casual 2D puzzle game designed for Android portrait orientation and one-thumb controls. The planned core gameplay involves selecting shapes to control robots and solve short puzzles. The current implementation includes a Home screen, a Level greybox, scene navigation, and a persistent DNA Sparks currency. The planned meta layer uses currency for future progression and upgrades. The complete puzzle mechanics and upgrade system are not yet implemented.

## Tech

- Engine: Unity 6.6.7f1
- Language: C#
- Target: Android, portrait orientation
- UI: Unity Canvas and TextMeshPro
- Rendering: Universal Render Pipeline (URP)
- Persistence: Unity PlayerPrefs, accessed through SaveService
- Minimum Android API Level: 29

## Architecture

### Scenes

1. **Bootstrap** — initializes services and automatically opens Home.
2. **Home** — displays DNA Sparks, the Play button, the currency test button, and the sound setting.
3. **Level** — displays the current greybox level and provides navigation back to Home.

Bootstrap must be the first scene in the Build Profiles Scene List.

### Assemblies

- `Swipemata.Game` — gameplay and scene-related scripts.
- `Swipemata.Services` — service interfaces and implementations.

Game references Services. Services must never reference Game.

### Services

- `ISaveService` — defines the persistence interface.
- `SaveService` — reads and writes persistent integer values using PlayerPrefs.
- `SettingsService` — manages the persistent `SoundOn` preference.
- `Services` — central registry for accessing initialized services.

### Initialization Order

1. Bootstrap scene starts.
2. Bootstrapper calls `Services.Initialize()`.
3. SaveService is initialized first.
4. SettingsService is initialized using ISaveService.
5. Home scene opens when initialization is complete.

### Saved Data

- `dna_sparks` — integer currency, default value 100.
- `SoundOn` — persistent setting, ON by default.

The SoundOn setting is stored and displayed in Home. An audio system is not yet connected.

### Project Structure

- `Assets/Scenes/` — Unity scenes.
- `Assets/Scripts/Game/` — scene controllers, UI and navigation.
- `Assets/Scripts/Services/` — services and interfaces.
- `Assets/Settings/` — rendering and related configuration.
- `ProjectSettings/` — Unity project configuration.

## Rules for AI

- Follow the existing folder structure and naming. Do not create new top-level folders.
- Do not invent Unity APIs or claim unimplemented functionality works.
- Do not change Player Settings, package name, API levels or build settings unless asked.
- Game screens must use `Services` instead of accessing PlayerPrefs directly.
- Maintain one-way assembly dependencies: Game → Services.
- Preserve the existing Bootstrap → Home → Level navigation.
- Keep changes small and explain what changed and why.
- Test code changes in Unity and check the Console for errors.
- Never commit secrets, keystores, passwords or API keys.
- Record important architecture decisions in DECISIONS.md.

## Conventions

- Use PascalCase for class names, public methods and properties.
- Use camelCase for private fields and local variables.
- Prefix interface names with `I`.
- Keep one primary C# type per file.
- Place gameplay and UI scripts under `Assets/Scripts/Game/`.
- Place service implementations and interfaces under `Assets/Scripts/Services/`.
- Use MonoBehaviour for scene components and regular C# classes for services.
- Use descriptive English names for classes, methods and files.
- Review and test AI-generated code before committing it.

## AI Usage

AI assistance is optional. ChatGPT was used to assist with Unity setup, service architecture, C# implementation and troubleshooting. Code suggestions were applied and tested manually. Documentation must reflect the actual project state.


