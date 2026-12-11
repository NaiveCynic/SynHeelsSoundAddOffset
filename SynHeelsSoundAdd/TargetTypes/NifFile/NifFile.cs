using Mutagen.Bethesda;
using Mutagen.Bethesda.Skyrim;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SynHeelsSoundAdd.TargetTypes.NifFileTargetType.Tools;

namespace SynHeelsSoundAdd.TargetTypes.NifFileTargetType
{
    internal class NifFile : TargetTypeBase
    {
        protected override string Name => "Nif extradata reader";

        protected override bool IsValidArmor() { return true; }

        protected override bool IsValidArmorAddon()
        {
            if (ArmorAddon!.WorldModel == null) return false;
            if (ArmorAddon.WorldModel.Female == null) return false;

            var fileSubPath = ArmorAddon.WorldModel.Female.File;
            if (string.IsNullOrWhiteSpace(fileSubPath)) return false;

            var filePath = Data!.State!.DataFolderPath + "\\meshes\\" + fileSubPath;
            if (!File.Exists(filePath)) return false;

            if (NiflyTools.IsFoundValidMarker(filePath)) return true;

            return false;
        }

        public override void AddSound()
        {
            base.AddSound();

            var s = Program.PatchSettings.Value;
            Console.WriteLine($"[HH_OFFSET] NIF path reached. CreateMissingHhOffset={s.CreateMissingHhOffset}");
            if (!s.CreateMissingHhOffset) return;

            var sub = ArmorAddon!.WorldModel!.Female!.File;
            var src = Path.Combine(Data!.State!.DataFolderPath, "meshes", sub);
            var dst = string.IsNullOrWhiteSpace(s.HhOffsetNifOutputFolder)
                ? src
                : Path.Combine(s.HhOffsetNifOutputFolder, "meshes", sub);

            if (NiflyTools.TryAddMissingHhOffset(src, dst))
                Console.WriteLine($"Added HH_OFFSET to '{dst}'");
        }
    }
}﻿using Mutagen.Bethesda;
using Mutagen.Bethesda.Skyrim;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SynHeelsSoundAdd.TargetTypes.NifFileTargetType.Tools;

namespace SynHeelsSoundAdd.TargetTypes.NifFileTargetType
{
    internal class NifFile : TargetTypeBase
    {
        protected override string Name => "Nif extradata reader";

        protected override bool IsValidArmor() { return true; }

        protected override bool IsValidArmorAddon()
        {
            if (ArmorAddon!.WorldModel == null) return false;
            if (ArmorAddon.WorldModel.Female == null) return false;

            var fileSubPath = ArmorAddon.WorldModel.Female.File;
            if (string.IsNullOrWhiteSpace(fileSubPath)) return false;

            var filePath = Data!.State!.DataFolderPath + "\\meshes\\" + fileSubPath;
            if (!File.Exists(filePath)) return false;

            if (NiflyTools.IsFoundValidMarker(filePath)) return true;

            return false;
        }

        public override void AddSound()
        {
            base.AddSound();

            var s = Program.PatchSettings.Value;
            if (!s.CreateMissingHhOffset) return;

            var sub = ArmorAddon!.WorldModel!.Female!.File;
            var src = Path.Combine(Data!.State!.DataFolderPath, "meshes", sub);
            var dst = string.IsNullOrWhiteSpace(s.HhOffsetNifOutputFolder)
                ? src
                : Path.Combine(s.HhOffsetNifOutputFolder, "meshes", sub);

            if (NiflyTools.TryAddMissingHhOffset(src, dst))
                Console.WriteLine($"Added HH_OFFSET to '{dst}'");
        }
    }
}
