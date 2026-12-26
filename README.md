# EdBytes Game Development Internship – Milestone 5

**Task:** A Finish Point and Replay (Unity 6)

## Controls
- **Move Left / Right:** `A` / `D` or `Left` / `Right` Arrow keys
- **Jump:** `Space` (when grounded)
- **Replay:** Click the **Play again** button after reaching the Goal

## Features Implemented
- **Player Movement & Jumping (`Assets/EdBytes/PracticePlayer.cs`):** Horizontal movement (`horizontal * 4f`), grounded check, and upward jump impulse (`7f`) on `Space`. Input and velocity stop when `won` is `true`.
- **Goal & Win State (`Assets/EdBytes/PracticeGoal.cs`):** Detects when the player enters the Goal trigger at the end of the practice path (`(8, 0)`), triggers win once (`triggered` guard + local `hitPlayer` check), sets `player.won = true`, displays `"Level completed"`, and shows the `"Play again"` button.
- **Scene Replay (`Assets/EdBytes/PracticeGoal.cs`):** Clicking `"Play again"` reloads the active `Practice` scene via `SceneManager.LoadScene`, resetting player position, `won` state, coin count (`PracticeScore.Awake`), and collectibles.
- **Coins & Hazard (`Assets/EdBytes/PracticeCoin.cs`, `Assets/EdBytes/PracticeHazard.cs`):** Coins increment `PracticeCoin.count` once and are destroyed; the hazard respawns the player to `spawn` (ignored after winning).
- **Scene Setup (`Assets/Editor/BuildPracticeScene.cs`):** Generates `Assets/Practice.unity` and registers it in `EditorBuildSettings`.
- **Automated Verification (`Assets/Tests/Milestone5PlayModeTests.cs`):** Unity PlayMode test verifying coin collection, hazard respawn, goal win, movement stop, repeated-trigger protection, replay reset, and second run completion.
## Gameplay Demo Video

**Watch the Milestone 5 gameplay demonstration:**

[Watch Demo Video] https://drive.google.com/file/d/15PRFZ5FnP9lkuGfkcSKssV9GW-zylpWK/view?usp=drivesdk

### Demonstrated Features
- Player reaches the finish point.
- Win message appears when the goal is reached.
- Player movement stops after winning.
- Play Again button restarts the scene.
- Second gameplay run works successfully.

### Technologies Used
- Unity 6
- C#
- Unity 2D Physics
- Box Collider 2D
- Rigidbody 2D
