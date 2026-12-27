using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.Ancient;

[Pool(typeof(EventCardPool))]
public class Druniazth : ConstructedCardModel
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/druniazth.png";
    
    public Druniazth() : base(1, CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy)
    {
        WithCalculatedDamage(17, 2, (card, _) => PileType.Deck.GetPile(card.Owner).Cards.Count(c => c.Type == CardType.Curse));
        
    }
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        await CreatureCmd.LoseMaxHp(choiceContext, Owner.Creature, 2, true);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(5);
        DynamicVars.ExtraDamage.UpgradeValueBy(2);
    }
}