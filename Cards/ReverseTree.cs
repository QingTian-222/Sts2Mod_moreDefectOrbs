using BaseLib.Abstracts;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Orbs;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Orbs;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using moreDefectOrbs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using static MegaCrit.Sts2.Core.Models.Monsters.KnowledgeDemon;

namespace moreDefectOrbs.Cards
{
    [Pool(typeof(TokenCardPool))]
    public class ReverseTree : CustomCardModel
    {
        private const int energyCost = 0;
        private const CardType type = CardType.Skill;
        private const CardRarity rarity = CardRarity.Token;
        private const TargetType targetType = TargetType.Self;
        private const bool shouldShowInCardLibrary = true;

        public override string PortraitPath => $"res://Cards/image/{nameof(ReverseTree)}.png";

        protected override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[] { };

        public override IEnumerable<CardKeyword> CanonicalKeywords => new List<CardKeyword> { CardKeyword.Retain, CardKeyword.Exhaust };

        public ReverseTree() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }


        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {

            await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
            ReverseOrbQueue(Owner);
            await RefreshOrbQueueLayoutAndSync(Owner);
            await ReverseAllDefectOrbChildren(Owner, choiceContext);
            await Cmd.CustomScaledWait(0.2f, 0.2f);
        }



        private void ReverseOrbQueue(Player player)
        {
            var orbQueue = player.PlayerCombatState.OrbQueue;
            var field = typeof(OrbQueue).GetField("_orbs", BindingFlags.NonPublic | BindingFlags.Instance);
            if (field == null) return;
            var orbList = field.GetValue(orbQueue) as List<OrbModel>;
            if (orbList == null || orbList.Count <= 1) return;
            orbList.Reverse();
        }

        private async Task RefreshOrbQueueLayoutAndSync(Player player)
        {
            var orbManager = NCombatRoom.Instance?.GetCreatureNode(player.Creature)?.OrbManager;
            if (orbManager == null) return;

            var field = typeof(NOrbManager).GetField("_orbs", BindingFlags.NonPublic | BindingFlags.Instance);
            if (field == null) return;
            var orbList = field.GetValue(orbManager) as List<NOrb>;
            if (orbList == null) return;

            int orbCount = player.PlayerCombatState.OrbQueue.Orbs.Count;
            orbList.Reverse(0, orbCount);

            var tweenMethod = orbManager.GetType().GetMethod("TweenLayout", BindingFlags.NonPublic | BindingFlags.Instance);
            tweenMethod?.Invoke(orbManager, null);

            await Cmd.CustomScaledWait(0.2f, 0.2f);
        }

        private async Task ReverseAllDefectOrbChildren(Player player, PlayerChoiceContext choiceContext)
        {
            var orbQueue = player.PlayerCombatState.OrbQueue;
            var defectOrbs = orbQueue.Orbs.OfType<DefectOrb>().ToList();
            foreach (var defectOrb in defectOrbs)
            {
                if (defectOrb.RootOrb == null) continue;
                ReverseMiniOrbTree(defectOrb.RootOrb);
                defectOrb.RootOrb.Layout(90f);
                await defectOrb.RootOrb.AnimateLayoutToTargetsRescursive();
            }
        }

        private void ReverseMiniOrbTree(MiniOrb orb)
        {
            if (orb == null || orb.Children.Count == 0) return;
            orb.Children.Reverse();
            foreach (var child in orb.Children)
            {
                ReverseMiniOrbTree(child);
            }
        }

        //protected override void OnUpgrade()
        //{
        //    base.EnergyCost.UpgradeBy(-1);
        //}
    }
}