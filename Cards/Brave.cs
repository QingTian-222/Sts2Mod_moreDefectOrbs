using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using System.Linq;
using System.Threading.Tasks;
using static MegaCrit.Sts2.Core.Models.Monsters.KnowledgeDemon;

namespace moreDefectOrbs.Cards
{
	[Pool(typeof(EventCardPool))]
	public class Brave : CustomCardModel, IChoosable
	{
		private const int energyCost = -1;
		private const CardType type = CardType.Status;
		private const CardRarity rarity = CardRarity.Status;
		private const TargetType targetType = TargetType.None;
		private const bool shouldShowInCardLibrary = true;
		public override string PortraitPath => $"res://Cards/image/{nameof(Brave)}.png";

		protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<SovereignBlade>()];
		public Brave() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
		{
		}

		public async Task OnChosen()
		{
			var sovereignBlades = Owner.PlayerCombatState.AllCards
				.OfType<SovereignBlade>()
				.Where(sb => sb.Pile != null && sb.Pile.IsCombatPile)
				.ToList();

			if (sovereignBlades.Count == 0) return;

			var enemies = Owner.Creature.CombatState.HittableEnemies.ToList();
			if (enemies.Count == 0) return;
			var target = Owner.RunState.Rng.CombatTargets.NextItem(enemies);

			foreach (var blade in sovereignBlades)
			{
				if (blade.Pile.Type != PileType.Hand)
					await CardPileCmd.Add(blade, PileType.Hand);
				await CardCmd.AutoPlay(new BlockingPlayerChoiceContext(), blade, target);
				await Cmd.CustomScaledWait(0.1f, 0.2f);
			}
		}
	}
}
