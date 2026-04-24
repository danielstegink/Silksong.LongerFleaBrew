using LongerFleaBrew.Settings;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace LongerFleaBrew.HarmonyPatches
{
    [HarmonyPatch(typeof(HeroController), "ActivateQuickening")]
    public static class HeroController_ActivateQuickening
    {
        [HarmonyPostfix]
        public static void Postfix(HeroController __instance)
        {
            // We want to change duration after it is set
            // But we don't want to override anything that also modifies the duration
            // So, instead of hard-coding, we will create a modifier and apply that
            //BetterFleaBrew.instance.Log($"Flea Brew Duration: {__instance.quickeningTimeLeft}");
            float modifier = ConfigSettings.duration.Value / ConfigSettings.defaultDuration;
            __instance.quickeningTimeLeft *= modifier;
            //BetterFleaBrew.instance.Log($"New Flea Brew Duration: {__instance.quickeningTimeLeft}");
        }
    }
}
