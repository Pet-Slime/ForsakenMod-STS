namespace ForsakenMod.ForsakenModCode.Helpers;

public static class VirulentTrackerHelper
{
    private static int _triggerCount;

    // ------------------
    // READ (NON-DESTRUCTIVE)
    // ------------------
    public static int GetTriggers()
    {
        return _triggerCount;
    }

    // ------------------
    // MARK
    // ------------------
    public static void MarkTriggered()
    {
        _triggerCount++;
    }

    // ------------------
    // RESET (EXPLICIT)
    // ------------------
    public static void Reset()
    {
        _triggerCount = 0;
    }
}