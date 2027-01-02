using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.CardPools;
using STS2_Mulundus.STS2_MulundusCode.Enchantments;
using STS2_Mulundus.STS2_MulundusCode.Powers;
using MegaCrit.Sts2.Core.Models;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.Token;

[Pool(typeof(TokenCardPool))]
public class CrispAle : ConstructedCardModel
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/crisp_ale.png";
    public CrispAle() : base(0, CardType.Skill, CardRarity.Token, TargetType.Self)
    {
        WithTips(_ => [HoverTipFactory.FromPower<StrengthPower>(), HoverTipFactory.FromPower<DexterityPower>()]);
        WithPower<CrispAleStrengthPower>(1);
        WithPower<HangoverPower>(1);
        WithPower<ConstitutionPower>(1);
        WithCards(1);
        WithKeyword(CardKeyword.Exhaust);
    }
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<CrispAleStrengthPower>(choiceContext, this);
        await CommonActions.ApplySelf<HangoverPower>(choiceContext, this);
        await CommonActions.ApplySelf<ConstitutionPower>(choiceContext, this);
        var card = (await CommonActions.Draw(this, choiceContext))
            .LastOrDefault();

        var tipsy = ModelDb.Enchantment<Tipsy>();

        if (card != null && tipsy.CanEnchant(card))
        {
            CardCmd.Enchant<Tipsy>(card, 1);
        }
    }
    
    public static IEnumerable<CrispAle> Create(Player owner, decimal amount, ICombatState combatState)
    {
        var crispAleList = new List<CrispAle>();
        for (var index = 0; index < amount; ++index)
            crispAleList.Add(combatState.CreateCard<CrispAle>(owner));
        return crispAleList;
    }

    protected override void OnUpgrade()
    {
        DynamicVars["CrispAleStrengthPower"].UpgradeValueBy(1);
        DynamicVars["ConstitutionPower"].UpgradeValueBy(1);
    }
}