using System.Collections;
using UnityEngine;

namespace DebugMod.MonoBehaviours
{
    public class TimeScale : MonoBehaviour
    {
        private const string TimeSlowedCountField = "timeSlowedCount";
        private static float baseGameTimeScale = 1f;

        public void Awake()
        {
            DebugMod.TimeScaleActive = true;
            baseGameTimeScale = TimeController.GenericTimeScale;
            ApplyTimeScale(baseGameTimeScale);
            On.GameManager.SetTimeScale_float += GameManager_SetTimeScale;
            On.GameManager.FreezeMoment_float_float_float_float += GameManager_FreezeMoment;
            On.QuitToMenu.Start += QuitToMenu_Start;
        }

        public void OnDestroy()
        {
            baseGameTimeScale = 1f;
            TimeController.GenericTimeScale = 1f;
            DebugMod.CurrentTimeScale = 1f;
            DebugMod.TimeScaleActive = false;
            On.GameManager.SetTimeScale_float -= GameManager_SetTimeScale;
            On.GameManager.FreezeMoment_float_float_float_float -= GameManager_FreezeMoment;
            On.QuitToMenu.Start -= QuitToMenu_Start;
        }

        private IEnumerator QuitToMenu_Start(On.QuitToMenu.orig_Start orig, QuitToMenu self)
        {
            yield return orig(self);
            TimeController.GenericTimeScale = 1f;
        }

        private IEnumerator GameManager_FreezeMoment(
            On.GameManager.orig_FreezeMoment_float_float_float_float orig,
            GameManager self,
            float rampDownTime,
            float waitTime,
            float rampUpTime,
            float targetSpeed)
        {
            float scaledWaitTime = DebugMod.CurrentTimeScale > 0f
                ? waitTime / DebugMod.CurrentTimeScale
                : waitTime;
            yield return orig(self, rampDownTime, scaledWaitTime, rampUpTime, targetSpeed);
        }

        private static float GetBaseGenericTimeScale()
        {
            return baseGameTimeScale;
        }

        private static void ApplyTimeScale(float newTimeScale)
        {
            baseGameTimeScale = newTimeScale <= 0.01f ? 0f : newTimeScale;
            TimeController.GenericTimeScale = baseGameTimeScale * DebugMod.CurrentTimeScale;
        }

        internal static void SetMultiplier(float multiplier)
        {
            multiplier = Mathf.Max(0f, multiplier);
            DebugMod.CurrentTimeScale = multiplier;
            TimeController.GenericTimeScale = baseGameTimeScale * multiplier;
        }

        internal void ScheduleDestroyIfInactive()
        {
            StartCoroutine(DestroyIfInactiveAfterUpdate());
        }

        private IEnumerator DestroyIfInactiveAfterUpdate()
        {
            yield return null;
            if (!DebugMod.TimeScaleActive)
            {
                Destroy(this);
            }
        }

        private void GameManager_SetTimeScale(
            On.GameManager.orig_SetTimeScale_float orig,
            GameManager self,
            float newTimeScale)
        {
            SetGameTimeScale(self, newTimeScale);
        }

        private static void SetGameTimeScale(GameManager self, float newTimeScale)
        {
            if (GetTimeSlowedCount(self) > 1)
            {
                newTimeScale = Mathf.Min(newTimeScale, GetBaseGenericTimeScale());
            }

            ApplyTimeScale(newTimeScale);
        }

        private static int GetTimeSlowedCount(GameManager self)
        {
            return global::DebugMod.ReflectionHelper.GetField<GameManager, int>(self, TimeSlowedCountField);
        }
    }
}
