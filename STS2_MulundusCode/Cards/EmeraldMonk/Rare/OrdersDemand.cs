using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Rare;
[Pool(typeof(EmeraldMonkCardPool))]
public class OrdersDemand : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/orders_demand.png";
    protected override bool HasBalanceEffect => true;
    protected override bool ShouldGlowGoldInternal => ShouldGlowGoldFromBalance;

    public OrdersDemand() : base(2, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
    {
        WithTips(_ => [HoverTipFactory.FromKeyword(EmeraldMonkKeywords.Balanced), HoverTipFactory.Static(StaticHoverTip.Stun)]);
        WithKeyword(CardKeyword.Exhaust);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (!TreatAsBalancedWhilePlaying) return;

        if (CombatState != null)
        {
            var enemies = CombatState.HittableEnemies.Where(e => HasIntent(e, IntentType.Attack));
            foreach (var enemy in enemies)
            {
                await CreatureCmd.Stun(enemy);
            }
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}