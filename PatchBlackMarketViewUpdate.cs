using HarmonyLib;
using Duckov.BlackMarkets;
using Duckov.BlackMarkets.UI;
using TMPro;
using UnityEngine.UI;
using System.Linq;

namespace BetterBlackMarket
{
    [HarmonyPatch(typeof(BlackMarketView), "Update")]
    public class PatchBlackMarketViewUpdate
    {
        static void Postfix(BlackMarketView __instance)
        {
            if(ModBehaviour.RefreshType == ModBehaviour.RefreshTypeEnum.Round)
            {
                Traverse.Create(__instance).Field("refreshETAText").GetValue<TextMeshProUGUI>().text 
                = "撤离成功后补充刷新次数";
            }

            Traverse.Create(__instance).Field("btn_refresh").GetValue<Button>()
                .GetComponentsInChildren<TextMeshProUGUI>().ToList()
                .ForEach(text => 
                {
                    if(text.name != "Text (TMP)") return;
                    

                    if(ModBehaviour.UseNote && __instance.Target.RefreshChance == 0)
                    {
                        text.text = "使用黑市笔记刷新";
                    }
                    else
                    {
                        text.text = "刷新";
                    }
                });
        }
    }
}
