using System.ComponentModel;
using BeatSaberMarkupLanguage.Attributes;
using UnityEngine;

namespace ScoreHaptics
{
    // 曲選択画面の Mods タブ。変更はすぐ ScoreHaptics.json に保存する
    internal class SettingsTab : INotifyPropertyChanged
    {
        private static Settings S => Settings.Current;

        public event PropertyChangedEventHandler PropertyChanged;

        [UIValue("preset")]
        public int Preset
        {
            get => S.preset;
            set
            {
                Settings.SwitchPreset(value);
                // 切り替え後の値をタブの表示に反映する
                foreach (var name in new[]
                {
                    nameof(HighFrom), nameof(HighPercent), nameof(MiddleFrom), nameof(MiddlePercent),
                    nameof(LowFrom), nameof(LowPercent), nameof(BottomPercent), nameof(DurationMs)
                })
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }
        }

        [UIValue("enabled")]
        public bool Enabled { get => S.enabled; set { S.enabled = value; Settings.Save(); } }

        [UIValue("high-from")]
        public int HighFrom { get => S.highFrom; set { S.highFrom = value; Settings.Save(); } }

        [UIValue("high-percent")]
        public float HighPercent { get => S.highPercent; set { S.highPercent = value; Settings.Save(); } }

        [UIValue("middle-from")]
        public int MiddleFrom { get => S.middleFrom; set { S.middleFrom = value; Settings.Save(); } }

        [UIValue("middle-percent")]
        public float MiddlePercent { get => S.middlePercent; set { S.middlePercent = value; Settings.Save(); } }

        [UIValue("low-from")]
        public int LowFrom { get => S.lowFrom; set { S.lowFrom = value; Settings.Save(); } }

        [UIValue("low-percent")]
        public float LowPercent { get => S.lowPercent; set { S.lowPercent = value; Settings.Save(); } }

        [UIValue("bottom-percent")]
        public float BottomPercent { get => S.bottomPercent; set { S.bottomPercent = value; Settings.Save(); } }

        [UIValue("duration-ms")]
        public int DurationMs
        {
            get => Mathf.RoundToInt(S.duration * 1000f);
            set { S.duration = value / 1000f; Settings.Save(); }
        }

        [UIAction("number")]
        public string Number(float value) => value.ToString("0");
    }
}
