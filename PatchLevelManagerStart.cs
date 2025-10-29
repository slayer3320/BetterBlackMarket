using HarmonyLib;
using Duckov.BlackMarkets;
using EventReports;
using ItemStatsSystem;
using UnityEngine;
using Duckov.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;


namespace BetterBlackMarket
{
    [HarmonyPatch(typeof(LevelManager), "Start")]
    public class PatchLevelManagerStart
    {

        static void Prefix(LevelManager __instance)
        {
            LevelManager.OnEvacuated += OnEvacuated;
        }
        //static float _lastEvacuatedAt = -999f;
        static List<EvacuationInfo> evacuationInfos = new List<EvacuationInfo>();
        public static void OnEvacuated(EvacuationInfo evacuationInfo)
        {
            // if (Time.time - _lastEvacuatedAt < 1f)
            // {
            //     return;
            // }
            // _lastEvacuatedAt = Time.time;

            if(evacuationInfos.Where(e => e.subsceneID == evacuationInfo.subsceneID).Any())
            {
                return;
            }
            evacuationInfos.Add(evacuationInfo);

            if (ModBehaviour.RefreshType == ModBehaviour.RefreshTypeEnum.Round)
            {
                int before = BlackMarket.Instance.RefreshChance;
                Debug.Log($"[BetterBlackMarket] 撤离成功 刷新次数 (Before: {before}, After: {before + ModBehaviour.RoundRefreshCount})");
                BlackMarket.Instance.RefreshChance += ModBehaviour.RoundRefreshCount;

                //延迟1s后运行
                ModBehaviour.ModUI?.StartCoroutine(WaitAndPush());
            }

            //ItemUtilities.
            // SendToPlayerStorage(ItemAssetsCollection.InstantiateSync(424), false);
        }

        static IEnumerator WaitAndPush()
        {
            yield return new WaitForSeconds(1f);
            NotificationText.Push($"撤离成功 刷新次数+{ModBehaviour.RoundRefreshCount}");
        }
    }
}

