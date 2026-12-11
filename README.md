Synthesis patcher

# SynHeelsSoundAdd (HH_OFFSET fork)

Fork of [TokcDK/SynHeelsSoundAdd](https://github.com/TokcDK/SynHeelsSoundAdd). Auto-adds a high heels footstep sound to valid boots for hdtHighHeels and NIOHH/RMHH mods, and optionally **adds a missing `HH_OFFSET` value to NIOHH-only meshes** so they also work with RaceMenu High Heels (RMHH).

Required patchers manager is [here](https://github.com/Mutagen-Modding/Synthesis).
Target soft-required mod with sound is [here](https://www.loverslab.com/files/file/1795-heels-sound). You can set any preferred sound in Settings to autoadd for hdtHighHeels/NIOHH/RMHH marked boots.

## What this fork adds

NIOHH stores a boot's heel height as a string extra data block named `SDTA` (JSON with the Z offset). RMHH instead reads a float extra data block named `HH_OFFSET`. Meshes that have only the first won't get a height offset from RMHH.

With **Create missing HH_OFFSET** enabled, when the patcher finds a boot's mesh that has `SDTA` data but no `HH_OFFSET`, it:

1. Adds a `NiFloatExtraData` block named `HH_OFFSET` to the same shape that holds the `SDTA` block.
2. Sets its value to the Z value from `SDTA`.
3. Saves the modified mesh.

Meshes that already have `HH_OFFSET`, or have no `SDTA` data, are left alone. Each processed mesh is reported in the Synthesis log with a line starting with `[HH_OFFSET]`.

Also fixed: the NIOHH offset check used to fail on systems with a dot decimal separator whenever a minimum offset was set. Offsets are now parsed with invariant culture.

## Settings

| Setting | Description |
|---|---|
| Add only for clothing | Add the sound only for clothing boots, not armored ones. |
| Footstep sound set | Footstep set to apply. Default is the one from `Heels Sound.esm`. |
| Min offset value | Minimum heel offset to qualify for the sound. 0 = any. |
| Create missing HH_OFFSET | Enable the mesh feature described above. **Off by default.** |
| HhOffsetNifOutputFolder | Folder where modified meshes are written, with the `meshes\...` subpath preserved. If empty, **the original mesh is overwritten in place.** |

## Notes and limitations

- **Set an output folder** and add it as its own mod in your mod manager, so your original meshes stay untouched. The output mod needs higher priority than the mod providing the original mesh.
- Only the **female** model of the first feet armor addon is checked, and only **loose files**. Meshes inside BSA archives are not found.
- Meshes are only processed for boots that get the sound set by this patcher. Boots that already have the heel sound are skipped, and so are their meshes.
- Windows paths are required. Under Wine/Proton, a Linux folder can be given through the `Z:` drive, for example `Z:\home\you\HHOffsetOutput`.
- Back up your meshes and test on a few boots first. Check a result in NifSkope.

## Credits

Original patcher by TokcDK. See `LICENSE.txt` for license terms.
