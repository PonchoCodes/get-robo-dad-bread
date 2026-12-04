# Get robo-dad bread from around the corner

A robot climbs a mountain to buy bread for his robo-dad. I made it alone for the Level-Up Game Jam 2025 in Unity 2D (2022) and submitted it 4 hours and 7 seconds before the deadline. It plays in Spanish and English.

Play it on itch.io: https://itch.io/jam/level-up-game-jam-2025/rate/3717048

## Results

Ranked from 21 ratings. The jam adjusts each score by the median number of ratings per game.

| Criteria     | Rank | Score |
|--------------|------|-------|
| Art          | #38  | 3.333 |
| General      | #42  | 2.905 |
| Sound        | #58  | 2.286 |
| Narrative    | #62  | 2.095 |
| Innovative   | #66  | 2.333 |
| Use of Theme | #75  | 2.333 |

Use of AI: none.

## What's in this repo

The Unity project as I submitted it: the C# scripts, scenes, my Aseprite sprites and animations, tiles, prefabs and the ink dialogue manuscripts. The full commit history lives in a private repo, so this one starts from a single snapshot.

## What I removed, and how to open the project anyway

I took out every pack whose license doesn't let me republish it:

- Ultimate SFX Bundle – HD Remaster (sound effects)
- All In 1 Sprite Shader (Unity Asset Store)
- DOTween by Demigiant, plus its settings file
- TextMesh Pro resources and the font files (Pixeled, Renogare, Retro Gaming, Silkscreen and pixel)
- The music track and the vowel blips used for dialogue

The scenes still point at those files, so Unity will show missing references when you open them. To get it running, install DOTween (free) from the Asset Store, import TMP Essential Resources from Window > TextMeshPro, and pick any pixel font for the text.

## Free assets that stayed in

- Mountain at Dusk Background by ansimuz, CC0 ([OpenGameArt](https://opengameart.org/content/mountain-at-dusk-background))
- Space Background 7, CC0 ([OpenGameArt](https://opengameart.org/content/space-background-7)), the `bg_space_seamless.png` layer
- Input Prompts Pixel 16× by Kenney, CC0 (www.kenney.nl)
- ink-unity-integration by inkle, MIT license (see `Assets/Ink/LICENCE.md`)
