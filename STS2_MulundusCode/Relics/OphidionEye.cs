using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;


[Pool(typeof(EventRelicPool))]
public class OphidionEye : STS2_MulundusRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Ancient;

    // Artist: Magnific (flaticon.com)
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/ophidion_eye.png";
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Corrupted>();
    
    public override async Task AfterObtained()
    {
        var attacks = PileType.Deck.GetPile(Owner).Cards.Where(c => c is { Type: CardType.Attack, Enchantment: null });

        foreach (var attack in attacks)
        {
            CardCmd.Enchant<Corrupted>(attack, 1M);
            var child = NCardEnchantVfx.Create(attack);
            if (child == null) continue;
            var instance = NRun.Instance;
            instance?.GlobalUi.CardPreviewContainer.AddChildSafely(child);
        }

        await CreatureCmd.Heal(Owner.Creature, Owner.Creature.MaxHp - Owner.Creature.CurrentHp);
    }
}