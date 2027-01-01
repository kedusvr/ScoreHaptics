using System.Reflection;
using HarmonyLib;
using Libraries.HM.HMLib.VR;
using UnityEngine;
using UnityEngine.XR;

namespace ScoreHaptics
{
    // ノーツを正しく切った瞬間の振動を、点数に応じたものに差し替える
    [HarmonyPatch(typeof(NoteCutCoreEffectsSpawner), "PlayHitNoteHapticEffect")]
    internal static class HapticPatch
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

        private static readonly FieldInfo ManagerField =
            typeof(NoteCutHapticEffect).GetField("_hapticFeedbackManager", Private);
        private static readonly FieldInfo NormalPresetField =
            typeof(NoteCutHapticEffect).GetField("_normalPreset", Private);
        private static readonly MethodInfo ArcActiveMethod =
            typeof(NoteCutCoreEffectsSpawner).GetMethod("IsArcHapticsCurrentlyActive", Private);

        private static HapticPresetSO _preset;

        [HarmonyPrefix]
        private static bool Prefix(NoteCutCoreEffectsSpawner __instance, NoteCutInfo noteCutInfo,
            NoteData noteData, NoteCutHapticEffect ____noteCutHapticEffect)
        {
            var settings = Settings.Current;
            // true を返すとゲーム本来の振動になる
            if (!settings.enabled || !noteCutInfo.allIsOK) return true;
            // アーク(スライダー)の振動中は邪魔しない
            if ((bool)ArcActiveMethod.Invoke(__instance, new object[] { noteData.colorType })) return true;

            var manager = (HapticFeedbackManager)ManagerField.GetValue(____noteCutHapticEffect);
            var normal = (HapticPresetSO)NormalPresetField.GetValue(____noteCutHapticEffect);

            int score = CenterScore(noteCutInfo, noteData);
            float percent = score >= settings.highFrom ? settings.highPercent
                : score >= settings.middleFrom ? settings.middlePercent
                : score >= settings.lowFrom ? settings.lowPercent
                : settings.bottomPercent;

            if (_preset == null) _preset = ScriptableObject.CreateInstance<HapticPresetSO>();
            _preset._strength = Mathf.Clamp01(percent / 100f);
            _preset._duration = Mathf.Max(0f, settings.duration);
            _preset._frequency = normal._frequency;
            _preset._continuous = false;
            _preset._useAdvancedHapticsOnSupportedPlatforms = false;

            var node = noteCutInfo.saberType == SaberType.SaberA ? XRNode.LeftHand : XRNode.RightHand;
            manager.PlayHapticFeedback(node, _preset);
            return false;
        }

        // 中心精度の点数(0〜15)
        private static int CenterScore(NoteCutInfo info, NoteData noteData)
        {
            var def = ScoreModel.GetNoteScoreDefinition(noteData.scoringType);
            float distance = Mathf.Clamp01(info.cutDistanceToCenter / ScoreModel.kMaxDistanceForDistanceToCenterScore);
            return Mathf.RoundToInt(def.maxCenterDistanceCutScore * (1f - distance));
        }
    }
}
