using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Special;
[Pool(typeof(TokenCardPool))]
public class LunarBlast : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/lunar_blast.png";
    public int RetainedThisCombat = 0;
    
    public LunarBlast() : base(2, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
    {
        WithDamage(16);
        WithKeyword(EmeraldMonkKeywords.Stance);
        WithTags(MulundusTags.Water, MulundusTags.Stance);
        WithCalculatedVar("CalculatedHeal", 2, 2, (card, _) =>
        {
            if (card is LunarBlast lb) return lb.RetainedThisCombat;
            return 0;
        });
    }

    public override async Task AfterFlush(PlayerChoiceContext choiceContext, Player player, IReadOnlyCollection<CardModel> flushedCards, IReadOnlyCollection<CardModel> retainedCards)
    {
        await base.AfterFlush(choiceContext, player, flushedCards, retainedCards);

        if (player == Owner && retainedCards.Contains(this))
            RetainedThisCombat++;
    }
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        await CreatureCmd.Heal(Owner.Creature, (DynamicVars["CalculatedHeal"] as CalculatedVar)!.Calculate(Owner.Creature));
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
    
    public static IEnumerable<LunarBlast> Create(Player owner, decimal amount, ICombatState combatState)
    {
        var lunarBlast = new List<LunarBlast>();
        for (var index = 0; index < amount; ++index)
            lunarBlast.Add(combatState.CreateCard<LunarBlast>(owner));
        return lunarBlast;
    }
}