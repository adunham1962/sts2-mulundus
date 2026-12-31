using BaseLib.Abstracts;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.Ancient;

[Pool(typeof(EventCardPool))]
public class Mirage : ConstructedCardModel
{
    private const string MiragePortrait = "res://STS2_Mulundus/images/card_portraits/mirage.png";

    public override string PortraitPath => ResourceLoader.Exists(MiragePortrait)
        ? MiragePortrait
        : "res://STS2_Mulundus/images/card_portraits/divine_thaumaturge.png";

    public Mirage() : base(0, CardType.Skill, CardRarity.Ancient, TargetType.Self)
    {
        WithCards(1);
        WithKeyword(CardKeyword.Exhaust);
        WithTips(_ => [HoverTipFactory.FromKeyword(CardKeyword.Ethereal)]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var pool = Owner.Character.CardPool
            .GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
            .Where(card => card.Type == CardType.Power);

        var powers = CardFactory.GetDistinctForCombat(
            Owner, pool, (int)DynamicVars.Cards.BaseValue, Owner.RunState.Rng.CombatCardGeneration).ToList();

        foreach (var power in powers)
        {
            if (!power.Keywords.Contains(CardKeyword.Ethereal))
                power.AddKeyword(CardKeyword.Ethereal);

            await CardPileCmd.AddGeneratedCardToCombat(power, PileType.Hand, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}
