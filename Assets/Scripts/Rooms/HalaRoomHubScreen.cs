using UnityEngine;
using UnityEngine.UI;
using HalaManopoly.Foundation;
using HalaManopoly.Accounts;

namespace HalaManopoly.Rooms
{
    /// <summary>Voice room discovery and creation shell. Room data is never fabricated client-side.</summary>
    public sealed class HalaRoomHubScreen : MonoBehaviour
    {
        private GameObject panel;
        private RectTransform content;
        private Text status;
        private InputField search;
        private InputField roomName;
        private InputField roomPassword;
        private InputField roomDescription;
        private InputField roomRules;
        private InputField roomTags;
        private Dropdown category;
        private Dropdown language;
        private Dropdown visibility;
        private Toggle friendsOnly;
        private HalaRoomTab activeTab;
        private HalaRoomCategory? categoryFilter;
        private HalaRoomLanguage? languageFilter;
        private readonly IHalaRoomService service = new HalaRoomServiceUnavailable();
        private HalaAccountProfile account;

        public static HalaRoomHubScreen Open(Transform parent, HalaAccountProfile profile)
        {
            HalaRoomHubScreen existing = FindObjectOfType<HalaRoomHubScreen>();
            if (existing != null)
            {
                existing.account = profile;
                existing.panel.SetActive(true);
                existing.ShowTab(HalaRoomTab.Discover);
                return existing;
            }
            GameObject go = new GameObject("HALA Room Hub");
            go.transform.SetParent(parent, false);
            HalaRoomHubScreen screen = go.AddComponent<HalaRoomHubScreen>();
            screen.account = profile;
            screen.Build();
            screen.ShowTab(HalaRoomTab.Discover);
            return screen;
        }

        private void Build()
        {
            panel = new GameObject("RoomOverlay", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(transform, false);
            Stretch(panel.GetComponent<RectTransform>());
            panel.GetComponent<Image>().color = new Color32(14, 14, 15, 252);
            Text title = MakeText(panel.transform, "الغرف الصوتية", 34, HalaDesignTokens.MetallicGold);
            Place(title.rectTransform, 0.04f, 0.91f, 0.96f, 0.98f);

            string[] tabs = { "اكتشف", "الرائجة", "مقترحة", "غرفتي", "الوكلاء" };
            for (int i = 0; i < tabs.Length; i++)
            {
                int index = i;
                MakeButton(panel.transform, tabs[i], i * 0.20f, (i + 1) * 0.20f, 0.84f, 0.91f, () => ShowTab((HalaRoomTab)index));
            }

            search = MakeInput(panel.transform, "ابحث باسم الغرفة أو Room ID أو Owner ID");
            Place(search.GetComponent<RectTransform>(), 0.04f, 0.77f, 0.96f, 0.83f);
            MakeButton(panel.transform, "بحث", 0.78f, 0.96f, 0.71f, 0.765f, Search);

            friendsOnly = MakeToggle(panel.transform, "أصدقائي داخل الغرفة فقط");
            Place(friendsOnly.GetComponent<RectTransform>(), 0.52f, 0.71f, 0.96f, 0.76f);
            category = MakeDropdown(panel.transform, new[] { "كل التصنيفات", "دردشة عامة", "ألعاب", "التعارف", "مسابقات", "محادثات", "ترفيه" });
            Place(category.GetComponent<RectTransform>(), 0.04f, 0.71f, 0.48f, 0.765f);
            category.onValueChanged.AddListener(v => categoryFilter = v == 0 ? (HalaRoomCategory?)null : (HalaRoomCategory)(v - 1));
            language = MakeDropdown(panel.transform, new[] { "كل اللغات", "العربية", "English", "کوردی" });
            Place(language.GetComponent<RectTransform>(), 0.04f, 0.645f, 0.48f, 0.70f);
            language.onValueChanged.AddListener(v => languageFilter = v == 0 ? (HalaRoomLanguage?)null : (HalaRoomLanguage)(v - 1));

            content = MakePanel("RoomResults", panel.transform, new Color32(24, 23, 22, 255));
            Place(content, 0.04f, 0.18f, 0.96f, 0.625f);

            status = MakeText(panel.transform, "", 18, HalaDesignTokens.WarmWhite);
            Place(status.rectTransform, 0.04f, 0.115f, 0.96f, 0.17f);
            MakeButton(panel.transform, "إنشاء غرفة", 0.28f, 0.72f, 0.045f, 0.105f, ShowCreateForm);
            MakeButton(panel.transform, "إغلاق", 0.02f, 0.22f, 0.045f, 0.105f, () => panel.SetActive(false));
        }

        private void ShowTab(HalaRoomTab tab)
        {
            activeTab = tab;
            ClearContent();
            if (tab == HalaRoomTab.MyRoom)
            {
                if (!RequireAccount()) return;
                status.text = "جارٍ تحميل غرفتك...";
                service.GetMyRoom(HandleResult);
                return;
            }
            if (tab == HalaRoomTab.Agents)
            {
                if (!RequireAccount()) return;
                status.text = "جارٍ تحميل الوكلاء...";
                service.GetAgents(HandleResult);
                return;
            }
            LoadRooms();
        }

        private void Search()
        {
            if (search == null || string.IsNullOrWhiteSpace(search.text))
            {
                status.text = "أدخل اسم الغرفة أو رقم الغرفة أو رقم المالك.";
                return;
            }
            LoadRooms();
        }

        private void LoadRooms()
        {
            if (!RequireAccount()) return;
            status.text = "جارٍ طلب الغرف من الخادم...";
            service.SearchRooms(new HalaRoomSearchRequest
            {
                Query = search == null ? "" : search.text.Trim(),
                Tab = activeTab,
                Category = categoryFilter,
                Language = languageFilter,
                FriendsOnly = friendsOnly != null && friendsOnly.isOn,
                Limit = HalaRoomRules.DefaultSearchLimit
            }, HandleResult);
        }

        private bool RequireAccount()
        {
            if (account != null && !account.IsGuest) return true;
            status.text = "تحتاج إلى حساب مسجل للاتصال بخدمة الغرف.";
            return false;
        }

        private void HandleResult(HalaRoomResult result)
        {
            ClearContent();
            if (result == null || !result.Success)
            {
                status.text = result == null ? "تعذر الاتصال بالخادم." : result.UserMessage;
                return;
            }
            if (result.Room != null) RenderRoom(result.Room);
            if (result.Rooms != null)
                for (int i = 0; i < result.Rooms.Length && i < 8; i++) RenderRoom(result.Rooms[i]);
            status.text = "تم تحميل بيانات الغرف من الخادم.";
        }

        private void RenderRoom(HalaRoomSummary room)
        {
            if (room == null) return;
            float y = 0.88f - content.childCount * 0.105f;
            Text line = MakeText(content, room.Name + "\n" + "ID: " + room.RoomId + "  •  المالك: " + room.OwnerPlayerId +
                "\n" + HalaRoomRules.CategoryLabel(room.Category) + "  •  " + HalaRoomRules.LanguageLabel(room.Language) +
                "  •  " + room.MemberCount + "/" + room.Capacity + " عضو" +
                "\n" + "مقاعد المايك: " + room.OccupiedMicrophoneSeats + "/" + room.MicrophoneSeatCount +
                "  •  المستوى " + room.RoomLevel, 16, HalaDesignTokens.WarmWhite);
            Place(line.rectTransform, 0.03f, y - 0.09f, 0.97f, y);
            HalaRoomSummary captured = room;
            if (room.Membership == HalaRoomMembershipState.Member || room.Membership == HalaRoomMembershipState.Owner ||
                room.Membership == HalaRoomMembershipState.CoOwner || room.Membership == HalaRoomMembershipState.Moderator)
                MakeButton(content, "فتح", 0.78f, 0.96f, y - 0.095f, y - 0.045f, () => Join(captured));
            else
                MakeButton(content, "انضمام", 0.78f, 0.96f, y - 0.095f, y - 0.045f, () => Join(captured));
        }

        private void Join(HalaRoomSummary room)
        {
            if (room == null) return;
            service.JoinRoom(new HalaRoomActionRequest { RoomId = room.RoomId }, result =>
            {
                status.text = result == null ? "تعذر الاتصال." : result.UserMessage;
                if (result != null && result.Success)
                    HalaRoomInteriorScreen.Open(transform.parent, room.RoomId);
            });
        }

        private void ShowCreateForm()
        {
            if (!RequireAccount()) return;
            ClearContent();
            Text heading = MakeText(content, "إنشاء غرفتك المجانية", 25, HalaDesignTokens.MetallicGold);
            Place(heading.rectTransform, 0.05f, 0.88f, 0.95f, 0.98f);

            roomName = AddFormInput("اسم الغرفة", 0.76f, 0.86f);
            roomPassword = AddFormInput("كلمة المرور (للخاصة فقط)", 0.64f, 0.74f);
            roomDescription = AddFormInput("وصف الغرفة", 0.52f, 0.62f);
            roomRules = AddFormInput("قوانين الغرفة — حد 1000 حرف", 0.40f, 0.50f);
            roomTags = AddFormInput("الوسوم — حد 500 حرف", 0.28f, 0.38f);
            category = MakeDropdown(content, new[] { "دردشة عامة", "ألعاب", "التعارف", "مسابقات", "محادثات", "ترفيه" });
            Place(category.GetComponent<RectTransform>(), 0.52f, 0.17f, 0.96f, 0.25f);
            language = MakeDropdown(content, new[] { "العربية", "English", "کوردی" });
            Place(language.GetComponent<RectTransform>(), 0.04f, 0.17f, 0.48f, 0.25f);
            visibility = MakeDropdown(content, new[] { "عامة", "خاصة" });
            Place(visibility.GetComponent<RectTransform>(), 0.52f, 0.06f, 0.96f, 0.14f);
            MakeButton(content, "إنشاء", 0.04f, 0.48f, 0.06f, 0.14f, Create);
            status.text = "كل لاعب يملك غرفة مجانية واحدة فقط؛ Room ID يساوي Owner ID ويُثبته الخادم.";
        }

        private InputField AddFormInput(string hint, float y0, float y1)
        {
            InputField field = MakeInput(content, hint);
            Place(field.GetComponent<RectTransform>(), 0.04f, y0, 0.96f, y1);
            return field;
        }

        private void Create()
        {
            HalaRoomCreateRequest request = new HalaRoomCreateRequest
            {
                Name = roomName == null ? "" : roomName.text.Trim(),
                Password = roomPassword == null ? "" : roomPassword.text,
                Description = roomDescription == null ? "" : roomDescription.text,
                Rules = roomRules == null ? "" : roomRules.text,
                Tags = roomTags == null ? "" : roomTags.text,
                Category = category == null ? HalaRoomCategory.GeneralChat : (HalaRoomCategory)category.value,
                Language = language == null ? HalaRoomLanguage.Arabic : (HalaRoomLanguage)language.value,
                Visibility = visibility != null && visibility.value == 1 ? HalaRoomVisibility.Private : HalaRoomVisibility.Public
            };
            if (!HalaRoomRules.ValidateCreateRequest(request, out string error))
            {
                status.text = error;
                return;
            }
            status.text = "جارٍ إرسال طلب إنشاء الغرفة إلى الخادم...";
            service.CreateRoom(request, HandleResult);
        }

        private void ClearContent()
        {
            for (int i = content.childCount - 1; i >= 0; i--) Destroy(content.GetChild(i).gameObject);
        }

        private static RectTransform MakePanel(string name, Transform parent, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            return go.GetComponent<RectTransform>();
        }

        private static InputField MakeInput(Transform parent, string hint)
        {
            GameObject go = new GameObject("RoomInput", typeof(RectTransform), typeof(Image), typeof(InputField));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = new Color32(45, 40, 35, 255);
            InputField input = go.GetComponent<InputField>();
            Text value = MakeText(go.transform, "", 17, HalaDesignTokens.WarmWhite);
            Text placeholder = MakeText(go.transform, hint, 16, HalaDesignTokens.SecondaryText);
            Place(value.rectTransform, 0.03f, 0.05f, 0.97f, 0.95f);
            Place(placeholder.rectTransform, 0.03f, 0.05f, 0.97f, 0.95f);
            input.textComponent = value;
            input.placeholder = placeholder;
            input.targetGraphic = go.GetComponent<Image>();
            return input;
        }

        private static Dropdown MakeDropdown(Transform parent, string[] options)
        {
            GameObject go = new GameObject("Dropdown", typeof(RectTransform), typeof(Image), typeof(Dropdown));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = new Color32(62, 43, 30, 255);
            Dropdown dropdown = go.GetComponent<Dropdown>();
            Text label = MakeText(go.transform, options[0], 16, HalaDesignTokens.WarmWhite);
            Stretch(label.rectTransform);
            dropdown.captionText = label;
            dropdown.options.Clear();
            foreach (string option in options) dropdown.options.Add(new Dropdown.OptionData(option));
            dropdown.targetGraphic = go.GetComponent<Image>();

            GameObject template = new GameObject("Template", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            template.transform.SetParent(go.transform, false);
            RectTransform templateRect = template.GetComponent<RectTransform>();
            templateRect.anchorMin = new Vector2(0f, 0f);
            templateRect.anchorMax = new Vector2(1f, 0f);
            templateRect.pivot = new Vector2(0.5f, 1f);
            templateRect.sizeDelta = new Vector2(0f, 180f);
            template.GetComponent<Image>().color = new Color32(34, 31, 28, 255);

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            viewport.transform.SetParent(template.transform, false);
            RectTransform viewportRect = viewport.GetComponent<RectTransform>();
            Stretch(viewportRect);
            viewport.GetComponent<Image>().color = Color.white;
            viewport.GetComponent<Mask>().showMaskGraphic = false;

            GameObject itemContent = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            itemContent.transform.SetParent(viewport.transform, false);
            RectTransform itemRect = itemContent.GetComponent<RectTransform>();
            itemRect.anchorMin = new Vector2(0f, 1f);
            itemRect.anchorMax = new Vector2(1f, 1f);
            itemRect.pivot = new Vector2(0.5f, 1f);
            itemRect.sizeDelta = new Vector2(0f, 0f);
            VerticalLayoutGroup layout = itemContent.GetComponent<VerticalLayoutGroup>();
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            itemContent.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            GameObject item = new GameObject("Item", typeof(RectTransform), typeof(Toggle), typeof(Image), typeof(LayoutElement));
            item.transform.SetParent(itemContent.transform, false);
            item.GetComponent<LayoutElement>().preferredHeight = 42f;
            item.GetComponent<Image>().color = new Color32(48, 42, 36, 255);
            Toggle itemToggle = item.GetComponent<Toggle>();
            itemToggle.targetGraphic = item.GetComponent<Image>();
            Text itemLabel = MakeText(item.transform, "Option", 16, HalaDesignTokens.WarmWhite);
            Stretch(itemLabel.rectTransform);
            itemToggle.graphic = itemLabel;

            ScrollRect scroll = template.GetComponent<ScrollRect>();
            scroll.viewport = viewportRect;
            scroll.content = itemRect;
            scroll.horizontal = false;
            scroll.vertical = true;
            dropdown.template = templateRect;
            dropdown.itemText = itemLabel;
            template.SetActive(false);
            return dropdown;
        }

        private static Toggle MakeToggle(Transform parent, string label)
        {
            GameObject go = new GameObject("Toggle", typeof(RectTransform), typeof(Image), typeof(Toggle));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = new Color32(54, 44, 35, 255);
            Toggle toggle = go.GetComponent<Toggle>();
            toggle.targetGraphic = go.GetComponent<Image>();
            Text text = MakeText(go.transform, label, 15, HalaDesignTokens.WarmWhite);
            Stretch(text.rectTransform);
            toggle.graphic = text;
            return toggle;
        }

        private static Button MakeButton(Transform parent, string label, float x0, float x1, float y0, float y1, UnityEngine.Events.UnityAction action)
        {
            GameObject go = new GameObject("Button_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            Place(go.GetComponent<RectTransform>(), x0, y0, x1, y1);
            go.GetComponent<Image>().color = new Color32(76, 48, 31, 255);
            Button button = go.GetComponent<Button>();
            button.targetGraphic = go.GetComponent<Image>();
            button.onClick.AddListener(action);
            Text text = MakeText(go.transform, label, 16, HalaDesignTokens.WarmWhite);
            Stretch(text.rectTransform);
            return button;
        }

        private static Text MakeText(Transform parent, string value, int size, Color color)
        {
            GameObject go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            Text text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.text = value;
            text.fontSize = size;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.raycastTarget = false;
            return text;
        }

        private static void Place(RectTransform rt, float x0, float y0, float x1, float y1)
        {
            rt.anchorMin = new Vector2(x0, y0);
            rt.anchorMax = new Vector2(x1, y1);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}