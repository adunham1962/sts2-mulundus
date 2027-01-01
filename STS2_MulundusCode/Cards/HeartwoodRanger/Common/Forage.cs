using STS2_Mulundus.STS2_MulundusCode.Powers;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using STS2_Mulundus.STS2_MulundusCode.Cards.Token;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Common;

[Pool(typeof(HeartwoodRangerCardPool))]
public class Forage : HeartWoodRangerCard
{
    public Forage() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithTips(_ => [HoverTipFactory.FromCard<Goodberry>(), HoverTipFactory.FromPower<SownPower>()]);
        WithKeyword(HeartwoodRangerKeywords.Cultivate);
        WithTags(MulundusTags.Wood);
    }

    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/forage.png";
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null) return;
        var amount = await ConsumeSown();
        foreach (var berry in Goodberry.Create(Owner, amount, CombatState))
        {
            if (IsUpgraded) CardCmd.Upgrade(berry);
            await CardPileCmd.AddGeneratedCardToCombat(berry, PileType.Hand, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        // The generated Goodberries are upgraded in OnPlay.
    }
}