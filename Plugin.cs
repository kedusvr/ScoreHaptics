using System;
using System.Reflection;
using BeatSaberMarkupLanguage.GameplaySetup;
using BeatSaberMarkupLanguage.Util;
using HarmonyLib;
using IPA;

namespace ScoreHaptics
{
    [Plugin(RuntimeOptions.SingleStartInit)]
    public class Plugin
    {
        private Harmony _harmony;

        [Init]
        public void Init() { }

        [OnStart]
        public void OnStart()
        {
            Settings.Reload();
            _harmony = new Harmony("local.scorehaptics");
            _harmony.PatchAll(Assembly.GetExecutingAssembly());
            MainMenuAwaiter.MainMenuInitializing += AddSettingsTab;
        }

        [OnExit]
        public void OnExit()
        {
            MainMenuAwaiter.MainMenuInitializing -= AddSettingsTab;
            _harmony?.UnpatchSelf();
        }

        private static void AddSettingsTab()
        {
            try
            {
                // メニューが作り直されても二重に追加されないよう、先に外す
                GameplaySetup.Instance.RemoveTab("ScoreHaptics");
                GameplaySetup.Instance.AddTab("ScoreHaptics", "ScoreHaptics.SettingsTab.bsml", new SettingsTab());
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError("[ScoreHaptics] 設定タブを追加できません: " + e);
            }
        }
    }
}
