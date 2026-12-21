
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class DialogConfig : MonoBehaviour
{
    [SerializeField]
    private InputActionAsset inputActions;

    [SerializeField]
    private TMP_Dropdown[] dropdowns;

    [SerializeField]
    private Button resetButton;

    [SerializeField]
    private Button exitButton;

    private InputAction[] buttonInputs;     // ボタン設定を扱う変数
    private int[] buttonInputValues;        // 入力されたボタンの値
    
    private readonly string[] buttonText =
    {
        "Up", "Down", "Right", "Left"
    };
    
    private InputActionAsset activeAsset;
    private bool isChangingDropdown;
    
    public Action onExitCallback = null;

    private void Start()
    {
        activeAsset = inputActions != null ? inputActions : InputSystem.actions;
        
        var count = dropdowns.Length;
        buttonInputs = new InputAction[count];
        buttonInputValues = new int[count];

        for (var i = 0; i < count; i++)
        {
            buttonInputs[i] = activeAsset.FindAction(buttonText[i]);
            
            var index = InputBindingUtility.FormatButtonID(buttonInputs[i], "Gamepad");
            if(index != InputDirection.None)
            {
                dropdowns[i].value = (int)index;
            }
            
            var dropValue = dropdowns[i].value;
            buttonInputValues[i] = dropValue;
            InputBindingUtility.BindButton(buttonInputs[i], dropValue);

            var dropdownIndex = i;
            dropdowns[i].onValueChanged.AddListener(value => OnDropdownChanged(dropdownIndex, value));
        }

        resetButton.onClick.AddListener(ResetCallback);
        exitButton.onClick.AddListener(ExitCallback);
    }

    /// <summary>
    /// ドロップダウンの値が変更されたときに呼ばれるコールバック関数
    /// </summary>
    private void OnDropdownChanged(int changedIndex, int newValue)
    {
        if (isChangingDropdown)
        {
            return;
        }

        isChangingDropdown = true;

        var oldValue = buttonInputValues[changedIndex];

        for (var i = 0; i < buttonInputValues.Length; i++)
        {
            if (i != changedIndex && buttonInputValues[i] == newValue)
            {
                dropdowns[i].value = oldValue;
                buttonInputValues[i] = oldValue;
                InputBindingUtility.BindButton(buttonInputs[i], oldValue);
                break;
            }
        }

        buttonInputValues[changedIndex] = newValue;
        InputBindingUtility.BindButton(buttonInputs[changedIndex], newValue);
        isChangingDropdown = false;
    }

    /// <summary>
    /// リセットボタンが押されたときに呼ばれるコールバック関数
    /// </summary>
    private void ResetCallback()
    {
        InputBindingUtility.BindReset(activeAsset);

        for (var i = 0; i < dropdowns.Length; i++)
        {
            buttonInputValues[i] = i;
            dropdowns[i].value = buttonInputValues[i];
        }
    }
    
    /// <summary>
    /// 終了ボタンが押されたときに呼ばれるコールバック関数
    /// </summary>
    private void ExitCallback()
    {
        InputBindingUtility.BindSave(activeAsset);
        onExitCallback?.Invoke();
    }
    
}
