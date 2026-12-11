Synthesis patcher

# SynHeelsSoundAdd (HH_OFFSET fork)

Fork of [TokcDK/SynHeelsSoundAdd](https://github.com/TokcDK/SynHeelsSoundAdd). Auto-adds a high heels footstep sound to valid boots for hdtHighHeels and NIOHH/RMHH mods, and optionally **adds a missing `HH_OFFSET` value to NIOHH-only meshes** so they also work with RaceMenu High Heels (RMHH).

Required patchers manager is [here](https://github.com/Mutagen-Modding/Synthesis).
Target soft-required mod with sound is [here](https://www.loverslab.com/files/file/1795-heels-sound). You can set any preferred sound in Settings to autoadd for hdtHighHeels/NIOHH/RMHH marked boots.

## What this fork adds

NIOHH stores a boot's heel height as a string extra data block named `SDTA` (JSON containing the Z offset). RMHH instead reads a float extra data block named `HH_OFFSET`. Meshes that have only the first won't get a height offset from RMHH.

With **Create missing HH_OFFSET** enabled, when the patcher finds a boot mesh that has `SDTA` data but no `HH_OFFSET`, it:

1. Adds a `NiFloatExtraData` block named `HH_OFFSET` to the same shape that holds the `SDTA` block.
2. Sets its value to the Z value from `SDTA`.
3. Saves the modified mesh to your output folder.

Meshes that already have `HH_OFFSET`, or that have no `SDTA` data, are left alone.

Other changes from upstream:

- **Boots that already have the heel sound are also checked** when the mesh option is on. Their plugin records are not changed, only their meshes. With the option off, behavior is the same as upstream.
- **Both weight variants are processed.** An armor addon points at one mesh (usually `_1.nif`), but the game uses the `_0`/`_1` pair. The sibling file is edited as well.
- **Block names are matched case-insensitively.** Some meshes, including vanilla replacers, use `sdta` in lowercase. These were previously missed, both for the mesh edit and for assigning the heel sound.
- **Fixed a locale bug.** The NIOHH offset check used to fail on systems with a dot decimal separator whenever a minimum offset was set. Offsets are now parsed with invariant culture.
- **Each mesh is analysed and edited only once**, even when many armors share it.

## Settings

| Setting | Description |
|---|---|
| Add only for clothing | Add the sound only for clothing boots, not armored ones. |
| Footstep sound set | Footstep set to apply. Default is the one from `Heels Sound.esm`. |
| Min offset value | Minimum heel offset to qualify for the sound. 0 = any. |
| Create missing HH_OFFSET | Enable the mesh feature described above. **Off by default.** |
| Hh offset NIF output folder | Folder where modified meshes are written, with the `meshes\...` subpath preserved. If empty, **the original meshes are overwritten in place.** |

## Usage

1. Add the patcher in Synthesis from this repository's URL.
2. Tick **Create missing HH_OFFSET** and set an **output folder** (an empty folder, not your Data folder).
3. Run the patcher. The log shows one line per mesh:
   - `Save result 0` - a modified mesh was written.
   - `Already has HH_OFFSET, skipped` - nothing to do.
   - `No SDTA data found, skipped` - the mesh has no NIOHH data to convert.
4. Add the output folder as a mod in your mod manager, **with higher priority than the mods providing the original meshes**.
5. Open one of the written meshes in NifSkope to confirm `HH_OFFSET` is present with the right value, and test a pair of boots in game.

## Notes and limitations

- **Back up your meshes and test on a few boots first.**
- Only the **female** model of the first feet armor addon is checked, and only **loose files**. Meshes inside BSA archives are not found.
- Only block names `SDTA` and `HH_OFFSET` attached to **shapes** are detected, and the `SDTA` JSON must match the NPC position format `[{"name":"NPC","pos":[0,0,<number>]}]`. Data on the root node, or in other formats, is not detected.
- **One `HH_OFFSET` is written per file.** If a mesh has several `SDTA` blocks with different values on different shapes, the first one found is used.
- Armors that use a template armor are skipped, as in upstream.
- Windows paths are required. Under Wine/Proton, a Linux folder can be given through the `Z:` drive, for example `Z:\home\you\HHOffsetOutput`.
- `hdtHighHeel.esm` is optional. If it isn't in your load order, the script-based detector is disabled and only mesh data is used.

## Credits

Original patcher by TokcDK. See `LICENSE.txt` for license terms.
