using STS2_Mulundus.STS2_MulundusCode.Powers;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using STS2_Mulundus.STS2_MulundusCode.Cards.Token;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Common;
[Pool(typeof(HeartwoodRangerCardPool))]
public class Decompose : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/decompose.png";

    public Decompose() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithTip(CardKeyword.Exhaust);
        WithKeyword(HeartwoodRangerKeywords.Sow);
        WithTips(_ => [HoverTipFactory.FromPower<SownPower>()]);
        WithTags(MulundusTags.Wood);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        if (PileType.Discard.GetPile(Owner).IsEmpty)
        {
            return;
        }
        var card = (await CardSelectCmd.FromSimpleGrid(choiceContext, PileType.Discard.GetPile(Owner).Cards.ToList(), Owner, prefs)).FirstOrDefault();
        if (card == null)
            return;
        if (Owner == card.Owner && CombatState is not null)
        {
            var amount = card.EnergyCost.CostsX ? 0 : Math.Max(0, card.EnergyCost.GetResolved());
            await CardCmd.Exhaust(choiceContext, card);
            await Sow(choiceContext, amount);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}