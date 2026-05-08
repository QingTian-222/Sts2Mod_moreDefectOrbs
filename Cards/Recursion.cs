using BaseLib.Abstracts;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace moreDefectOrbs.Cards
{
	[Pool(typeof(DefectCardPool))]
	public class Recursion : CustomCardModel
	{
		private const int energyCost = 1;
		private const CardType type = CardType.Skill;
		private const CardRarity rarity = CardRarity.Common;
		private const TargetType targetType = TargetType.Self;
		private const bool shouldShowInCardLibrary = true;
		public override string PortraitPath => $"res://Cards/image/{nameof(Recursion)}.png";

		protected override System.Collections.Generic.IEnumerable<IHoverTip> ExtraHoverTips =>
			new IHoverTip[] { HoverTipFactory.Static(StaticHoverTip.Channeling), HoverTipFactory.Static(StaticHoverTip.Evoke) };

		public Recursion() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

		protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
		{
			await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

			var queue = Owner.PlayerCombatState.OrbQueue;
			if (queue.Orbs.Count == 0) return;

			var originalOrb = queue.Orbs.First();


			var clonedOrb = DeepCloneOrb(originalOrb);
			if (clonedOrb == null) return;


			await OrbCmd.EvokeNext(choiceContext, Owner, dequeue: true);


			if (queue.Orbs.Count >= queue.Capacity)
			{
				await OrbCmd.EvokeNext(choiceContext, Owner, dequeue: true);
			}
			if (await queue.TryEnqueue(clonedOrb))
			{
				CombatManager.Instance.History.OrbChanneled(Owner.Creature.CombatState, clonedOrb);
				clonedOrb.PlayChannelSfx();
				NCombatRoom.Instance?.GetCreatureNode(Owner.Creature)?.OrbManager?.AddOrbAnim();
				await Hook.AfterOrbChanneled(Owner.Creature.CombatState, choiceContext, Owner, clonedOrb);
			}

            int focus = Owner.Creature.GetPower<FocusPower>()?.Amount ?? 0;
            GlobalBadgeUpdater.RefreshAll(focus);
        }

		private OrbModel DeepCloneOrb(OrbModel original)
		{
			if (original is DefectOrb defectOrb)
			{
				var clone = defectOrb.Clone();
				return clone;
			}

			if (original is DarkOrb darkOrb)
			{
				var clone = ModelDb.Orb<DarkOrb>().ToMutable();
				var field = typeof(DarkOrb).GetField("_evokeVal", BindingFlags.NonPublic | BindingFlags.Instance);
				if (field != null)
				{
					var value = field.GetValue(darkOrb);
					field.SetValue(clone, value);
				}
				clone.Owner = Owner;
				return clone;
			}

            if (original is GlassOrb glassOrb)
            {
                var clone = ModelDb.Orb<GlassOrb>().ToMutable();
                var field = typeof(GlassOrb).GetField("_passiveVal", BindingFlags.NonPublic | BindingFlags.Instance);
                if (field != null)
                {
                    var value = field.GetValue(glassOrb);
                    field.SetValue(clone, value);
                }
                clone.Owner = Owner;
                return clone;
            }


            var prototype = ModelDb.GetById<OrbModel>(ModelDb.GetId(original.GetType()));
			var mutableClone = prototype.ToMutable();
			mutableClone.Owner = Owner;
			return mutableClone;
		}

		protected override void OnUpgrade()
		{
			base.EnergyCost.UpgradeBy(-1);
		}
	}
}
