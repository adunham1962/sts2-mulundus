using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Common;
[Pool(typeof(EmeraldMonkCardPool))]
public class TidalUppercut : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/tidal_uppercut.png";
    public TidalUppercut() : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithDamage(13);
        WithPower<DrenchedPower>(3);
        WithPower<WeakPower>(3);
    }
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        if (CombatManager.Instance.History.CardPlaysFinished.LastOrDefault()?.CardPlay.Card.Type == CardType.Attack)
        {
            if (play.Target != null) await CommonActions.Apply<WeakPower>(choiceContext, play.Target, this);
        }

        if (CombatManager.Instance.History.CardPlaysFinished.LastOrDefault()?.CardPlay.Card.Type == CardType.Skill)
        {
            if (play.Target != null) await CommonActions.Apply<DrenchedPower>(choiceContext, play.Target, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
}