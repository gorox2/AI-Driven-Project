using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CaveOfGold.Menu
{
    [RequireComponent(typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster))]
    public abstract class MenuView : MonoBehaviour
    {
        [SerializeField] private TMP_FontAsset heading, body;
        [SerializeField] private Texture compass;
        protected static readonly Color Ivory = new Color32(239, 230, 210, 255);
        protected static readonly Color Brass = new Color32(210, 163, 84, 255);
        protected static readonly Color Navy = new Color32(23, 37, 54, 225);

        protected void ConfigureCanvas()
        {
            var canvas = GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scale = GetComponent<CanvasScaler>();
            scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution = new Vector2(1920, 1080);
            scale.matchWidthOrHeight = 1;
        }

        protected static RectTransform Rect(Transform parent, string name, float x, float y, float width, float height)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = Vector2.one * .5f;
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }

        protected static Image Box(Transform parent, string name, Color color, float x, float y, float w, float h)
        {
            var image = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        protected static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = rect.anchoredPosition = Vector2.zero;
        }

        protected TextMeshProUGUI Label(Transform parent, string text, float x, float y, float w, float size,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center, bool regular = false)
        {
            var label = Rect(parent, text, x, y, w, size * 1.6f).gameObject.AddComponent<TextMeshProUGUI>();
            label.font = regular ? body : heading;
            label.fontSize = size;
            label.color = Ivory;
            label.alignment = alignment;
            label.text = text;
            label.raycastTarget = false;
            return label;
        }

        protected Button ActionButton(Transform parent, string title, float x, float y, Action action,
            float width = 440, bool left = false)
        {
            var hit = Box(parent, title, Color.clear, x, y, width, 68);
            hit.raycastTarget = true;
            var pointer = hit.gameObject.AddComponent<EventTrigger>();
            var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            pointer.triggers.Add(enter);
            var button = hit.gameObject.AddComponent<Button>();
            var select = new EventTrigger.Entry { eventID = EventTriggerType.Select };
            pointer.triggers.Add(select);
            select.callback.AddListener(_ => GameAudio.Interface("Select"));
            enter.callback.AddListener(_ =>
            {
                if (EventSystem.current.currentSelectedGameObject != button.gameObject)
                    GameAudio.Interface("Hover");
                Select(button);
            });
            var text = Label(hit.transform, title, left ? 32 : 0, 0, width - 64, 36,
                left ? TextAlignmentOptions.Left : TextAlignmentOptions.Center);
            float markerX = left ? -width / 2 + 25 : -text.preferredWidth / 2 - 36;
            var marker = Rect(hit.transform, "Compass", markerX, 0, 34, 34).gameObject.AddComponent<RawImage>();
            marker.texture = compass;
            marker.raycastTarget = false;
            marker.color = Color.clear;
            button.targetGraphic = text;
            var colors = button.colors;
            colors.highlightedColor = colors.selectedColor = colors.pressedColor = Brass;
            colors.normalColor = Ivory;
            button.colors = colors;
            button.onClick.AddListener(() =>
            {
                if (title != "Resume" && title != "Continue Playing" && title != "Back" && title != "Revert")
                    GameAudio.Interface("Confirm");
                action();
            });
            return button;
        }

        protected static void Highlight(Button button)
        {
            var marker = button.GetComponentInChildren<RawImage>();
            marker.color = EventSystem.current && EventSystem.current.currentSelectedGameObject == button.gameObject ? Brass : Color.clear;
        }

        protected static void Select(Selectable control)
        {
            EventSystem.current.SetSelectedGameObject(control.gameObject);
        }
    }
}
