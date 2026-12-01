using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace HakureiReimu.HakureiReimuMod.Enchant
{
    public class Purify :AbstractEnchantment
    {
        public override bool ShowAmount => false;
        public override bool HasExtraCardText => true;
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Eternal)];
        public override bool CanEnchant(CardModel card)
        {
            return card.Enchantment == null || this.IsStackable && !(card.Enchantment.GetType() != this.GetType());
        }

        protected override void OnEnchant()
        {
            Card.RemoveKeyword(CardKeyword.Eternal);
        }
    }
}