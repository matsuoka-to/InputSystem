using UnityEngine;
using UnityEngine.InputSystem;

public enum InputDirection
{
    None = -1,
    Up = 0,
    Down,
    Right,
    Left,
}

public static class InputBindingUtility
{
    private static readonly string PlayerPreferenceKey = "ButtonConfig";

    private static readonly string[] PadButtonPaths =
    {
        "<Gamepad>/buttonNorth", // Up
        "<Gamepad>/buttonSouth", // Down
        "<Gamepad>/buttonEast",  // Right
        "<Gamepad>/buttonWest",  // Left
    };

    /// <summary>
    /// 指定されたInputActionのバインディングの中から、指定されたグループ名に一致するバインディングのパスを返す
    /// </summary>
    public static InputDirection FormatButtonID(InputAction action, string groupName)
    {
        var rawPath = GetActiveBindingPath(action, groupName);
        return ConvertPathToDirection(rawPath);
    }
    
    /// <summary>
    /// コントロールパスまたはコントロール名からInputDirectionへ変換する
    /// </summary>
    private static InputDirection ConvertPathToDirection(string rawPath)
    {
        if (string.IsNullOrEmpty(rawPath))
        {
            return InputDirection.None;
        }

        var trimmed = rawPath.TrimStart('/');
        var lastSlash = trimmed.LastIndexOf('/');
        var buttonName = lastSlash >= 0 ? trimmed.Substring(lastSlash + 1) : trimmed;

        return buttonName switch
        {
            "buttonNorth" => InputDirection.Up,
            "buttonSouth" => InputDirection.Down,
            "buttonEast"  => InputDirection.Right,
            "buttonWest"  => InputDirection.Left,
            _ => InputDirection.None
        };
    }
    
    /// <summary>
    /// 指定されたInputActionのバインディングの中から、指定されたグループ名に一致するバインディングのパスを返す
    /// </summary>
    private static string GetActiveBindingPath(InputAction action, string groupName)
    {
        var bindingIndex = FindBindingIndexByGroup(action, groupName);
        var binding = action.bindings[bindingIndex];
        return string.IsNullOrEmpty(binding.overridePath)
            ? binding.effectivePath
            : binding.overridePath;
    }
    
    /// <summary>
    /// 指定されたInputActionのバインディングの中から、指定されたグループ名に一致するバインディングのインデックスを返す
    /// 一致するバインディングがない場合は-1を返す
    /// </summary>
    private static int FindBindingIndexByGroup(InputAction action, string groupName)
    {
        if (action == null)
        {
            return -1;
        }

        var bindings = action.bindings;
        for (int i = 0; i < bindings.Count; i++)
        {
            if (bindings[i].isComposite)
            {
                continue;
            }

            // groups判定
            if (!string.IsNullOrEmpty(bindings[i].groups) && bindings[i].groups.Contains(groupName))
            {
                return i;
            }
        }
        return -1;
    }

    /// <summary>
    /// 指定されたボタンの入力アクションに、ドロップダウンで選択されたボタンのパスをバインドする
    /// </summary>
    public static void BindButton(InputAction action, int value)
    {
        if (action == null)
        {
            return;
        }

        var wasEnabled = action.enabled;
        if (wasEnabled)
        {
            action.Disable();
        }

        var bindingIndex = FindBindingIndexByGroup(action, "Gamepad");
        action.ApplyBindingOverride(bindingIndex, PadButtonPaths[value]);

        if (wasEnabled)
        {
            action.Enable();
        }
    }

    /// <summary>
    /// PlayerPrefsからバインディングの設定を読み込み
    /// </summary>
    public static void BindLoad(InputActionAsset asset)
    {
        if (asset == null)
        {
            return;
        }

        var rebinds = PlayerPrefs.GetString(PlayerPreferenceKey, string.Empty);
        if (string.IsNullOrEmpty(rebinds))
        {
            return;
        }

        asset.LoadBindingOverridesFromJson(rebinds);
        Debug.LogFormat("Load rebinds: {0}", rebinds);
    }
    
    /// <summary>
    /// PlayerPrefsにバインディングの設定を保存
    /// </summary>
    public static void BindSave(InputActionAsset asset)
    {
        if (asset == null)
        {
            return;
        }

        var rebinds = asset.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString(PlayerPreferenceKey, rebinds);
        PlayerPrefs.Save();
        Debug.LogFormat("Save rebinds: {0}", rebinds);
    }

    /// <summary>
    /// バインディングの設定をリセットして、PlayerPrefsに保存
    /// </summary>
    public static void BindReset(InputActionAsset asset)
    {
        if (asset == null)
        {
            return;
        }

        asset.RemoveAllBindingOverrides();
        PlayerPrefs.DeleteKey(PlayerPreferenceKey);
        PlayerPrefs.Save();
        Debug.LogFormat("Reset rebinds");
    }
}

