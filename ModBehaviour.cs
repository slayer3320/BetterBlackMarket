using Duckov.UI;
using Duckov.UI.Animations;
using Duckov.Utilities;
using HarmonyLib;
using ItemStatsSystem;
using SodaCraft.Localizations;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

//Todo：用黑市笔记刷新，可以修改任务/升级/钥匙是否出现，升级UI(每个刷新方式显示其自己的面板)
//时间刷新显示时间系数 对局刷新显示撤离增加的刷新次数
//笔记刷新应该在时间/撤离刷新之后判定，如果启用的话，在次数不够的情况下使用笔记可以刷新


namespace BetterBlackMarket
{
    public class ModBehaviour : Duckov.Modding.ModBehaviour
    {
        private const string Id = "Slayer3320.BetterBlackMarket";
        private Harmony? harmony;

        public enum RefreshTypeEnum
        {
            Time,
            Round,
        }

        public static float BlackMarketSpecialRefreshProbability = 0.75f;

        public static RefreshTypeEnum RefreshType = RefreshTypeEnum.Time;
        public static bool UseNote = false;

        public static float BlackMarketRefreshTimeMultiplier = 1f;
        public static int RoundRefreshCount = 5;

        public static bool DeleteColdNuclearFragment = true;
        public static bool DeleteBlueBlock = true;
        public static bool DeleteFish = true;

        public static bool IncludeUnobtainedKeys = true;
        public static bool IncludePerkUpgradeItems = true;
        public static bool IncludeQuestItems = true;
        
        public static string ProbString = "0.75";
        public static string MultString = "1.000";

        public static ModUI? ModUI;

        public static bool IsInitialized = false;

        private void OnEnable()
        {
            UnityEngine.Debug.Log("[BetterBlackMarket] OnEnable");

            ModUI = gameObject.AddComponent<ModUI>();
            LoadSettings();
            
            Localization.Initialize();
            SubscribeToLanguageChange();

            harmony = new Harmony(Id);
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }

        private void OnDisable()
        {
            UnsubscribeFromLanguageChange();
            
            PatchLevelManagerStart.Unregister();
            
            harmony?.UnpatchAll(Id);
        }

        private void SubscribeToLanguageChange()
        {
            LocalizationManager.OnSetLanguage += OnLanguageChanged;
            Debug.Log("[BetterBlackMarket] 已订阅游戏语言切换事件");
        }

        private void UnsubscribeFromLanguageChange()
        {
            LocalizationManager.OnSetLanguage -= OnLanguageChanged;
            Debug.Log("[BetterBlackMarket] 已取消订阅游戏语言切换事件");
        }

        private void OnLanguageChanged(SystemLanguage newLanguage)
        {
            Debug.Log($"[BetterBlackMarket] 检测到语言切换: {newLanguage}");
            Localization.Reinitialize();
            Debug.Log("[BetterBlackMarket] 本地化系统已重新初始化");
        }

        public static void SaveSettings()
        {
            PlayerPrefs.SetInt("BBM_RefreshType", (int)RefreshType);
            PlayerPrefs.SetFloat("BBM_Prob", BlackMarketSpecialRefreshProbability);
			PlayerPrefs.SetInt("BBM_UseNote", UseNote ? 1 : 0);
            PlayerPrefs.SetInt("BBM_DelCold", DeleteColdNuclearFragment ? 1 : 0);
            PlayerPrefs.SetInt("BBM_DelBlue", DeleteBlueBlock ? 1 : 0);
            PlayerPrefs.SetInt("BBM_DelFish", DeleteFish ? 1 : 0);
            PlayerPrefs.SetInt("BBM_IncludeKeys", IncludeUnobtainedKeys ? 1 : 0);
            PlayerPrefs.SetInt("BBM_IncludePerk", IncludePerkUpgradeItems ? 1 : 0);
            PlayerPrefs.SetInt("BBM_IncludeQuest", IncludeQuestItems ? 1 : 0);
            PlayerPrefs.SetFloat("BBM_Multiplier", BlackMarketRefreshTimeMultiplier);
            PlayerPrefs.SetString("BBM_ProbString", ProbString);
            PlayerPrefs.SetString("BBM_MultString", MultString);
			PlayerPrefs.SetInt("BBM_RoundCount", RoundRefreshCount);
            PlayerPrefs.Save();
            UnityEngine.Debug.Log("[BetterBlackMarket] Settings saved to PlayerPrefs.");
        }

        public static void LoadSettings()
        {
            RefreshType = (RefreshTypeEnum)PlayerPrefs.GetInt("BBM_RefreshType", (int)RefreshTypeEnum.Time);
            BlackMarketSpecialRefreshProbability = PlayerPrefs.GetFloat("BBM_Prob", 0.75f);
			UseNote = PlayerPrefs.GetInt("BBM_UseNote", 0) == 1;
            DeleteColdNuclearFragment = PlayerPrefs.GetInt("BBM_DelCold", 1) == 1;
            DeleteBlueBlock = PlayerPrefs.GetInt("BBM_DelBlue", 1) == 1;
            DeleteFish = PlayerPrefs.GetInt("BBM_DelFish", 1) == 1;
            IncludeUnobtainedKeys = PlayerPrefs.GetInt("BBM_IncludeKeys", 1) == 1;
            IncludePerkUpgradeItems = PlayerPrefs.GetInt("BBM_IncludePerk", 1) == 1;
            IncludeQuestItems = PlayerPrefs.GetInt("BBM_IncludeQuest", 1) == 1;
            BlackMarketRefreshTimeMultiplier = PlayerPrefs.GetFloat("BBM_Multiplier", 1f);
			RoundRefreshCount = PlayerPrefs.GetInt("BBM_RoundCount", 5);
            
            ProbString = PlayerPrefs.GetString("BBM_ProbString", "0.75");
            MultString = PlayerPrefs.GetString("BBM_MultString", "1.000");

            UnityEngine.Debug.Log("[BetterBlackMarket] Settings loaded from PlayerPrefs.");
        }
    }
}

