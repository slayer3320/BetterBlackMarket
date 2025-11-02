using HarmonyLib;
using Duckov.BlackMarkets;
using Duckov.BlackMarkets.UI;
using System;
using TMPro;
using UnityEngine;

namespace BetterBlackMarket
{
    [HarmonyPatch(typeof(BlackMarketView), "RefreshRefreshButton")]
    public class PatchBlackMarketViewRefreshRefreshButton
    {
        static void Postfix(BlackMarketView __instance)
        {
            if(__instance.Target.RefreshChance == 0 && ModBehaviour.UseNote)
            {
                long count = ItemUtilities.GetItemCount(424);

                Traverse.Create(__instance).Field("refreshInteractableIndicator").GetValue<GameObject>()
                    .SetActive(count > 0);

                Traverse.Create(__instance).Field("refreshChanceText").GetValue<TextMeshProUGUI>()
                    .text = Localization.GetText(Localization.BBM_REMAINING_COUNT, count);
            }
        }
    }
}
