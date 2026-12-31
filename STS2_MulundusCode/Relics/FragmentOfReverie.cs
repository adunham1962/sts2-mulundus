using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class FragmentOfReverie : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/fragment_of_renewal.png";

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CardKeyword.Ethereal),
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust)
    ];

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != Owner.Creature.Side || !participants.Contains(Owner.Creature) || !Owner.Creature.IsAlive)
            return;

        var combatState = Owner.Creature.CombatState;
        if (combatState is null)
            return;

        var lastCard = CombatManager.Instance.History.CardPlaysFinished
            .LastOrDefault(e => e.HappenedThisTurn(combatState) &&
                                e.CardPlay.Card.Owner == Owner &&
                                (e.CardPlay.Card.Type is CardType.Attack or CardType.Skill))?.CardPlay.Card;

        if (lastCard is null)
            return;

        var clone = lastCard.Pile is not null && lastCard.Pile.Type.IsCombatPile()
            ? lastCard.CreateClone()
            : combatState.CloneCard(lastCard);

        if (!clone.Keywords.Contains(CardKeyword.Ethereal))
            clone.AddKeyword(CardKeyword.Ethereal);
        if (!clone.Keywords.Contains(CardKeyword.Exhaust))
            clone.AddKeyword(CardKeyword.Exhaust);

        Flash();
        await CardPileCmd.AddGeneratedCardToCombat(clone, PileType.Draw, Owner, CardPilePosition.Top);
    }
}
