using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Common;

[Pool(typeof(EmeraldMonkCardPool))]
public class Atonement : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/atonement.png";
    protected override bool HasBalanceEffect => true;
    
    protected override bool ShouldGlowGoldInternal => ShouldGlowGoldFromBalance;
    
    public Atonement() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithEnergy(2); // Next turn energy
        WithPower<WisdomPower>(1);
        WithTips(_ => [HoverTipFactory.FromKeyword(EmeraldMonkKeywords.Balanced), HoverTipFactory.FromPower<WisdomPower>()]);
    }
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, Owner.Creature, DynamicVars.Energy.BaseValue, Owner.Creature, this);
        
        if (TreatAsBalancedWhilePlaying)
            await CommonActions.ApplySelf<WisdomPower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Energy.UpgradeValueBy(1);
    }
}