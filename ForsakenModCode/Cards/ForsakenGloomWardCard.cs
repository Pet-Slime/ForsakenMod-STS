using ForsakenMod.ForsakenModCode.Models;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.ValueProps;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenGloomWardCard()
    : ForsakenModCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override string Name => "blight_shroud_card";

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2), new BlockVar(4, ValueProp.Move)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ForsakenHoverTips.Virulent];
    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
        if (CombatState is { } combat && !CombatManager.Instance.IsOverOrEnding && Owner.Creature.IsAlive
            && CombatManager.Instance.History.CardPlaysFinished.Any(entry =>
                entry.HappenedThisTurn(combat) && entry.CardPlay.Player == Owner
                && ForsakenKeywordModel.WasVirulent(entry.CardPlay)))
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3);
}
