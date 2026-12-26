# Sanctuary — Computer Graphics Final Project

**Course:** Computer Graphics | **Semester:** 3
**Team Members:** Esra Suleyman, Irem Musli

- **Live WebGL Version:** https://hhajdar92-glitch.github.io/cg-unity-sanctuary/
- **Demo Video (2–3 min):** https://drive.google.com/file/d/1JlvMQ29Jnnda1i_g-CaJfnQScWxQ0KNG/view?usp=sharing
- **GitHub Release v1.0 (Desktop Build):** https://github.com/hhajdar92-glitch/cg-unity-sanctuary/releases/tag/v1.0

## Description
Sanctuary is an interactive 3D Unity (URP, Linear color space) scene where the player leaves a cabin, explores paths to collect two seal stones, toggles day/night and camera views, and opens the temple gate. The project demonstrates core computer graphics concepts including transformations, procedural geometry, spline motion, custom shaders, lighting/probes, and real-time interaction.

## Screenshots & GIF
![Screenshot 1](docs/media/Screenshot%202026-12-26%20180128.png)
![Screenshot 2](docs/media/Screenshot%202026-12-26%20180055.png)
![Screenshot 3](docs/media/Screenshot%202026-12-26%20175948.png)
![Gameplay GIF](docs/media/gameplay.gif)


## Controls
- **Move / Jump:** `WASD` / Arrow Keys, `Space`
- **Look / Unlock Cursor:** Mouse, `Esc`
- **Interact:** `E` (collect seal stones / finish)
- **Day / Night Toggle:** `Q`
- **Camera Projection Toggle:** `V` (Perspective / Orthographic top-down)
- **Restart:** `R` (after completion)

## Topic Mapping
| Requirement | Where It Is (Scene / GameObject / Script / Shader) | Short Explanation |
| :--- | :--- | :--- |
| World & flow controller | `ss.unity` / `CleanWorldAndController.cs` | Builds world, handles input, UI, seals, gate, and audio. |
| Custom shading / lighting | `CustomBlinnPhong.shader` / `BlinnPhong_Mat` | Custom lighting model and material setup. |
| Shader Graph effect | `SanctuaryGlow_SG.shadergraph` | Node-based emissive/glow shading. |
| Procedural mesh / altar | `ProceduralAltarPedestal.cs` | Procedural pedestal geometry for the temple area. |
| Spline / curve motion | `BezierSplineFollower.cs` | Curve-based movement utility. |
| Live WebGL build | https://hhajdar92-glitch.github.io/cg-unity-sanctuary/ | Browser-playable build tested in incognito mode. |

## How to Run
- **Unity Version:** Unity 6 (`6000.4.0f1`)
- **Render Pipeline:** Universal Render Pipeline (URP), Linear Color Space
- **Main Scene:** `Assets/Scenes/ss.unity`
- **Build:** Open **Build Profiles**, select target platform (WebGL for browser; Windows/macOS for Release `v1.0`), verify `ss.unity` in Scene List, and build outside the repo (or `docs/` for GitHub Pages).

## Team Contribution
- Esra Suleyman: Gameplay/movement scripts, custom shaders, external Blender 5.3.1 stepped platform modeling & import (`Untitled.blend`), Windows v1.0 release, GitHub Pages/WebGL setup & troubleshooting.
- Irem Musli: Scene layout review, playtesting, demo video capture/upload & README/documentation proofreading.

## Credits & Licenses
- Unity / TextMeshPro / URP packages: Unity Editor & official Unity Registry packages (UGUI/TextMeshPro, Universal Render Pipeline) — subject to Unity Terms of Service / Unity Companion License.
- External models, textures, audio, tutorials (if any): Custom stepped platform / stairs mesh (`Cube`, `Material.001`) created by author in Blender 5.3.1 (`Untitled.blend`) — Original / Course project asset.

## AI-Tool Disclosure
AI assistants like Gemini and Claude were used for code refactoring, debugging support, documentation drafting, and troubleshooting; all submitted code, shaders, and graphics theory were reviewed and verified by the team.