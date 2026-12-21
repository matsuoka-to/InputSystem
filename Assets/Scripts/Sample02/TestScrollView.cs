using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class TestScrollView : MonoBehaviour
{
    [SerializeField]
    private ScrollRect scrollRect;
    
    [SerializeField]
    private Button button;

    [SerializeField]
    private TextMeshProUGUI selectedText;
    
    private RectTransform content;
    private RectTransform viewport;
    private GameObject lastSelected;

    private readonly float scrollSpeed = 10f;
    private readonly float edgeScrollPadding = 2f;
    private readonly float edgeScrollSpeed = 120f;

    private float targetVerticalPos = 1f;
    
    private void Start()
    {
        content = scrollRect.content;
        viewport = scrollRect.viewport != null ? scrollRect.viewport : GetComponent<RectTransform>();
        
        for(var i = 0; i < 20; i++)
        {
            var id = i;
            var data = Instantiate(button, content.gameObject.transform);
            data.GetComponentInChildren<TextMeshProUGUI>().text = $"Button {i}";
            data.onClick.AddListener(() => OnButtonClick(id));
        }
    }
    
    private void Update()
    {
        var current = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;

        // 選択対象が変わり、かつこのScrollViewのContent配下にある場合のみ更新
        if (current != null && current != lastSelected && current.transform.IsChildOf(content))
        {
            lastSelected = current;
            UpdateTargetScrollPosition(current.GetComponent<RectTransform>());
        }

        if (scrollRect.vertical)
        {
            // 選択中のオブジェクトがScrollViewの表示範囲内に収まるようにスクロール位置を更新
            if (current != null && current.transform.IsChildOf(content))
            {
                ScrollToKeepSelectedVisible(current.GetComponent<RectTransform>());
            }

            // 選択中のオブジェクトがScrollViewの表示範囲内に完全に収まっていない場合は、ターゲット位置に向かってスクロールする
            if (!IsSelectedFullyVisible(current))
            {
                scrollRect.verticalNormalizedPosition = Mathf.Lerp(
                    scrollRect.verticalNormalizedPosition,
                    targetVerticalPos,
                    Time.unscaledDeltaTime * scrollSpeed
                );
            }
        }
    }

    /// <summary>
    /// 選択中のオブジェクトがScrollViewの表示範囲内に収まるようにスクロール位置を更新する
    /// </summary>
    private void ScrollToKeepSelectedVisible(RectTransform target)
    {
        if (target == null)
        {
            return;
        }

        var viewportWorldRect = GetWorldRect(viewport);
        var targetWorldRect = GetWorldRect(target);

        if (targetWorldRect.min.y < viewportWorldRect.min.y - edgeScrollPadding)
        {
            var overflow = viewportWorldRect.min.y - targetWorldRect.min.y;
            scrollRect.verticalNormalizedPosition -= overflow * Time.unscaledDeltaTime
                * edgeScrollSpeed / Mathf.Max(viewport.rect.height, 1f);
        }
        else if (targetWorldRect.max.y > viewportWorldRect.max.y + edgeScrollPadding)
        {
            var overflow = targetWorldRect.max.y - viewportWorldRect.max.y;
            scrollRect.verticalNormalizedPosition += overflow * Time.unscaledDeltaTime
                * edgeScrollSpeed / Mathf.Max(viewport.rect.height, 1f);
        }

        scrollRect.verticalNormalizedPosition = Mathf.Clamp01(scrollRect.verticalNormalizedPosition);
    }

    /// <summary>
    /// 選択中のオブジェクトがScrollViewの表示範囲内に完全に収まっているかどうかを判定する
    /// </summary>
    private bool IsSelectedFullyVisible(GameObject selected)
    {
        if (selected == null || !selected.transform.IsChildOf(content))
        {
            return false;
        }

        var viewportWorldRect = GetWorldRect(viewport);
        var targetWorldRect = GetWorldRect(selected.GetComponent<RectTransform>());

        return targetWorldRect.min.y >= viewportWorldRect.min.y - edgeScrollPadding
            && targetWorldRect.max.y <= viewportWorldRect.max.y + edgeScrollPadding;
    }

    /// <summary>
    /// RectTransformのワールド座標での矩形を取得する
    /// </summary>
    private Rect GetWorldRect(RectTransform rectTransform)
    {
        var corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);
        return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
    }

    /// <summary>
    /// ターゲットの位置に合わせてScrollViewのスクロール位置を更新する
    /// </summary>
    private void UpdateTargetScrollPosition(RectTransform target)
    {
        if (target == null || content == null || viewport == null) return;

        var contentHeight = content.rect.height;
        var viewportHeight = viewport.rect.height;
        if (contentHeight <= viewportHeight)
        {
            targetVerticalPos = 1f;
            return;
        }

        // Content基準でのターゲットの上端・下端位置を算出
        var itemTop = -target.anchoredPosition.y + target.rect.height * (1f - target.pivot.y);
        var itemBottom = itemTop - target.rect.height;

        var currentTop = (1f - scrollRect.verticalNormalizedPosition) * (contentHeight - viewportHeight);
        var currentBottom = currentTop + viewportHeight;

        if (itemTop > currentTop)
        {
            currentTop = itemTop;
        }
        else if (itemBottom < currentBottom)
        {
            currentTop = itemBottom - viewportHeight;
        }

        var scrollableHeight = contentHeight - viewportHeight;
        targetVerticalPos = Mathf.Clamp01(1f - (currentTop / scrollableHeight));
    }
    
    /// <summary>
    /// ボタンがクリックされたときの処理
    /// </summary>
    private void OnButtonClick(int id)
    {
        selectedText.text = $"Button {id} clicked";
    }
    
}
