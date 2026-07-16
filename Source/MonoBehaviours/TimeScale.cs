using System.Collections;
using UnityEngine;

namespace DebugMod.MonoBehaviours
{
    public class TimeScale : MonoBehaviour
    {
        public void Awake()
        {
            DebugMod.TimeScaleActive = true;
            Time.timeScale = DebugMod.CurrentTimeScale;
        }

        public void Update()
        {
            if (!DebugMod.TimeScaleActive || DebugMod.PauseGameNoUIActive) return;
            if (GameManager.instance != null && GameManager.instance.IsGamePaused()) return;
            Time.timeScale = DebugMod.CurrentTimeScale;
        }

        public void OnDestroy()
        {
            DebugMod.CurrentTimeScale = 1f;
            DebugMod.TimeScaleActive = false;
            Time.timeScale = 1f;
        }

        internal static void SetMultiplier(float multiplier)
        {
            DebugMod.CurrentTimeScale = Mathf.Max(0f, multiplier);
            Time.timeScale = DebugMod.CurrentTimeScale;
        }

        internal void ScheduleDestroyIfInactive()
        {
            StartCoroutine(DestroyIfInactiveAfterUpdate());
        }

        private IEnumerator DestroyIfInactiveAfterUpdate()
        {
            yield return null;
            if (!DebugMod.TimeScaleActive) Destroy(this);
        }
    }
}
