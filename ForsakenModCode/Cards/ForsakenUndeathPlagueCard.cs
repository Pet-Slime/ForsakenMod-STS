using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace ForsakenMod.ForsakenModCode.Cards;

[Pool(typeof(TokenCardPool))]
public sealed class ForsakenUndeathPlagueCard : PlagueCard
{
    private const int BaseRaise = 4;
    private const int UpgradeRaise = 2;

    public ForsakenUndeathPlagueCard()
        : base(
            cost: 0,
            type: CardType.Skill,
            rarity: CardRarity.Token, // matches other plague cards
            target: TargetType.Self)
    {
    }

    // -----------------------------
    // KEYWORDS
    // -----------------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Virulent;
            yield return CardKeyword.Exhaust;
        }
    }

    // -----------------------------
    // PLAY (auto via PlagueCard)
    // -----------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        await RaiseHelper.ApplyRaise(
            ctx,
            this.Owner.Creature,
            BaseRaise + (this.IsUpgraded ? UpgradeRaise : 0)
        );
    }

    // -----------------------------
    // UPGRADE
    // -----------------------------
    protected override void OnUpgrade()
    {
        // Nothing needed if using inline scaling
        // (keeps it consistent with your other plague implementations)
    }
}