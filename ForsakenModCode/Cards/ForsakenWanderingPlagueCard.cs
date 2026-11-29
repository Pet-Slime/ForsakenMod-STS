using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenWanderingPlagueCard()
    : ForsakenModCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self), IDiscardExitCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ForsakenHoverTips.PlagueCards];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!PlaguedHelper.CanGenerate(Owner) || CombatState is not { } combat)
            return;

        var plagues = Enumerable.Range(0, DynamicVars.Cards.IntValue)
            .Select(_ => PlaguedHelper.CreateRandomPlague(combat, Owner, IsUpgraded))
            .ToArray();
        var results = await CardPileCmd.AddGeneratedCardsToCombat(plagues, PileType.Discard, Owner);
        PlaguedHelper.PreviewGeneratedCards(results);
    }

    async Task IDiscardExitCard.OnDiscardExit()
    {
        if (PlaguedHelper.CanGenerate(Owner))
            CardCmd.PreviewCardPileAdd(await PlaguedHelper.AddRandomPlague(Owner, PileType.Draw, IsUpgraded));
    }

    protected override void OnUpgrade() { }
}
