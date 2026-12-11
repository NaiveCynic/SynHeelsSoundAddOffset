using Mutagen.Bethesda;
using Mutagen.Bethesda.Skyrim;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using SynHeelsSoundAdd.TargetTypes.NifFileTargetType.Tools;

namespace SynHeelsSoundAdd.TargetTypes.NifFileTargetType
{
    internal class NifFile : TargetTypeBase
    {
        protected override string Name => "Nif extradata reader";

        // also check meshes of boots that already have the heel sound, when HH_OFFSET creation is on
        protected override bool ProcessWhenSoundAlreadySet => Program.PatchSettings.Value.CreateMissingHhOffset;

        static readonly Regex WeightSuffix = new(@"_([01])(\.nif)$", RegexOptions.IgnoreCase);

        /// "...\boots_0.nif" -> "...\boots_1.nif" and vice versa. Null if the name has no weight suffix.
        static string? GetWeightSibling(string subPath)
        {
            var m = WeightSuffix.Match(subPath);
            if (!m.Success) return null;
            var other = m.Groups[1].Value == "0" ? "1" : "0";
            return subPath.Substring(0, m.Index) + "_" + other + m.Groups[2].Value;
        }

        // TEMPORARY diagnostic: log why meshes matching this text are rejected
        static void Diag(string? path, string message)
        {
            if (path != null && path.Contains("dwarven", StringComparison.OrdinalIgnoreCase))
                Console.WriteLine($"[HH_DIAG] {message}: {path}");
        }

        protected override bool IsValidArmor() { return true; }

        protected override bool IsValidArmorAddon()
        {
            if (ArmorAddon!.WorldModel == null) { Diag(ArmorAddon.EditorID, "No WorldModel"); return false; }
            if (ArmorAddon.WorldModel.Female == null) { Diag(ArmorAddon.EditorID, "No Female model"); return false; }

            var fileSubPath = ArmorAddon.WorldModel.Female.File;
            if (string.IsNullOrWhiteSpace(fileSubPath)) { Diag(ArmorAddon.EditorID, "Empty female path"); return false; }

            var filePath = Data!.State!.DataFolderPath + "\\meshes\\" + fileSubPath;
            if (!File.Exists(filePath)) { Diag(fileSubPath, "File not found on disk (BSA or missing?)"); return false; }

            if (NiflyTools.IsFoundValidMarker(filePath)) { Diag(fileSubPath, "Marker found"); return true; }

            Diag(fileSubPath, "No valid marker found (name not SDTA, bad value, or below min offset)");
            return false;
        }

        public override void AddSound()
        {
            base.AddSound();

            var settings = Program.PatchSettings.Value;
            if (!settings.CreateMissingHhOffset) return;

            var sub = ArmorAddon!.WorldModel!.Female!.File;

            // the record points at one weight variant, but the game uses both
            var subPaths = new List<string> { sub };
            var sibling = GetWeightSibling(sub);
            if (sibling != null) subPaths.Add(sibling);

            foreach (var subPath in subPaths)
            {
                var src = Path.Combine(Data!.State!.DataFolderPath, "meshes", subPath);
                if (!File.Exists(src)) continue;

                var dst = string.IsNullOrWhiteSpace(settings.HhOffsetNifOutputFolder)
                    ? src
                    : Path.Combine(settings.HhOffsetNifOutputFolder, "meshes", subPath);

                if (NiflyTools.TryAddMissingHhOffset(src, dst))
                    Console.WriteLine($"Added HH_OFFSET to '{dst}'");
            }
        }
    }
}
