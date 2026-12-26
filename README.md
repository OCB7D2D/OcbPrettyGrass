# OCB Grass Shader Mod - 7 Days to Die (V3.4) Addon

Replaces original Grass Shader (Game/SwayingGrass Surface) with
a new one that supports real-time shading (e.g. point lights).
The original shader only seems to allow shadows from the main
directional light (aka the sun). Therefore this mod mostly
shines at night (pun intended). Most obvious improvements is
close to houses that have lights inside. Grass behind walls
will still be illuminated as if the wall wasn't there.

Additionally this mod also enables shadow casting for grass
if terrain quality is at least set to "high". On lowest, all
shadows (casting and receiving) are disabled. Of course this
does strain the GPU a little more, but on my machine the FPS
drop is barely noticeable (57 to 55 on GTX 1070 ti @ 2K).

![Grass with new shader](Screens/in-game-day-new-shader.jpg)

It also includes a small part from my [OcbCrookedDeco][1] mod.
The grass will get more random, with varying heights, rotation
and also how many "blades" are rendered. Of course both mods
should work together without a problem.

## Video Options

The following settings are added to Options > Video > Quality,
below "Grass Distance". They only change how grass looks to you.

| Option                | Values           | Effect                              |
|-----------------------|------------------|-------------------------------------|
| Grass Detail          | Off to Ultra+    | Adds more geometry to each plant    |
| Grass Position Jitter | Off to High      | Shifts plants within their block    |
| Grass Patches         | Off to High      | Areas of taller and lower grass     |
| Grass Color Patches   | Off to High      | Tints lower grass yellow and taller |
|                       |                  | grass green, with some darker areas |

Grass Detail adds a random number of extra planes to each plant.
From "High" on it also fills the base of tall grass with a grid.

| Grass Detail  | Extra planes | Base grid |
|---------------|--------------|-----------|
| Off           | none         | none      |
| Low (default) | 0 to 1       | none      |
| Medium        | 0 to 3       | none      |
| High          | 1 to 4       | 2x2       |
| Ultra         | 2 to 5       | 3x3       |
| Ultra+        | 3 to 6       | 4x4       |

Only Grass Detail has a relevant impact on performance.
The other three options default to "Medium".

Choosing one of the game's quality presets also sets Grass Detail,
and changing it by hand switches the preset to "Custom". The other
three options keep what you have chosen.

| Quality Preset | Grass Detail |
|----------------|--------------|
| Lowest         | Off          |
| Low            | Low          |
| Medium         | Low          |
| High           | Medium       |
| Ultra          | High         |

![Grass with color patches](Screens/grass-color-patches.jpg)

[![GitHub CI Compile Status][3]][2]

## Download and Install

End-Users are encouraged to download my mods from [NexusMods][4].  
Every download there helps me to buy stuff for mod development.

Otherwise please use one of the [official releases][5] here.  
Only clone or download the repo if you know what you do!

## Changelog

### Version 0.7.0

- Add a "Grass Detail" video option to control how dense the grass is
- Let the game's quality presets also set the new "Grass Detail" option
- The grass option needs version 0.8.0 or later of OcbCrookedDeco, if installed
- Add video options to shift plants within blocks and to grow grass in patches
- Fix the random grass variation repeating with every chunk of the world
- Add a video option to vary the color of the grass in patches
- Add automated translations for the new grass video options

### Version 0.6.0

- Update for 7 Days to Die V3.4
- Fix startup shader factor property names
- Improve shader bundle validation and asset loading errors
- Improve shrub console settings and use vanilla float parsing

### Version 0.5.0

- Update for 7D2D V2.1 stable

### Version 0.4.0

- Added Motion Vector Pass
- For temporal anti-aliasing
- Compiled for V1.2 stable (b27)

### Version 0.3.2

- Recompile for V1.0 stable (b333)

### Version 0.3.1

- Fix parameter for wind speed and time

### Version 0.3.0

- First compatibility with V1.0 (exp)
- Bumped unity version to 2022.3.29f1

### Version 0.2.2

- Backport improvements from OcbCrookedDeco mod:
- Fix issue with short grass being to "pointy"
- Avoid re-randomization when ground is damaged

### Version 0.2.1

- Fix issue/compatibility with OcbCrookedDeco
- No longer randomizing Grass and Plants twice
- Add Metal shader variant for MacOSX
- Disable plant-shrub billboard LOD

### Version 0.2.0

- Update compatibility for 7D2D A21.0(b313)

### Version 0.1.3

- Fix issue when added to dedicated server

### Version 0.1.2

- Automated deployment and release packaging

### Version 0.1.1

- Fix index out of bound error (@s7092910)

### Version 0.1.0

- Initial version

[1]: https://github.com/OCB7D2D/OcbCrookedDeco
[2]: https://github.com/OCB7D2D/OcbPrettyGrass/actions/workflows/ci.yml
[3]: https://github.com/OCB7D2D/OcbPrettyGrass/actions/workflows/ci.yml/badge.svg
[4]: https://www.nexusmods.com/7daystodie/mods/2097
[5]: https://github.com/OCB7D2D/OcbPrettyGrass/releases
