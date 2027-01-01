using System;
using System.IO;
using UnityEngine;

namespace ScoreHaptics
{
    [Serializable]
    public class Settings
    {
        public bool enabled = true;
        public int preset = 1;             // 使用中のプリセット(1〜5)
        // 中心点(0〜15)の区切り。「この点数以上」で判定する
        public int highFrom = 13;
        public int middleFrom = 9;
        public int lowFrom = 2;
        // 振動の強さ(%)
        public float highPercent = 40f;    // 13〜15
        public float middlePercent = 20f;  // 9〜12
        public float lowPercent = 5f;      // 2〜8
        public float bottomPercent = 1f;   // 0〜1
        public float duration = 0.08f;     // 秒

        private static readonly string FilePath =
            Path.Combine(Environment.CurrentDirectory, "UserData", "ScoreHaptics.json");
        private static Settings _current = new Settings();
        private static DateTime _loadedStamp;
        private static float _nextCheck;

        // ゲーム中にファイルを保存すると、約2秒以内に反映される
        public static Settings Current
        {
            get
            {
                if (Time.realtimeSinceStartup >= _nextCheck) Reload();
                return _current;
            }
        }

        public static void Save()
        {
            try
            {
                var json = JsonUtility.ToJson(_current, true);
                File.WriteAllText(FilePath, json);
                File.WriteAllText(PresetPath(_current.preset), json);
                _loadedStamp = File.GetLastWriteTimeUtc(FilePath);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[ScoreHaptics] 設定を保存できません: " + e.Message);
            }
        }

        private static string PresetPath(int number) =>
            Path.Combine(Environment.CurrentDirectory, "UserData", "ScoreHaptics.preset" + number + ".json");

        // 今の内容を元のプリセットに残してから、指定のプリセットを読み込む
        public static void SwitchPreset(int number)
        {
            number = Mathf.Clamp(number, 1, 5);
            var current = Current;
            if (number == current.preset) return;
            try
            {
                File.WriteAllText(PresetPath(current.preset), JsonUtility.ToJson(current, true));

                // まだ無いプリセットは、今の設定のコピーから始める
                var next = new Settings();
                var source = File.Exists(PresetPath(number))
                    ? File.ReadAllText(PresetPath(number))
                    : JsonUtility.ToJson(current);
                JsonUtility.FromJsonOverwrite(source, next);
                next.preset = number;
                next.enabled = current.enabled; // 有効・無効はプリセット共通
                _current = next;
                Save();
            }
            catch (Exception e)
            {
                Debug.LogWarning("[ScoreHaptics] プリセットを切り替えられません: " + e.Message);
            }
        }

        public static void Reload()
        {
            _nextCheck = Time.realtimeSinceStartup + 2f;
            try
            {
                if (!File.Exists(FilePath))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                    File.WriteAllText(FilePath, JsonUtility.ToJson(_current, true));
                }
                else if (File.ReadAllText(FilePath).Contains("\"maxStrength\""))
                {
                    File.Copy(FilePath, FilePath + ".bak", true);
                    File.WriteAllText(FilePath, JsonUtility.ToJson(new Settings(), true));
                }
                var stamp = File.GetLastWriteTimeUtc(FilePath);
                if (stamp == _loadedStamp) return;
                _loadedStamp = stamp;
                var loaded = new Settings();
                JsonUtility.FromJsonOverwrite(File.ReadAllText(FilePath), loaded);
                _current = loaded;
            }
            catch (Exception e)
            {
                // 書き間違いがあっても直前の設定のまま動かす
                Debug.LogWarning("[ScoreHaptics] 設定を読めません: " + e.Message);
            }
        }
    }
}
