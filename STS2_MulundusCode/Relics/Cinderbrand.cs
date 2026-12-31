using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class Cinderbrand : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/cinderbrand.png";

    private const int HpLoss = 1;
    private const int StrengthGain = 2;

    private bool _usedThisTurn;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (_usedThisTurn ||
            cardPlay.Card.Owner != Owner ||
            cardPlay.Card.Type != CardType.Attack ||
            !Owner.Creature.IsAlive ||
            Owner.Creature.CombatState?.CurrentSide != Owner.Creature.Side)
            return;

        _usedThisTurn = true;

        Flash();

        var choiceContext = new ThrowingPlayerChoiceContext();

        await CreatureCmd.Damage(choiceContext, Owner.Creature, HpLoss, ValueProp.Unblockable | ValueProp.Unpowered, Owner.Creature);

        if (!Owner.Creature.IsAlive)
            return;

        await PowerCmd.Apply<CinderbrandPower>(choiceContext, Owner.Creature, StrengthGain, Owner.Creature, null);
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == Owner.Creature.Side && participants.Contains(Owner.Creature))
        {
            _usedThisTurn = false;
        }

        return Task.CompletedTask;
    }

    public override Task BeforeCombatStart()
    {
        _usedThisTurn = false;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _usedThisTurn = false;
        return Task.CompletedTask;
    }
}