using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Rare;

[Pool(typeof(EmeraldMonkCardPool))]
public class StunningStrike : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/stunning_strike.png";
    protected override bool ShouldGlowGoldInternal => ShouldStun;

    private bool ShouldStun => CombatManager.Instance.History.CardPlaysFinished.Count(e =>
        e.HappenedThisTurn(CombatState) && e.Actor == Owner.Creature &&
        e.CardPlay.Card.Type == CardType.Attack) == 4;
    
    public StunningStrike() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithTips(_ => [HoverTipFactory.Static(StaticHoverTip.Stun)]);
        WithDamage(10);
        WithKeyword(CardKeyword.Exhaust);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {

        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        
        if (ShouldStun)
        {
            if (play.Target != null) await CreatureCmd.Stun(play.Target);
        };
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}