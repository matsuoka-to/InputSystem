using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Layouts;

#if UNITY_EDITOR
using UnityEditor;
#endif

#if UNITY_EDITOR
[InitializeOnLoad]
#endif
public class DpadStickComposite : InputBindingComposite<Vector2>
{
    [InputControl(layout = "Dpad")]
    public int dpad;

    [InputControl(layout = "Stick")]
    public int stick;

    [InputControl(layout = "Button")]
    public int keyboardUp;

    [InputControl(layout = "Button")]
    public int keyboardDown;

    [InputControl(layout = "Button")]
    public int keyboardLeft;

    [InputControl(layout = "Button")]
    public int keyboardRight;

    static DpadStickComposite()
    {
        InputSystem.RegisterBindingComposite<DpadStickComposite>();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        InputSystem.RegisterBindingComposite<DpadStickComposite>();
    }

    public override Vector2 ReadValue(ref InputBindingCompositeContext context)
    {
        var dpadValue = context.ReadValue<Vector2, Vector2MagnitudeComparer>(dpad);
        var stickValue = context.ReadValue<Vector2, Vector2MagnitudeComparer>(stick);

        // Stickを優先
        if (stickValue.sqrMagnitude > 0.04f)
        {
            return stickValue;
        }

        // D-Padを優先
        if (dpadValue.sqrMagnitude > 0.01f)
        {
            return dpadValue;
        }

        // キーボード入力
        var x = (context.ReadValue<float>(keyboardRight) - context.ReadValue<float>(keyboardLeft));
        var y = (context.ReadValue<float>(keyboardUp) - context.ReadValue<float>(keyboardDown));

        return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
    }
}

public class Vector2MagnitudeComparer : IComparer<Vector2>
{
    public int Compare(Vector2 x, Vector2 y)
    {
        return x.sqrMagnitude.CompareTo(y.sqrMagnitude);
    }
}