using BaseLib.Utils;
using DD2ModConfig.Code.Abstract;
using DD2ModConfig.Code.Extensions;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace DD2ModConfig.Code.Relics;

[Pool(typeof(DarkestDungeonRelicPool))]
public class DeathsHeadBase : DarkestDungeonRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override string BigIconPath
    {
        get
        {
            return "deaths_head.png".RelicImagePath(CurrentModId);
        }
    }
    public override string PackedIconPath
    {
        get
        {
            return BigIconPath;
        }
    }
    protected override string PackedIconOutlinePath
    {
        get
        {
            return "deaths_head_outline.png".RelicImagePath(CurrentModId);
        }
    }
}