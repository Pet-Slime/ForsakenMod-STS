using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using ForsakenMod.ForsakenModCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Cards;

[Pool(typeof(ForsakenModCardPool))]
public abstract class ForsakenModCard(
    int cost,
    CardType type,
    CardRarity rarity,
    TargetType target)
    : CustomCardModel(cost, type, rarity, target)
{
    
    public virtual bool HasPlagued => false;

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            if (this.HasPlagued)
                yield return HoverTipFactory.FromKeyword(ForsakenKeywords.Plagued);
        }
    }

    // -------------------------------------------------
    // ART NAMING
    // -------------------------------------------------

    private string Name => Id.Entry.CleanCardName();

    // Image size:
    // Normal art: 1000x760
    // Full art: 606x852
    public override string CustomPortraitPath =>
        $"{Name}.png".BigCardImagePath();

    // Smaller variants for performance
    public override string PortraitPath =>
        $"{Name}.png".CardImagePath();

    // Beta art (small portrait only unless you also override big manually)
    public override string BetaPortraitPath =>
        $"beta/{Name}.png".CardImagePath();
    
    
}