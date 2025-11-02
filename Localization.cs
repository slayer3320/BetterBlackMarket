using System.Collections.Generic;
using UnityEngine;
using SodaCraft.Localizations;

namespace BetterBlackMarket
{
    public static class Localization
    {
        public const string BBM_WINDOW_TITLE = "BBM_WindowTitle";
        public const string BBM_REFRESH_PROB_SETTINGS = "BBM_RefreshProbSettings";
        public const string BBM_SPECIAL_REFRESH_PROB = "BBM_SpecialRefreshProb";
        public const string BBM_USE_BLACK_MARKET_NOTE = "BBM_UseBlackMarketNote";
        public const string BBM_REFRESH_TYPE = "BBM_RefreshType";
        public const string BBM_TIME_REFRESH = "BBM_TimeRefresh";
        public const string BBM_ROUND_SUCCESS_REFRESH = "BBM_RoundSuccessRefresh";
        public const string BBM_REFRESH_TIME_SETTINGS = "BBM_RefreshTimeSettings";
        public const string BBM_REFRESH_TIME_MULTIPLIER = "BBM_RefreshTimeMultiplier";
        public const string BBM_ROUND_REFRESH_SETTINGS = "BBM_RoundRefreshSettings";
        public const string BBM_ROUND_REFRESH_COUNT = "BBM_RoundRefreshCount";
        public const string BBM_INCLUDE_ITEM_TYPES = "BBM_IncludeItemTypes";
        public const string BBM_INCLUDE_UNOBTAINED_KEYS = "BBM_IncludeUnobtainedKeys";
        public const string BBM_INCLUDE_PERK_ITEMS = "BBM_IncludePerkItems";
        public const string BBM_INCLUDE_QUEST_ITEMS = "BBM_IncludeQuestItems";
        public const string BBM_FILTER_ITEMS = "BBM_FilterItems";
        public const string BBM_FILTER_COLD_NUCLEAR = "BBM_FilterColdNuclear";
        public const string BBM_FILTER_BLUE_BLOCK = "BBM_FilterBlueBlock";
        public const string BBM_FILTER_FISH = "BBM_FilterFish";
        public const string BBM_CLOSE = "BBM_Close";
        public const string BBM_NOTE_REFRESH_SUCCESS = "BBM_NoteRefreshSuccess";
        public const string BBM_NOTE_REFRESH_FAILED = "BBM_NoteRefreshFailed";
        public const string BBM_NOTE_INSUFFICIENT = "BBM_NoteInsufficient";
        
        // BlackMarketView 相关文本
        public const string BBM_AFTER_EVACUATION = "BBM_AfterEvacuation";
        public const string BBM_REFRESH_WITH_NOTE = "BBM_RefreshWithNote";
        public const string BBM_REFRESH = "BBM_Refresh";
        public const string BBM_REMAINING_COUNT = "BBM_RemainingCount";

        private static bool isInitialized = false;

        public static void Initialize()
        {
            if (isInitialized)
            {
                return;
            }

            SystemLanguage currentLanguage = LocalizationManager.CurrentLanguage;
            Debug.Log($"[BetterBlackMarket] 初始化本地化系统，当前语言: {currentLanguage}");

            RegisterLocalizations(currentLanguage);
            isInitialized = true;
        }

        private static void RegisterLocalizations(SystemLanguage language)
        {
            Dictionary<string, string> localizations = GetLocalizations(language);

            foreach (var kvp in localizations)
            {
                LocalizationManager.SetOverrideText(kvp.Key, kvp.Value);
            }

            Debug.Log($"[BetterBlackMarket] 已注册 {localizations.Count} 条本地化文本");
        }

        private static Dictionary<string, string> GetLocalizations(SystemLanguage language)
        {
            switch (language)
            {
                case SystemLanguage.ChineseSimplified:
                case SystemLanguage.Chinese:
                    return GetChineseSimplifiedLocalizations();

                case SystemLanguage.ChineseTraditional:
                    return GetChineseTraditionalLocalizations();

                case SystemLanguage.English:
                    return GetEnglishLocalizations();

                case SystemLanguage.Japanese:
                    return GetJapaneseLocalizations();

                case SystemLanguage.Korean:
                    return GetKoreanLocalizations();

                case SystemLanguage.Russian:
                    return GetRussianLocalizations();

                case SystemLanguage.German:
                    return GetGermanLocalizations();

                case SystemLanguage.French:
                    return GetFrenchLocalizations();

                case SystemLanguage.Spanish:
                    return GetSpanishLocalizations();

                default:
                    // 默认使用英语
                    Debug.LogWarning($"[BetterBlackMarket] 不支持的语言 {language}，使用英语作为默认语言");
                    return GetEnglishLocalizations();
            }
        }

        /// <summary>
        /// 简体中文本地化
        /// </summary>
        private static Dictionary<string, string> GetChineseSimplifiedLocalizations()
        {
            return new Dictionary<string, string>
            {
                { BBM_WINDOW_TITLE, "BetterBlackMarket Settings" },
                { BBM_REFRESH_PROB_SETTINGS, "刷新概率设置" },
                { BBM_SPECIAL_REFRESH_PROB, "特殊刷新概率" },
                { BBM_USE_BLACK_MARKET_NOTE, "使用黑市笔记刷新" },
                { BBM_REFRESH_TYPE, "刷新类型" },
                { BBM_TIME_REFRESH, "按时间刷新" },
                { BBM_ROUND_SUCCESS_REFRESH, "撤离成功刷新" },
                { BBM_REFRESH_TIME_SETTINGS, "刷新时间设置" },
                { BBM_REFRESH_TIME_MULTIPLIER, "刷新时间倍率" },
                { BBM_ROUND_REFRESH_SETTINGS, "对局刷新设置" },
                { BBM_ROUND_REFRESH_COUNT, "撤离成功增加的刷新次数: {0}" },
                { BBM_INCLUDE_ITEM_TYPES, "包含物品类型" },
                { BBM_INCLUDE_UNOBTAINED_KEYS, "包含未获得的钥匙" },
                { BBM_INCLUDE_PERK_ITEMS, "包含升级需要的物品" },
                { BBM_INCLUDE_QUEST_ITEMS, "包含任务中需要的物品" },
                { BBM_FILTER_ITEMS, "过滤物品" },
                { BBM_FILTER_COLD_NUCLEAR, "过滤冷核/赤核碎片" },
                { BBM_FILTER_BLUE_BLOCK, "过滤蓝色方块" },
                { BBM_FILTER_FISH, "过滤鱼类" },
                { BBM_CLOSE, "关闭" },
                { BBM_NOTE_REFRESH_SUCCESS, "使用黑市笔记刷新成功" },
                { BBM_NOTE_REFRESH_FAILED, "使用黑市笔记刷新失败" },
                { BBM_NOTE_INSUFFICIENT, "黑市笔记数量不足" },
                { BBM_AFTER_EVACUATION, "撤离成功后" },
                { BBM_REFRESH_WITH_NOTE, "黑市笔记刷新" },
                { BBM_REFRESH, "刷新" },
                { BBM_REMAINING_COUNT, "剩余数量: {0}" }
            };
        }

        /// <summary>
        /// 繁体中文本地化
        /// </summary>
        private static Dictionary<string, string> GetChineseTraditionalLocalizations()
        {
            return new Dictionary<string, string>
            {
                { BBM_WINDOW_TITLE, "BetterBlackMarket Settings" },
                { BBM_REFRESH_PROB_SETTINGS, "刷新機率設置" },
                { BBM_SPECIAL_REFRESH_PROB, "特殊刷新機率" },
                { BBM_USE_BLACK_MARKET_NOTE, "使用黑市筆記刷新" },
                { BBM_REFRESH_TYPE, "刷新類型" },
                { BBM_TIME_REFRESH, "按時間刷新" },
                { BBM_ROUND_SUCCESS_REFRESH, "撤離成功刷新" },
                { BBM_REFRESH_TIME_SETTINGS, "刷新時間設置" },
                { BBM_REFRESH_TIME_MULTIPLIER, "刷新時間倍率" },
                { BBM_ROUND_REFRESH_SETTINGS, "對局刷新設置" },
                { BBM_ROUND_REFRESH_COUNT, "撤離成功增加的刷新次數: {0}" },
                { BBM_INCLUDE_ITEM_TYPES, "包含物品類型" },
                { BBM_INCLUDE_UNOBTAINED_KEYS, "包含未獲得的鑰匙" },
                { BBM_INCLUDE_PERK_ITEMS, "包含升級需要的物品" },
                { BBM_INCLUDE_QUEST_ITEMS, "包含任務中需要的物品" },
                { BBM_FILTER_ITEMS, "過濾物品" },
                { BBM_FILTER_COLD_NUCLEAR, "過濾冷核/赤核碎片" },
                { BBM_FILTER_BLUE_BLOCK, "過濾藍色方塊" },
                { BBM_FILTER_FISH, "過濾魚類" },
                { BBM_CLOSE, "關閉" },
                { BBM_NOTE_REFRESH_SUCCESS, "使用黑市筆記刷新成功" },
                { BBM_NOTE_REFRESH_FAILED, "使用黑市筆記刷新失敗" },
                { BBM_NOTE_INSUFFICIENT, "黑市筆記數量不足" },
                { BBM_AFTER_EVACUATION, "撤離成功後" },
                { BBM_REFRESH_WITH_NOTE, "黑市筆記刷新" },
                { BBM_REFRESH, "刷新" },
                { BBM_REMAINING_COUNT, "剩餘數量: {0}" }
            };
        }

        /// <summary>
        /// 英语本地化
        /// </summary>
        private static Dictionary<string, string> GetEnglishLocalizations()
        {
            return new Dictionary<string, string>
            {
                { BBM_WINDOW_TITLE, "BetterBlackMarket Settings" },
                { BBM_REFRESH_PROB_SETTINGS, "Refresh Probability Settings" },
                { BBM_SPECIAL_REFRESH_PROB, "Special Refresh Probability" },
                { BBM_USE_BLACK_MARKET_NOTE, "Use Black Market Note to Refresh" },
                { BBM_REFRESH_TYPE, "Refresh Type" },
                { BBM_TIME_REFRESH, "Refresh by Time" },
                { BBM_ROUND_SUCCESS_REFRESH, "Refresh on Successful Evacuation" },
                { BBM_REFRESH_TIME_SETTINGS, "Refresh Time Settings" },
                { BBM_REFRESH_TIME_MULTIPLIER, "Refresh Time Multiplier" },
                { BBM_ROUND_REFRESH_SETTINGS, "Round Refresh Settings" },
                { BBM_ROUND_REFRESH_COUNT, "Refresh Count Added on Evacuation: {0}" },
                { BBM_INCLUDE_ITEM_TYPES, "Include Item Types" },
                { BBM_INCLUDE_UNOBTAINED_KEYS, "Include Unobtained Keys" },
                { BBM_INCLUDE_PERK_ITEMS, "Include Perk Upgrade Items" },
                { BBM_INCLUDE_QUEST_ITEMS, "Include Quest Items" },
                { BBM_FILTER_ITEMS, "Filter Items" },
                { BBM_FILTER_COLD_NUCLEAR, "Filter Cold/Red Nuclear Fragments" },
                { BBM_FILTER_BLUE_BLOCK, "Filter Blue Blocks" },
                { BBM_FILTER_FISH, "Filter Fish" },
                { BBM_CLOSE, "Close" },
                { BBM_NOTE_REFRESH_SUCCESS, "Successfully refreshed using Black Market Note" },
                { BBM_NOTE_REFRESH_FAILED, "Failed to refresh using Black Market Note" },
                { BBM_NOTE_INSUFFICIENT, "Insufficient Black Market Notes" },
                { BBM_AFTER_EVACUATION, "After Successful Evacuation" },
                { BBM_REFRESH_WITH_NOTE, "Refresh with Note" },
                { BBM_REFRESH, "Refresh" },
                { BBM_REMAINING_COUNT, "Remaining: {0}" }
            };
        }

        /// <summary>
        /// 日语本地化
        /// </summary>
        private static Dictionary<string, string> GetJapaneseLocalizations()
        {
            return new Dictionary<string, string>
            {
                { BBM_WINDOW_TITLE, "BetterBlackMarket Settings" },
                { BBM_REFRESH_PROB_SETTINGS, "リフレッシュ確率設定" },
                { BBM_SPECIAL_REFRESH_PROB, "特殊リフレッシュ確率" },
                { BBM_USE_BLACK_MARKET_NOTE, "闇市メモでリフレッシュ" },
                { BBM_REFRESH_TYPE, "リフレッシュタイプ" },
                { BBM_TIME_REFRESH, "時間ベースリフレッシュ" },
                { BBM_ROUND_SUCCESS_REFRESH, "脱出成功時リフレッシュ" },
                { BBM_REFRESH_TIME_SETTINGS, "リフレッシュ時間設定" },
                { BBM_REFRESH_TIME_MULTIPLIER, "リフレッシュ時間倍率" },
                { BBM_ROUND_REFRESH_SETTINGS, "ラウンドリフレッシュ設定" },
                { BBM_ROUND_REFRESH_COUNT, "脱出成功時の追加リフレッシュ回数: {0}" },
                { BBM_INCLUDE_ITEM_TYPES, "アイテムタイプを含む" },
                { BBM_INCLUDE_UNOBTAINED_KEYS, "未入手の鍵を含む" },
                { BBM_INCLUDE_PERK_ITEMS, "アップグレードアイテムを含む" },
                { BBM_INCLUDE_QUEST_ITEMS, "クエストアイテムを含む" },
                { BBM_FILTER_ITEMS, "アイテムフィルター" },
                { BBM_FILTER_COLD_NUCLEAR, "冷核/熱核の破片をフィルター" },
                { BBM_FILTER_BLUE_BLOCK, "青いブロックをフィルター" },
                { BBM_FILTER_FISH, "魚をフィルター" },
                { BBM_CLOSE, "閉じる" },
                { BBM_NOTE_REFRESH_SUCCESS, "闇市メモでリフレッシュ成功" },
                { BBM_NOTE_REFRESH_FAILED, "闇市メモでリフレッシュ失敗" },
                { BBM_NOTE_INSUFFICIENT, "闇市メモが不足しています" },
                { BBM_AFTER_EVACUATION, "脱出成功後" },
                { BBM_REFRESH_WITH_NOTE, "メモでリフレッシュ" },
                { BBM_REFRESH, "リフレッシュ" },
                { BBM_REMAINING_COUNT, "残り: {0}" }
            };
        }

        /// <summary>
        /// 韩语本地化
        /// </summary>
        private static Dictionary<string, string> GetKoreanLocalizations()
        {
            return new Dictionary<string, string>
            {
                { BBM_WINDOW_TITLE, "BetterBlackMarket Settings" },
                { BBM_REFRESH_PROB_SETTINGS, "새로고침 확률 설정" },
                { BBM_SPECIAL_REFRESH_PROB, "특수 새로고침 확률" },
                { BBM_USE_BLACK_MARKET_NOTE, "암시장 메모로 새로고침" },
                { BBM_REFRESH_TYPE, "새로고침 유형" },
                { BBM_TIME_REFRESH, "시간 기반 새로고침" },
                { BBM_ROUND_SUCCESS_REFRESH, "탈출 성공 시 새로고침" },
                { BBM_REFRESH_TIME_SETTINGS, "새로고침 시간 설정" },
                { BBM_REFRESH_TIME_MULTIPLIER, "새로고침 시간 배율" },
                { BBM_ROUND_REFRESH_SETTINGS, "라운드 새로고침 설정" },
                { BBM_ROUND_REFRESH_COUNT, "탈출 성공 시 추가 새로고침 횟수: {0}" },
                { BBM_INCLUDE_ITEM_TYPES, "아이템 유형 포함" },
                { BBM_INCLUDE_UNOBTAINED_KEYS, "미획득 열쇠 포함" },
                { BBM_INCLUDE_PERK_ITEMS, "업그레이드 아이템 포함" },
                { BBM_INCLUDE_QUEST_ITEMS, "퀘스트 아이템 포함" },
                { BBM_FILTER_ITEMS, "아이템 필터" },
                { BBM_FILTER_COLD_NUCLEAR, "냉핵/열핵 파편 필터" },
                { BBM_FILTER_BLUE_BLOCK, "파란색 블록 필터" },
                { BBM_FILTER_FISH, "물고기 필터" },
                { BBM_CLOSE, "닫기" },
                { BBM_NOTE_REFRESH_SUCCESS, "암시장 메모로 새로고침 성공" },
                { BBM_NOTE_REFRESH_FAILED, "암시장 메모로 새로고침 실패" },
                { BBM_NOTE_INSUFFICIENT, "암시장 메모가 부족합니다" },
                { BBM_AFTER_EVACUATION, "탈출 성공 후" },
                { BBM_REFRESH_WITH_NOTE, "메모로 새로고침" },
                { BBM_REFRESH, "새로고침" },
                { BBM_REMAINING_COUNT, "남은 수량: {0}" }
            };
        }

        /// <summary>
        /// 俄语本地化
        /// </summary>
        private static Dictionary<string, string> GetRussianLocalizations()
        {
            return new Dictionary<string, string>
            {
                { BBM_WINDOW_TITLE, "BetterBlackMarket Settings" },
                { BBM_REFRESH_PROB_SETTINGS, "Настройки вероятности обновления" },
                { BBM_SPECIAL_REFRESH_PROB, "Вероятность специального обновления" },
                { BBM_USE_BLACK_MARKET_NOTE, "Использовать записку черного рынка" },
                { BBM_REFRESH_TYPE, "Тип обновления" },
                { BBM_TIME_REFRESH, "Обновление по времени" },
                { BBM_ROUND_SUCCESS_REFRESH, "Обновление при успешной эвакуации" },
                { BBM_REFRESH_TIME_SETTINGS, "Настройки времени обновления" },
                { BBM_REFRESH_TIME_MULTIPLIER, "Множитель времени обновления" },
                { BBM_ROUND_REFRESH_SETTINGS, "Настройки обновления раунда" },
                { BBM_ROUND_REFRESH_COUNT, "Количество обновлений при эвакуации: {0}" },
                { BBM_INCLUDE_ITEM_TYPES, "Включить типы предметов" },
                { BBM_INCLUDE_UNOBTAINED_KEYS, "Включить неполученные ключи" },
                { BBM_INCLUDE_PERK_ITEMS, "Включить предметы улучшений" },
                { BBM_INCLUDE_QUEST_ITEMS, "Включить квестовые предметы" },
                { BBM_FILTER_ITEMS, "Фильтр предметов" },
                { BBM_FILTER_COLD_NUCLEAR, "Фильтр холодных/горячих ядерных фрагментов" },
                { BBM_FILTER_BLUE_BLOCK, "Фильтр синих блоков" },
                { BBM_FILTER_FISH, "Фильтр рыбы" },
                { BBM_CLOSE, "Закрыть" },
                { BBM_NOTE_REFRESH_SUCCESS, "Обновление с помощью записки успешно" },
                { BBM_NOTE_REFRESH_FAILED, "Обновление с помощью записки не удалось" },
                { BBM_NOTE_INSUFFICIENT, "Недостаточно записок черного рынка" },
                { BBM_AFTER_EVACUATION, "После успешной эвакуации" },
                { BBM_REFRESH_WITH_NOTE, "Обновить запиской" },
                { BBM_REFRESH, "Обновить" },
                { BBM_REMAINING_COUNT, "Осталось: {0}" }
            };
        }

        /// <summary>
        /// 德语本地化
        /// </summary>
        private static Dictionary<string, string> GetGermanLocalizations()
        {
            return new Dictionary<string, string>
            {
                { BBM_WINDOW_TITLE, "BetterBlackMarket Settings" },
                { BBM_REFRESH_PROB_SETTINGS, "Aktualisierungswahrscheinlichkeit" },
                { BBM_SPECIAL_REFRESH_PROB, "Spezielle Aktualisierungswahrscheinlichkeit" },
                { BBM_USE_BLACK_MARKET_NOTE, "Schwarzmarkt-Notiz verwenden" },
                { BBM_REFRESH_TYPE, "Aktualisierungstyp" },
                { BBM_TIME_REFRESH, "Zeitbasierte Aktualisierung" },
                { BBM_ROUND_SUCCESS_REFRESH, "Aktualisierung bei erfolgreicher Evakuierung" },
                { BBM_REFRESH_TIME_SETTINGS, "Aktualisierungszeiteinstellungen" },
                { BBM_REFRESH_TIME_MULTIPLIER, "Aktualisierungszeit-Multiplikator" },
                { BBM_ROUND_REFRESH_SETTINGS, "Runden-Aktualisierungseinstellungen" },
                { BBM_ROUND_REFRESH_COUNT, "Aktualisierungen bei Evakuierung: {0}" },
                { BBM_INCLUDE_ITEM_TYPES, "Artikeltypen einschließen" },
                { BBM_INCLUDE_UNOBTAINED_KEYS, "Nicht erhaltene Schlüssel einschließen" },
                { BBM_INCLUDE_PERK_ITEMS, "Upgrade-Gegenstände einschließen" },
                { BBM_INCLUDE_QUEST_ITEMS, "Quest-Gegenstände einschließen" },
                { BBM_FILTER_ITEMS, "Gegenstände filtern" },
                { BBM_FILTER_COLD_NUCLEAR, "Kalte/Heiße Kernfragmente filtern" },
                { BBM_FILTER_BLUE_BLOCK, "Blaue Blöcke filtern" },
                { BBM_FILTER_FISH, "Fische filtern" },
                { BBM_CLOSE, "Schließen" },
                { BBM_NOTE_REFRESH_SUCCESS, "Aktualisierung mit Notiz erfolgreich" },
                { BBM_NOTE_REFRESH_FAILED, "Aktualisierung mit Notiz fehlgeschlagen" },
                { BBM_NOTE_INSUFFICIENT, "Nicht genug Schwarzmarkt-Notizen" },
                { BBM_AFTER_EVACUATION, "Nach erfolgreicher Evakuierung" },
                { BBM_REFRESH_WITH_NOTE, "Mit Notiz aktualisieren" },
                { BBM_REFRESH, "Aktualisieren" },
                { BBM_REMAINING_COUNT, "Verbleibend: {0}" }
            };
        }

        /// <summary>
        /// 法语本地化
        /// </summary>
        private static Dictionary<string, string> GetFrenchLocalizations()
        {
            return new Dictionary<string, string>
            {
                { BBM_WINDOW_TITLE, "BetterBlackMarket Settings" },
                { BBM_REFRESH_PROB_SETTINGS, "Paramètres de probabilité de rafraîchissement" },
                { BBM_SPECIAL_REFRESH_PROB, "Probabilité de rafraîchissement spécial" },
                { BBM_USE_BLACK_MARKET_NOTE, "Utiliser la note du marché noir" },
                { BBM_REFRESH_TYPE, "Type de rafraîchissement" },
                { BBM_TIME_REFRESH, "Rafraîchissement temporel" },
                { BBM_ROUND_SUCCESS_REFRESH, "Rafraîchissement après évacuation réussie" },
                { BBM_REFRESH_TIME_SETTINGS, "Paramètres de temps de rafraîchissement" },
                { BBM_REFRESH_TIME_MULTIPLIER, "Multiplicateur de temps de rafraîchissement" },
                { BBM_ROUND_REFRESH_SETTINGS, "Paramètres de rafraîchissement de round" },
                { BBM_ROUND_REFRESH_COUNT, "Rafraîchissements ajoutés après évacuation: {0}" },
                { BBM_INCLUDE_ITEM_TYPES, "Inclure les types d'objets" },
                { BBM_INCLUDE_UNOBTAINED_KEYS, "Inclure les clés non obtenues" },
                { BBM_INCLUDE_PERK_ITEMS, "Inclure les objets d'amélioration" },
                { BBM_INCLUDE_QUEST_ITEMS, "Inclure les objets de quête" },
                { BBM_FILTER_ITEMS, "Filtrer les objets" },
                { BBM_FILTER_COLD_NUCLEAR, "Filtrer les fragments nucléaires froids/chauds" },
                { BBM_FILTER_BLUE_BLOCK, "Filtrer les blocs bleus" },
                { BBM_FILTER_FISH, "Filtrer les poissons" },
                { BBM_CLOSE, "Fermer" },
                { BBM_NOTE_REFRESH_SUCCESS, "Rafraîchissement avec la note réussi" },
                { BBM_NOTE_REFRESH_FAILED, "Échec du rafraîchissement avec la note" },
                { BBM_NOTE_INSUFFICIENT, "Notes de marché noir insuffisantes" },
                { BBM_AFTER_EVACUATION, "Après évacuation réussie" },
                { BBM_REFRESH_WITH_NOTE, "Rafraîchir avec note" },
                { BBM_REFRESH, "Rafraîchir" },
                { BBM_REMAINING_COUNT, "Restant: {0}" }
            };
        }

        /// <summary>
        /// 西班牙语本地化
        /// </summary>
        private static Dictionary<string, string> GetSpanishLocalizations()
        {
            return new Dictionary<string, string>
            {
                { BBM_WINDOW_TITLE, "BetterBlackMarket Settings" },
                { BBM_REFRESH_PROB_SETTINGS, "Configuración de probabilidad de actualización" },
                { BBM_SPECIAL_REFRESH_PROB, "Probabilidad de actualización especial" },
                { BBM_USE_BLACK_MARKET_NOTE, "Usar nota del mercado negro" },
                { BBM_REFRESH_TYPE, "Tipo de actualización" },
                { BBM_TIME_REFRESH, "Actualización por tiempo" },
                { BBM_ROUND_SUCCESS_REFRESH, "Actualización tras evacuación exitosa" },
                { BBM_REFRESH_TIME_SETTINGS, "Configuración de tiempo de actualización" },
                { BBM_REFRESH_TIME_MULTIPLIER, "Multiplicador de tiempo de actualización" },
                { BBM_ROUND_REFRESH_SETTINGS, "Configuración de actualización de ronda" },
                { BBM_ROUND_REFRESH_COUNT, "Actualizaciones añadidas tras evacuación: {0}" },
                { BBM_INCLUDE_ITEM_TYPES, "Incluir tipos de objetos" },
                { BBM_INCLUDE_UNOBTAINED_KEYS, "Incluir llaves no obtenidas" },
                { BBM_INCLUDE_PERK_ITEMS, "Incluir objetos de mejora" },
                { BBM_INCLUDE_QUEST_ITEMS, "Incluir objetos de misión" },
                { BBM_FILTER_ITEMS, "Filtrar objetos" },
                { BBM_FILTER_COLD_NUCLEAR, "Filtrar fragmentos nucleares fríos/calientes" },
                { BBM_FILTER_BLUE_BLOCK, "Filtrar bloques azules" },
                { BBM_FILTER_FISH, "Filtrar peces" },
                { BBM_CLOSE, "Cerrar" },
                { BBM_NOTE_REFRESH_SUCCESS, "Actualización con nota exitosa" },
                { BBM_NOTE_REFRESH_FAILED, "Actualización con nota fallida" },
                { BBM_NOTE_INSUFFICIENT, "Notas de mercado negro insuficientes" },
                { BBM_AFTER_EVACUATION, "Después de evacuación exitosa" },
                { BBM_REFRESH_WITH_NOTE, "Actualizar con nota" },
                { BBM_REFRESH, "Actualizar" },
                { BBM_REMAINING_COUNT, "Restante: {0}" }
            };
        }

        public static string GetText(string key)
        {
            if (!isInitialized)
            {
                Initialize();
            }
            return LocalizationManager.GetPlainText(key);
        }

        public static string GetText(string key, params object[] args)
        {
            if (!isInitialized)
            {
                Initialize();
            }
            string text = LocalizationManager.GetPlainText(key);
            return string.Format(text, args);
        }

        public static void Reinitialize()
        {
            isInitialized = false;
            Initialize();
        }
    }
}

