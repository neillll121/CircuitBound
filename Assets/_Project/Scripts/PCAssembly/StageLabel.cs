using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CircuitBound.PCAssembly
{
    // A name tag on the screen that follows a 3D part.
    public class StageLabel : MonoBehaviour
    {
        private static readonly Vector2 Padding = new Vector2(16f, 6f);

        private RectTransform rect;
        private TMP_Text label;
        private Image background;

        // Stays true while the tag is hidden only because its part is outside the stage.
        public bool IsShown { get; private set; }

        // Copies the style of a text that is already on the stage. A clear back color means no background.
        // The pivot is the side of the tag that touches the 3D part.
        public static StageLabel Create(TMP_Text style, float fontSize, Color backColor, Vector2 pivot)
        {
            GameObject item = new GameObject("Label", typeof(RectTransform));
            StageLabel tag = item.AddComponent<StageLabel>();
            tag.rect = (RectTransform)item.transform;
            tag.rect.SetParent(style.transform.parent, false);
            tag.rect.anchorMin = tag.rect.anchorMax = new Vector2(0.5f, 0.5f);
            tag.rect.pivot = pivot;

            // Keeps white text readable on top of the camera picture.
            tag.background = item.AddComponent<Image>();
            tag.background.color = backColor;
            tag.background.raycastTarget = false;

            tag.label = Instantiate(style, tag.rect);
            tag.label.name = "Text";
            tag.label.fontSize = fontSize;
            tag.label.textWrappingMode = TextWrappingModes.NoWrap;
            tag.label.alignment = pivot.x > 0.9f ? TextAlignmentOptions.Right : TextAlignmentOptions.Center;
            RectTransform textRect = tag.label.rectTransform;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = textRect.offsetMax = Vector2.zero;

            item.SetActive(false);
            return tag;
        }

        public void SetText(string text)
        {
            label.text = text;
            name = "Label " + text;
            background.enabled = background.color.a > 0f && text.Length > 0;
            rect.sizeDelta = label.GetPreferredValues(text) + (background.enabled ? Padding : Vector2.zero);
        }

        public void Show(bool show)
        {
            IsShown = show;
            if (!show) gameObject.SetActive(false);
        }

        // Moves the tag to a point of the 3D scene. It hides while that point is outside the stage.
        public void Follow(Vector3 worldPoint, Camera view, PCStage stage, bool stageVisible)
        {
            Vector3 point = view.WorldToScreenPoint(worldPoint);
            bool inside = RectTransformUtility.RectangleContainsScreenPoint((RectTransform)stage.transform, point);
            gameObject.SetActive(IsShown && stageVisible && point.z > 0f && inside);
            rect.position = new Vector3(point.x, point.y, 0f);
        }
    }
}
