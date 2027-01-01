using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Uncommon;

[Pool(typeof(HeartwoodRangerCardPool))]
public class ManifestDread : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/manifest_dread.png";
    public ManifestDread() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.AllEnemies)
    {
        WithKeyword(CardKeyword.Exhaust);
        WithTips(_ => [HoverTipFactory.FromPower<VulnerablePower>(), HoverTipFactory.FromPower<WeakPower>()]);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
            return;

        var amount = CardPile.GetCards(Owner, PileType.Draw).Take(10)
            .Sum(card => card.EnergyCost.CostsX ? 0 : Math.Max(0, card.EnergyCost.GetResolved()));
        if (amount <= 0)
            return;

        var enemies = CombatState.HittableEnemies.ToList();
        await PowerCmd.Apply<VulnerablePower>(choiceContext, enemies, amount, Owner.Creature, this);
        await PowerCmd.Apply<WeakPower>(choiceContext, enemies, amount, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}