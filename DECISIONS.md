# Decision log

Add an entry every time the team makes a real choice: a tool, a design, a trade-off.
About 1–2 entries a week. Newest at the top. Write the reasoning yourselves; AI may fix the wording.

## Template
```
## YYYY-MM-DD — [The decision, in a few words]
Options: [A] / [B] / [C]
Chose: [what] — [why]
AI: [what the AI suggested, and what you did with it — or "not used"]
Who: [name(s)]
```

## Example
```
## 2026-11-20 — Save progress locally first
Options: PlayerPrefs / JSON file / Cloud Save
Chose: JSON file now, Cloud Save later
Why: works offline, easy to move later
AI: suggested a SQLite database — rejected, too heavy for one save file
Who: Yuval
```

---

<!-- Your entries start here -->

# Decision log

This file documents the team's game design and engineering decisions.

## 2026-11-05 : Choose Swipemata as my mobile game concept

**Options:** One-thumb endless runner / Sorting puzzle / Gesture-based autonomous robot puzzle (Swipemata)

**Chose:** Swipemata — a hybrid-casual puzzle game where drawing a circle, straight line, or zigzag creates a robot with a specific autonomous behavior.

**Why:** The concept fits the course requirements: Android portrait mode, one-thumb controls, 1–3 minute sessions, a simple core loop, and measurable goals. The initial version can be developed with three levels and a small upgrade system. It also offers meaningful software engineering challenges, including gesture recognition, finite-state machines, data-driven levels, and saving player progress. We chose to limit the initial scope to three predefined gestures instead of implementing unrestricted drawing recognition or complex AI models.

**AI:** ChatGPT helped brainstorm different game concepts, suggested the shape-to-robot mechanic, and assisted with drafting the pitch and decision log. The final choice and scope are reviewed and approved.

**Who:** Wardah Abu Freih



## Milestone 2 — Android Configuration Decision

**Decision:** Use Minimum API Level 29 (Android 10).

**Reason:**
API Level 29 provides compatibility with Android 10
and newer devices while keeping the supported
Android version range reasonably broad.

**Implementation:**
The Android minimum API level is configured in
Unity Player Settings.

**AI Assistance:**
ChatGPT was used as a development assistant for
Unity UI setup, scene navigation, Android build
configuration, troubleshooting, and documentation.

The suggested steps were reviewed and applied
manually in Unity. The Home → Level → Home
navigation was tested in the Unity Editor.

**Outcome:**
The Android APK was built successfully using Unity.


The Home → Level → Home flow was also verified on a physical Android device.




## 2026-12-06 — Save Data Through an Interface

**Decision:** Use ISaveService instead of accessing
PlayerPrefs directly from game screens.

**Alternatives:**
- Access PlayerPrefs directly from UI scripts.
- Use ISaveService with a separate SaveService.
- Use a cloud-based saving system.

**Chosen solution:**
ISaveService with SaveService.

**Reason:**
Separating game logic from data storage makes
the code easier to maintain, test, and extend.

Home accesses saved data through Services.
SaveService is responsible for PlayerPrefs.

SettingsService also uses ISaveService to
persist the SoundOn preference.

**AI Usage:**
ChatGPT assisted with the service architecture
and C# implementation. The code was reviewed
and tested manually in Unity Editor.

**Verification:**
- DNA Sparks persist between Play Mode sessions.
- SoundOn persists between Play Mode sessions.
- Bootstrap initializes both services in order.
- No Console errors were observed during testing.




### Milestone 4 — Visual Art Scope

**Decision:** Complete the required Home screen artwork and Android app icon during Milestone 4. Defer full visual polish of the Level board, robot character, crystals, and CIRCLE/LINE/ZIGZAG controls to later milestones.

**Rationale:** Prioritize the playable loop, persistent economy, upgrade system, and required deliverables while keeping the Level screen functional. Full visual consistency across all gameplay elements will be addressed in future development stages.



### Milestone 4 — Economy Design Decisions

**Decision:** Use a configuration-driven economy with the following values:

- Starting Coins: 0 DNA Sparks
- Win Reward: 25 DNA Sparks
- First Upgrade Price: 50 DNA Sparks
- Upgrade Price Growth: 1.5

**Rationale:** Players can afford their first robot upgrade after two wins, creating an early sense of progression. The 1.5 growth multiplier increases upgrade costs gradually while keeping later upgrades achievable.

**Economy Validation:** The Economy Sheet uses an assumed average of three wins per session. Both economy balance checks return "Yes" under this assumption.

**Future Review:** Revisit the three-wins-per-session assumption after Milestone 6. If rewards, upgrade prices, or gameplay pacing change, update the Economy Sheet and verify both balance checks again.

**Implementation Note:** Upgrade prices are calculated from `EconomyConfig`, and player progress is persisted using the save service.




  
