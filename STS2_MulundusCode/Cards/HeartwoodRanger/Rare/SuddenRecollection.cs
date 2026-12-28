using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Rare;
[Pool(typeof(HeartwoodRangerCardPool))]
public class SuddenRecollection : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/sudden_recollection.png";
    public SuddenRecollection() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithKeyword(CardKeyword.Exhaust);
    } 
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var possibleCards = PileType.Exhaust.GetPile(Owner).Cards
            .Where(c => c != this)
            .ToList();

        var block = 0;

        for (var i = 0; i < 5 && possibleCards.Count > 0; i++)
        {
            var randomCard = Owner.RunState.Rng.CombatCardSelection.NextItem(possibleCards);

            if (randomCard is null)
                break;

            await CardPileCmd.Add(randomCard, PileType.Discard);

            block += randomCard.EnergyCost.GetResolved();

            possibleCards.Remove(randomCard);
        }

        await CommonActions.CardBlock(
            this, new BlockVar(block, ValueProp.Move), play);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}