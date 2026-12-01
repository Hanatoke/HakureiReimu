using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HakureiReimu.HakureiReimuMod.Enchant;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace HakureiReimu.HakureiReimuMod.Cards.Skill.Uncommon {
    public class YakuyokeKigan : AbstractCard
    {
        protected override IEnumerable<IHoverTip> ExtraHoverTips => [
            new HoverTip(TitleLocString,Tip),
            HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
        ];
        private LocString _tip;
        public LocString Tip => _tip ??= new LocString("cards", Id.Entry + ".tip");
        public override Character.HakureiReimu.Animation Animation => Character.HakureiReimu.Animation.SpellLongB;
        public YakuyokeKigan(
            ) : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.None) {
        }
        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            CardSelectorPrefs prefs = new(SelectionScreenPrompt, 1)
            {
                Cancelable = false
            };
            CardModel c=(await CardSelectCmd.FromHand(choiceContext, Owner, prefs,null,this)).FirstOrDefault();
            if (c!=null)
            {
                await CardCmd.Exhaust(choiceContext, c);
                if (c.Type is CardType.Status or CardType.Curse)
                {
                    CardModel deck = c.DeckVersion;
                    if (deck is null)return;
                    if (deck.IsRemovable)
                    {
                        await CardPileCmd.RemoveFromDeck(deck);
                    }
                    else if (deck.Keywords.Contains(CardKeyword.Eternal))
                    {
                        if (deck.Enchantment!=null)
                        {
                            CardCmd.ClearEnchantment(deck);
                        }
                        CardCmd.Enchant<Purify>(deck, 1);
                        CardCmd.Preview(deck);
                    }
                }
            }
        }

        protected override void OnUpgrade()
        {
            EnergyCost.UpgradeBy(-1);
        }
    }
}
