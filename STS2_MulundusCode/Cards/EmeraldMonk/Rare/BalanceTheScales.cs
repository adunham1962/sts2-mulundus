using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Rare;
[Pool(typeof(EmeraldMonkCardPool))]
public class BalanceTheScales : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/balance_the_scales.png";
    public BalanceTheScales() : base(2, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithKeyword(CardKeyword.Ethereal);
        WithKeyword(CardKeyword.Exhaust);
    }

    protected override Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target is null)
            return Task.CompletedTask;

        // Snapshot all existing buffs and debuffs before changing any of them.
        var powers = Owner.Creature.Powers.Concat(play.Target.Powers)
            .Where(power => power.TypeForCurrentAmount is PowerType.Buff or PowerType.Debuff)
            .Where(power => power.Amount != 0)
            .ToList();

        if (powers.Count == 0)
            return Task.CompletedTask;

        var highest = powers.Max(power => Math.Abs(power.Amount));
        foreach (var power in powers)
        {
            // Negative stat modifiers must remain debuffs, rather than becoming positive buffs.
            var newAmount = power.Amount < 0 ? -highest : highest;
            if (power.Amount != newAmount)
                power.SetAmount(newAmount);
        }
        return Task.CompletedTask;
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Ethereal);
    }
}