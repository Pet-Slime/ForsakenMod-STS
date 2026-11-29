using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Extensions;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

[Pool(typeof(ForsakenModCardPool))]
public abstract class
    ForsakenModCard(
        int cost,
        CardType type,
        CardRarity rarity,
        TargetType target)
    : CustomCardModel(
        cost,
        type,
        rarity,
        target)
{
    internal virtual bool AddsPlagueOnPlay => false;

    // -------------------------------------------------
    // ART NAMING
    // -------------------------------------------------
    protected virtual string
        Name
        => Id
            .Entry
            .CleanCardName();

    // Big portrait
    public override string
        CustomPortraitPath
        =>
        $"{Name}.png"
            .BigCardImagePath();

    // Small portrait
    public override string
        PortraitPath
        =>
        $"{Name}.png"
            .CardImagePath();

    // Beta art
    public override string
        BetaPortraitPath
        =>
        $"beta/{Name}.png"
            .CardImagePath();
}
