# Recording 02:17 — Found-Footage Psychological Horror Prototype

[![Play on itch.io](https://img.shields.io/badge/Play-itch.io-FA5C5C?style=for-the-badge&logo=itch.io&logoColor=white)](https://yassir001.itch.io/recording-0217)
[![Engine](https://img.shields.io/badge/Engine-Unity-black?style=for-the-badge&logo=unity&logoColor=white)](https://unity.com/)
[![Aesthetic](https://img.shields.io/badge/Style-PSX%20%2F%20Found--Footage-blueviolet?style=for-the-badge)](https://yassir001.itch.io/recording-0217)
[![Genre](https://img.shields.io/badge/Genre-Psychological%20Horror-darkred?style=for-the-badge)](https://yassir001.itch.io/recording-0217)

> *"A recovered magnetic VHS tape recorded at 02:17 AM. Explore an unsettling domestic layout where sounds emanate from rooms that shouldn't exist."*

**Recording 02:17** is a found-footage psychological horror prototype built in Unity. Designed around psychological spatial audio and tactile environmental manipulation, players navigate through an unearthly midnight investigation documented through the lens of a handheld camcorder.

🎮 **[Play on itch.io](https://yassir001.itch.io/recording-0217)**  
📁 **[View on Portfolio](https://yessirdev.vercel.app)**

---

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

**Yassir ESSABAHY** — Solo Game Developer  
* Portfolio: [yessirdev.vercel.app](https://yessirdev.vercel.app) | itch.io: [yassir001.itch.io](https://yassir001.itch.io/)
