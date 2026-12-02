using BaseLib.Abstracts;
using ForsakenMod.ForsakenModCode.DynamicVars;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.ValueProps;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenPutridEchoesCard()
    : ForsakenModCard(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy), ITranscendenceCard
{
    public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<ForsakenPutridChorusCard>();

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(6, ValueProp.Move), new RaiseDynamicVar(4)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [ForsakenKeywords.Raise];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ForsakenHoverTips.Ghoul];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target is not { IsAlive: true } target)
            return;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, play).Targeting(target).WithHitFx("vfx/vfx_attack_slash").Execute(context);

        if (!CombatManager.Instance.IsOverOrEnding)
            await RaiseHelper.Raise(Owner.Creature, context, DynamicVars[RaiseDynamicVar.Key].IntValue);
    }

    protected override void OnUpgrade() => DynamicVars[RaiseDynamicVar.Key].UpgradeValueBy(2);
}
