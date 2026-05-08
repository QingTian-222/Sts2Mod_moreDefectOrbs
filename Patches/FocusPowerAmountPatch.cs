using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using System.Reflection;

//集中变化更新ui

[HarmonyPatch]
public static class FocusPowerSetAmountPatch
{

    public static MethodBase TargetMethod()
    {

        return typeof(PowerModel).GetMethod("SetAmount", BindingFlags.Public | BindingFlags.Instance, null, new[] { typeof(int), typeof(bool) }, null);
    }

    [HarmonyPostfix]
    public static void AfterSetAmount(PowerModel __instance, int amount)
    {
        
        if (__instance is FocusPower)
        {
            GlobalBadgeUpdater.RefreshAll(amount);
        }
    }
}