using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Rare;

[Pool(typeof(HeartwoodRangerCardPool))]
public class VolatileFrenzy : HeartWoodRangerCard
{
    
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/volatile_frenzy.png";
    public VolatileFrenzy() : base(6, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
    {
        WithCalculatedDamage(0, 3, (card, _) => card.Owner.Creature.GetPowerAmount<PoisonPower>());
        WithKeyword(HeartwoodRangerKeywords.Cultivate);
        WithTips(_ => [HoverTipFactory.FromPower<SownPower>(), HoverTipFactory.FromPower<PoisonPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await Cultivate<PoisonPower>(choiceContext, Owner.Creature);
        var poison = Owner.Creature.GetPowerAmount<PoisonPower>();
        if (poison > 0 && CombatState is not null && CombatState.HittableEnemies.Count > 0)
            await CommonActions.CardAttack(this, play).Execute(choiceContext);
    }

    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power is PoisonPower && amount > 0 && applier == Owner.Creature)
            EnergyCost.AddThisCombat(-1);
        return Task.CompletedTask;
    }

    protected override void OnUpgrade()
    {
        DynamicVars.ExtraDamage.UpgradeValueBy(1);
    }
}