namespace ZeyhDramTweaker.Core.Hardware;

/// <summary>Where the value in the memory chip field comes from.</summary>
public enum ChipSource { NotRead, DriverMissing, Module, Estimated, Hidden }

public static class Detection
{
    /// <summary>Rank count from WMI (SMBIOS) when every stick reports the same known value, capped at 2; null otherwise.</summary>
    public static int? CommonRank(IEnumerable<int> ranks)
    {
        var distinct = ranks.Distinct().ToList();
        return distinct is [> 0] ? Math.Min(distinct[0], 2) : null;
    }

    /// <summary>
    /// <paramref name="readIc"/> is the chip the last SPD read stands for (null: not identified). A different
    /// selection was made by hand or imported, so nothing is claimed about it.
    /// </summary>
    public static ChipSource ChipSourceOf(bool driverInstalled, bool spdRead, string? selectedIc, string? readIc, bool certain)
    {
        if (!spdRead) return driverInstalled ? ChipSource.NotRead : ChipSource.DriverMissing;
        if (readIc == null || selectedIc != readIc) return ChipSource.Hidden;
        return certain ? ChipSource.Module : ChipSource.Estimated;
    }
}
