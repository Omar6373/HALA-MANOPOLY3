using UnityEngine;
using UnityEngine.UI;
using HalaManopoly.Foundation;
using HalaManopoly.Accounts;

namespace HalaManopoly.Social
{
    /// <summary>Profile and friends hub. All lists are server-fed; unavailable service never fabricates entries.</summary>
    public sealed class HalaSocialHubScreen : MonoBehaviour
    {
        private enum Tab { Profile, Friends, Requests, Search }
        private Tab activeTab;
        private GameObject panel;
        private RectTransform contentRoot;
        private Text status;
        private InputField searchInput;
        private readonly IHalaSocialService social = new HalaSocialServiceUnavailable();
        private HalaAccountProfile account;
        private HalaPublicPlayer[] friendRows;
        private HalaFriendRequest[] incomingRows;
        private HalaFriendRequest[] outgoingRows;

        public static HalaSocialHubScreen Open(Transform parent, HalaAccountProfile profile, bool openFriends)
        {
            HalaSocialHubScreen existing = FindObjectOfType<HalaSocialHubScreen>();
            if (existing != null)
            {
                existing.account = profile;
                existing.panel.SetActive(true);
                existing.Show(openFriends ? Tab.Friends : Tab.Profile);
                return existing;
            }

            GameObject go = new GameObject("HALA Social Hub");
            go.transform.SetParent(parent, false);
            HalaSocialHubScreen screen = go.AddComponent<HalaSocialHubScreen>();
            screen.account = profile;
            screen.Build();
            screen.Show(openFriends ? Tab.Friends : Tab.Profile);
            return screen;
        }

        private void Build()
        {
            panel = new GameObject("SocialOverlay", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(transform, false);
            RectTransform root = panel.GetComponent<RectTransform>();
            Stretch(root);
            panel.GetComponent<Image>().color = new Color32(15, 15, 16, 250);

            Text title = MakeText(panel.transform, "الملف الشخصي والأصدقاء", 34, HalaDesignTokens.MetallicGold);
            Place(title.rectTransform, 0.05f, 0.88f, 0.95f, 0.97f);

            string[] labels = { "ملفي", "الأصدقاء", "الطلبات", "البحث" };
            for (int i = 0; i < labels.Length; i++)
            {
                int tab = i;
                Button b = MakeButton(panel.transform, labels[i], i * 0.25f, (i + 1) * 0.25f, 0.80f, 0.87f, () => Show((Tab)tab));
            }

            contentRoot = MakePanel("SocialContent", panel.transform, new Color32(25, 24, 23, 255));
            Place(contentRoot, 0.04f, 0.16f, 0.96f, 0.78f);

            status = MakeText(panel.transform, "", 19, HalaDesignTokens.WarmWhite);
            Place(status.rectTransform, 0.05f, 0.095f, 0.95f, 0.15f);

            MakeButton(panel.transform, "إغلاق", 0.30f, 0.70f, 0.025f, 0.085f, () => panel.SetActive(false));
        }

        private void Show(Tab tab)
        {
            activeTab = tab;
            ClearContent();
            if (tab == Tab.Profile) ShowProfile();
            else if (tab == Tab.Friends) LoadFriends();
            else if (tab == Tab.Requests) LoadRequests();
            else ShowSearch();
        }

        private void ShowProfile()
        {
            if (account == null)
            {
                AddContentText("لا توجد جلسة حساب حالياً.", 26, HalaDesignTokens.WarmWhite, 0.58f, 0.90f);
                status.text = "سجّل الدخول أو ادخل كضيف لعرض الملف.";
                return;
            }

            AddContentText(account.DisplayName, 32, HalaDesignTokens.WarmWhite, 0.75f, 0.92f);
            AddContentText("ID: " + account.PlayerId, 20, HalaDesignTokens.MetallicGold, 0.62f, 0.76f);
            AddContentText(account.IsGuest ? "حساب ضيف مؤقت" : "حساب مسجل", 19, HalaDesignTokens.SecondaryText, 0.52f, 0.64f);
            AddContentText("المستوى: " + account.PlayerLevel, 22, HalaDesignTokens.WarmWhite, 0.40f, 0.53f);
            AddContentText("الذهب: " + account.GoldBalance + "     الجواهر: " + account.JewelBalance, 21, HalaDesignTokens.MetallicGold, 0.29f, 0.42f);
            AddContentText("VIP: " + Safe(account.VipStatus) + "     AL FAKHER: " + account.AlFakherLevel, 18, HalaDesignTokens.SecondaryText, 0.18f, 0.31f);
            status.text = "بيانات الملف مأخوذة من جلسة التطبيق؛ القيم النهائية يحددها الخادم.";
        }

        private void LoadFriends()
        {
            AddContentText("قائمة الأصدقاء", 27, HalaDesignTokens.WarmWhite, 0.82f, 0.95f);
            if (IsGuest())
            {
                status.text = "الأصدقاء متاحون بعد ربط حساب مسجل بالخادم.";
                AddContentText("الدخول كضيف لا يتيح إرسال الطلبات أو تحميل قائمة الأصدقاء.", 22, HalaDesignTokens.SecondaryText, 0.43f, 0.76f);
                return;
            }
            status.text = "جارٍ طلب قائمة الأصدقاء من الخادم...";
            social.GetFriends(result => {
                if (result == null || !result.Success) { status.text = result == null ? "تعذر الاتصال." : result.UserMessage; return; }
                friendRows = result.Players;
                RenderPlayers(friendRows);
            });
        }

        private void LoadRequests()
        {
            AddContentText("طلبات الصداقة", 27, HalaDesignTokens.WarmWhite, 0.82f, 0.95f);
            if (IsGuest())
            {
                status.text = "طلبات الصداقة تتطلب حساباً مسجلاً.";
                return;
            }
            status.text = "جارٍ تحميل الطلبات الواردة والصادرة...";
            social.GetIncomingRequests(incoming => {
                if (incoming == null || !incoming.Success) { status.text = incoming == null ? "تعذر الاتصال." : incoming.UserMessage; return; }
                incomingRows = incoming.Requests;
                status.text = "تم تحميل الطلبات الواردة. جارٍ تحميل الصادرة...";
                social.GetOutgoingRequests(outgoing => {
                    if (outgoing == null || !outgoing.Success) { status.text = outgoing == null ? "تعذر الاتصال." : outgoing.UserMessage; return; }
                    outgoingRows = outgoing.Requests;
                    RenderRequests();
                });
            });
        }

        private void ShowSearch()
        {
            AddContentText("ابحث عن لاعب بالاسم أو رقم ID", 25, HalaDesignTokens.WarmWhite, 0.82f, 0.95f);
            searchInput = MakeInput(contentRoot, "اسم اللاعب أو ID");
            Place(searchInput.GetComponent<RectTransform>(), 0.08f, 0.64f, 0.92f, 0.78f);
            MakeButton(contentRoot, "بحث", 0.28f, 0.72f, 0.51f, 0.62f, Search);
            status.text = IsGuest() ? "يمكن للضيف تصفح الواجهة فقط؛ البحث يتطلب حساباً مسجلاً." : "اكتب الاسم أو رقم اللاعب ثم اضغط بحث.";
        }

        private void Search()
        {
            string query = searchInput == null ? "" : searchInput.text.Trim();
            if (query.Length < 2) { status.text = "أدخل حرفين على الأقل للبحث."; return; }
            if (IsGuest()) { status.text = "سجّل الدخول بحساب مسجل لاستخدام البحث."; return; }
            status.text = "جارٍ البحث في الخادم...";
            social.SearchPlayers(new HalaPlayerSearchRequest { Query = query, Limit = HalaSocialRules.DefaultSearchLimit }, result => {
                if (result == null || !result.Success) { status.text = result == null ? "تعذر الاتصال." : result.UserMessage; return; }
                RenderPlayers(result.Players);
            });
        }

        private void RenderPlayers(HalaPublicPlayer[] players)
        {
            ClearContent();
            if (players == null || players.Length == 0)
            {
                AddContentText("لا توجد نتائج لعرضها.", 23, HalaDesignTokens.SecondaryText, 0.45f, 0.70f);
                status.text = "اكتمل الطلب دون نتائج.";
                return;
            }
            float top = 0.88f;
            for (int i = 0; i < players.Length && i < 8; i++)
            {
                HalaPublicPlayer player = players[i];
                string line = Safe(player.DisplayName) + "  •  " + Safe(player.PlayerId) +
                    "\n" + HalaSocialRules.PresenceLabel(player);
                AddContentText(line, 18, HalaDesignTokens.WarmWhite, top - 0.10f, top);
                top -= 0.105f;
                if (HalaSocialRules.CanSendFriendRequest(player) && !IsGuest())
                {
                    HalaPublicPlayer target = player;
                    MakeButton(contentRoot, "إضافة", 0.72f, 0.92f, top, top + 0.075f, () => SendRequest(target));
                }
                else if (player != null && player.Friendship == HalaFriendshipState.Friends && !IsGuest())
                {
                    HalaPublicPlayer target = player;
                    MakeButton(contentRoot, "إزالة", 0.72f, 0.92f, top, top + 0.075f, () => RemoveFriend(target));
                }
            }
            status.text = "البيانات المعروضة تأتي من نتيجة الخادم.";
        }

        private void RenderRequests()
        {
            ClearContent();
            float top = 0.88f;
            AddContentText("الواردة", 23, HalaDesignTokens.MetallicGold, top - 0.08f, top);
            top -= 0.09f;
            if (incomingRows != null)
            {
                for (int i = 0; i < incomingRows.Length && i < 4; i++)
                {
                    HalaFriendRequest req = incomingRows[i];
                    AddContentText(Safe(req.Player == null ? "" : req.Player.DisplayName) + "  •  " + Safe(req.Player == null ? "" : req.Player.PlayerId), 17, HalaDesignTokens.WarmWhite, top - 0.06f, top);
                    top -= 0.065f;
                    HalaFriendRequest captured = req;
                    MakeButton(contentRoot, "قبول", 0.72f, 0.92f, top, top + 0.05f, () => Accept(captured));
                    MakeButton(contentRoot, "رفض", 0.48f, 0.68f, top, top + 0.05f, () => Reject(captured));
                    top -= 0.065f;
                }
            }
            AddContentText("الصادرة", 23, HalaDesignTokens.MetallicGold, top - 0.08f, top);
            top -= 0.09f;
            if (outgoingRows != null)
            {
                for (int i = 0; i < outgoingRows.Length && i < 3; i++)
                {
                    HalaFriendRequest req = outgoingRows[i];
                    AddContentText(Safe(req.Player == null ? "" : req.Player.DisplayName) + "  •  بانتظار الرد", 17, HalaDesignTokens.WarmWhite, top - 0.06f, top);
                    HalaFriendRequest captured = req;
                    MakeButton(contentRoot, "إلغاء", 0.72f, 0.92f, top - 0.06f, top - 0.01f, () => CancelRequest(captured));
                    top -= 0.08f;
                }
            }
            status.text = "إدارة الطلبات تتم عبر الخادم.";
        }

        private void SendRequest(HalaPublicPlayer player)
        {
            if (player == null || !HalaSocialRules.CanSendFriendRequest(player)) return;
            social.SendFriendRequest(new HalaSocialActionRequest { TargetPlayerId = player.PlayerId }, result => status.text = result == null ? "تعذر الاتصال." : result.UserMessage);
        }

        private void Accept(HalaFriendRequest request)
        {
            if (request == null) return;
            social.AcceptFriendRequest(new HalaSocialActionRequest { RequestId = request.RequestId }, result => {
                status.text = result == null ? "تعذر الاتصال." : result.UserMessage;
                if (result != null && result.Success) Show(Tab.Requests);
            });
        }

        private void RemoveFriend(HalaPublicPlayer player)
        {
            if (player == null || string.IsNullOrWhiteSpace(player.PlayerId)) return;
            social.RemoveFriend(new HalaSocialActionRequest { TargetPlayerId = player.PlayerId }, result =>
            {
                status.text = result == null ? "تعذر الاتصال." : result.UserMessage;
                if (result != null && result.Success) Show(Tab.Friends);
            });
        }

        private void Reject(HalaFriendRequest request)
        {
            if (request == null) return;
            social.RejectFriendRequest(new HalaSocialActionRequest { RequestId = request.RequestId }, result =>
            {
                status.text = result == null ? "تعذر الاتصال." : result.UserMessage;
                if (result != null && result.Success) Show(Tab.Requests);
            });
        }

        private void CancelRequest(HalaFriendRequest request)
        {
            if (request == null) return;
            social.CancelFriendRequest(new HalaSocialActionRequest { RequestId = request.RequestId }, result =>
            {
                status.text = result == null ? "تعذر الاتصال." : result.UserMessage;
                if (result != null && result.Success) Show(Tab.Requests);
            });
        }

        private bool IsGuest() { return account != null && account.IsGuest; }
        private static string Safe(string value) { return string.IsNullOrEmpty(value) ? "—" : value; }

        private void ClearContent()
        {
            for (int i = contentRoot.childCount - 1; i >= 0; i--)
                Destroy(contentRoot.GetChild(i).gameObject);
        }

        private void AddContentText(string value, int size, Color color, float y0, float y1)
        {
            Text t = MakeText(contentRoot, value, size, color);
            Place(t.rectTransform, 0.06f, y0, 0.94f, y1);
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
            GameObject go = new GameObject("SearchInput", typeof(RectTransform), typeof(Image), typeof(InputField));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = new Color32(45, 40, 35, 255);
            InputField input = go.GetComponent<InputField>();
            Text value = MakeText(go.transform, "", 21, HalaDesignTokens.WarmWhite);
            Text placeholder = MakeText(go.transform, hint, 19, HalaDesignTokens.SecondaryText);
            Place(value.rectTransform, 0.04f, 0.05f, 0.96f, 0.95f);
            Place(placeholder.rectTransform, 0.04f, 0.05f, 0.96f, 0.95f);
            input.textComponent = value;
            input.placeholder = placeholder;
            input.targetGraphic = go.GetComponent<Image>();
            return input;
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

        private static Button MakeButton(Transform parent, string label, float x0, float x1, float y0, float y1, UnityEngine.Events.UnityAction action)
        {
            GameObject go = new GameObject("Button_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            Place(go.GetComponent<RectTransform>(), x0, y0, x1, y1);
            go.GetComponent<Image>().color = new Color32(76, 48, 31, 255);
            Button button = go.GetComponent<Button>();
            button.targetGraphic = go.GetComponent<Image>();
            button.onClick.AddListener(action);
            Text text = MakeText(go.transform, label, 17, HalaDesignTokens.WarmWhite);
            Stretch(text.rectTransform);
            return button;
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