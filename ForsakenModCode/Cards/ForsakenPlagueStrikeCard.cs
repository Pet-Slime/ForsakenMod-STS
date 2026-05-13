using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenPlagueStrikeCard : ForsakenModCard
{
    private const int Damage = 10;
    private const int UpgradeDamage = 2;

    public ForsakenPlagueStrikeCard()
        : base(
            1,
            CardType.Attack,
            CardRarity.Basic,
            TargetType.AnyEnemy)
    {
    }

    // ------------------
    // KEYWORDS
    // ------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Plagued;
        }
    }

    // ------------------
    // VARIABLES
    // ------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(Damage, ValueProp.Move);
        }
    }

    // ------------------
    // TAGS
    // ------------------
    protected override HashSet<CardTag> CanonicalTags
    {
        get => new HashSet<CardTag>()
        {
            CardTag.Strike
        };
    }

    // ------------------
    // PLAY
    // ------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        // ------------------
        // DAMAGE
        // ------------------
        if (play.Target != null)
        {
            await DamageCmd
                .Attack(
                    this.DynamicVars
                        .Damage
                        .BaseValue
                )
                .FromCard(
                    this
                )
                .Targeting(
                    play.Target
                )
                .Execute(
                    ctx
                );
        }

        // ------------------
        // PLAGUED TRIGGER
        // ------------------
        if (HasKeyword(this, ForsakenKeywords.Plagued))
        {
            await PlaguedHelper.TriggerIfPlagued(ctx, this);
        }
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
    }

    // ------------------
    // KEYWORD HELPER
    // ------------------
    private static bool HasKeyword(CardModel card, CardKeyword keyword)
    {
        if (card.Keywords != null && card.Keywords.Contains(keyword))
            return true;

        if (card.CanonicalKeywords != null)
        {
            foreach (var kw in card.CanonicalKeywords)
            {
                if (kw == keyword)
                    return true;
            }
        }

        return false;
    }
}