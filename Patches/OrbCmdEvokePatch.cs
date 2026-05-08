using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Orbs;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

//处理动画

namespace moreDefectOrbs.Patches
{
    [HarmonyPatch]
    public static class OrbCmd_Evoke_Patch
    {
        [HarmonyPatch(typeof(OrbCmd), "Evoke")]
        [HarmonyPrefix]
        public static bool Prefix(
            PlayerChoiceContext choiceContext,
            Player player,
            OrbModel evokedOrb,
            bool dequeue,
            ref Task __result)
        {
            if (evokedOrb is not DefectOrb defectOrb)
                return true;


            __result = DefectEvokeAsync(choiceContext, player, defectOrb, dequeue);
            return false; // 跳过原版
        }

        private static async Task DefectEvokeAsync(PlayerChoiceContext choiceContext, Player player, DefectOrb evokedOrb, bool dequeue)
        {
            if (CombatManager.Instance.IsOverOrEnding)
                return;

            var orbQueue = player.PlayerCombatState.OrbQueue;
            if (orbQueue.Orbs.Count <= 0)
                return;

            bool removed = false;
            if (dequeue)
            {
                removed = orbQueue.Remove(evokedOrb);

            }

            choiceContext.PushModel(evokedOrb);


            IEnumerable<Creature> targets = await evokedOrb.Evoke(choiceContext);

            choiceContext.PopModel(evokedOrb);


            var orbManager = NCombatRoom.Instance?.GetCreatureNode(player.Creature)?.OrbManager;
            if (orbManager != null && removed)
            {
                orbManager.EvokeOrbAnim(evokedOrb);
                await Task.Delay(300);
            }

            if (player.Creature.CombatState != null)
            {
                await Hook.AfterOrbEvoked(choiceContext, player.Creature.CombatState, evokedOrb, targets);
                if (removed)
                    evokedOrb.RemoveInternal();
            }
        }
    }
}