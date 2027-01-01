using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using STS2_Mulundus.STS2_MulundusCode.Cards.Token;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Uncommon;

[Pool(typeof(HeartwoodRangerCardPool))]
public class Bramblefeast : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/bramblefeast.png";

    public Bramblefeast() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithDamage(8);
        WithTags(MulundusTags.Wood);
        WithTips(_ => [HoverTipFactory.FromCard<Goodberry>(), HoverTipFactory.FromPower<BleedPower>()]);
    }

    private static int BerriesPlayedThisTurn(CardModel card) =>
        card.CombatState is null ? 0 : CombatManager.Instance.History.CardPlaysFinished.Count(e =>
            e.HappenedThisTurn(card.CombatState) && e.CardPlay.Card.Owner == card.Owner &&
            e.CardPlay.Card is Goodberry);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var amount = BerriesPlayedThisTurn(this);
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        if (amount > 0 && play.Target is { IsAlive: true } target)
            await PowerCmd.Apply<BleedPower>(choiceContext, target, amount, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}
