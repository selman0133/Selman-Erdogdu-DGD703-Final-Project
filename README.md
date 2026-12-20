# Lumi

> A cheerful, cosy mobile sorting game where you use a wand to separate mixed shapes by colour.

Name: Selman Erdoğdu · Student No: 240404033 · GitHub: selman0133  
Unity version: 6000.6.10f1  
Playable build (Windows): https://github.com/selman0133/Selman-Erdogdu-DGD703-Final-Project/releases/tag/v0.2-playtest  
Figma board: https://www.figma.com/design/6UcTdHCFJu7EVXSyU40bMx/Lumi-Board?node-id=0-1&t=lvgOvzykL5hP6SAA-1  
Gameplay video: `Video/Selman-Erdogdu-Gameplay.mp4`  

## 1. Concept
Lumi is a portrait mobile sorting puzzle game. Each level starts with one shape in two colours (for example 10 green and 10 pink triangles) mixed together in the middle of a wooden table. The player moves a wand and pushes the shapes with its tip to the left or right side so that each colour ends up on its own side. The goal is to sort every shape in all three levels without running out of lives.

## 2. Core Mechanic
- The player: drags a wand over the table and pushes shapes with its tip towards the left or right zone. Shapes slide, bump into each other and slow down. The first shape that enters a zone claims that zone for its colour.
- Win when: all shapes in a level are sorted by colour into their own zones (3 levels in total)
- Lose when: all 3 lives are lost (each wrong-colour shape that enters a zone costs one) or the player runs out of moves
- Moves: every shape that enters a zone counts as one move. Limits: 25 moves in Level 1, 23 in Level 2 and 33 in Level 3.
- Mistake feedback: the wrong shape flashes red and returns to the middle, and the health bar shakes and loses a heart.
- Reward: completing a level earns 20 coins. Continue starts the next level straight away; Main Menu shows the coins flying into the total counter with a sound, and the level button shows the next level.
- Progress is saved. After Level 3 the coins are kept and the level button stays on Level 3. Settings > Reset Progress (with a Cancel / Reset confirmation card) sets the game back to Level 1, 0 coins and no skins, and shows the tutorial again.
- Shop: coins can be spent on wand skins and shape skins (Classic is free). A bought skin can be equipped and is used in the game.
- Tutorial: the first time the game is played, a short "How to Play" card explains the controls in 3 steps.

Levels:

| Level | Shapes | Colours | Moves |
|-------|--------|---------|-------|
| 1 | Triangles (10 + 10) | Green / pink | 25 |
| 2 | Circles (10 + 10) | Blue / yellow | 23 |
| 3 | Circles (15 + 15), more crowded | Orange / purple | 33 |

## 3. Controls
| Key / Input | Action |
|---------------|----------|
| Touch and drag (mouse on PC) | Move the wand and push shapes with its tip |
| Release | The wand stays where it is and turns back upright |
| Pause button (or Esc on PC) | Open the pause menu |
| Settings gear (Main Menu), 1st tap | The Exit button appears under the gear and stays visible |
| Settings gear (Main Menu), next taps | Open the Settings panel |
| Exit button | Quit the game |

## 4. UI Vision
- Bright, cheerful and cute: a sunny sky, soft clouds, glossy rounded buttons and few elements on screen, so the game stays easy to read.
- Inspirations:
  - Chopstick Rice Sort: a single wooden table as the focus, with a simple panel for level and progress.
  - Water Sort Puzzle: clear colour grouping, a minimal HUD and simple rounded buttons.
  - Other mobile game UIs on the Figma moodboard: rounded buttons and icons, clear and readable buttons, and a clear lives indicator.
- The UI shows lives as hearts, the level number and the sorting progress, so the player understands the situation at a glance.

## 5. Style Guide
| Item | Choice |
|------|--------|
| Font(s) | Fredoka (titles and body) |
| Colours | #B5DFFF (background), #00B103 (buttons), #4289BF (panels and blue accent), #E10000 (lives and warnings), #FFFFFF (text and board) |
| Button style | Rounded, glossy green with a light border (blue for secondary buttons, red for Exit and Reset) |
| Reference resolution | 1080 × 1920 (portrait), Scale With Screen Size, Expand (kept in a 9:16 frame by ViewportFitter.cs) |

## 6. Project Structure
```
Assets/
  Scenes/    Splash, MainMenu, Game
  Scripts/
  Art/UI/
  Fonts/
  Prefabs/
  Audio/
Video/
  Selman-Erdogdu-Gameplay.mp4
```

- Scenes in Build order: 0 Splash · 1 MainMenu · 2 Game
- Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Play.png`, `PauseMenu.cs`)
- Responsive: the Canvas Scaler uses a 1080x1920 reference with Expand, and `ViewportFitter.cs` keeps the game in a centred 9:16 frame on wide or resized windows, with solid bars on the sides.

## 7. Screen List

| # | Screen | What's on it | Goes to | Status |
|---|--------|--------------|---------|--------|
| 1 | Splash | Lumi logo, loading bar | Main Menu (auto) | Done |
| 2 | Main Menu | Level button (shows the next level), Settings gear, Exit button (appears after the first tap on the gear), total coins, bottom navigation (Shop, Home, Leaderboard) | Game, Settings, Shop, Leaderboard, Quit | Done |
| 3 | Settings | Music, Sound and Vibration toggles (on / off), Reset Progress (opens a Cancel / Reset confirm card), Back (X button) | Main Menu | Done |
| 4 | Game | "Level N" label above the hearts, health bar (3 hearts), moves left, Pause button, wooden table with two sorting zones and the wand | Pause, Win, Lose | Done |
| 5 | Pause | Music, Sound and Vibration toggles, Continue, Main Menu | Game, Main Menu | Done |
| 6 | Win | "Level N Completed" ribbon, 3 stars that fly in, coins earned, Continue, Main Menu | Game (next level), Main Menu | Done |
| 7 | Lose | "Level N Failed" ribbon, coins lost, Try again, Main Menu | Game, Main Menu | Done |
| 8 | Shop | Coin total, preview of the equipped wand and shapes, Wands / Shapes tabs, skin cards with prices, Buy / Equip button, close button | Main Menu | Done |
| 9 | Leaderboard | "Coming Soon" placeholder page, close button | Main Menu | Placeholder |
| 10 | Tutorial | "How to Play" card with 3 steps and a "Got it!" button (first game only) | Game | Done |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List

| # | Where | Effect | Trigger | DOTween | Status |
|---|-------|--------|---------|---------|--------|
| 1 | Main Menu buttons | Punch scale | Click | DOPunchScale | Done |
| 2 | Main Menu Level button | Breathing | Always (loop) | DOScale + Yoyo | Done |
| 3 | Splash bar | Fill, then punch | Scene start | DOFillAmount, DOPunchScale | Done |
| 4 | Splash logo | Scale up and fade in | Scene start | DOScale (OutBack), DOFade | Done |
| 5 | Splash screen | Fade to black, then Main Menu opens | Bar full | DOFade, SceneManager | Done |
| 6 | Settings, Pause, Win, Lose, Confirm panels | Pop and fade in, faster shrink and fade out | Open and close | DOScale (OutBack / InBack), DOFade | Done |
| 7 | Background music | Fades in near the end of the loading bar | Bar ~85% | Coroutine volume fade | Done |
| 8 | Click feedback | Click sound and vibration (if enabled) | Any button | AudioSource, Handheld.Vibrate | Done |
| 9 | Shapes | Pop in one after another | Level start | DOScale (OutBack) with delay | Done |
| 10 | Correct shape | Settles into its slot | Shape enters the right zone | DOLocalMove (OutBack), DOScale | Done |
| 11 | Wrong shape | Flashes red and returns to the middle | Wrong zone | DOColor, DOLocalMove (OutBack) | Done |
| 12 | Health bar | Shakes and loses a heart | Wrong placement | DOShakeScale | Done |
| 13 | Sorting zone | Fades to the colour it claims | First shape in a zone | DOColor | Done |
| 14 | Moves counter | Pop | A shape is placed | DOPunchScale | Done |
| 15 | Win panel | Coin count rolls up to +20 | Level complete | DOTween.To | Done |
| 16 | Main Menu coins | Coins fly into the total counter, the counter pops and a sound plays with rising pitch | After Continue | DOMove, DOScale, DOPunchScale | Done |
| 17 | Exit button | Pops out under the gear | First tap on the gear | DOScale (OutBack), DOAnchorPos, DOFade | Done |
| 18 | Level, Win Continue and Lose Try again buttons | Only the top face presses down, the base stays | Press | DOAnchorPos (OutQuad, OutBack) | Done |
| 19 | All buttons | Darken on hover and darken more on press | Pointer enter / down | DOColor, Unity ColorTint | Done |
| 20 | All code-made buttons, Lose Main Menu | Shrink and sink in when pressed, spring back on release | Press | DOScale, DOAnchorPos (OutBack) | Done |
| 21 | Win panel stars | The 3 stars spin and scale in one after another | Win panel opens | DOScale (OutBack), DOLocalRotate | Done |
| 22 | Win / Lose panels | Rounded card with ribbon pops in at the centre | Level end | DOScale (OutBack), DOFade | Done |
| 23 | Shop, Leaderboard pages | Fade and scale in, faster close | Bottom navigation | DOFade, DOScale (OutBack / InBack) | Done |
| 24 | Bottom navigation | The active tab icon grows and lifts up, its label and highlight fade in | Tab change | DOScale, DOAnchorPosY (OutBack), DOFade | Done |
| 25 | Equip button (Shop) | Breathes only while hovered and sinks when pressed | Hover, press | DOScale, DOAnchorPos | Done |
| 26 | Reset Progress confirm card | Pops in with a breathing Reset button | Reset Progress | DOScale (OutBack), DOFade | Done |
| 27 | Tutorial card | Pops in and out | First game | DOScale (OutBack / InBack), DOFade | Done |

## 9. Playtest
Played in class on 17 December 2026.

**Testers:** Enes Hoca (instructor) and classmates.

**What confused them:**
- There was no explanation of how to play (the instructor suggested a small tutorial).
- Buttons gave very little feedback: it was hard to see which button the pointer was on, and nothing happened when pressing one.
- The hearts and the Moves icon were too small on the game screen.
- The Level Completed / Level Failed screens just appeared without an animation.
- The coins had nothing to be spent on (the instructor suggested a shop).
- The "Are you sure? Yes / No" box of Reset Progress looked unclear and plain (classmates asked me to change it).

**What they liked:**
- The buttons and the general look and feel of the game.
- The overall game: sorting shapes with the wand is easy to understand and fun to play.

**What I changed after the test:**
- Added a short "How to Play" tutorial card that appears the first time the game is played (3 steps and a "Got it!" button).
- Made the health bar (hearts) and the Moves badge bigger.
- All buttons now darken when hovered and darken more when pressed. Buttons also shrink and sink in a little when pressed.
- Level Completed / Level Failed now pop in animated in the centre, with a ribbon, bigger buttons and 3 stars that fly in one by one on a win.
- Added a Shop where wand skins and shape skins can be bought with coins, equipped and used in the game.
- Added a bottom navigation bar (Shop, Home, Leaderboard) and a Leaderboard "Coming Soon" page.
- Replaced the "Yes / No" box of Reset Progress with a clear confirmation card: a warning badge, the text "All your coins, levels and skins will be lost." and Cancel / Reset buttons.

## 10. AI Use
- Claude (Anthropic): step-by-step guidance for the Unity setup, writing and fixing the C# scripts (game logic, wand control, UI panels, DOTween effects), structuring this README, and the features added after the playtest (Shop, tutorial, button feedback and the result screens). I designed the screens in Figma and built and tested all the scenes in Unity myself.
- Gemini (Google): the splash and main menu background images, the Lumi character art and the coin icon.

## 11. Credits & Licences
- DOTween (Demigiant): animation plugin, free version.
- Fredoka font: SIL Open Font License 1.1, from Google Fonts.
- Music: "Magic Roundabout" by geoffharvey, Pixabay Content License. https://pixabay.com/music/fantasy-dreamy-childrens-magic-roundabout-388479/
- Click sound: "Interface Sounds" by Kenney (kenney.nl), CC0. https://kenney.nl/assets/interface-sounds
- Coin sound: "8-Bit Coins Collect Triple" by Chisper (marked AI generated on Pixabay), Pixabay Content License. https://pixabay.com/sound-effects/film-special-effects-8-bit-coins-collect-triple-634759/
- Exit icon: "exit-bold" from the Iconamoon set (Iconify), used in the Exit button.
- Background images, the Lumi character and the coin icon: AI-generated with Gemini (see section 10).
- Moodboard images are screenshots of other games' UI, used only as references on the Figma board and not in the game.