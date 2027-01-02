using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Uncommon;

[Pool(typeof(HeartwoodRangerCardPool))]
public class LesserRestoration : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/lesser_restoration.png";
    public LesserRestoration() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithHeal(1);
        WithKeyword(HeartwoodRangerKeywords.Sow);
        WithKeyword(CardKeyword.Exhaust);
    }
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var debuffs = Owner.Creature.Powers.Count(p => p.Type == PowerType.Debuff);
        if (debuffs > 0)
        {
            await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue * debuffs);
            await Sow(choiceContext, debuffs);
        }
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}