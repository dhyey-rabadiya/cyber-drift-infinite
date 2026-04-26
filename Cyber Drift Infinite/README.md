# 🏎️ Cyber Drift Infinite

An endless 3D driving game built in **Unity 6.3 LTS** with destructible cars, procedural level generation, AI traffic, collectible diamonds, and environmental hazards — all wrapped in a cyberpunk neon aesthetic.

Developed as a final portfolio project for **CSYE 7270 — Building Virtual Environments** at Northeastern University.

---

## 🎮 Gameplay

Drive through an endless neon-lit cityscape, dodging AI traffic and lightning hazards while collecting diamonds. The road is procedurally generated from randomized section prefabs, making every run feel different. One wrong move and your car shatters into pieces with a dramatic slow-motion crash.

**Controls:**
- **W / Up Arrow** — Accelerate
- **S / Down Arrow** — Brake
- **A / Left Arrow** — Steer Left
- **D / Right Arrow** — Steer Right

---

## ✨ Features

### Core Gameplay
- Force-based car physics with speed-dependent steering
- Endless procedural level generation using randomized pre-built sections
- Destructible car system — car explodes into individual parts on collision
- AI traffic with lane-toggling behavior for unpredictable difficulty
- Slow-motion crash effect with automatic time scale recovery
- Game over screen with restart functionality

### Diamond Collectible System
- 3D diamond prefab with procedural spin and bounce animation
- Object-pooled spawner with automatic cleanup and configurable spacing
- Trigger-based collection with coin pickup sound effect
- Real-time diamond counter UI with game over summary
- Singleton DiamondManager for global score tracking

### Environmental Hazards
- Electric orb particle effects mounted on lamp posts
- Lightning bolt particles striking the ground
- Trigger-based hazard zones — car explodes on contact with lightning

### Visual Design
- Cyberpunk neon grid ground replacing standard terrain
- Hexagonal tiles with wet/reflective ground shader
- Emissive brake light shader effects
- Cinematic camera dips under arches for speed effect
- Post-processing for neon city atmosphere

### Audio
- Dynamic engine audio with AnimationCurve-based pitch scaling
- Speed-reactive skid sounds on braking
- Velocity-scaled crash sound effects
- Diamond collection audio feedback

### UI/UX
- Real-time distance counter
- Diamond collection counter
- Fade-in game over panel with final stats
- One-tap restart

---

## 🛠️ Tech Stack

- **Engine:** Unity 6.3 LTS (6000.3.7f1)
- **Render Pipeline:** Universal Render Pipeline (URP)
- **Camera:** Cinemachine
- **UI:** TextMeshPro
- **Language:** C#
- **Platform:** Windows, Mac, Linux

---

## 📁 Project Structure

```
Assets/
├── Prefabs/
│   ├── Cars/                  # Player and AI car prefabs
│   ├── Cyber Base/            # Neon grid ground tiles
│   ├── Diamond Object/        # Diamond collectible prefab
│   └── Repeated Sections/     # Endless level section variants
│       └── Endless sections/  # 6 procedural section prefabs
├── Scripts/
│   ├── AI/
│   │   ├── AIHandler.cs           # AI driving behavior with lane toggling
│   │   └── AICarSpawner.cs        # Two-lane AI car pool and spawner
│   ├── Car/
│   │   ├── CarHandler.cs          # Core car physics and controls
│   │   └── ExplodeHandler.cs      # Destructible car explosion system
│   ├── Diamond/
│   │   ├── DiamondAnimation.cs    # Spin and bounce animation
│   │   ├── DiamondCollectible.cs  # Collection trigger and SFX
│   │   ├── DiamondSpawner.cs      # Object-pooled diamond spawner
│   │   └── DiamondManager.cs      # Global diamond count singleton
│   ├── Endless/
│   │   └── EndlessLevelHandler.cs # Procedural section placement
│   ├── Explode/
│   │   └── LightningHazard.cs     # Environmental hazard trigger
│   ├── Input/
│   │   └── InputHandler.cs        # Player input processing
│   └── Utils/
│       ├── UIHandler.cs           # HUD and game over screen
│       └── Utils.cs               # Lane positions and helpers
├── Scenes/
│   └── SampleScene.unity          # Main game scene
└── Settings/                      # URP and project settings
```

---

## 🚀 Getting Started

### Prerequisites
- Unity 6.3 LTS or later
- Universal Render Pipeline (URP) package

### Setup
1. Clone this repository
   ```bash
   git clone https://github.com/YOUR_USERNAME/cyber-drift-infinite.git
   ```
2. Open the project in Unity Hub
3. Open `Assets/Scenes/SampleScene.unity`
4. Press **Play**

---

## 📖 Attribution

### Base Tutorial
This project extends the **"How to make an Endless Driving Game in Unity"** tutorial series by [Pretty Fly Games](https://www.youtube.com/c/PrettyFlyGames) (Fredrik Kellermann).
- [YouTube Playlist](https://youtube.com/playlist?list=PLyDa4NP_nvPcP4l93hJQDoRMvp3emkSs7)

### Additional References
- Wet Ground Shader: [YouTube Tutorial](https://www.youtube.com/watch?v=bwL-420wjzM)
- Electric Orb Effect: [YouTube Tutorial](https://www.youtube.com/watch?v=ctmqr_8esT0&t=510s)
- Lightning Bolt Effect: [YouTube Tutorial](https://www.youtube.com/watch?v=8NWqTKYEIlU&list=PLpPd_BKEUoYhN8CiOoNLTSVh-7U5yjg3n&index=39)

### 3D Models
- Low Poly Models by [Kay Lousberg](https://kaylousberg.itch.io/)

### Music
- "Backbay Lounge" and "Newer Wave" by Kevin MacLeod ([incompetech.com](https://incompetech.com))
- Licensed under [Creative Commons: By Attribution 3.0](http://creativecommons.org/licenses/by/3.0/)

### Sound Effects
- "Drop Coin" by CrunchPixStudio (Freesound.org)

---

## 📄 License

This project is licensed under the MIT License — see the [LICENSE](LICENSE.md) file for details.

Copyright © 2026 Dhyeykumar Rabadiya

---

## 👤 Author

**Dhyeykumar Rabadiya**
CSYE 7270 — Building Virtual Environments
Northeastern University
Professor: Nik Bear Brown