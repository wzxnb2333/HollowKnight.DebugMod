using HarmonyLib;
using InControl;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DebugMod.UI.Canvas;

[HarmonyPatch]
public class CanvasTextField : CanvasText
{
    public static bool AnyFieldFocused { get; private set; }

    private InputField inputField;
    public event Action<string> OnSubmit;
    protected override bool Interactable => true;

    public CanvasTextField(string name) : base(name) { }

    public override void Build()
    {
        base.Build();

        inputField = gameObject.AddComponent<InputField>();
        inputField.textComponent = t;
        inputField.transition = Selectable.Transition.None;
        inputField.enabled = false;

        inputField.onSubmit.AddListener(value =>
        {
            Text = value;
            OnSubmit?.Invoke(value);
        });

        inputField.onEndEdit.AddListener(_ =>
        {
            inputField.enabled = false;
            t.text = Text;
            AnyFieldFocused = false;
            InputManager.Enabled = true;
        });

        AddEventTrigger(EventTriggerType.PointerDown, _ =>
        {
            if (!IsFocused()) Activate();
        });
    }

    public void Activate()
    {
        if (!inputField) return;

        inputField.text = t.text;
        inputField.enabled = true;
        inputField.Select();
        AnyFieldFocused = true;
        InputManager.Enabled = false;

        Color selectionColor = inputField.selectionColor;
        inputField.selectionColor = Color.clear;
        inputField.StartCoroutine(DeselectRoutine());

        IEnumerator DeselectRoutine()
        {
            yield return null;
            inputField.MoveTextEnd(false);
            inputField.selectionColor = selectionColor;
        }
    }

    public void UpdateDefaultText(string value)
    {
        if (IsFocused()) return;

        Text = value;
        if (inputField) inputField.text = value;
    }

    public bool IsFocused() => inputField && inputField.enabled;

    public override void Destroy()
    {
        if (IsFocused())
        {
            AnyFieldFocused = false;
            InputManager.Enabled = true;
        }

        base.Destroy();
    }

    [HarmonyPatch(typeof(HollowKnightInputModule), "ProcessMove")]
    [HarmonyPrefix]
    private static void Prefix(HollowKnightInputModule __instance, ref bool __state)
    {
        __state = __instance.focusOnMouseHover;
        if (AnyFieldFocused) __instance.focusOnMouseHover = false;
    }

    [HarmonyPatch(typeof(HollowKnightInputModule), "ProcessMove")]
    [HarmonyPostfix]
    private static void Postfix(HollowKnightInputModule __instance, bool __state)
    {
        __instance.focusOnMouseHover = __state;
    }
}
