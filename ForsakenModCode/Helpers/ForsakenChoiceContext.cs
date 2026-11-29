using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Runs;

namespace ForsakenMod.ForsakenModCode.Helpers;

internal static class ForsakenChoiceContext
{

    public static PlayerChoiceContext ForOwner(Player player)
    {
        var action = RunManager.Instance.ActionExecutor.CurrentlyRunningAction;
        return action != null && action.OwnerId == player.NetId
            ? new GameActionPlayerChoiceContext(action)
            : new BlockingPlayerChoiceContext();
    }

    // A few engine hooks do not provide a context. Reuse the executing action when
    // there is one, otherwise finish any synchronized choice inside the turn hook.
    public static PlayerChoiceContext ForCurrentAction()
    {
        var action = RunManager.Instance.ActionExecutor.CurrentlyRunningAction;
        return action != null
            ? new GameActionPlayerChoiceContext(action)
            : new BlockingPlayerChoiceContext();
    }
}
