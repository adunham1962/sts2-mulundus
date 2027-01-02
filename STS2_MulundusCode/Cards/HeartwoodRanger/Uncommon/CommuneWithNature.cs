using BaseLib.Utils;
using STS2_Mulundus.STS2_MulundusCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;
using static MegaCrit.Sts2.Core.Combat.CombatManager;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Uncommon;
[Pool(typeof(HeartwoodRangerCardPool))]
public class CommuneWithNature : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/commune_with_nature.png";
    private bool IsFirstCardThisTurn => !Instance.History.CardPlaysFinished.Any(e => e.HappenedThisTurn(CombatState) && e.CardPlay.Card.Owner == Owner);

    protected override bool ShouldGlowGoldInternal => IsFirstCardThisTurn;
    
    public CommuneWithNature() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithCards(2);
        WithPower<WisdomPower>(1);
        WithTags(MulundusTags.Wood);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var isFirst = IsFirstCardThisTurn;
        await CommonActions.Draw(this, choiceContext);
        if (isFirst) await CommonActions.ApplySelf<WisdomPower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["WisdomPower"].UpgradeValueBy(1);
    }
}