using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Monsters;

public class Nothic : CustomMonsterModel
{
  
  private async Task SoulBeamMove(IReadOnlyList<Creature> targets)
  {
    var monster = this;
    var creatureNode1 = monster.Creature.GetCreatureNode();
    var specialNode = creatureNode1?.GetSpecialNode<Node2D>("Visuals/LaserControlBone");
    if (specialNode != null && creatureNode1 != null)
    {
      if (targets.Count > 0)
      {
        var creatureNode2 = targets[0].GetCreatureNode();
        if (creatureNode2 != null)
        {
          var num = 400f * creatureNode1.Visuals.Scale.X;
          specialNode.GlobalPosition = new Vector2(creatureNode2.GlobalPosition.X + num, specialNode.GlobalPosition.Y);
        }
      }
      else
        specialNode.Position = Vector2.Left * 3000f;
    }
    await DamageCmd.Attack(monster.BalefulEyeDamage).WithHitCount(3).FromMonster(monster).WithAttackerAnim("DebuffTrigger", 0.8f).OnlyPlayAnimOnce().WithAttackerFx(sfx: "event:/sfx/enemy/enemy_attacks/torch_head_amalgam/torch_head_amalgam_beam").WithHitFx("vfx/vfx_attack_blunt").Execute(null);
  }
  
  private const string BeamSfx = "event:/sfx/enemy/enemy_attacks/torch_head_amalgam/torch_head_amalgam_beam";
  private int TheftDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 9, 8);

  private int BalefulEyeDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 14, 17);
  
  private static readonly Func<CardModel, bool>[] StealPriorities =
  [
    c => c.Enchantment is not Imbued && c.Rarity == CardRarity.Common,
    c =>
    {
      var flag1 = c.Enchantment is not Imbued;
      if (!flag1) return flag1;
      var flag2 = c.Rarity switch
      {
        CardRarity.Common or CardRarity.Rare or CardRarity.Event => true,
        _ => false
      };
      flag1 = flag2;
      return flag1;
    },
    c =>
    {
      var flag3 = !(c.Enchantment is Imbued);
      if (!flag3) return flag3;
      var flag4 = c.Rarity switch
      {
        CardRarity.Basic or CardRarity.Quest => true,
        _ => false
      };
      flag3 = flag4;
      return flag3;
    },
    c => c.Rarity == CardRarity.Ancient || c.Enchantment is Imbued
  ];
  
    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
      var states = new List<MonsterState>();
      var initialState = new MoveState("BRAIN_DRAIN_MOVE", BrainDrainMove, new DebuffIntent());
      var stealThoughtsState = new MoveState("STEAL_THOUGHTS_MOVE", StealThoughtsMove,
        new SingleAttackIntent(TheftDamage), new CardDebuffIntent());
      states.Add(initialState);
      states.Add(stealThoughtsState);
      return new MonsterMoveStateMachine(states, initialState);
    }

    private async Task BalefulEyeMove(IReadOnlyList<Creature> targets)
    {
      await DamageCmd.Attack(BalefulEyeDamage).FromMonster(this).WithNoAttackerAnim().WithHitFx("vfx/vfx_attack_blunt").Execute(null);
      await DamageCmd.Attack(TheftDamage).FromMonster(this).WithNoAttackerAnim().WithHitFx("vfx/vfx_attack_blunt").Execute(null);
    }
    
    private async Task BrainDrainMove(IReadOnlyList<Creature> targets)
    {
        await PowerCmd.Apply<IntelligencePower>(new ThrowingPlayerChoiceContext(), targets, -1, this.Creature, null);
        await PowerCmd.Apply<VulnerablePower>(new ThrowingPlayerChoiceContext(), targets, 1, this.Creature, null);
    }

    private async Task StealThoughtsMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.TriggerAnim(Creature, "Steal", 0.25f);
        SfxCmd.Play("event:/sfx/enemy/enemy_attacks/thieving_hopper/thieving_hopper_steal");
        var cardsToSteal = new List<CardModel>();
        foreach (var target in targets)
        {
          if (!target.IsDead)
          {
            var list = CardPile.GetCards((target.Player ?? target.PetOwner)!, PileType.Draw, PileType.Discard).Where((c => c.DeckVersion != null)).ToList();
            var cardModels = list;
            foreach (var stealPriority in StealPriorities)
            {
              var source = list.Where(stealPriority);
              if (source.Any())
              {
                cardModels = (List<CardModel>)source;
                break;
              }
            }
            if (cardModels.Count != 0)
            {
              var cardToSteal = RunRng.CombatCardGeneration.NextItem(cardModels);
              await CardPileCmd.RemoveFromCombat(cardToSteal!);
              cardsToSteal.Add(cardToSteal!);
            }
          }
      }
      await Cmd.Wait(0.6f);
      foreach (var card in cardsToSteal)
      {
        var swipe = (SwipePower) ModelDb.Power<SwipePower>().ToMutable();
        await swipe.Steal(card);
        await PowerCmd.Apply(new ThrowingPlayerChoiceContext(),swipe, Creature, 1M, Creature, null);
      }
      await DamageCmd.Attack(TheftDamage).FromMonster(this).WithNoAttackerAnim().WithHitFx("vfx/vfx_attack_blunt").Execute(null);
    }

    public override int MinInitialHp => 65;
    public override int MaxInitialHp => 85;
}