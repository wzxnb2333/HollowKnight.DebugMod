using InControl;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DebugMod.UI.Canvas;

public class CanvasTextField : CanvasText
{
    public static bool AnyFieldFocused { get; private set; }

    private InputField inputField;
    public event Action<string> OnSubmit;
    protected override bool Interactable => true;
    private static bool hookActive;

    static CanvasTextField()
    {
        InitializeHook();
    }

    internal static void InitializeHook()
    {
        if (hookActive) return;
        hookActive = true;
        On.InControl.HollowKnightInputModule.ProcessMove += ProcessMove;
    }

    internal static void UnloadHook()
    {
        if (!hookActive) return;
        hookActive = false;
        On.InControl.HollowKnightInputModule.ProcessMove -= ProcessMove;
        AnyFieldFocused = false;
        InputManager.Enabled = true;
    }

    public CanvasTextField(string name) : base(name) { }

    public override void Build()
    {
        base.Build();

        inputField = gameObject.AddComponent<InputField>();
        inputField.textComponent = t;
        inputField.transition = Selectable.Transition.None;
        inputField.enabled = false;

        inputField.onEndEdit.AddListener(value =>
        {
            Text = value;
            OnSubmit?.Invoke(value);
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

    private static void ProcessMove(On.InControl.HollowKnightInputModule.orig_ProcessMove orig,
        HollowKnightInputModule self, PointerEventData eventData)
    {
        bool focusOnMouseHover = self.focusOnMouseHover;
        if (AnyFieldFocused) self.focusOnMouseHover = false;
        try
        {
            orig(self, eventData);
        }
        finally
        {
            self.focusOnMouseHover = focusOnMouseHover;
        }
    }
}
