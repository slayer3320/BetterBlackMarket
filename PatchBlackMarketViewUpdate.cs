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
                = Localization.GetText(Localization.BBM_AFTER_EVACUATION);
            }

            

            Traverse.Create(__instance).Field("btn_refresh").GetValue<Button>()
                .GetComponentsInChildren<TextMeshProUGUI>().ToList()
                .ForEach(text => 
                {
                    if(text.name != "Text (TMP)") return;
                    

                    if(ModBehaviour.UseNote && __instance.Target.RefreshChance == 0)
                    {
                        text.text = Localization.GetText(Localization.BBM_REFRESH_WITH_NOTE);
                    }
                    else
                    {
                        text.text = Localization.GetText(Localization.BBM_REFRESH);
                    }
                });
        }
    }
}
