using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Random;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace moreDefectOrbs.Cards
{
	[Pool(typeof(DefectCardPool))]
	public class InstantiateMate : CustomCardModel
	{

		private const int energyCost = 1;
		private const CardType type = CardType.Skill;
		private const CardRarity rarity = CardRarity.Rare;
		private const TargetType targetType = TargetType.Self;
		private const bool shouldShowInCardLibrary = true;
		public override string PortraitPath => $"res://Cards/image/{nameof(InstantiateMate)}.png";

		protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
		{
			new RepeatVar(1)
		};


		protected override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[]
		{
			HoverTipFactory.Static(StaticHoverTip.Channeling)
		};

		public InstantiateMate() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
		{
		}

		protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
		{
			await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);


			int count = DynamicVars.Repeat.IntValue; 
			for (int i = 0; i < count; i++)
			{

				int rand = Owner.RunState.Rng.CombatOrbGeneration.NextInt(4);
				switch (rand)
				{
					case 0:
						await OrbCmd.Channel<IronCladOrb>(choiceContext, Owner);
						break;
					case 1:
						await OrbCmd.Channel<SilentOrb>(choiceContext, Owner);
						break;
					case 2:
						await OrbCmd.Channel<RegentOrb>(choiceContext, Owner);
						break;
					case 3:
						await OrbCmd.Channel<NecrobinderOrb>(choiceContext, Owner);
						break;
				}
			}
			//await OrbCmd.Channel<DefectOrb>(choiceContext, Owner);


		}

		protected override void OnUpgrade()
		{

			DynamicVars.Repeat.UpgradeValueBy(1);
		}
	}
}
