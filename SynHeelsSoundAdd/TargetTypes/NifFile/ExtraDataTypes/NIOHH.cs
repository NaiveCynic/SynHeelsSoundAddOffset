using nifly;
using static nifly.niflycpp;
using System.Globalization;
using System.Text.RegularExpressions;

namespace SynHeelsSoundAdd.TargetTypes.NifFileTargetType.ExtraDataTypes
{
    public class NIOHH : IExtraDataTypeBase
    {
        static readonly Regex SdtaRegex = new(
            @"\[{\""name\"":\s*\""NPC\"",\s*\""pos\"":\s*\[0,\s*0,\s*([0-9\.]+)\]}\]");

        public static bool TryGetOffset(NiBlockRefNiExtraData extraDataRef, BlockCache blockCache, out float offset)
        {
            offset = 0;
            var data = blockCache.EditableBlockById<NiStringExtraData>(extraDataRef.index);
            if (data == null) return false;

            using var name = data.name;
            using var value = data.stringData;
            if (!string.Equals(name.get(), "SDTA", StringComparison.OrdinalIgnoreCase)) return false;

            var match = SdtaRegex.Match(value.get());
            if (!match.Success) return false;

            return float.TryParse(match.Groups[1].Value, NumberStyles.Float,
                CultureInfo.InvariantCulture, out offset);
        }

        public bool IsValid(NiBlockRefNiExtraData extraDataRef, BlockCache blockCache)
        {
            if (!TryGetOffset(extraDataRef, blockCache, out var offset)) return false;
            var min = Program.PatchSettings.Value.MinOffsetValue;
            return min <= 0 || offset >= min;
        }
    }
}using nifly;
using static nifly.niflycpp;
using System.Globalization;
using System.Text.RegularExpressions;

namespace SynHeelsSoundAdd.TargetTypes.NifFileTargetType.ExtraDataTypes
{
    public class NIOHH : IExtraDataTypeBase
    {
        static readonly Regex SdtaRegex = new(
            @"\[{\""name\"":\s*\""NPC\"",\s*\""pos\"":\s*\[0,\s*0,\s*([0-9\.]+)\]}\]");

        public static bool TryGetOffset(NiBlockRefNiExtraData extraDataRef, BlockCache blockCache, out float offset)
        {
            offset = 0;
            var data = blockCache.EditableBlockById<NiStringExtraData>(extraDataRef.index);
            if (data == null) return false;

            using var name = data.name;
            using var value = data.stringData;
            if (name.get() != "SDTA") return false;

            var match = SdtaRegex.Match(value.get());
            if (!match.Success) return false;

            return float.TryParse(match.Groups[1].Value, NumberStyles.Float,
                CultureInfo.InvariantCulture, out offset);
        }

        public bool IsValid(NiBlockRefNiExtraData extraDataRef, BlockCache blockCache)
        {
            if (!TryGetOffset(extraDataRef, blockCache, out var offset)) return false;
            var min = Program.PatchSettings.Value.MinOffsetValue;
            return min <= 0 || offset >= min;
        }
    }
}
