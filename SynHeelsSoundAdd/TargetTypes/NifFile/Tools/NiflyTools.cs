using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nifly;
using SynHeelsSoundAdd.TargetTypes.NifFileTargetType.ExtraDataTypes;
using static nifly.niflycpp;

namespace SynHeelsSoundAdd.TargetTypes.NifFileTargetType.Tools
{
    public class NiflyTools
    {
        static readonly List<IExtraDataTypeBase> CheckersList = new()
        {
            new NIOHH(),
            new RMHH(),
        };

        // each mesh is analysed and edited only once, even when many armors share it
        static readonly Dictionary<string, bool> MarkerCache = new(StringComparer.OrdinalIgnoreCase);
        static readonly HashSet<string> OffsetProcessed = new(StringComparer.OrdinalIgnoreCase);

        // examples of using: https://github.com/SteveTownsend/AllGUDMeshGen
        public static bool IsFoundValidMarker(string filePath)
        {
            if (MarkerCache.TryGetValue(filePath, out var cached)) return cached;

            var result = ScanForMarker(filePath);
            MarkerCache[filePath] = result;
            return result;
        }

        static bool ScanForMarker(string filePath)
        {
            var nifFile = new nifly.NifFile();
            var loadResult = nifFile.Load(filePath, new NifLoadOptions { isTerrain = false });
            if (loadResult != 0) return false; // nif cant be loaded

            var blockCache = new BlockCache(nifFile.GetHeader());
            var shapes = nifFile.GetShapes();
            foreach (var shape in shapes)
            {
                foreach (var extraDataRef in shape.extraDataRefs.GetRefs())
                {
                    using (extraDataRef)
                    {
                        if (extraDataRef.IsEmpty()) continue;

                        foreach (var checker in CheckersList) if (checker.IsValid(extraDataRef, blockCache)) return true;
                    }
                }
            }

            return false;
        }

        /// Adds HH_OFFSET (= SDTA Z) to the shape holding SDTA if the NIF has no HH_OFFSET.
        /// Returns true if a modified NIF was written to dstPath.
        public static bool TryAddMissingHhOffset(string srcPath, string dstPath)
        {
            if (!OffsetProcessed.Add(srcPath)) return false; // this mesh was already handled

            var nif = new nifly.NifFile();
            var loadResult = nif.Load(srcPath, new NifLoadOptions { isTerrain = false });
            if (loadResult != 0)
            {
                Console.WriteLine($"[HH_OFFSET] Load failed ({loadResult}): {srcPath}");
                return false;
            }

            var blockCache = new BlockCache(nif.GetHeader());
            var shapes = nif.GetShapes();

            bool hasHhOffset = false;
            NiShape? sdtaShape = null;
            float sdtaZ = 0;

            foreach (var shape in shapes)
            {
                foreach (var extraDataRef in shape.extraDataRefs.GetRefs())
                {
                    using (extraDataRef)
                    {
                        if (extraDataRef.IsEmpty()) continue;

                        if (new RMHH().IsValidIgnoringMin(extraDataRef, blockCache)) hasHhOffset = true;
                        else if (sdtaShape == null && NIOHH.TryGetOffset(extraDataRef, blockCache, out var z))
                        {
                            sdtaShape = shape;
                            sdtaZ = z;
                        }
                    }
                }
            }

            if (hasHhOffset)
            {
                Console.WriteLine($"[HH_OFFSET] Already has HH_OFFSET, skipped: {srcPath}");
                return false;
            }
            if (sdtaShape == null)
            {
                Console.WriteLine($"[HH_OFFSET] No SDTA data found, skipped: {srcPath}");
                return false;
            }

            var extra = new NiFloatExtraData();
            extra.name = new NiStringRef("HH_OFFSET");
            extra.floatData = sdtaZ;
            nif.AssignExtraData(sdtaShape, extra);

            // The NifFile now owns this block. Stop the C# wrapper from freeing it a second time.
            GC.SuppressFinalize(extra);

            Directory.CreateDirectory(Path.GetDirectoryName(dstPath)!);
            var saveResult = nif.Save(dstPath, new NifSaveOptions());
            Console.WriteLine($"[HH_OFFSET] Save result {saveResult} (0 = ok), Z={sdtaZ}: {dstPath}");
            return saveResult == 0;
        }
    }
}
