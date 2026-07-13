using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using UnityEngine;

namespace DebugMod.MonoBehaviours
{
    public class TimeScale:MonoBehaviour
    {
        private static readonly FieldInfo TimeSlowedCount = AccessTools.Field(typeof(GameManager), "timeSlowedCount");
        private Harmony _harmony;

        public void Awake()
        {
            DebugMod.TimeScaleActive = true;
            Time.timeScale = DebugMod.CurrentTimeScale;

            _harmony = new Harmony("io.github.themulhima.debugmod.timescale");
            _harmony.Patch(
                AccessTools.Method(typeof(GameManager), "SetTimeScale", new[] { typeof(float) }),
                prefix: new HarmonyMethod(AccessTools.Method(typeof(TimeScale), nameof(GameManager_SetTimeScale))));
            _harmony.Patch(
                AccessTools.Method(typeof(QuitToMenu), "Start"),
                postfix: new HarmonyMethod(AccessTools.Method(typeof(TimeScale), nameof(QuitToMenu_Start))));

            _coroutineHooks = new ILHook[FreezeCoroutines.Length];

            foreach ((MethodInfo coro, int idx) in FreezeCoroutines.Select((mi, idx) => (mi, idx)))
            {
                _coroutineHooks[idx] = new ILHook(coro, ScaleFreeze);
            }
            
        }
        
        public void OnDestroy()
        {
            
            foreach (ILHook hook in _coroutineHooks)
                hook.Dispose();

            Time.timeScale = 1;
            DebugMod.CurrentTimeScale = 1f;

            _harmony?.UnpatchSelf();
        }
         
         private readonly MethodInfo[] FreezeCoroutines = (
             from method in typeof(GameManager).GetMethods()
             where method.Name.StartsWith("FreezeMoment")
             where method.ReturnType == typeof(IEnumerator)
             select method.GetCustomAttribute<IteratorStateMachineAttribute>() into attr
             select attr.StateMachineType into type
             select type.GetMethod("MoveNext", BindingFlags.NonPublic | BindingFlags.Instance)
         ).ToArray();

         private ILHook[] _coroutineHooks;
         private void ScaleFreeze(ILContext il)
         {
             var cursor = new ILCursor(il);

             cursor.GotoNext
             (
                 MoveType.After,
                 x => x.MatchLdfld(out _),
                 x => x.MatchCall<Time>("get_unscaledDeltaTime")
             );

             cursor.EmitDelegate<Func<float>>(() => DebugMod.CurrentTimeScale);

             cursor.Emit(OpCodes.Mul);
         }

        private static void QuitToMenu_Start(ref IEnumerator __result)
        {
            __result = ResetTimeScaleAfterQuit(__result);
        }

        private static IEnumerator ResetTimeScaleAfterQuit(IEnumerator original)
        {
            while (original.MoveNext()) yield return original.Current;
            TimeController.GenericTimeScale = DebugMod.CurrentTimeScale;
        }

        private static bool GameManager_SetTimeScale(GameManager __instance, float newTimeScale)
        {
            if ((int)TimeSlowedCount.GetValue(__instance) > 1)
                newTimeScale = Math.Min(newTimeScale, TimeController.GenericTimeScale);

            TimeController.GenericTimeScale = (newTimeScale <= 0.01f ? 0f : newTimeScale) * DebugMod.CurrentTimeScale;
            return false;
        }
    }
}
