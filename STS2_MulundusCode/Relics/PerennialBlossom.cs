using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class PerennialBlossom : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/perennial_blossom.png";
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    private bool _usedThisCombat;
    private CardModel? _pending;
    private int _exhaustedTurn;

    public override Task BeforeCombatStart()
    {
        _usedThisCombat = false;
        _pending = null;
        return Task.CompletedTask;
    }

    public override Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (!_usedThisCombat && card.Owner == Owner && Owner.Creature.IsAlive)
        {
            _usedThisCombat = true;
            _pending = card;
            _exhaustedTurn = Owner.PlayerCombatState?.TurnNumber ?? -1;
        }
        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || _pending is not { } card ||
            Owner.PlayerCombatState?.TurnNumber == _exhaustedTurn) return;
        _pending = null;
        if (!Owner.Creature.IsAlive || card.Pile?.Type != PileType.Exhaust) return;
        Flash();
        await CardPileCmd.Add(card, PileType.Hand);
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _pending = null;
        _usedThisCombat = false;
        return Task.CompletedTask;
    }
}
