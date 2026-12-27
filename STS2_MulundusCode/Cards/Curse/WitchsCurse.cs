using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.Curse;
[Pool(typeof(CurseCardPool))]
public class WitchsCurse : MulundusCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/witchs_curse.png";
    public WitchsCurse() : base(-1, CardType.Curse, CardRarity.Curse, TargetType.None)
    {
        WithKeyword(CardKeyword.Unplayable);
        WithKeyword(CardKeyword.Eternal);
    }

    public override async Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if (PileType.Hand.GetPile(Owner).Cards.Contains(this))
        {
            await CreatureCmd.Damage(choiceContext, Owner.Creature, new DamageVar(5, ValueProp.Unpowered), this, null);
        }
    }
}