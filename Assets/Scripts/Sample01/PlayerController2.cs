using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController2 : MonoBehaviour
{
    [SerializeField]
    private InputActionAsset inputActions;

    [SerializeField]
    private Button[] buttons;
    
    [SerializeField]
    private GameObject player;
    
    [SerializeField]
    private float moveSpeed = 5f;   // プレイヤーの移動速度

    [SerializeField]
    private Text text;

    [SerializeField]
    private Button optionButton;

    [SerializeField]
    private DialogConfig configDialog;

    private InputAction playerInput;    // 入力設定を扱う変数
    private Vector2 moveInput;          // 入力された移動方向
    private InputAction[] buttonInputs; // ボタン設定を扱う変数
    private DialogConfig dialog;
    private bool isPointerDownOnUiButton;

    private readonly string[] buttonActionNames =
    {
        "Up", "Down", "Right", "Left"
    };
    
    private void Start()
    {
        playerInput = inputActions.FindAction("Move");

        buttonInputs = new InputAction[buttons.Length];
        for (var i = 0; i < buttons.Length; i++)
        {
            var buttonIndex = i;
            var trigger = buttons[i].gameObject.GetComponent<EventTrigger>();
            var entry = new EventTrigger.Entry
            {
                eventID = EventTriggerType.PointerDown,
            };
            entry.callback.AddListener(_ => OnButtonClicked(buttonIndex));
            trigger.triggers.Add(entry);

            // GamePadに対して、ボタンがクリックされたときのコールバックを登録
            var actionName = buttonActionNames[buttonIndex];
            buttonInputs[buttonIndex] = inputActions.FindAction(actionName);
            buttonInputs[buttonIndex].started += OnGamepadClicked;
        }
        
        InputBindingUtility.BindLoad(inputActions);
        
        // オプションボタンがクリックされたときのコールバックを登録
        optionButton.onClick.AddListener(() => OnOptionClicked());
        var optionAction = inputActions.FindAction("Start");
        optionAction.started += context =>
        {
            OnOptionClicked();
        };
        
        // 入力を有効にする
        inputActions.FindActionMap("Player").Enable();
    }

    private void OnDestroy()
    {
        if (buttonInputs != null)
        {
            for (var i = 0; i < buttonInputs.Length; i++)
            {
                if (buttonInputs[i] != null)
                {
                    buttonInputs[i].started -= OnGamepadClicked;
                }
            }
        }
        
        // 入力を無効にする
        inputActions.FindActionMap("Player").Disable();
    }

    private void Update()
    {
        if (playerInput.IsPressed())
        {
            moveInput = playerInput.ReadValue<Vector2>();
        }
        if (playerInput.WasReleasedThisFrame())
        {
            moveInput = Vector2.zero;
        }

        // 入力値を使ってプレイヤーを移動させる
        var movement = new Vector3(moveInput.x, moveInput.y, 0);
        player.transform.Translate(movement * moveSpeed * Time.deltaTime);
    }

    /// <summary>
    /// ボタンがクリックされたときに呼ばれるコールバック関数
    /// </summary>
    private void OnButtonClicked(int buttonIndex)
    {
        isPointerDownOnUiButton = true;

        var action = buttonInputs[buttonIndex];
        text.text = InputBindingUtility.FormatButtonID(action, "Gamepad").ToString();

        isPointerDownOnUiButton = false;
    }

    /// <summary>
    /// GamePadのボタンがクリックされたときに呼ばれるコールバック関数
    /// </summary>
    private void OnGamepadClicked(InputAction.CallbackContext context)
    {
        if (isPointerDownOnUiButton)
        {
            return;
        }
        
        text.text = context.action.name;
    }
    
    /// <summary>
    /// オプションボタンがクリックされたときに呼ばれるコールバック関数
    /// </summary>
    private void OnOptionClicked()
    {
        if(dialog != null)
        {
            return;
        }

        dialog = Instantiate(configDialog, transform, false);
        dialog!.onExitCallback += () =>
        {
            Destroy(dialog.gameObject);
            dialog = null;
        };
    }
  
}
