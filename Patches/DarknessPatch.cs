using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Orbs;


//处理漆黑

[HarmonyPatch(typeof(Darkness))]
public static class DarknessPatch
{
    [HarmonyPostfix]
    [HarmonyPatch("OnPlay", typeof(PlayerChoiceContext), typeof(CardPlay))]
    public static void Postfix(Darkness __instance, PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _ = TriggerMiniDarkOrbs(__instance, choiceContext, cardPlay);
    }

    private static async Task TriggerMiniDarkOrbs(Darkness __instance, PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int triggerCount = __instance.IsUpgraded ? 2 : 1;
        var miniDarkOrbs = GlobalBadgeUpdater.GetMiniOrbsOfType<DarkOrb>().ToList();
        foreach (var miniOrb in miniDarkOrbs)
        {
            for (int i = 0; i < triggerCount; i++)
            {
                await miniOrb.Passive(choiceContext);
            }
        }
    }
}