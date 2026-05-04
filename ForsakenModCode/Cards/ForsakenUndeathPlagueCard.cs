using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using BaseLib.Utils;

using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace ForsakenMod.ForsakenModCode.Cards;


[Pool(typeof(TokenCardPool))]
public sealed class ForsakenUndeathPlagueCard : PlagueCard
{
    public ForsakenUndeathPlagueCard()
        : base(
            cost: 3,
            type: CardType.Skill,
            rarity: CardRarity.Common,
            target: TargetType.Self)
    {
    }

    // -------------------------------------------------
    // KEYWORDS
    // -------------------------------------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Virulent;
        }
    }

    // -------------------------------------------------
    // DYNAMIC VARS
    // -------------------------------------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new RaiseDynamicVar(4);
        }
    }

    // -------------------------------------------------
    // PLAY (auto via Virulent)
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature = this.Owner!.Creature;

        var queue = GhoulComponent.GetOrCreate(creature);

        int raise = (int)this.DynamicVars["Raise"].BaseValue;

        await queue.Channel(new GhoulModel(raise), ctx);
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars["Raise"].UpgradeValueBy(2); // 4 → 6
    }
}