namespace ForsakenMod.ForsakenModCode.Helpers;

public static class
    VirulentTrackerHelper
{
    private static int
        _triggerCount;

    // -------------------------------------------------
    // READ
    // -------------------------------------------------
    public static int
        GetTriggers()
    {
        return
            _triggerCount;
    }

    // -------------------------------------------------
    // MARK
    // -------------------------------------------------
    public static void
        MarkTriggered()
    {
        _triggerCount++;
    }

    // -------------------------------------------------
    // RESET
    // -------------------------------------------------
    public static void
        Reset()
    {
        _triggerCount =
            0;
    }
}