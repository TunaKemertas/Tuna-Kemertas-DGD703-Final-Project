# Veggie Slice

> Swipe your finger to slice flying 3D veggies, chain combos and never touch a bomb.

**Name:** Tuna Kemertas · **Student No:** 230404024 · **GitHub:** TunaKemertas  
**Unity version:** 6000.3.10f1  
**Figma board:** (link will be added here)  
**Gameplay video:** `Video/Tuna-Kemertas-Gameplay.mp4`

## 1. Concept
Veggie Slice is a fast mobile arcade game in landscape mode. Tomatoes, eggplants, carrots, peppers and onions are thrown up from the bottom of the screen and the player slices them in half by swiping. Every sliced veggie gives a point, slicing 3 or more in one swipe gives a combo bonus. The goal is to reach the target score before the time runs out without losing all lives or hitting a bomb.

## 2. Core Mechanic
- **The player:** swipes (finger or mouse) across the screen; a fast swipe slices every veggie it passes through.
- **Win when:** the score reaches the goal (40 points) before the 60 second timer ends.
- **Difficulty:** the first 10 seconds throw one veggie at a time; waves get bigger and faster over time, bombs appear after 8 seconds.
- **Lose when:** a bomb is sliced, 3 veggies fall down without being sliced (3 lives), or the time runs out before the goal.

## 3. Controls
| Key / Input | Action |
|---|---|
| Swipe (touch) / hold left mouse and drag | Slice |
| Pause button (top right) | Pause |
| ESC / Android back button | Pause / Resume |

## 4. UI Vision
- **Feel:** playful, juicy and bouncy, like a kitchen arcade. Thick dark outlines, rounded buttons, big readable numbers, everything reacts when touched.
- **Inspiration:**
  - *Fruit Ninja:* the swipe-to-slice idea, the juice splashes and the combo pop-ups.
  - *Cut the Rope:* friendly rounded buttons with a dark outline and a light top highlight.
  - *Subway Surfers:* a clean HUD that sits in the corners so the middle of the screen stays free for the action.
- **How the UI helps:** score (star) is top left, time (clock) is top centre and lives (hearts) are top right, so the player can read their state with a quick look without covering the play area. The timer turns red and pulses in the last 10 seconds, a lost heart shakes, and combos pop up in the centre.

## 5. Style Guide
| | |
|---|---|
| Font(s) | Fredoka SemiBold (titles, buttons, numbers), Nunito Bold (body text) |
| Colours | `#1F2B24` (background), `#FFC845` (titles / highlight), `#FFB020` (primary button), `#5CC45A` (secondary button), `#E8483C` (danger button), `#FFF4DC` (panels and text) |
| Button style | rounded, 9-sliced, dark `#1A1718` outline, light top highlight, darker bottom edge for depth |
| Reference resolution | 1920 × 1080, Match 0.5, Scale With Screen Size |

## 6. Project Structure
```
Assets/
  Scenes/     Splash, MainMenu, Game
  Scripts/    one script per class
  Art/UI/     buttons, panels, icons, background, logo
  Art/Game/   juice and splat effects
  Art/Models/ 3D veggies and their sliced halves
  Art/Materials/
  Fonts/      font files and TMP font assets
  Prefabs/    UI (StyledButton, SettingsPanel) and Game (veggies, halves, effects)
  Audio/      music and sound effects
  Plugins/    DOTween (installed by the plugin)
Video/        Tuna-Kemertas-Gameplay.mp4
```
- **Scenes in Build order:** 0 Splash · 1 MainMenu · 2 Game
- **Naming:** PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Primary.png`, `PauseMenu.cs`)

## 7. Screen List
| # | Screen | What's on it | Goes to | Status |
|---|---|---|---|---|
| 1 | Splash | Logo, title, loading bar, loading % | Main Menu (auto) | Done |
| 2 | Main Menu | Logo, title, Play, Settings, Quit | Game Play, Settings | Done |
| 3 | Settings | Volume slider, music toggle, quality dropdown, Back | Main Menu / Pause | Done |
| 4 | Game Play | Score, goal, time, lives, Pause button, combo text | Pause, Game Over / Win | Done |
| 5 | Pause | Resume, Settings, Main Menu | Game Play, Settings, Main Menu | Done |
| 6 | Game Over / Win | Result, icon, score, best score, Restart, Menu | Game Play, Main Menu | Done |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List
At least 5 different effects across the project.

| # | Where | Effect | Trigger | DOTween | Status |
|---|---|---|---|---|---|
| 1 | All buttons | Punch scale + click sound | Click | DOPunchScale | Done |
| 2 | Main Menu title | Breathing | Always (loop) | DOScale + Yoyo | Done |
| 3 | Splash logo | Spin, pop and fade in | Scene start | DOScale, DOFade, DORotate | Done |
| 4 | Splash bar | Fill, then punch with the logo | Scene start | DOFillAmount, DOPunchScale | Done |
| 5 | Splash | Fade to black, then Main Menu | Bar full | DOFade | Done |
| 6 | Settings panel | Pop and fade in, faster on close | Open / Back | DOScale, DOFade | Done |
| 7 | Score text | Pop | Score changes | DOPunchScale | Done |
| 8 | Time text | Turns red and pulses | Last 10 seconds | DOPunchScale | Done |
| 9 | Heart icon | Shake and punch | Life lost | DOShakeAnchorPos, DOPunchScale | Done |
| 10 | Combo text | Pop in, fade out | 3+ veggies in one swipe | DOScale, DOFade | Done |
| 11 | Camera | Shake | Bomb / life lost | DOShakePosition | Done |
| 12 | Juice splat | Splash in, fade out | Veggie sliced | DOScale, DOFade | Done |
| 13 | Pause panel | Drop in from above | Pause | DOAnchorPos, DOFade | Done |
| 14 | Game Over panel | Scale in + fade, icon spin, score counts up | Game ends | DOScale, DOFade, DORotate, DOVirtual.Int | Done |

## 9. Playtest
(Filled in class on 17 December.)
- Tester: 
- What confused them: 
- What they liked: 
- What I changed after the test: 

## 10. AI Use
- **Claude (Anthropic):** helped plan the screens, wrote the first versions of the C# scripts, generated the scene skeletons (Canvas, panels, buttons, anchors) with a one-time editor setup tool, drew the 2D UI art and 3D veggie models, and made the music and sound effects. Layout, anchors and the final look were checked and adjusted by hand in the Unity editor.

## 11. Credits & Licences
| Asset | Source | Licence |
|---|---|---|
| Fredoka font | https://fonts.google.com/specimen/Fredoka | SIL Open Font License 1.1 (`Assets/Fonts/FredokaOFL.txt`) |
| Nunito font | https://fonts.google.com/specimen/Nunito | SIL Open Font License 1.1 (`Assets/Fonts/NunitoOFL.txt`) |
| DOTween (free) | http://dotween.demigiant.com | DOTween licence (free for commercial and non-commercial use) |
| UI art, 3D veggie models, music and sound effects | Made for this project (with Claude, see AI Use) | Own work |
