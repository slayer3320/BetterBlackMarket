using HarmonyLib;
using Duckov.BlackMarkets;
using Duckov.Economy;
using UnityEngine;
using Duckov.UI;
using Duckov.BlackMarkets.UI;

namespace BetterBlackMarket
{
    [HarmonyPatch(typeof(BlackMarket), "PayAndRegenerate")]
    public class PatchBlackMarketPayAndRegenerate
    {
        //优先使用刷新次数，然后使用黑市笔记
        static bool Prefix(BlackMarket __instance)
        {
            if (__instance.RefreshChance > 0)
			{
				return true;
			}

            if (ModBehaviour.UseNote)
            {
                if((long)ItemUtilities.GetItemCount(424) > 0)
                {
                    bool ok = Traverse.Create(typeof(ItemUtilities))
                                        .Method("ConsumeItems", new Cost((424, 1L)))
                                        .GetValue<bool>();
                    
                    if(ok)
                    {
                        Debug.Log($"[BetterBlackMarket] {Localization.GetText(Localization.BBM_NOTE_REFRESH_SUCCESS)}");
                        Traverse.Create(__instance).Method("GenerateDemandsAndSupplies").GetValue();
                        Traverse.Create(BlackMarketView.Instance).Method("RefreshRefreshButton").GetValue();
                    }
                    else
                    {
                        Debug.Log($"[BetterBlackMarket] {Localization.GetText(Localization.BBM_NOTE_REFRESH_FAILED)}");
                    }

                    return true;
                }
                else
                {
                    NotificationText.Push(Localization.GetText(Localization.BBM_NOTE_INSUFFICIENT));
                    return false;
                }
            }
            return true;
        }
    }
}


