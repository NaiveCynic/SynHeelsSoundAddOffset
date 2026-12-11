using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Synthesis.Settings;

namespace SynHeelsSoundAdd
{
    public class Settings
    {
        [SynthesisSettingName("Add only for clothing")]
        [SynthesisTooltip("Enable if want heels sound to be added only for clothing hh boots and not for armored")]
        public bool IsAddForClothingOnly = false;
        [SynthesisTooltip("Footsteps sound set. Default is set set for Heels Sound.esm but you can set it to any.")]
        public FormLink<IFootstepSetGetter> FootstepSoundSet = FormKey.Factory("004527:Heels Sound.esm");
        [SynthesisTooltip("Minimal valid offset value to add heels sound. 0 = any")]
        public float MinOffsetValue = 0;

        [SynthesisSettingName("Create missing HH_OFFSET")]
        [SynthesisTooltip("If a NIF has NIOHH SDTA data but no HH_OFFSET, write a copy with HH_OFFSET added (value = SDTA Z offset).")]
        public bool CreateMissingHhOffset = false;

        [SynthesisTooltip("Folder where modified NIFs are written (meshes\\... subpath is preserved). Empty = overwrite original in Data\\meshes.")]
        public string HhOffsetNifOutputFolder = "";
    }
}
