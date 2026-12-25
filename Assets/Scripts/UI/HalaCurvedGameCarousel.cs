using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using HalaManopoly.Foundation;

namespace HalaManopoly.UI
{
    /// <summary>Figma-inspired circular game selector with real procedural game-symbol sprites.</summary>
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
        private const float HorizontalSpacing = 245f;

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
                GameObject card = new GameObject("CircularGame_" + games[i].EnglishName,
                    typeof(RectTransform), typeof(Image), typeof(Button), typeof(CanvasGroup));
                card.transform.SetParent(parent, false);
                cards[i] = card.GetComponent<RectTransform>();
                Image plate = card.GetComponent<Image>();
                plate.sprite = HalaGameIconFactory.CirclePlate();
                plate.type = Image.Type.Simple;
                plate.preserveAspect = true;
                plate.color = HalaDesignTokens.DarkBronze;
                buttons[i] = card.GetComponent<Button>();
                buttons[i].targetGraphic = plate;
                buttons[i].onClick.AddListener(() => Select(captured, true));

                GameObject iconGo = new GameObject("GameArtwork", typeof(RectTransform), typeof(Image));
                iconGo.transform.SetParent(card.transform, false);
                RectTransform iconRect = iconGo.GetComponent<RectTransform>();
                iconRect.anchorMin = new Vector2(.13f,.22f);
                iconRect.anchorMax = new Vector2(.87f,.88f);
                iconRect.offsetMin = Vector2.zero; iconRect.offsetMax = Vector2.zero;
                Image icon = iconGo.GetComponent<Image>();
                icon.sprite = HalaGameIconFactory.Create(games[i].Id);
                icon.preserveAspect = true;
                icon.raycastTarget = false;

                Text title = CreateText(card.transform, games[i].ArabicName, 28,
                    HalaDesignTokens.WarmWhite, TextAnchor.MiddleCenter, true);
                SetStretch(title.rectTransform, .04f, .02f, .96f, .24f);
            }
            Select(0, false);
            LayoutCards();
        }

        public void OnBeginDrag(PointerEventData eventData) { dragStartX = eventData.position.x; dragDeltaX = 0f; }
        public void OnDrag(PointerEventData eventData) { dragDeltaX = eventData.position.x - dragStartX; }
        public void OnEndDrag(PointerEventData eventData)
        {
            if (Mathf.Abs(dragDeltaX) > 45f) Select(selectedIndex + (dragDeltaX < 0f ? 1 : -1), true);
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
            if (games != null && OnGameConfirmed != null) OnGameConfirmed(games[selectedIndex]);
        }

        private void LayoutCards()
        {
            if (cards == null || area == null) return;
            float usable = Mathf.Max(260f, area.rect.width - 20f);
            float spacing = Mathf.Min(HorizontalSpacing, usable * .34f);
            for (int i = 0; i < cards.Length; i++)
            {
                int offset = i - selectedIndex;
                if (offset > cards.Length / 2) offset -= cards.Length;
                if (offset < -cards.Length / 2) offset += cards.Length;
                float size = offset == 0 ? Mathf.Min(310f, usable * .60f) : Mathf.Min(220f, usable * .43f);
                float x = offset * spacing;
                float y = -Mathf.Abs(offset) * 34f;
                cards[i].anchorMin = cards[i].anchorMax = new Vector2(.5f,.5f);
                cards[i].pivot = new Vector2(.5f,.5f);
                cards[i].sizeDelta = new Vector2(size,size);
                cards[i].anchoredPosition = new Vector2(x,y);
                cards[i].localScale = Vector3.one * (offset == 0 ? 1f : .84f);
                cards[i].SetSiblingIndex(offset == 0 ? cards.Length - 1 : i);
                cards[i].GetComponent<CanvasGroup>().alpha = offset == 0 ? 1f : .72f;
                cards[i].GetComponent<Image>().color = offset == 0 ? Color.white : new Color(.62f,.62f,.62f,1f);
            }
        }

        private static Text CreateText(Transform parent, string value, int size, Color color, TextAnchor alignment, bool bold)
        {
            GameObject go = new GameObject("Label", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            Text text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.text = value; text.fontSize = size; text.color = color;
            text.alignment = alignment; text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate; text.raycastTarget = false;
            return text;
        }

        private static void SetStretch(RectTransform rt, float xMin, float yMin, float xMax, float yMax)
        {
            rt.anchorMin = new Vector2(xMin,yMin); rt.anchorMax = new Vector2(xMax,yMax);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }
    }
}