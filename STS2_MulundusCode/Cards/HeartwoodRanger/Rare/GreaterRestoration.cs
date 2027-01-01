using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Rare;
[Pool(typeof(HeartwoodRangerCardPool))]
public class GreaterRestoration : HeartWoodRangerCard 
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/greater_restoration.png";
    public GreaterRestoration() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithHeal(2);
        WithKeyword(CardKeyword.Exhaust);
        WithCards(1);
    }
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var debuffs = Owner.Creature.Powers.Count(p => p.Type == PowerType.Debuff);
        if (debuffs <= 0)
            return;

        await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue * debuffs);
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue * debuffs, Owner);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}