# Fall Down - Hyper-Casual Unity Prototype

This repository contains a simple, student-friendly prototype setup for a **3D endless "Fall Down" game** in Unity LTS.

## 1) Required GameObject Hierarchy

Create a new **3D (URP or Built-in)** Unity project, then create this hierarchy in your scene:

- `GameManager`
  - `Canvas`
    - `ScoreText`
    - `GameOverPanel`
      - `GameOverText`
      - `RestartButton`
- `Spawner`
- `Player` (Sphere)
- `Main Camera`
- `Directional Light`

Optional organization:
- `Environment`
  - `PlatformPrefab` (used as prefab asset, not kept active in scene)

## 2) Scripts and Where to Attach

- Attach `GameManager.cs` to `GameManager`
- Attach `PlatformSpawner.cs` to `Spawner`
- Attach `PlayerController.cs` to `Player`
- Attach `CameraFollow.cs` to `Main Camera`

## 3) Scene Setup Steps

### A. Player Setup
1. Create a Sphere named `Player`.
2. Add/verify components:
   - `Rigidbody`
     - Use Gravity: **On**
     - Is Kinematic: **Off**
     - Collision Detection: **Continuous Dynamic**
     - Constraints: freeze `Rotation X` and `Rotation Z` (optional for stability)
3. Tag: leave as `Untagged`.
4. Position: `(0, 2, 0)`.

### B. Platform Prefab Setup
1. Create an empty object named `PlatformPrefab`.
2. Add a Cylinder child named `RingMesh`:
   - Scale: `(8, 0.4, 8)`
3. Create a Cube child named `GapCutter`:
   - Scale around `(3, 1, 6)`
   - Position it so it removes a radial section of the ring.
4. On the parent `PlatformPrefab`, add components:
   - `Mesh Collider` (Convex **Off**) OR several primitive colliders around the ring.
5. Use ProBuilder/CSG workflow to subtract `GapCutter` from ring mesh, or import a pre-made ring mesh with a gap.
6. Ensure parent object has tag **Platform**.
7. Save parent as prefab in `Assets/Prefabs/PlatformPrefab.prefab`.

> Important: The collider must exist only on the solid ring area. The gap must have no collider.

### C. Spawner Setup
1. Create `Spawner` at `(0, 0, 0)`.
2. Add `PlatformSpawner` and set:
   - `Player` = Player transform
   - `Platform Prefab` = your platform prefab
   - `Initial Pool Size` = 24
   - `Visible Platform Count` = 18
   - `Vertical Spacing` = 2.8
   - `Start Y` = 0
   - `Despawn Offset Above Player` = 8
   - `Random Rotation Step` = 30

### D. Camera Setup
1. Position camera initially at `(0, 10, -10)`, rotation approx `(35, 0, 0)`.
2. Add `CameraFollow`:
   - `Target` = Player
   - `Offset` = `(0, 8, -10)`
   - `Follow Speed` = 8

### E. UI Setup
1. Create `Canvas` (Screen Space - Overlay).
2. Add `ScoreText` (UI Text): top-left, text `Score: 0`.
3. Add `GameOverPanel` full-screen panel (disabled by default).
4. Add centered `GameOverText` with text `Game Over`.
5. Add `RestartButton` under panel:
   - Text: `Restart`
   - OnClick → drag `GameManager` and choose `GameManager.RestartGame()`.

### F. GameManager Setup
1. Attach `GameManager` script.
2. Assign references:
   - `Player` = Player object with `PlayerController`
   - `Platform Spawner` = Spawner object
   - `Score Text` = ScoreText (UI Text)
   - `Game Over Panel` = GameOverPanel
   - `Score Multiplier` = 1

## 4) Inspector Values (Recommended Defaults)

### PlayerController
- Horizontal Speed: `10`
- Horizontal Clamp: `4.5`
- Input Sensitivity: `0.02`
- Smoothing: `12`

### PlatformSpawner
- Initial Pool Size: `24`
- Visible Platform Count: `18`
- Vertical Spacing: `2.8`
- Start Y: `0`
- Despawn Offset Above Player: `8`
- Random Rotation Step: `30`

### CameraFollow
- Offset: `(0, 8, -10)`
- Follow Speed: `8`

### GameManager
- Score Multiplier: `1`

## 5) Controls

- **Desktop**: Hold left mouse button and drag left/right to move the player horizontally.
- **Mobile**: Touch and drag left/right.
- The ball always falls due to gravity.

## 6) Game Rules

- Falling through platform gaps is safe.
- Colliding with a platform (`Platform` tag) triggers game over.
- Score increases by downward distance travelled.

## 7) Mobile Build Steps

### Android
1. File → Build Settings → switch platform to Android.
2. Player Settings:
   - Set package name (e.g., `com.student.falldown`).
   - Set minimum API according to your target devices.
3. Connect device (USB debugging on) or build APK/AAB.
4. Build and Run.

### iOS
1. File → Build Settings → switch platform to iOS.
2. Set bundle identifier in Player Settings.
3. Build Xcode project.
4. Open in Xcode, set signing team, run on device.

## 8) Performance Notes

- Platforms use pooling (`Queue<GameObject>`) to avoid frequent Instantiate/Destroy.
- Spawner only keeps a bounded active platform count.
- No LINQ/alloc-heavy operations in gameplay loops.
- Physics handled by `Rigidbody`; only horizontal velocity is adjusted.

## 9) Beginner Extension Ideas

- Add coins and combo multipliers.
- Add different platform materials/colors per depth.
- Add simple haptic feedback on game over.
- Add start countdown and best-score persistence (`PlayerPrefs`).
