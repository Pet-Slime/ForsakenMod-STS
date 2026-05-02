namespace ForsakenMod.ForsakenModCode.Helpers;

public static class VirulentTrackerHelper
{
    private static bool _triggeredThisDraw;

    public static bool TriggeredThisDraw => _triggeredThisDraw;

    // ------------------
    // MARK
    // ------------------
    public static void MarkTriggered()
    {
        _triggeredThisDraw = true;
    }

    // ------------------
    // RESET
    // ------------------
    public static void Reset()
    {
        _triggeredThisDraw = false;
    }
}