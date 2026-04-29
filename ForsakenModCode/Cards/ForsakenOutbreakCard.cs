using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Linq;
using System.Threading.Tasks;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenOutbreakCard : ForsakenModCard
{
    public ForsakenOutbreakCard()
        : base(
            2,
            CardType.Skill,
            CardRarity.Uncommon,
            TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var combat = this.CombatState;
        if (combat == null)
            return;

        var ebon = combat.CreateCard<ForsakenEbonPlagueCard>(this.Owner);
        var necro = combat.CreateCard<ForsakenNecroPlagueCard>(this.Owner);
        var blood = combat.CreateCard<ForsakenBloodPlagueCard>(this.Owner);
        var undeath = combat.CreateCard<ForsakenUndeathPlagueCard>(this.Owner); // ✅ NEW

        if (this.IsUpgraded)
        {
            CardCmd.Upgrade(ebon);
            CardCmd.Upgrade(necro);
            CardCmd.Upgrade(blood);
            CardCmd.Upgrade(undeath); // ✅ NEW
        }

        await CardPileCmd.Add(ebon, PileType.Discard);
        await CardPileCmd.Add(necro, PileType.Discard);
        await CardPileCmd.Add(blood, PileType.Discard);
        await CardPileCmd.Add(undeath, PileType.Discard); // ✅ NEW

        // Native game wait so visuals finish first
        await Cmd.CustomScaledWait(1f, 2f);

        var selected =
            (await CardSelectCmd.FromSimpleGrid(
                ctx,
                PileType.Discard.GetPile(this.Owner).Cards,
                this.Owner,
                new CardSelectorPrefs(this.SelectionScreenPrompt, 1)))
            .FirstOrDefault();

        if (selected == null)
            return;

        await CardPileCmd.Add(
            selected,
            PileType.Draw,
            CardPilePosition.Top);
    }

    protected override void OnUpgrade()
    {
    }
}