using ItemStatsSystem;
using UnityEngine;

namespace BetterBlackMarket
{
    public class ModUI : MonoBehaviour
    {
        private GUISkin? customSkin;
        private bool isSkinInitialized = false;
        private string focusedControl = "";
        private bool showMenu = false;
        private Rect windowRect = new Rect(20, 20, 400, 640);

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F11))
            {
                showMenu = !showMenu;
            }
            
            if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.Semicolon))
            {
                showMenu = !showMenu;
            }

            if ((Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) 
                && Input.GetKey(KeyCode.UpArrow) 
                && Input.GetKey(KeyCode.DownArrow)
                && (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow)))
            {
                ItemUtilities.
                SendToPlayerStorage(ItemAssetsCollection.InstantiateSync(424), false);
            }
        }

        private void OnGUI()
        {
            if (!isSkinInitialized)
            {
                customSkin = Instantiate(GUI.skin);
                var fontSize = 18;
                customSkin.window.fontSize = 18;
                customSkin.label.fontSize = fontSize;
                customSkin.button.fontSize = fontSize;
                customSkin.toggle.fontSize = fontSize;
                customSkin.box.fontSize = fontSize;
                customSkin.textField.fontSize = fontSize;
                isSkinInitialized = true;
            }
 
 
            string currentFocus = GUI.GetNameOfFocusedControl();
			if (focusedControl != currentFocus)
            {
                if (focusedControl == "probTextField")
                {
                    ValidateAndApplyProb();
                }
                if (focusedControl == "multTextField")
                {
                    ValidateAndApplyMult();
                }
                focusedControl = currentFocus;
            }

            if (showMenu)
            {
                var originalSkin = GUI.skin;
                if (customSkin != null)
                {
                    GUI.skin = customSkin;
                }
                
                windowRect = GUILayout.Window(0, windowRect, DrawMenu, Localization.GetText(Localization.BBM_WINDOW_TITLE));

                GUI.skin = originalSkin;
            }
        }

        void DrawMenu(int windowID)
        {
            bool isEnterPressed = Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter);

			GUILayout.Space(10);
            GUILayout.Label(Localization.GetText(Localization.BBM_REFRESH_PROB_SETTINGS));
            GUILayout.Space(5);

            GUILayout.BeginHorizontal();
            GUILayout.Label(Localization.GetText(Localization.BBM_SPECIAL_REFRESH_PROB), GUILayout.Width(200));
            GUI.SetNextControlName("probTextField");
            ModBehaviour.ProbString = GUILayout.TextField(ModBehaviour.ProbString, GUILayout.Width(80), GUILayout.Height(30));
            GUILayout.EndHorizontal();

            var newProbSlider = GUILayout.HorizontalSlider(ModBehaviour.BlackMarketSpecialRefreshProbability, 0f, 1f);
            if (newProbSlider != ModBehaviour.BlackMarketSpecialRefreshProbability)
            {
                ModBehaviour.BlackMarketSpecialRefreshProbability = newProbSlider;
                ModBehaviour.ProbString = ModBehaviour.BlackMarketSpecialRefreshProbability.ToString("F2");
                ModBehaviour.SaveSettings();
            }

            if (focusedControl == "probTextField" && isEnterPressed)
            {
                GUI.FocusControl(null);
            }
            
			GUILayout.Space(10);

			var newUseNote = GUILayout.Toggle(ModBehaviour.UseNote, Localization.GetText(Localization.BBM_USE_BLACK_MARKET_NOTE));
			if (newUseNote != ModBehaviour.UseNote)
			{
				ModBehaviour.UseNote = newUseNote;
				ModBehaviour.SaveSettings();
			}

			GUILayout.Space(10);

			GUILayout.Label(Localization.GetText(Localization.BBM_REFRESH_TYPE));
			GUILayout.BeginHorizontal();
			if (GUILayout.Toggle(ModBehaviour.RefreshType == ModBehaviour.RefreshTypeEnum.Time, Localization.GetText(Localization.BBM_TIME_REFRESH)))
			{
				if (ModBehaviour.RefreshType != ModBehaviour.RefreshTypeEnum.Time)
				{
					ModBehaviour.RefreshType = ModBehaviour.RefreshTypeEnum.Time;
					ModBehaviour.SaveSettings();
				}
			}
			if (GUILayout.Toggle(ModBehaviour.RefreshType == ModBehaviour.RefreshTypeEnum.Round, Localization.GetText(Localization.BBM_ROUND_SUCCESS_REFRESH)))
			{
				if (ModBehaviour.RefreshType != ModBehaviour.RefreshTypeEnum.Round)
				{
					ModBehaviour.RefreshType = ModBehaviour.RefreshTypeEnum.Round;
					ModBehaviour.SaveSettings();
				}
			}
			GUILayout.EndHorizontal();
			GUILayout.Space(20);

			if (ModBehaviour.RefreshType == ModBehaviour.RefreshTypeEnum.Time)
			{
				GUILayout.Label(Localization.GetText(Localization.BBM_REFRESH_TIME_SETTINGS));
				GUILayout.Space(5);
				GUILayout.BeginHorizontal();
				GUILayout.Label(Localization.GetText(Localization.BBM_REFRESH_TIME_MULTIPLIER), GUILayout.Width(200));
				GUI.SetNextControlName("multTextField");
				ModBehaviour.MultString = GUILayout.TextField(ModBehaviour.MultString, GUILayout.Width(80), GUILayout.Height(30));
				GUILayout.EndHorizontal();
				var newMultSlider = GUILayout.HorizontalSlider(ModBehaviour.BlackMarketRefreshTimeMultiplier, 0.001f, 1f);
				if (newMultSlider != ModBehaviour.BlackMarketRefreshTimeMultiplier)
				{
					ModBehaviour.BlackMarketRefreshTimeMultiplier = newMultSlider;
					ModBehaviour.MultString = ModBehaviour.BlackMarketRefreshTimeMultiplier.ToString("F3");
					ModBehaviour.SaveSettings();
				}
				if (focusedControl == "multTextField" && isEnterPressed)
				{
					GUI.FocusControl(null);
				}
			}
			else if (ModBehaviour.RefreshType == ModBehaviour.RefreshTypeEnum.Round)
			{
				GUILayout.Label(Localization.GetText(Localization.BBM_ROUND_REFRESH_SETTINGS));
				GUILayout.Space(5);
				GUILayout.BeginHorizontal();
				GUILayout.Label(Localization.GetText(Localization.BBM_ROUND_REFRESH_COUNT, ModBehaviour.RoundRefreshCount), GUILayout.Width(300));
				GUILayout.EndHorizontal();
				var roundSlider = GUILayout.HorizontalSlider(ModBehaviour.RoundRefreshCount, 1f, 5f);
				int newRound = Mathf.Clamp(Mathf.RoundToInt(roundSlider), 1, 5);
				if (newRound != ModBehaviour.RoundRefreshCount)
				{
					ModBehaviour.RoundRefreshCount = newRound;
					ModBehaviour.SaveSettings();
				}
			}

			GUILayout.Space(20);
			GUILayout.Label(Localization.GetText(Localization.BBM_INCLUDE_ITEM_TYPES));
			GUILayout.Space(5);
			GUILayout.BeginVertical("box");
			var newIncludeKeys = GUILayout.Toggle(ModBehaviour.IncludeUnobtainedKeys, Localization.GetText(Localization.BBM_INCLUDE_UNOBTAINED_KEYS));
			if (newIncludeKeys != ModBehaviour.IncludeUnobtainedKeys)
			{
				ModBehaviour.IncludeUnobtainedKeys = newIncludeKeys;
				ModBehaviour.SaveSettings();
			}
			var newIncludePerk = GUILayout.Toggle(ModBehaviour.IncludePerkUpgradeItems, Localization.GetText(Localization.BBM_INCLUDE_PERK_ITEMS));
			if (newIncludePerk != ModBehaviour.IncludePerkUpgradeItems)
			{
				ModBehaviour.IncludePerkUpgradeItems = newIncludePerk;
				ModBehaviour.SaveSettings();
			}
			var newIncludeQuest = GUILayout.Toggle(ModBehaviour.IncludeQuestItems, Localization.GetText(Localization.BBM_INCLUDE_QUEST_ITEMS));
			if (newIncludeQuest != ModBehaviour.IncludeQuestItems)
			{
				ModBehaviour.IncludeQuestItems = newIncludeQuest;
				ModBehaviour.SaveSettings();
			}
			GUILayout.EndVertical();

			GUILayout.Space(20);
			GUILayout.Label(Localization.GetText(Localization.BBM_FILTER_ITEMS));
			GUILayout.Space(5);
			GUILayout.BeginVertical("box");
			var newDeleteCold = GUILayout.Toggle(ModBehaviour.DeleteColdNuclearFragment, Localization.GetText(Localization.BBM_FILTER_COLD_NUCLEAR));
			if (newDeleteCold != ModBehaviour.DeleteColdNuclearFragment)
			{
				ModBehaviour.DeleteColdNuclearFragment = newDeleteCold;
				ModBehaviour.SaveSettings();
			}
			var newDeleteBlue = GUILayout.Toggle(ModBehaviour.DeleteBlueBlock, Localization.GetText(Localization.BBM_FILTER_BLUE_BLOCK));
			if (newDeleteBlue != ModBehaviour.DeleteBlueBlock)
			{
				ModBehaviour.DeleteBlueBlock = newDeleteBlue;
				ModBehaviour.SaveSettings();
			}
			var newDeleteFish = GUILayout.Toggle(ModBehaviour.DeleteFish, Localization.GetText(Localization.BBM_FILTER_FISH));
			if (newDeleteFish != ModBehaviour.DeleteFish)
			{
				ModBehaviour.DeleteFish = newDeleteFish;
				ModBehaviour.SaveSettings();
			}
			GUILayout.EndVertical();

            GUILayout.Space(20);

            if (GUILayout.Button(Localization.GetText(Localization.BBM_CLOSE)))
            {
                showMenu = false;
            }
            GUI.DragWindow(new Rect(0, 0, 10000, 20));
        }

        private void ValidateAndApplyProb()
        {
            if (float.TryParse(ModBehaviour.ProbString, out var parsedProb))
            {
                var clampedProb = Mathf.Clamp(parsedProb, 0f, 1f);
                ModBehaviour.ProbString = clampedProb.ToString("F2");
                if (Mathf.Abs(clampedProb - ModBehaviour.BlackMarketSpecialRefreshProbability) > float.Epsilon)
                {
                    ModBehaviour.BlackMarketSpecialRefreshProbability = clampedProb;
                    ModBehaviour.SaveSettings();
                }
            }
            else
            {
                ModBehaviour.ProbString = ModBehaviour.BlackMarketSpecialRefreshProbability.ToString("F2");
            }
        }

        private void ValidateAndApplyMult()
        {
            if (float.TryParse(ModBehaviour.MultString, out var parsedMult))
            {
                var clampedMult = Mathf.Clamp(parsedMult, 0.001f, 1f);
                ModBehaviour.MultString = clampedMult.ToString("F3");
                if (Mathf.Abs(clampedMult - ModBehaviour.BlackMarketRefreshTimeMultiplier) > float.Epsilon)
                {
                    ModBehaviour.BlackMarketRefreshTimeMultiplier = clampedMult;
                    ModBehaviour.SaveSettings();
                }
            }
            else
            {
                ModBehaviour.MultString = ModBehaviour.BlackMarketRefreshTimeMultiplier.ToString("F3");
            }
        }

        
    }
}
