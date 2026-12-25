using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using HalaManopoly.Foundation;
using HalaManopoly.Accounts;
using HalaManopoly.Social;
using HalaManopoly.Rooms;
using HalaManopoly.UI;

namespace HalaManopoly
{
    /// <summary>
    /// Runtime lobby shell. The carousel and navigation are interactive; connected services are not simulated.
    /// </summary>
    public sealed class HalaLobbyBootstrap : MonoBehaviour
    {
        private GameObject canvasRoot;
        private RectTransform gamesView;
        private Text statusText;
        private HalaCurvedGameCarousel carousel;
        private Text sectionTitle;
        private HalaAccountScreen accountScreen;
        private HalaAccountProfile activeGuest;
        private readonly Color panel = HalaDesignTokens.SmokyBlack;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateLobby()
        {
            if (FindObjectOfType<HalaLobbyBootstrap>() != null) return;
            GameObject root = new GameObject("HALA_MANOPOLY_RUNTIME");
            DontDestroyOnLoad(root);
            root.AddComponent<HalaLobbyBootstrap>();
        }

        private void Start()
        {
            EnsureEventSystem();
            BuildLobby();
        }

        private static void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null) return;
            GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(es);
        }

        private void BuildLobby()
        {
            canvasRoot = new GameObject("HALA Lobby Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasRoot.transform.SetParent(transform, false);
            Canvas canvas = canvasRoot.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasRoot.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(HalaDesignTokens.ReferenceWidth, HalaDesignTokens.ReferenceHeight);
            scaler.matchWidthOrHeight = 0.5f;

            RectTransform background = MakePanel("Background", canvasRoot.transform, HalaDesignTokens.DeepCharcoal);
            Stretch(background);

            BuildTopBar(background);
            BuildGamesView(background);
            BuildBottomNavigation(background);
            BuildStatus(background);
        }

        private void BuildTopBar(Transform parent)
        {
            RectTransform top = MakePanel("TopBar", parent, panel);
            SetRect(top, 0.035f, 0.895f, 0.965f, 0.985f);

            CreateActionButton(top, "⚙", 0.000f, 0.125f, () => ShowStatus("الإعدادات ستُنفذ ضمن مرحلة الحساب والإعدادات."));
            CreateActionButton(top, "المتجر", 0.125f, 0.250f, () => ShowStatus("المتجر ينتظر ربط خدمة الاقتصاد والشراء."));
            CreateActionButton(top, "+💎", 0.250f, 0.375f, () => ShowStatus("شراء الجواهر غير متاح قبل ربط بوابة الدفع."));
            CreateActionButton(top, "جواهر", 0.375f, 0.500f, () => ShowStatus("رصيد الجواهر سيظهر بعد ربط الحساب."));
            CreateActionButton(top, "+🪙", 0.500f, 0.625f, () => ShowStatus("شراء الذهب غير متاح قبل ربط بوابة الدفع."));
            CreateActionButton(top, "ذهب", 0.625f, 0.750f, () => ShowStatus("رصيد الذهب سيظهر بعد ربط الحساب."));
            CreateActionButton(top, "الملف", 0.750f, 0.875f, OpenProfileOrAccount);
            CreateActionButton(top, "المستوى", 0.875f, 1.000f, () => ShowStatus("مستوى اللاعب سيظهر بعد ربط الحساب."));
        }

        private void OpenAccountScreen()
        {
            accountScreen = HalaAccountScreen.Open(canvasRoot.transform);
            accountScreen.OnGuestEntered = profile =>
            {
                activeGuest = profile;
                ShowStatus("دخلت كضيف — " + profile.PlayerId + " — جلسة مؤقتة");
            };
        }

        private void OpenProfileOrAccount()
        {
            if (activeGuest != null) OpenSocialHub(false);
            else OpenAccountScreen();
        }

        private void OpenSocialHub(bool friendsTab)
        {
            HalaSocialHubScreen.Open(canvasRoot.transform, activeGuest, friendsTab);
        }

        private void OpenRoomHub()
        {
            HalaRoomHubScreen.Open(canvasRoot.transform, activeGuest);
        }

        private void BuildGamesView(Transform parent)
        {
            gamesView = MakePanel("GamesView", parent, HalaDesignTokens.DeepCharcoal);
            SetRect(gamesView, 0.025f, 0.145f, 0.975f, 0.875f);

            Text heading = CreateText(gamesView, "اختر لعبتك", 37, HalaDesignTokens.WarmWhite, TextAnchor.MiddleCenter, true);
            SetRect(heading.rectTransform, 0.05f, 0.83f, 0.95f, 0.98f);

            Text hint = CreateText(gamesView, "اسحب يميناً أو يساراً للتنقل بين الألعاب", 20,
                HalaDesignTokens.SecondaryText, TextAnchor.MiddleCenter, false);
            SetRect(hint.rectTransform, 0.04f, 0.74f, 0.96f, 0.84f);

            RectTransform carouselArea = MakePanel("CurvedCarouselArea", gamesView, new Color(0, 0, 0, 0));
            SetRect(carouselArea, 0.015f, 0.27f, 0.985f, 0.75f);
            Image areaImage = carouselArea.GetComponent<Image>();
            areaImage.color = new Color(0, 0, 0, 0);
            carousel = carouselArea.gameObject.AddComponent<HalaCurvedGameCarousel>();
            carousel.OnGameSelected = OnGameSelected;
            carousel.OnGameConfirmed = OnGameConfirmed;
            carousel.Build(carouselArea);

            Button choose = CreateActionButton(gamesView, "متابعة اللعبة المختارة", 0.18f, 0.82f, () =>
            {
                if (carousel != null) carousel.ConfirmSelection();
            });
            SetRect(choose.GetComponent<RectTransform>(), 0.16f, 0.08f, 0.84f, 0.20f);

            sectionTitle = heading;
        }

        private void BuildBottomNavigation(Transform parent)
        {
            RectTransform bottom = MakePanel("BottomNavigation", parent, panel);
            SetRect(bottom, 0f, 0f, 1f, 0.105f);
            string[] labels = { "الألعاب", "الغرف", "الأصدقاء", "الأحداث" };
            for (int i = 0; i < labels.Length; i++)
            {
                int index = i;
                CreateActionButton(bottom, labels[i], i * 0.25f, (i + 1) * 0.25f, () => { if (index == 1) OpenRoomHub(); else if (index == 2) OpenSocialHub(true); else OpenSection(index); });
            }
        }

        private void BuildStatus(Transform parent)
        {
            statusText = CreateText(parent, "HALA MANOPOLY  •  ASHURIAN STUDIO", 18,
                HalaDesignTokens.MetallicGold, TextAnchor.MiddleCenter, false);
            SetRect(statusText.rectTransform, 0.04f, 0.108f, 0.96f, 0.14f);
        }

        private void OnGameSelected(HalaGameDefinition game)
        {
            if (game == null) return;
            ShowStatus("اللعبة المختارة: " + game.ArabicName + " — " + game.EnglishName);
        }

        private void OnGameConfirmed(HalaGameDefinition game)
        {
            if (game == null) return;
            if (game.Id == HalaGameId.Manopoly)
            {
                if (canvasRoot != null) canvasRoot.SetActive(false);
                ManopolyGamePrototype.Open();
                return;
            }
            ShowStatus("تم اختيار " + game.ArabicName + ". واجهة هذه اللعبة ومحرك قواعدها لم يُنفذا بعد.");
        }

        private void OpenSection(int index)
        {
            if (index == 0)
            {
                Transform old = canvasRoot.transform.Find("SectionPlaceholder");
                if (old != null) Destroy(old.gameObject);
                gamesView.gameObject.SetActive(true);
                sectionTitle.text = "اختر لعبتك";
                ShowStatus("قسم الألعاب");
                return;
            }

            gamesView.gameObject.SetActive(false);
            string[] names = { "الألعاب", "الغرف", "الأصدقاء", "الأحداث" };
            ShowStatus("قسم " + names[index] + " — سيتم بناء وظائفه وربطه بالخدمات في مرحلته، دون عرض بيانات وهمية.");
            if (sectionTitle != null) sectionTitle.text = names[index];
            ShowSectionPlaceholder(names[index]);
        }

        private void ShowSectionPlaceholder(string title)
        {
            Transform old = canvasRoot.transform.Find("SectionPlaceholder");
            if (old != null) Destroy(old.gameObject);
            RectTransform view = MakePanel("SectionPlaceholder", canvasRoot.transform, HalaDesignTokens.DeepCharcoal);
            SetRect(view, 0.05f, 0.18f, 0.95f, 0.86f);
            Text heading = CreateText(view, title, 40, HalaDesignTokens.MetallicGold, TextAnchor.MiddleCenter, true);
            SetRect(heading.rectTransform, 0.05f, 0.58f, 0.95f, 0.82f);
            Text detail = CreateText(view, "هذه الصفحة لم تُنفذ بعد. لن نعرض غرفاً أو حسابات أو أحداثاً وهمية.", 25,
                HalaDesignTokens.WarmWhite, TextAnchor.MiddleCenter, false);
            SetRect(detail.rectTransform, 0.08f, 0.30f, 0.92f, 0.60f);
            Button back = CreateActionButton(view, "العودة إلى الألعاب", 0.18f, 0.82f, () => OpenSection(0));
            SetRect(back.GetComponent<RectTransform>(), 0.18f, 0.12f, 0.82f, 0.27f);
        }

        private Button CreateActionButton(Transform parent, string label, float xMin, float xMax, UnityEngine.Events.UnityAction action)
        {
            GameObject go = new GameObject("Action_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            SetRect(rt, xMin, 0.08f, xMax, 0.92f);
            Image image = go.GetComponent<Image>();
            image.color = new Color32(48, 39, 32, 255);
            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);
            Text text = CreateText(go.transform, label, 19, HalaDesignTokens.WarmWhite, TextAnchor.MiddleCenter, true);
            Stretch(text.rectTransform);
            return button;
        }

        private void ShowStatus(string value)
        {
            if (statusText != null) statusText.text = value;
        }

        public void ShowLobby()
        {
            if (canvasRoot != null) canvasRoot.SetActive(true);
        }

        private static RectTransform MakePanel(string name, Transform parent, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            return go.GetComponent<RectTransform>();
        }

        private static Text CreateText(Transform parent, string value, int size, Color color, TextAnchor alignment, bool bold)
        {
            GameObject go = new GameObject("Text_" + value, typeof(RectTransform), typeof(Text));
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