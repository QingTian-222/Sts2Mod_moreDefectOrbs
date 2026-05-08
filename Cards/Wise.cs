using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using System.Linq;
using System.Threading.Tasks;
using static MegaCrit.Sts2.Core.Models.Monsters.KnowledgeDemon;

namespace moreDefectOrbs.Cards
{
	[Pool(typeof(EventCardPool))]
	public class Wise : CustomCardModel, IChoosable
	{
		private const int energyCost = -1;
		private const CardType type = CardType.Status;
		private const CardRarity rarity = CardRarity.Status;
		private const TargetType targetType = TargetType.None;
		private const bool shouldShowInCardLibrary = true;


		public override string PortraitPath => $"res://Cards/image/{nameof(Wise)}.png";
		public Wise() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
		{
		}
		private static readonly HashSet<string> Banned = new()
		{
			"DecisionsDecisions",
		};
		public async Task OnChosen()
		{
			var cardPool = ModelDb.CardPool<RegentCardPool>();
			var candidates = cardPool.GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
				.Where(x => !Banned.Contains(x.GetType().Name))
				.ToList();

			if (candidates.Count == 0) return;

			var template = Owner.RunState.Rng.CombatCardGeneration.NextItem(candidates);
			var newCard = Owner.Creature.CombatState.CreateCard(template, Owner);
			newCard.SetToFreeThisTurn();
			newCard.ExhaustOnNextPlay = true;

			Creature? target = null;
			if (newCard.Type == CardType.Attack)
			{
				var enemies = Owner.Creature.CombatState.HittableEnemies.ToList();
				if (enemies.Count > 0)
					target = Owner.RunState.Rng.CombatTargets.NextItem(enemies);
			}

			await CardCmd.AutoPlay(new BlockingPlayerChoiceContext(), newCard, target);
		}
	}
}
