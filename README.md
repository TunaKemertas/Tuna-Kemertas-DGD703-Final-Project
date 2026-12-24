# Veggie Slice

> Swipe your finger to slice flying 3D veggies, chain combos and never touch a bomb.

**Name:** Tuna Kemertas · **Student No:** 230404024 · **GitHub:** TunaKemertas  
**Unity version:** 6000.3.10f1  
**Figma board:** https://www.figma.com/design/2ck69OwXzsqrpvTCZxbVbn/Veggie-Slice---UI-Board (moodboard, style guide, wireframes, screen flow)  
**Gameplay video:** [`Video/Tuna-Kemertas-Gameplay.mp4`](Video/Tuna-Kemertas-Gameplay.mp4)

| | | |
|---|---|---|
| ![Main Menu](Screenshots/Screenshot_MainMenu.jpg) | ![Mode cards](Screenshots/Screenshot_ModeCards.jpg) | ![Game Play](Screenshots/Screenshot_GamePlay.jpg) |
| ![Recipe mode](Screenshots/Screenshot_Recipe.jpg) | ![Pause](Screenshots/Screenshot_Pause.jpg) | ![Game Over / Win](Screenshots/Screenshot_GameOver.jpg) |

## 1. Concept
Veggie Slice is a fast mobile arcade game in landscape mode. Nine kinds of 3D veggies are thrown up from the bottom of the screen and the player slices them by swiping. The veggies are really cut along the swipe, and every veggie has its own sound: a carrot crunches, a tomato squishes. There are three modes: **60 Seconds** (highest score before the time runs out), **Endless** (no clock, only 3 lives, and the flying pieces can be sliced again) and **Recipe** (slice the veggies of an order from left to right to cook a dish).

## 2. Core Mechanic
- **The player:** swipes (finger or mouse) across the screen; a fast swipe slices everything it passes through.
- **Goal:** get the highest score. Every mode saves its own best score; beating it shows "New Best!".
- **Points:** 1 for every veggie. In Endless mode a flying piece can be sliced again (up to 3 times) for 1 more point each. Combos: 3 veggies = x2, 4 = x3, 5 or more = x4.
- **Power-ups:** Ice (5 seconds of slow motion), Chili (8 seconds of double points), Heart (one life back).
- **Recipe mode:** the card at the top shows the order. The next veggie is highlighted, a finished dish gives +5 points and extra time. No bombs here, but a wrong veggie costs a life.
- **Difficulty:** the first seconds throw one veggie at a time; waves get bigger and faster over time, bombs appear after 8 seconds. Recipe orders grow from 3 to 5 veggies.
- **Lose when:** all 3 lives are gone. A life is lost when a veggie falls down without being sliced, when a bomb is sliced, or when the wrong veggie is sliced in Recipe mode.

## 3. Controls
| Key / Input | Action |
|---|---|
| Swipe (touch) / hold left mouse and drag | Slice |
| Slice the big eggplant in the Main Menu | Start the last played mode |
| Pause button (top right) | Pause |
| ESC / Android back button | Pause / Resume |

## 4. UI Vision
- **Feel:** playful, juicy and bouncy, like a kitchen arcade. Thick dark outlines, rounded buttons, big readable numbers, everything reacts when touched.
- **Inspiration:**
  - *Fruit Ninja:* the swipe-to-slice idea, slicing something in the menu to start, the juice splashes and the combo pop-ups.
  - *Cut the Rope:* friendly rounded buttons with a dark outline and a light top highlight.
  - *Subway Surfers:* a clean HUD that sits in the corners so the middle of the screen stays free for the action.
- **How the UI helps:** score (star) is top left, time (clock) is top centre and lives (hearts) are top right, so the player can read their state with a quick look without covering the play area. Active power-ups show a ring that runs out, the recipe card highlights the next veggie, the timer turns red and pulses in the last 10 seconds, a lost heart shakes, and combos pop up in the centre. Bombs have a pulsing red ring.

## 5. Style Guide
| | |
|---|---|
| Font(s) | Fredoka SemiBold (titles, buttons, numbers), Nunito Bold (body text) |
| Colours | `#1F2B24` (background), `#FFB020` (primary button, titles use a lighter tint), `#5CC45A` (secondary button), `#E8483C` (danger button), `#FFF4DC` (panels and text) |
| Button style | rounded, 9-sliced, dark outline, light top highlight, darker bottom edge for depth |
| Reference resolution | 1920 × 1080, Match 0.5, Scale With Screen Size |

## 6. Project Structure
```
Assets/
  Scenes/     Splash, MainMenu, Game
  Scripts/    one script per class
  Art/UI/     buttons, panels, icons, background, logo
  Art/Game/   juice, splat, slash and glow effects
  Art/Models/ 3D veggies, bomb and power-ups
  Art/Materials/
  Fonts/      font files and TMP font assets
  Prefabs/    UI (StyledButton, SettingsPanel) and Game (veggies, power-ups, pieces, effects)
  Audio/      music and sound effects
  Plugins/    DOTween (installed by the plugin)
Screenshots/  pictures for this README
Video/        Tuna-Kemertas-Gameplay.mp4
```
- **Scenes in Build order:** 0 Splash · 1 MainMenu · 2 Game
- **Naming:** PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Primary.png`, `PauseMenu.cs`)

## 7. Screen List
| # | Screen | What's on it | Goes to | Status |
|---|---|---|---|---|
| 1 | Splash | Logo, title, loading bar, loading % | Main Menu (auto) | Done |
| 2 | Main Menu | Logo, title, Play, Settings, Quit, eggplant to slice; Play opens the mode cards (60 Seconds, Endless, Recipe) with best scores | Game Play, Settings | Done |
| 3 | Settings | Volume slider, music toggle, sounds toggle, quality dropdown, Back | Main Menu / Pause | Done |
| 4 | Game Play | Score, best score, time, lives, Pause button, power-up badges, recipe card, combo text | Pause, Game Over / Win | Done |
| 5 | Pause | Resume, Settings, Main Menu | Game Play, Settings, Main Menu | Done |
| 6 | Game Over / Win | Result (Time's Up / New Best / Game Over), icon, mode, score, best score, Restart, Menu | Game Play, Main Menu | Done |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List
At least 5 different effects across the project.

| # | Where | Effect | Trigger | DOTween | Status |
|---|---|---|---|---|---|
| 1 | All buttons | Punch scale + click sound | Click | DOPunchScale | Done |
| 2 | Main Menu title | Breathing | Always (loop) | DOScale + Yoyo | Done |
| 3 | Splash logo | Spin, pop and fade in | Scene start | DOScale, DOFade, DORotate | Done |
| 4 | Splash bar | Fill, then punch with the logo | Scene start | DOFillAmount, DOPunchScale | Done |
| 5 | Splash and Main Menu | Fade to black before the next scene | Bar full / game starts | DOFade | Done |
| 6 | Settings and mode windows | Pop and fade in, faster on close | Open / Back | DOScale, DOFade | Done |
| 7 | Mode cards | Pop in one after the other | Play | DOScale | Done |
| 8 | Main Menu veggies | Really cut in two, juice, then grow back; the pieces can be sliced again | Slice | DOScale | Done |
| 9 | Score text | Pop | Score changes | DOPunchScale | Done |
| 10 | Time text | Turns red and pulses | Last 10 seconds | DOPunchScale | Done |
| 11 | Heart icon | Shake and punch; pops back with the Heart power-up | Life lost / won | DOShakeAnchorPos, DOPunchScale, DOScale | Done |
| 12 | Combo and power-up text | Pop in, fade out | Combo, power-up, dish ready | DOScale, DOFade | Done |
| 13 | Camera | Shake | Bomb / life lost | DOShakePosition | Done |
| 14 | Whole screen | White flash | Bomb sliced | DOFade | Done |
| 15 | Bomb and power-ups | Pulsing glow | Always (loop) | DOScale + Yoyo | Done |
| 16 | Juice stain on the wall, slash line | Splash in, fade out | Veggie sliced | DOScale, DOFade | Done |
| 17 | Power-up badge | Pops in, ring runs out | Power-up collected | DOScale | Done |
| 18 | Recipe card | Drops in, the slot punches when done, shakes when wrong; the dish pops up | Recipe mode | DOAnchorPosY, DOPunchScale, DOShakeAnchorPos, DOFade | Done |
| 19 | Pause panel | Drops in from above | Pause | DOAnchorPos, DOFade | Done |
| 20 | Game Over panel | Scale in + fade, icon spin, score counts up | Game ends | DOScale, DOFade, DORotate, DOVirtual.Int | Done |

## 9. Playtest
Playtested outside class (I was ill on 17 December, the teacher was informed). **14 testers** played the game and filled in a feedback form (Google Forms).

- **Testers:** Eray Ertür, Mehmet Ali Kaleci, Ömer Efe Acar, Çağan Eren Gözel, Nil Seçuk, İbrahim Berk Er, Sarp Bostancı, Muhammet Raşit Algan, Ada Gundog, Orkun Erdem, Talha Errgün, Arda Özata, Halit Adnan Kaleci, Arda Kavas
- **Results:** 14/14 understood slicing at once, 13/14 understood the Main Menu at once, 14/14 had no frame drops.

| Question | Answers |
|---|---|
| Difficulty (1 easy – 5 hard) | 2 (×5), 3 (×8), 4 (×1) |
| Feel and effects (1–5) | 3 (×6), 4 (×3), 5 (×5) |
| Sounds | Good (×4), OK (×5), Annoying (×5) |
| What should be added | More game modes (×6), power-ups (×6), endless mode (×5), more veggies (×5), recipe mode (×1), better music (×1), more effects (×1), wall stains and a bomb flash (×1), slicing the pieces again (×1) |

- **What they liked:** the slicing feel, slicing many veggies at once, combos, the soft graphics, smooth play, being able to turn the music off.
- **What did not work and what I changed (this is the version they did not see yet):**

| Feedback | Change |
|---|---|
| The sounds and the "8-bit" music are annoying | All sounds and the music were made again: softer music without square waves, a different slicing sound for each of the 9 veggies, and a separate Sounds toggle in Settings |
| More modes, endless mode, recipe mode | Mode cards after Play: 60 Seconds, Endless, Recipe |
| Power-ups | Ice, Chili and Heart |
| More veggies | From 5 to 9: cucumber, corn, broccoli and beet are new |
| The combo logic is strange | A combo now counts veggies sliced within a short time (not everything while the finger is down) and has a clear multiplier: x2, x3, x4 |
| Cutting carrots feels wrong | Veggies are cut along the real swipe line, and long veggies are hit along their whole length |
| Slice the pieces again | Possible in Endless mode (up to 3 cuts, each one gives a point) and in the Main Menu |
| Bombs are too strong | A bomb costs one life instead of ending the game |
| Bombs are hard to see between the veggies | Pulsing red ring, and the lanes next to a bomb stay empty in its wave |
| The halves cover the screen | Pieces are pushed apart and shrink away quickly |
| Wall stains, bomb flash, more effects | Bigger juice stains, white flash and camera shake for bombs, slash line, glowing power-ups |
| The 40 point goal with a timer did not feel good (first testers) | No goal any more: play for the best score |

## 10. AI Use
- **Claude (Anthropic)** was used for most of the production work: planning the screens, writing the C# scripts, building the scenes and prefabs with a one-time editor setup tool (everything is saved in the scenes, nothing is created on Play), drawing the 2D UI art, making the 3D models, making the music and sound effects, and building the Figma board. It also helped to write this README and to turn the playtest answers into changes.
- **Gameplay video:** recorded in the Unity editor. The swipes and clicks in the video are done by a small recording script (white dot = finger), which is not part of the project.
- **Me:** game idea and direction, choosing what to keep or change, collecting the playtests, testing and feedback on every version.

## 11. Credits & Licences
| Asset | Source | Licence |
|---|---|---|
| Fredoka font | https://fonts.google.com/specimen/Fredoka | SIL Open Font License 1.1 (`Assets/Fonts/FredokaOFL.txt`) |
| Nunito font | https://fonts.google.com/specimen/Nunito | SIL Open Font License 1.1 (`Assets/Fonts/NunitoOFL.txt`) |
| DOTween (free) | http://dotween.demigiant.com | DOTween licence (free for commercial and non-commercial use) |
| Moodboard references (only on the Figma board, not in the game) | UI Pack and Medals by Kenney (https://kenney.nl) · Fluent Emoji by Microsoft (https://github.com/microsoft/fluentui-emoji) | CC0 1.0 · MIT |
| UI art, 3D models, music and sound effects | Made for this project with Claude (see AI Use) | Made for this project |
