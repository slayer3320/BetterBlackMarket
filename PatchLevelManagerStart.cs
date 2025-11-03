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
        static bool isRegistered = false;
        static void Prefix(LevelManager __instance)
        {
            if(isRegistered) return;
            LevelManager.OnEvacuated += OnEvacuated;
            isRegistered = true;
        }

        public static void Unregister()
        {
            if (!isRegistered) return;
            LevelManager.OnEvacuated -= OnEvacuated;
            isRegistered = false;
            Debug.Log("[BetterBlackMarket] 已取消订阅 LevelManager.OnEvacuated 事件");
        }

        public static void OnEvacuated(EvacuationInfo evacuationInfo)
        {
            if(evacuationInfo.position == Vector3.zero)
            {
                return;
            }

            if (ModBehaviour.RefreshType == ModBehaviour.RefreshTypeEnum.Round)
            {
                int before = BlackMarket.Instance.RefreshChance;
                Debug.Log($"[BetterBlackMarket] 撤离成功 刷新次数 (Before: {BlackMarket.Instance.RefreshChance})");
                BlackMarket.Instance.RefreshChance += ModBehaviour.RoundRefreshCount;
                Debug.Log($"[BetterBlackMarket] 撤离成功 刷新次数 (After: {BlackMarket.Instance.RefreshChance})");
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

