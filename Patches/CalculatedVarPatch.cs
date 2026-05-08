using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using moreDefectOrbs;
using System.Linq;
using System.Reflection;

[HarmonyPatch(typeof(CalculatedVar))]
public static class CalculatedVarPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(CalculatedVar.Calculate))]
    public static void Postfix(CalculatedVar __instance, ref decimal __result, Creature? target)
    {
        if (!CombatManager.Instance.IsInProgress || CombatManager.Instance.IsOverOrEnding)
            return;

        var ownerField = typeof(DynamicVar).GetField("_owner", BindingFlags.NonPublic | BindingFlags.Instance);
        if (ownerField == null) return;
        var owner = ownerField.GetValue(__instance);
        if (owner is not CardModel card) return;

        var player = card.Owner;
        if (player?.PlayerCombatState?.OrbQueue == null) return;

        // 弹幕齐射
        if (card is Barrage)
        {
            int childCount = GlobalBadgeUpdater.GetTotalMiniOrbCount(player);
            __result += childCount;
        }
        // 编译冲击
        else if (card is CompileDriver)
        {
            var queueTypes = player.PlayerCombatState.OrbQueue.Orbs
                .Select(orb => orb.GetType())
                .Distinct();
            var miniOrbTypes = GlobalBadgeUpdater.GetAllMiniOrbTypes();
            int totalDistinctTypes = queueTypes.Union(miniOrbTypes).Count();
            __result = totalDistinctTypes;
        }
        // 同步
        else if (card is Synchronize)
        {
            var queueTypes = player.PlayerCombatState.OrbQueue.Orbs
                .Select(orb => orb.GetType())
                .Distinct();
            var miniOrbTypes = GlobalBadgeUpdater.GetAllMiniOrbTypes();
            int totalDistinctTypes = queueTypes.Union(miniOrbTypes).Count();
            __result = totalDistinctTypes * 2;
        }
    }
}