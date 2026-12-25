using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using HalaManopoly.Foundation;

namespace HalaManopoly.UI
{
    /// <summary>
    /// Touch-driven four-game carousel arranged on an upward-open arc.
    /// Uses only the canonical product catalog; no game is added here implicitly.
    /// </summary>
    public sealed class HalaCurvedGameCarousel : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
    {
        public Action<HalaGameDefinition> OnGameSelected;
        public Action<HalaGameDefinition> OnGameConfirmed;
        private HalaGameDefinition[] games;
        private RectTransform[] cards;
        private Button[] buttons;
        private int selectedIndex;
        private float dragStartX;
        private float dragDeltaX;
        private RectTransform area;

        private const float HorizontalSpacing = 205f;
        private const float ArcDepth = 72f;

        public int SelectedIndex { get { return selectedIndex; } }

        public void Build(RectTransform parent)
        {
            area = parent;
            games = HalaProductDefinition.GetGames();
            cards = new RectTransform[games.Length];
            buttons = new Button[games.Length];

            for (int i = 0; i < games.Length; i++)
            {
                int captured = i;
                GameObject card = new GameObject("GameCard_" + games[i].EnglishName,
                    typeof(RectTransform), typeof(Image), typeof(Button));
                card.transform.SetParent(parent, false);
                cards[i] = card.GetComponent<RectTransform>();
                Image image = card.GetComponent<Image>();
                image.color = i == selectedIndex ? HalaDesignTokens.DarkBronze : HalaDesignTokens.SmokyBlack;
                buttons[i] = card.GetComponent<Button>();
                buttons[i].targetGraphic = image;
                buttons[i].onClick.AddListener(() => Select(captured, true));

                Text title = CreateText(card.transform, games[i].ArabicName, 31,
                    HalaDesignTokens.WarmWhite, TextAnchor.MiddleCenter, true);
                SetStretch(title.rectTransform, 0.04f, 0.42f, 0.92f, 0.86f);
                Text subtitle = CreateText(card.transform, games[i].EnglishName, 17,
                    HalaDesignTokens.MetallicGold, TextAnchor.MiddleCenter, true);
                SetStretch(subtitle.rectTransform, 0.04f, 0.19f, 0.92f, 0.46f);
                Text action = CreateText(card.transform, "اختيار اللعبة", 15,
                    HalaDesignTokens.SecondaryText, TextAnchor.MiddleCenter, false);
                SetStretch(action.rectTransform, 0.04f, 0.04f, 0.92f, 0.20f);
            }

            Select(0, false);
            LayoutCards();
        }

        private void Update()
        {
            if (area == null || cards == null) return;
            if (Mathf.Abs(dragDeltaX) > 0.01f)
            {
                float step = Mathf.Sign(dragDeltaX);
                if (Mathf.Abs(dragDeltaX) > 65f)
                {
                    Select(selectedIndex + (step < 0 ? 1 : -1), true);
                    dragDeltaX = 0f;
                }
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            dragStartX = eventData.position.x;
            dragDeltaX = 0f;
        }

        public void OnDrag(PointerEventData eventData)
        {
            dragDeltaX = eventData.position.x - dragStartX;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (Mathf.Abs(dragDeltaX) > 45f)
                Select(selectedIndex + (dragDeltaX < 0f ? 1 : -1), true);
            dragDeltaX = 0f;
        }

        public void Select(int index, bool notify)
        {
            if (games == null || games.Length == 0) return;
            selectedIndex = (index % games.Length + games.Length) % games.Length;
            LayoutCards();
            if (notify && OnGameSelected != null) OnGameSelected(games[selectedIndex]);
        }

        public void ConfirmSelection()
        {
            if (games != null && OnGameConfirmed != null)
                OnGameConfirmed(games[selectedIndex]);
        }

        private void LayoutCards()
        {
            if (cards == null || area == null) return;
            float width = area.rect.width;
            float usable = Mathf.Max(250f, width - 30f);
            float spacing = Mathf.Min(HorizontalSpacing, usable * 0.43f);
            for (int i = 0; i < cards.Length; i++)
            {
                int offset = i - selectedIndex;
                if (offset > cards.Length / 2) offset -= cards.Length;
                if (offset < -cards.Length / 2) offset += cards.Length;

                float normalized = offset / 1.5f;
                float x = offset * spacing;
                float y = -ArcDepth * normalized * normalized + 20f;
                float scale = offset == 0 ? 1f : 0.78f;
                cards[i].anchorMin = new Vector2(0.5f, 0.5f);
                cards[i].anchorMax = new Vector2(0.5f, 0.5f);
                cards[i].pivot = new Vector2(0.5f, 0.5f);
                cards[i].sizeDelta = new Vector2(usable * (offset == 0 ? 0.66f : 0.48f), 250f);
                cards[i].anchoredPosition = new Vector2(x, y);
                cards[i].localScale = Vector3.one * scale;
                cards[i].SetSiblingIndex(offset == 0 ? cards.Length - 1 : i);
                Image image = cards[i].GetComponent<Image>();
                image.color = offset == 0 ? HalaDesignTokens.DarkBronze : HalaDesignTokens.SmokyBlack;
                image.raycastTarget = true;
                CanvasGroup group = cards[i].GetComponent<CanvasGroup>();
                if (group == null) group = cards[i].gameObject.AddComponent<CanvasGroup>();
                group.alpha = offset == 0 ? 1f : 0.78f;
            }
        }

        private static Text CreateText(Transform parent, string value, int size, Color color, TextAnchor alignment, bool bold)
        {
            GameObject go = new GameObject("Label", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            Text text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.text = value;
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.raycastTarget = false;
            return text;
        }

        private static void SetStretch(RectTransform rt, float xMin, float yMin, float xMax, float yMax)
        {
            rt.anchorMin = new Vector2(xMin, yMin);
            rt.anchorMax = new Vector2(xMax, yMax);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}