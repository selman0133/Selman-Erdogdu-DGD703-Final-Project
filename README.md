# Lumi

> A cheerful, cosy mobile sorting game where you use a wand to separate mixed shapes by colour.

Name: Selman Erdoğdu · Student No: 240404033 · GitHub: selman0133  
Unity version: 6000.6.10f1  
Figma board: https://www.figma.com/design/6UcTdHCFJu7EVXSyU40bMx/Lumi-Board?node-id=0-1&t=lvgOvzykL5hP6SAA-1  

## 1. Concept
Lumi is a portrait mobile sorting puzzle game. Each level starts with one shape in two colours (for example 10 green and 10 pink triangles) mixed together in the middle of a wooden table. The player picks them up with a wand and moves them to the left or right side so that each colour ends up on its own side. The goal is to sort every shape in all three levels without running out of lives.

## 2. Core Mechanic
- The player: drags a wand to pick up shapes from the middle and places them on the left or right side. The first shape placed on a side claims that side for its colour.
- Win when: all shapes in a level are sorted by colour onto their own sides (3 levels in total)
- Lose when: all 3 lives are lost (each wrong-colour placement costs one) or the player runs out of moves
- Moves: each level has a move limit (25 moves for the 20 shapes of Level 1). Every shape placed counts as one move.
- Mistake feedback: the wrong shape flashes red and returns to its start position, and a heart shakes and is lost.
- Reward: completing a level earns coins (more for each heart left). The total coin count is shown on the Main Menu. After a level is completed, Continue returns to the Main Menu, where the level button shows the next level.

Levels:

| Level | Shapes | Colours |
|-------|--------|---------|
| 1 | Triangles (10 + 10) | Green / pink |
| 2 | Circles (10 + 10) | Blue / yellow |
| 3 | Circles (15 + 15), more crowded | Orange / purple |

## 3. Controls
| Key / Input | Action |
|---------------|----------|
| Touch and drag | Move the wand and pick up a shape |
| Release | Place the shape |
| Pause button | Open the pause menu |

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
| Button style | Rounded, glossy green with a light border |
| Reference resolution | 1080 × 1920 (portrait), Match 0.5 |

## 6. Project Structure
```
Assets/
  Scenes/    Splash, MainMenu, Game
  Scripts/
  Art/UI/
  Fonts/
  Prefabs/
  Audio/
```

- Scenes in Build order: 0 Splash · 1 MainMenu · 2 Game
- Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Play.png`, `PauseMenu.cs`)

## 7. Screen List

| # | Screen | What's on it | Goes to | Status |
|---|--------|--------------|---------|--------|
| 1 | Splash | Lumi logo, loading bar | Main Menu (auto) | Done |
| 2 | Main Menu | Level button (Level 1), Settings button, total coins | Game, Settings | In Unity |
| 3 | Settings | Music, Sound and Vibration toggles (on / off), Back (X button) | Main Menu | Done |
| 4 | Game HUD | Hearts (lives), moves left, level number, sorting progress, Pause button | Pause, Game Over / Win | Wireframed |
| 5 | Pause | Music, Sound and Vibration toggles, Continue, Main Menu | Game, Main Menu | Wireframed |
| 6 | Game Over / Win | Level Complete (coins earned, Continue) or Level Failed (Try again) | Main Menu (Continue), Game (Try again) | Wireframed |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List

| # | Where | Effect | Trigger | DOTween | Status |
|---|-------|--------|---------|---------|--------|
| 1 | Main Menu buttons | Punch scale | Click | DOPunchScale | Done |
| 2 | Main Menu Level button | Breathing | Always (loop) | DOScale + Yoyo | Done |
| 3 | Splash bar | Fill, then punch | Scene start | DOFillAmount, DOPunchScale | Done |
| 4 | Heart | Shake and shrink | Wrong placement | DOShakeScale, DOScale | Planned |
| 5 | Wrong shape | Flash red and return | Wrong placement | DOColor, DOMove | Planned |
| 6 | Progress text | Pop | A shape is sorted | DOPunchScale | Planned |
| 7 | Game Over / Win panel | Scale in + fade | Level ends | DOScale, DOFade | Planned |
| 8 | Coin counter | Pop and count up | Level complete | DOPunchScale, DOTween.To | Planned |
| 9 | Splash logo | Scale up and fade in | Scene start | DOScale (OutBack), DOFade | Done |
| 10 | Splash screen | Fade to black, then Main Menu opens | Bar full | DOFade, SceneManager | Done |
| 11 | Settings panel open | Pop and fade in | Settings button | DOScale (OutBack), DOFade | Done |
| 12 | Settings panel close | Shrink and fade out, faster | X button | DOScale (InBack), DOFade | Done |
| 13 | Background music | Fades in near the end of the loading bar | Bar ~85% | Coroutine volume fade | Done |
| 14 | Click feedback | Click sound and vibration (if enabled) | Any button | AudioSource, Handheld.Vibrate | Done |

## 9. Playtest
(Filled in class on 17 December.)
- Tester: 
- What confused them:
- What they liked:
- What I changed after the test:

## 10. AI Use
- Claude (Anthropic): step-by-step guidance for the Unity setup, help structuring this README and planning the DOTween effects.
- Gemini (Google): the splash and main menu background images, the Lumi character art and the coin icon.

## 11. Credits & Licences
- DOTween (Demigiant): animation plugin, free version.
- Fredoka font: SIL Open Font License 1.1, from Google Fonts.
- Music: "Magic Roundabout" by geoffharvey, Pixabay Content License. https://pixabay.com/music/fantasy-dreamy-childrens-magic-roundabout-388479/
- Click sound: "Interface Sounds" by Kenney (kenney.nl), CC0. https://kenney.nl/assets/interface-sounds
- Background images, the Lumi character and the coin icon: AI-generated with Gemini (see section 10).
- Moodboard images are screenshots of other games' UI, used only as references on the Figma board and not in the game.