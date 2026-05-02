using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenApocalypseCard : ForsakenModCard
{
    private const int BaseDamage = 5;
    private const int BaseRaise = 5;
    private const int UpgradeBonus = 7;

    private decimal _extraDamage;
    private decimal _extraRaise;

    public ForsakenApocalypseCard()
        : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    // ------------------
    // KEYWORDS
    // ------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return CardKeyword.Exhaust;
            yield return ForsakenKeywords.Raise;
        }
    }

    // ------------------
    // VARS
    // ------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(BaseDamage, ValueProp.Move);
            yield return new RaiseDynamicVar(BaseRaise);
        }
    }

    private decimal ExtraDamage
    {
        get => _extraDamage;
        set { this.AssertMutable(); _extraDamage = value; }
    }

    private decimal ExtraRaise
    {
        get => _extraRaise;
        set { this.AssertMutable(); _extraRaise = value; }
    }

    // ------------------
    // PREVIEW TARGET
    // ------------------
    private CardModel? GetPreviewVirulentCard()
    {
        var owner = this.Owner;
        if (owner == null)
            return null;

        var discard = PileType.Discard.GetPile(owner);

        return discard.Cards
            .Where(c => c.Keywords.Contains(ForsakenKeywords.Virulent))
            .OrderByDescending(c => c.EnergyCost.GetResolved())
            .FirstOrDefault();
    }

    // ------------------
    // HOVER PREVIEW
    // ------------------
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            var preview = GetPreviewVirulentCard();
            if (preview != null)
                yield return HoverTipFactory.FromCard(preview.CreateClone());
        }
    }

    // ------------------
    // GLOW
    // ------------------
    public bool ShouldApplyRedGlow(CardModel card)
    {
        return GetPreviewVirulentCard() == null;
    }

    // ------------------
    // PLAY
    // ------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        var damageVar = this.DynamicVars.Damage;
        var raiseVar = this.DynamicVars["Raise"];

        var virulent = GetPreviewVirulentCard();

        if (virulent != null)
        {
            int value = virulent.EnergyCost.GetResolved();

            if (value > 0)
            {
                damageVar.BaseValue += value;
                raiseVar.BaseValue += value;

                this.ExtraDamage += value;
                this.ExtraRaise += value;
            }

            await CardCmd.Exhaust(ctx, virulent);
        }

        await DamageCmd.Attack(damageVar.BaseValue)
            .FromCard(this)
            .Targeting(play.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(ctx);

        // Raise handled by global hook
    }

    // ------------------
    // CLEANUP
    // ------------------
    public override async Task AfterCardPlayed(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        if (play.Card != this)
            return;

        var damageVar = this.DynamicVars.Damage;
        var raiseVar = this.DynamicVars["Raise"];

        damageVar.BaseValue -= this.ExtraDamage;
        raiseVar.BaseValue -= this.ExtraRaise;

        this.ExtraDamage = 0;
        this.ExtraRaise = 0;
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(UpgradeBonus);
        this.DynamicVars["Raise"].UpgradeValueBy(UpgradeBonus);
    }
}