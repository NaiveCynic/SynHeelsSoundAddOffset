using nifly;
using static nifly.niflycpp;

namespace SynHeelsSoundAdd.TargetTypes.NifFileTargetType.ExtraDataTypes
{
    public class RMHH : IExtraDataTypeBase
    {
        public bool IsValid(NiBlockRefNiExtraData extraDataRef, BlockCache blockCache)
        {
            var floatExtraData = blockCache.EditableBlockById<NiFloatExtraData>(extraDataRef.index);
            if (floatExtraData == null) return false;

            using var name = floatExtraData.name;

            if (!string.Equals(name.get(), "HH_OFFSET", StringComparison.OrdinalIgnoreCase)) return false; // check if HH_OFFSET
            if (Program.PatchSettings.Value.MinOffsetValue <= 0) return true; // dont need to check effect offset when it 0
            if (floatExtraData.floatData < Program.PatchSettings.Value.MinOffsetValue) return false; // check if valid offset value

            return true;
        }

        public bool IsValidIgnoringMin(NiBlockRefNiExtraData extraDataRef, BlockCache blockCache)
        {
            var d = blockCache.EditableBlockById<NiFloatExtraData>(extraDataRef.index);
            if (d == null) return false;
            using var name = d.name;
            return string.Equals(name.get(), "HH_OFFSET", StringComparison.OrdinalIgnoreCase);
        }
    }
}﻿using nifly;
using static nifly.niflycpp;

namespace SynHeelsSoundAdd.TargetTypes.NifFileTargetType.ExtraDataTypes
{
    public class RMHH : IExtraDataTypeBase
    {
        public bool IsValid(NiBlockRefNiExtraData extraDataRef, BlockCache blockCache)
        {
            var floatExtraData = blockCache.EditableBlockById<NiFloatExtraData>(extraDataRef.index);
            if (floatExtraData == null) return false;

            using var name = floatExtraData.name;

            if (name.get() != "HH_OFFSET") return false; // check if HH_OFFSET
            if (Program.PatchSettings.Value.MinOffsetValue <= 0) return true; // dont need to check effect offset when it 0
            if (floatExtraData.floatData < Program.PatchSettings.Value.MinOffsetValue) return false; // check if valid offset value

            return true;
        }

        public bool IsValidIgnoringMin(NiBlockRefNiExtraData extraDataRef, BlockCache blockCache)
        {
            var d = blockCache.EditableBlockById<NiFloatExtraData>(extraDataRef.index);
            if (d == null) return false;
            using var name = d.name;
            return name.get() == "HH_OFFSET";
        }
    }
}
