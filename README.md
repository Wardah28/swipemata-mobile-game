# Swipemata

**Team:** Wardah Abu Freih
**Course:** Mobile Game Development, Shenkar

## The game in one sentence
Swipemata is a one-thumb, portrait Android puzzle game in which players draw simple shapes to spawn autonomous robots that solve short challenges, earn DNA Sparks, and upgrade their lab.

## How to open and build
1. Open the project in Unity 6 LTS (the exact version is on Moodle).
2. File → Build Profiles → Android → Switch Platform.
3. Build and run on an Android phone.

## Repo map
| File | What it is |
| --- | --- |
| `pitch.md` | One-page pitch of the game |
| `DECISIONS.md` | Every real decision the team made, and why |
| `AGENTS.md` | Context for AI coding tools: architecture, rules, conventions |

> **Note:** Swipemata is a working title; the commercial name may change following availability checks.



## UI Concept Art

[View all eight Swipemata concept screens](docs/concept-art/)

These images represent the planned visual design.
The Milestone 2 implementation uses greybox UI.




## Milestone 2 — Android Greybox

### Project Information
- Game: Swipemata
- Engine: Unity 6.6.7f1
- Platform: Android (Portrait)
- Scenes: Home and Level
- Scene Navigation: Home → Level → Home
- Minimum Android API Level: 29

### Unity Project
The Unity project is located in the [Swipemata folder](Swipemata/).

### Device Simulator Screenshots
- [Notched Phone Screenshot](docs/milestone-2/simulator_notched.png)
- [Classic 16:9 Phone Screenshot](docs/milestone-2/simulator_16x9.png)

### Real Device Demonstration
- [Watch the Android Demo Video](docs/milestone-2/phone_demo.mp4)

### Implementation
The milestone includes a Home screen and a Level screen,
responsive Canvas UI, safe-area handling, and scene
navigation using the ScreenFlow script.

### Development Notes
Android configuration decisions and AI-assisted
development notes are documented in [DECISIONS.md](DECISIONS.md).



## Milestone 3 — Architecture

The game starts in the Bootstrap scene, initializes
SaveService and SettingsService in order, and then
opens Home.

### Architecture Diagram

![Swipemata Architecture](docs/milestone-3/architecture.png)



