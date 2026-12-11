using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Synthesis;

namespace SynHeelsSoundAdd.TargetTypes
{
    public class TargetTypeData
    {
        public IPatcherState<ISkyrimMod, ISkyrimModGetter>? State;
        public FormKey HighHeelSoundFormKey;
    }

    public abstract class TargetTypeBase
    {
        protected TargetTypeData? Data;
        bool IsValid = false;

        public bool SetIsValid(IPatcherState<ISkyrimMod, ISkyrimModGetter> state) { return IsValid = IsValidType(state); }

        protected virtual bool IsValidType(IPatcherState<ISkyrimMod, ISkyrimModGetter> state) { return true; }

        public void SetInputData(TargetTypeData data) { Data = data; }

        protected IArmorAddonGetter? ArmorAddon;
        protected IArmorGetter? Armor;

        protected abstract string Name { get; }

        /// True if the matched armor addon already had the heel sound when IsFound ran.
        public bool SoundAlreadySet { get; private set; }

        /// Types that do more than set the sound (e.g. mesh edits) can return true
        /// to still be processed when the sound is already set.
        protected virtual bool ProcessWhenSoundAlreadySet => false;

        public bool IsFound(IArmorGetter armor)
        {
            if (!IsValid) return false;

            Armor = armor;
            ArmorAddon = null;
            SoundAlreadySet = false;

            if (!IsValidArmor() 
                || Armor.Armature == null 
                || (Armor.TemplateArmor!=null && !Armor.TemplateArmor.IsNull)) // all templated have same armor addon
                return false;

            GetArmorAddon();

            if (ArmorAddon == null || !IsValidArmorAddon()) return false;

            SoundAlreadySet = ArmorAddon.FootstepSound.FormKey == Data!.HighHeelSoundFormKey;
            if (SoundAlreadySet && !ProcessWhenSoundAlreadySet) return false;

            return true;
        }

        protected abstract bool IsValidArmor();
        protected abstract bool IsValidArmorAddon(); 


        protected void GetArmorAddon()
        {
            foreach (var aaFormlinkGetter in Armor!.Armature)
            {
                // skip all armor addons except boots
                if (!aaFormlinkGetter.TryResolve(Data!.State!.LinkCache, out var aa)) continue;
                if (aa.BodyTemplate == null) continue;
                if (!aa.BodyTemplate.FirstPersonFlags.HasFlag(BipedObjectFlag.Feet)) continue;

                ArmorAddon = aa;
                break;
            }
        }

        public virtual void AddSound()
        {
            if (SoundAlreadySet) return; // nothing to change in the plugin

            var armorReportName = Armor == null ? $"'{ArmorAddon!.EditorID}|{ArmorAddon!.FormKey}'" : $"'{Armor!.EditorID}|{Armor!.FormKey}'";
            Console.WriteLine($"Set heels sound for {armorReportName} using '{Name}'");
            Data!.State!.PatchMod.ArmorAddons.GetOrAddAsOverride(ArmorAddon!).FootstepSound.FormKey = Data.HighHeelSoundFormKey;
        }
    }
}
