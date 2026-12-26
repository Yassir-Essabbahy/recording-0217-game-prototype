# Recording 02:17

Found-footage psychological horror prototype in Unity.

- Camcorder-style presentation
- Spatial audio and environmental interactions

[Play on itch.io](https://yassir001.itch.io/recording-0217)

## 📹 Core Mechanics & Design

* **Spatial Acoustic Storytelling**:
  * Zone-based environmental audio cues (`room1.wav`, `room2.wav`) that dynamically shift volume and low-pass filtering based on open and closed door states.
  * Realistic physical door manipulation audio (creaking hinges, lock latches, distant knocks).
* **Found-Footage Camcorder Interface**:
  * Authentic 4:3 aspect ratio framing with date, battery indicator, and timecode HUD locked at `02:17 AM`.
  * Analog lens distortion, chromatic aberration, and tape tracking interference.
* **Environmental Exploration & Level Design**:
  * Tight corridors, oppressive ceiling heights, and claustrophobic domestic rooms designed to elicit tension through negative space.

---

## 📁 Repository Structure

```
Assets/
├── Audio/                      # Spatialized atmospheric sound cues (doors, room ambiences)
├── Images/                     # Controls UI overlays and title cards
├── Scripts/                    # Player movement, camera sway, and audio trigger zones
├── Scenes/                     # Prototype residential interior scenes
└── Prefabs/                    # Interactive door rigs, light fixtures, and props
```

---

## 🎮 Controls

| Action | Control |
| :--- | :--- |
| **Move** | `W`, `A`, `S`, `D` |
| **Look** | Mouse |
| **Interact / Open Door** | `E` or `Left Click` |
| **Sprint** | `Left Shift` |
| **Zoom Camcorder** | `Right Click` |

---

## 💻 Unity Setup

1. Clone repository:
   ```bash
   git clone https://github.com/Yassir-Essabbahy/Recording0217Porject.git
   ```
2. Open with Unity Hub (Unity 2022.3 LTS or Unity 6).
3. Load `Assets/Scenes/Main.unity` and hit Play.

---

## 👨‍💻 Author

**Yassir ESSABAHY** - Solo Game Developer  
* Portfolio: [yassir-essabbahy.cv](https://yassir-essabbahy.cv) | itch.io: [yassir001.itch.io](https://yassir001.itch.io/)
