using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class PlayerController3 : MonoBehaviour
{
    [SerializeField]
    private Button[] buttons;

    [SerializeField]
    private TextMeshProUGUI selectedText;
    
    private void Start()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            var index = i;
            buttons[i].onClick.AddListener(() => OnButtonClick(index));
        }
        
        EventSystem.current.SetSelectedGameObject(buttons[0].gameObject);
    }
    
    private void OnButtonClick(int index)
    {
        selectedText.text = $"Button Clicked: {index}";
    }
}
