using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Rare;

[Pool(typeof(EmeraldMonkCardPool))]
public class VortexStrike : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/vortex_strike.png";
    public VortexStrike() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithTips(_ => [HoverTipFactory.FromPower<DexterityPower>()]);
        WithTags(CardTag.Strike, MulundusTags.Water);
        WithDamage(10);
        WithCalculatedVar("CalculatedDrenchedPower", 1, 1, (card, _) => card.Owner.Creature.GetPowerAmount<DexterityPower>());
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target is null) return;
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        await CommonActions.Apply<DrenchedPower>(choiceContext, play.Target, this, (DynamicVars["CalculatedDrenchedPower"] as CalculatedVar)!.Calculate(play.Target));
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
}