using STS2_Mulundus.STS2_MulundusCode.Enchantments;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using STS2_Mulundus.STS2_MulundusCode.Cards.Token;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Rare;

[Pool(typeof(EmeraldMonkCardPool))]
public class OpenATavern : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/open_a_tavern.png";
    public OpenATavern() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithTips(_ => [..HoverTipFactory.FromEnchantment<Tipsy>()]);
        WithPower<TavernEarningsPower>(1);
        WithTips(_ => [HoverTipFactory.FromCard<CrispAle>()]);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var crispAles = CrispAle.Create(Owner, 5, CombatState!).ToList();
        var drawResult = await CardPileCmd.AddGeneratedCardsToCombat(crispAles, PileType.Draw, Owner, CardPilePosition.Random);
        CardCmd.PreviewCardPileAdd(drawResult);
        await CommonActions.ApplySelf<TavernEarningsPower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}