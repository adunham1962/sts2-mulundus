using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Uncommon;

[Pool(typeof(EmeraldMonkCardPool))]
public class WaterWalk : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/water_walk.png";
    public WaterWalk() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithCalculatedVar("CalculatedDraw", 2, (c, _) => c.Owner.Creature.GetPowerAmount<DexterityPower>());
        WithTips(_ => [HoverTipFactory.FromPower<DexterityPower>()]);
        WithKeyword(EmeraldMonkKeywords.Ebb);
        WithTags(MulundusTags.Water);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var amount = (DynamicVars["CalculatedDraw"] as CalculatedVar)!.Calculate(Owner.Creature);
        await CardPileCmd.Draw(choiceContext, amount, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["CalculatedDrawBase"].UpgradeValueBy(1);
    }
}