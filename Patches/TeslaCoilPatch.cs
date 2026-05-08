using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Orbs;

//处理特斯拉线圈

[HarmonyPatch(typeof(TeslaCoil))]
public static class TeslaCoilPatch
{
    [HarmonyPostfix]
    [HarmonyPatch("OnPlay", typeof(PlayerChoiceContext), typeof(CardPlay))]
    public static void Postfix(TeslaCoil __instance, PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _ = TriggerMiniLightningOrbs(__instance, choiceContext, cardPlay);
    }

    private static async Task TriggerMiniLightningOrbs(TeslaCoil __instance, PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var miniLightningOrbs = GlobalBadgeUpdater.GetMiniOrbsOfType<LightningOrb>().ToList();
        if (miniLightningOrbs.Count == 0) return;
        foreach (var miniOrb in miniLightningOrbs)
        {
            await miniOrb.Passive(choiceContext, cardPlay.Target);
        }
    }
}