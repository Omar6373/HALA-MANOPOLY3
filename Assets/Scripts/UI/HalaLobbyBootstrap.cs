using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

namespace HalaManopoly
{
    /// <summary>
    /// Phase 1 playable shell: responsive Arabic-first lobby with working navigation feedback.
    /// This is a front-end foundation; online services and board-game rules are not implemented here.
    /// </summary>
    public sealed class HalaLobbyBootstrap : MonoBehaviour
    {
        private static readonly Color Background = new Color32(13, 13, 14, 255);
        private static readonly Color Panel = new Color32(27, 25, 23, 255);
        private static readonly Color Orange = new Color32(190, 103, 48, 255);
        private static readonly Color Gold = new Color32(210, 176, 112, 255);
        private static readonly Color WarmWhite = new Color32(242, 235, 222, 255);

        private Text statusText;
        private GameObject lobbyCanvas;
        private readonly List<Button> navButtons = new List<Button>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateLobby()
        {
            if (FindObjectOfType<HalaLobbyBootstrap>() != null) return;
            var root = new GameObject("HALA_MANOPOLY_RUNTIME");
            DontDestroyOnLoad(root);
            root.AddComponent<HalaLobbyBootstrap>();
        }

        private void Start()
        {
            EnsureEventSystem();
            BuildUI();
        }

        private static void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null) return;
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(es);
        }

        private void BuildUI()
        {
            var canvasObject = new GameObject("HALA Lobby Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            lobbyCanvas = canvasObject;
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1080, 1920);
            canvasObject.GetComponent<CanvasScaler>().matchWidthOrHeight = 0.5f;

            var bg = PanelRect("Background", canvasObject.transform, Background);
            Stretch(bg);

            var header = PanelRect("Header", bg, Panel);
            SetRect(header, 0, 0.86f, 1, 1);
            AddText(header, "HALA MANOPOLY", 42, Gold, TextAnchor.MiddleCenter, FontStyle.Bold);

            var balances = PanelRect("Balances", bg, new Color32(20, 19, 18, 255));
            SetRect(balances, 0.06f, 0.79f, 0.94f, 0.85f);
            AddText(balances, "💎 0                         🪙 0", 30, WarmWhite, TextAnchor.MiddleCenter, FontStyle.Bold);

            var welcome = PanelRect("Welcome", bg, Background);
            SetRect(welcome, 0.06f, 0.70f, 0.94f, 0.77f);
            AddText(welcome, "مرحباً بك في هلا مانوبولي", 38, WarmWhite, TextAnchor.MiddleCenter, FontStyle.Bold);

            var gamesTitle = PanelRect("GamesTitle", bg, Background);
            SetRect(gamesTitle, 0.06f, 0.62f, 0.94f, 0.69f);
            AddText(gamesTitle, "اختر لعبتك", 34, Gold, TextAnchor.MiddleCenter, FontStyle.Bold);

            CreateGameCard(bg, "مانوبولي", "MANOPOLY", 0.53f, Orange);
            CreateGameCard(bg, "دومينو", "DOMINO", 0.40f, Panel);
            CreateGameCard(bg, "شطرنج", "CHESS", 0.27f, Panel);
            CreateGameCard(bg, "طاولي", "TABLE", 0.14f, Panel);

            var footer = PanelRect("BottomNavigation", bg, Panel);
            SetRect(footer, 0, 0, 1, 0.09f);
            CreateNavButton(footer, "الألعاب", 0);
            CreateNavButton(footer, "الغرف", 1);
            CreateNavButton(footer, "الأصدقاء", 2);
            CreateNavButton(footer, "الأحداث", 3);

            statusText = AddText(bg, "الإصدار التجريبي — اختر لعبة للمتابعة", 23, Gold, TextAnchor.MiddleCenter, FontStyle.Normal);
            SetRect(statusText.rectTransform, 0.04f, 0.095f, 0.96f, 0.13f);
        }

        private void CreateGameCard(Transform parent, string arabic, string english, float y, Color accent)
        {
            var card = PanelRect(english + " Card", parent, accent);
            SetRect(card, 0.08f, y, 0.92f, y + 0.115f);
            var button = card.gameObject.AddComponent<Button>();
            button.targetGraphic = card.GetComponent<Image>();
            button.onClick.AddListener(() =>
            {
                if (english == "MANOPOLY")
                {
                    if (lobbyCanvas != null) lobbyCanvas.SetActive(false);
                    ManopolyGamePrototype.Open();
                }
                else ShowStatus("قسم " + arabic + " قيد التطوير وسيضاف في تحديث لاحق.");
            });
            var label = AddText(card, arabic + "   •   " + english, 34, WarmWhite, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(label.rectTransform);
        }

        private void CreateNavButton(Transform parent, string label, int index)
        {
            var go = new GameObject("Nav " + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(index * 0.25f, 0);
            rt.anchorMax = new Vector2((index + 1) * 0.25f, 1);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = Panel;
            var text = AddText(go.transform, label, 24, WarmWhite, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(text.rectTransform);
            var button = go.GetComponent<Button>();
            button.onClick.AddListener(() => ShowStatus("تم اختيار: " + label));
            navButtons.Add(button);
        }

        public void ShowLobby()
        {
            if (lobbyCanvas != null) lobbyCanvas.SetActive(true);
        }

        private void ShowStatus(string message)
        {
            if (statusText != null) statusText.text = message;
        }

        private static RectTransform PanelRect(string name, Transform parent, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            return go.GetComponent<RectTransform>();
        }

        private static Text AddText(Transform parent, string value, int size, Color color, TextAnchor anchor, FontStyle style)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = size;
            text.color = color;
            text.alignment = anchor;
            text.fontStyle = style;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void SetRect(RectTransform rt, float xMin, float yMin, float xMax, float yMax)
        {
            rt.anchorMin = new Vector2(xMin, yMin);
            rt.anchorMax = new Vector2(xMax, yMax);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}