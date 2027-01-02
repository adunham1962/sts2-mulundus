using STS2_Mulundus.STS2_MulundusCode.Powers;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using STS2_Mulundus.STS2_MulundusCode.Enchantments;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class PrimordialCoal : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/primordial_coal.png";

    public override bool HasUponPickupEffect => true;

    private bool _usedThisTurn;
    private CardPlay? _pendingPlay;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [..HoverTipFactory.FromEnchantment<Firebending>(), HoverTipFactory.FromPower<DrenchedPower>()];

    public override async Task AfterObtained()
    {
        var enchantment = ModelDb.Enchantment<Firebending>();

        var eligibleCards = PileType.Deck.GetPile(Owner).Cards.Where(enchantment.CanEnchant).ToList();

        var count = Math.Min(3, eligibleCards.Count);

        if (count == 0)
            return;

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, count);

        var selectedCards = await CardSelectCmd.FromDeckForEnchantment(eligibleCards, enchantment, 1, prefs);

        foreach (var card in selectedCards.ToList())
        {
            CardCmd.Enchant<Firebending>(card, 1m);
            CardCmd.Preview(card);
        }
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (_usedThisTurn || cardPlay.Card.Owner != Owner || !cardPlay.Card.IsFire())
            return Task.CompletedTask;

        _usedThisTurn = true;
        _pendingPlay = cardPlay;

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayedLate(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (!ReferenceEquals(cardPlay, _pendingPlay))
            return;

        _pendingPlay = null;

        var combatState = Owner.Creature.CombatState;

        if (combatState is null)
            return;

        var enemies = combatState.HittableEnemies.ToList();

        if (enemies.Count == 0)
            return;

        var index = Owner.RunState.Rng.CombatTargets.NextInt(enemies.Count);

        Flash();

        await CreatureCmd.Damage(choiceContext, enemies[index], new DamageVar(5, ValueProp.Unpowered), Owner.Creature);
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == Owner.Creature.Side)
            ResetEffect();

        return Task.CompletedTask;
    }

    public override Task BeforeCombatStart()
    {
        ResetEffect();

        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        ResetEffect();

        return Task.CompletedTask;
    }

    private void ResetEffect()
    {
        _usedThisTurn = false;
        _pendingPlay = null;
    }
}