# MapGyver 2 Shader Library

Open **Shader Library**, select **Official**, and drag a shader into **Medias** or a media folder.
Use **Shader catalog grid view** to browse the rendered previews.
The project embeds its own editable copy. Shader controls appear in the Shader channel Inspector.
For effects, open **Channels → Textures** on the Shader channel and bind media in the order below.
Use any Picture, Video, Shared Texture, or rendered Media channel as an input.

## Shaders

| Category | Shader | Use |
|---|---|---|
| Calibration | Alignment Grid | Square grid, center crosshair, and image border |
| Calibration | Signal Bars | Primary and secondary color bars and a grayscale ramp |
| Patterns | Checker Drift | Moving checker tiles with adjustable grout and angle |
| Patterns | Desert Highway | A winding road through sand, mesas, and saguaros beneath a striped sunset |
| Patterns | Dot Lattice | A traveling size wave across a dot grid |
| Patterns | Filament Fold | Fine light strands folding into braided ribbons |
| Patterns | Halftone Signal | Monochrome dot-screen waves with an inverted disc |
| Patterns | Ink Interference | Black-and-white curved-line interference and crosshatching |
| Patterns | Iso Kinetics | Isometric tiles with traveling face insets |
| Patterns | Orbit Etude | Pull, repel, and reshape a constellation of elliptical orbits |
| Patterns | Orbit Rings | Expanding or contracting concentric bands |
| Patterns | Palette Sweep | A rotating three-color gradient |
| Patterns | Prism Shards | Faceted glass bends around a movable light |
| Patterns | Prism Tiles | Triangles with independently cycling colors |
| Patterns | Prism Vault | A polygon tunnel with beveled ribs and twisting light rails |
| Patterns | Pulse Shell | A breathing, twisting shell made from incandescent dots |
| Patterns | Ribbon Terrain | Two-sided wireframe hills with a configurable flat center and steerable fly-through |
| Patterns | Spectral Bloom | Twisting neon petals and nested bands |
| Patterns | Stripe Loom | Traveling adjustable stripes, also usable as an alpha mask |
| Patterns | Velvet Magnets | Magnetic threads weave around two movable poles |
| Patterns | Voxel Descent | A fly-through of beveled cubes with a metallic inlay |
| Organic | Caustic Weave | Intersecting refracted light filaments |
| Organic | Cellular Reliquary | Rounded cells with glossy gel or a cracked ceramic finish |
| Organic | Contour Flow | Moving topographic lines and a tinted underlay |
| Organic | Contour Plexus | A noisy, steerable network with optional texture influence |
| Organic | Contour Range | Sculpted terrain traced by glowing elevation lines |
| Organic | Drift Clouds | Soft layered noise with variable detail and contrast |
| Organic | Liquid Alloy | Steer merging metallic drops and shape their orbit, film, and reflections |
| Organic | Mycelium Run | An organic worm tunnel with bending folds and luminous veins |
| Organic | Noise Field | Grayscale fractal noise for shader inputs, with optional motion, distortion, and color |
| Organic | Ripple Glass | Two interactive wave sources refract the liquid surface |
| Organic | Signal Erosion | Color clouds dragged into directional smears, dropouts, and stepped tears |
| Organic | Spectral Lacquer | Rippling chrome with iridescent rims and reflected strip lights |
| Organic | Vortex Dye | Moving eddies that stretch dye into marbled filaments |
| Organic | Wave Tank | Damped ripple interference with adjustable surface lighting |

| Shader | First input | Second input | Third input | Use |
|---|---|---|---|---|
| Channel Prism | Source Image | | | Animated RGB separation |
| Codec Veil | Source Image | | | Soft codec blocks pick up neighboring color while retaining original detail |
| Flow Warp | Source Image | | | Traveling waves displace a still or live feed |
| Kaleido Mirror | Source Image | | | Rotating kaleidoscope with movable origin |
| Luma Dissolve | Source A | Source B | Optional Mask | Dissolve by mask luminance. Leaving Optional Mask empty uses a horizontal ramp. |
| Phase Slip | Source Image | | | Brief horizontal shifts with fine color separation |
| Silhouette Scanner | Silhouette Input | | | Luminous scan lines and a moving light sheet clipped to the silhouette |
| Vector Displace | Source Image | Vector Map | | Red drives X displacement and green drives Y. Mid-gray is neutral and alpha controls strength. |
| Afterimage Silk | Silhouette Input | | | Body outlines pull colored, curling ribbons through time |
| Echo Trails | Source Image | | | Persistent luminance-gated trails. Try an animated high-contrast source. |
| Ember Draw | | | | Paint glowing strokes that cool, curl, and drift |
| Footfall Ripples | Silhouette Input | | | Changes in the silhouette send waves through a simulated water surface |
| Motion Matte | Camera Image | Optional Clean Plate | | Extract a soft white-on-transparent foreground matte from a fixed camera |
| Optical Flow Fluid | Optional Motion Source | | | Motion drives fluid ink, emitted particles, and permanent tracers |
| Orbit Memory | Source Image | Optional Flow Map | | Persistent rotation, zoom and advection. Try Stripe Loom as the source and Drift Clouds as the map. |

For **Echo Trails** and **Orbit Memory**, adjust **Half Life** to change how long history lasts.
To reset the stored image, enable **Clear History** for a rendered frame and turn it off again.
Raise **Luma Gate** on Echo Trails to isolate streaks from a bright moving subject over a dark background.

For **Optical Flow Fluid**, bind a webcam, video, or animated Media to **Optical Flow / Motion
Source**. The built-in animated source runs when the slot is empty. **Preview / Index**
selects the combined output (0), source (1), optical flow (2), or particles and tracers (3).

On most generators with a **Phase** control, set **Motion / Speed** to zero to hold the pattern.
Adjust **Phase** to choose a still or animate it from the timeline.

In **Contour Range**, set **Travel Speed** and **Evolution Speed** to zero to hold both the camera
and terrain.

- In **Pulse Shell**, adjust **Fold Rate**, **Spin Rate**, and **Color Rate** independently. **Lobes**
  sets the shape of the silhouette, and **Surface Pleats** bends the dot lattice. **Columns** and
  **Rows** accept any positive integer the host supports, with subpixel dots blending into a
  continuous tone at very high densities.
- In **Cellular Reliquary**, **Warp Evolution** animates the field and **Cell Drift** animates the
  individual cells. Adjust **Warp / Scale** and **Detail** for broad distortion or fine variation.
  Enable **Cracked Ceramic** for bright walls and pigment in the wells.
- In **Filament Fold**, **Solid Fill** fills the gaps between strands and **Shadows** and **Sheen**
  shape the lit surface. For broad pleats, use one ribbon with **Ribbon Width** around 2.4,
  **Fullness** around 0.7, and **Solid Fill** set to 1. Bend, twist, color, flow, and noise
  evolution have separate controls.
- In **Signal Erosion**, **Tear Strength** ranges from 0 to 3. The lower end gives small local
  distortions, and the upper end exposes displaced fragments, color fringes, and dropouts.
  **Tear Scale** sets the size in screen space, independent of **Field / Scale**.
- In **Voxel Descent**, use **Travel Heading** and **Travel Elevation** to aim the camera's
  movement. Camera yaw, pitch, and roll set where it looks. **Spin Speed** is independent of
  camera travel, so set both speeds to zero to hold the scene. **Near Fade** sets how soon
  cubes soften near the camera. **Metallic**, **Roughness**, and **Brushing** shape reflections.

**Noise Field** starts with five layers of opaque grayscale simplex noise that slowly evolves
in place. Bind it under **Textures** on another shader and sample the RGB channels for a mask
or modulation map.
Increase **Pattern / Scale** for finer grain. Use **Detail / Octaves** and **Persistence**
to adjust the finer layers, and **Distortion** to bend the pattern. **Fold** blends from
smooth noise at zero toward billows at −1 or ridges at +1. Pick a **Seed** to change the
layout and drag in the Shader Editor to pan it.

By default, **Motion / Evolution** is 0.5 and **Drift** is zero. Evolution morphs the pattern
through a continuous 3D noise field. Drift translates it in canvas heights per second at
**Speed** 1. Disable **Animate** and scrub **Phase** to choose a still.
Turn off **Color / Monochrome** to use the **Shadows**, **Midtones**,
and **Highlights** colors, including alpha. **Palette Midpoint** positions the midtone.

For **Contour Plexus**, bind **Textures → Optional Influence Map** to any Media or specific
Channel. **Luma Influence** uses bright areas to reveal the network, **Node Deflection** moves
points using the same luminance, and **Color Influence** blends the texture's color into the light.
Transparent areas have no influence. With the slot empty, the plexus runs on its own.
Raise **Scatter** to loosen the regular network. Use **Noise / Turbulence**, **Frequency**,
and **Speed** to bend and animate the field independently of its density.

In **Ribbon Terrain**, **Flat Center** sets the width, lateral position, height, and shoulder
blend of the level section. The ridge lines and crosswires continue across it. Set **Width**
to zero for hills across the frame. **Ridges** and **Perspective** control the spacing of
the ridge lines in depth. **Foreground** and **Horizon** color alpha control
ridge and surface opacity from near to far. **Colors / Wire Color** sets the foreground
crosswires and **Wire Horizon Color** sets their distant color and alpha. The crosswires
also follow the terrain's **Horizon** alpha and distance fog. Set **Crosswire Brightness**
to zero to hide the crosswires. **Sky** and **Sun / Color** control their own alpha.
Use **Camera** for yaw, pitch, roll, height, position, and focal length. **Depth of Field**
softens lines in front of and behind the focus distance. **Camera / Height** accepts negative
values to view the terrain from underneath. **View Distance** reaches 420 terrain units, and
**Ridges** reaches 256.
**Motion / Forward Speed** moves the camera through the grid in terrain units per second.
Negative values reverse travel. **Travel Direction** steers that movement in degrees.
At zero degrees it follows the flat center toward the horizon, independently of camera yaw.
**Wave Speed** controls how quickly the hills change shape. Set both speeds to zero for a still.

**Desert Highway** has the marked road, with its own width, curve, and dash spacing. **Desert**
controls the mesa skyline, the sand texture, and the foreground saguaros.

In **Liquid Alloy**, try increasing **Drops / Count**, lowering **Size**, and raising
**Motion / Turbulence** for a dispersed swarm. **Film / Bands** and **Thickness** shape the
iridescence. **Surface / Micro Ripples** breaks up the reflected light.

### Webcam and depth silhouettes

For a regular webcam, bind its Media to **Motion Matte → Textures → Camera Image**. Keep the
camera fixed. Step out of view, enable **Capture Background** while a frame renders, then turn
it off. **Lock Background** keeps that reference fixed so a person can hold a pose. Another
option is binding a still of the empty scene to **Optional Clean Plate**. Tune **Threshold** for
the room's lighting. The background matte uses differences against the empty scene, so lighting
changes and other moving objects can appear in the mask.

Bind **Motion Matte** to **Silhouette Input** in **Afterimage Silk**, **Silhouette Scanner**, or
**Footfall Ripples**. For a Kinect or another depth camera, bind an existing silhouette or
normalized grayscale depth feed directly. Use **Invert Luma** for dark subjects on a light
background. Enable **Use Alpha Only** for a feed with an alpha cutout whose colors should be
ignored. A white subject on black works with the defaults.

### Mouse and touch

Open the **Shader Editor** for any generator or for Contour Plexus and drag on the image.
Depending on the shader, the canvas steers a camera, moves a wave or light source, or
repositions the pattern. With the canvas focused, use the arrow keys to move the point,
hold **Shift** for larger steps, or press **Home** to center it.
The host updates **Interaction / Pointer Position** while you drag and records the drag as
one undoable edit. You can also set or animate that Point2D parameter in the Inspector.
In Ember Draw, enable **Clear Drawing** for a rendered frame and turn it off to start fresh.

In **Orbit Etude**, left drag or touch pulls nearby tracks and satellites into a glowing
gravity well. Middle drag pushes them away. Right drag rotates the whole system
horizontally and opens or closes the fan vertically. Use right together with left or
middle to combine the effects. The orbits ease back after release, and the last
pointer position gently steers the resting fan.

Analytic integer counts such as **Crosswires**, **Petals**, **Sides**, and **Plexus Rows**
have no authored maximum. Very dense patterns filter toward their average where the
output cannot resolve individual marks. Per-pixel loops stay bounded at 96 Ribbon ridges,
48 Liquid Alloy droplets, 48 Orbit Etude rings, 24 Vortex Dye eddies, and 24 Wave Tank
emitters.

The collection takes cues from the categories in [MadMapper's factory materials and generators](https://madmapper.com/files/01-Introduction%20to%20the%20User%20Interface.pdf#page=5).
Ribbon Terrain takes inspiration from the [Line Scape generator in Resolume](https://resolume.com/support/en/6/sources).
All shaders in this repository are original and released under the [MIT License](./LICENSE).

## Publish a change

Add or edit a self-contained ISF v2 file in `shaders/`. Use a stable lowercase kebab-case
filename and set `LABEL`, `DESCRIPTION`, `CATEGORIES`, and `INPUTS` in the leading JSON
header. List image inputs in binding order and give each one a readable `LABEL` for the
MapGyver Inspector. For persistent effects, declare the history pass
as a named persistent target, then use an untargeted final pass.

Capture a frame of the shader in MapGyver at 16:9 and save it as a 320 × 180 WebP in
`thumbnails/` with the same filename stem. Bind example media when capturing a texture
effect. Keep each thumbnail under 64 KiB.

Generate and check the catalog with Node.js. Commit the ISF sources, thumbnails, and `catalog.json` together
on `main`. MapGyver's Refresh button reads the new catalog once GitHub serves the updated snapshot.

```sh
node tools/build-catalog.mjs
node tools/build-catalog.mjs --check
```
