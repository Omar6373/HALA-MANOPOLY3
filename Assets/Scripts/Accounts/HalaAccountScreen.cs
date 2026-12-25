using System;
using UnityEngine;
using UnityEngine.UI;
using HalaManopoly.Foundation;

namespace HalaManopoly.Accounts
{
    /// <summary>
    /// Account entry UI with client-side validation. Authentication remains disabled until a real provider is configured.
    /// </summary>
    public sealed class HalaAccountScreen : MonoBehaviour
    {
        private enum ScreenMode { SignIn, Register, Recovery }
        private ScreenMode mode;
        private GameObject root;
        private InputField nameInput;
        private InputField emailInput;
        private InputField passwordInput;
        private InputField confirmInput;
        private Text titleText;
        private Text messageText;
        private Button primaryButton;
        private readonly IHalaAuthenticationService auth = new HalaAuthenticationUnavailable();
        private readonly HalaAccountSession session = new HalaAccountSession();
        public Action<HalaAccountProfile> OnGuestEntered;

        public static HalaAccountScreen Open(Transform parent)
        {
            HalaAccountScreen existing = FindObjectOfType<HalaAccountScreen>();
            if (existing != null)
            {
                existing.root.SetActive(true);
                existing.Show(ScreenMode.SignIn);
                return existing;
            }

            GameObject go = new GameObject("HALA Account Screen");
            go.transform.SetParent(parent, false);
            HalaAccountScreen screen = go.AddComponent<HalaAccountScreen>();
            screen.Build();
            return screen;
        }

        private void Build()
        {
            root = new GameObject("AccountOverlay", typeof(RectTransform), typeof(Image));
            root.transform.SetParent(transform, false);
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;
            root.GetComponent<Image>().color = new Color(0.035f, 0.033f, 0.03f, 0.97f);

            titleText = MakeText(root.transform, "تسجيل الدخول", 38, HalaDesignTokens.MetallicGold);
            Place(titleText.rectTransform, 0.08f, 0.83f, 0.92f, 0.94f);

            nameInput = MakeInput(root.transform, "اسم اللاعب (للتسجيل فقط)", InputField.ContentType.Standard);
            Place(nameInput.GetComponent<RectTransform>(), 0.10f, 0.69f, 0.90f, 0.78f);

            emailInput = MakeInput(root.transform, "البريد الإلكتروني", InputField.ContentType.EmailAddress);
            Place(emailInput.GetComponent<RectTransform>(), 0.10f, 0.57f, 0.90f, 0.66f);

            passwordInput = MakeInput(root.transform, "كلمة المرور", InputField.ContentType.Password);
            Place(passwordInput.GetComponent<RectTransform>(), 0.10f, 0.45f, 0.90f, 0.54f);

            confirmInput = MakeInput(root.transform, "تأكيد كلمة المرور", InputField.ContentType.Password);
            Place(confirmInput.GetComponent<RectTransform>(), 0.10f, 0.33f, 0.90f, 0.42f);

            messageText = MakeText(root.transform, "الحسابات غير متصلة بخدمة خادم حتى الآن.", 20, HalaDesignTokens.WarmWhite);
            Place(messageText.rectTransform, 0.08f, 0.275f, 0.92f, 0.325f);

            primaryButton = MakeButton(root.transform, "متابعة", 0.10f, 0.90f, 0.12f, 0.20f, Submit);
            MakeButton(root.transform, "الدخول كضيف", 0.10f, 0.90f, 0.205f, 0.265f, EnterGuest);
            MakeButton(root.transform, "تسجيل الدخول", 0.08f, 0.38f, 0.035f, 0.095f, () => Show(ScreenMode.SignIn));
            MakeButton(root.transform, "إنشاء حساب", 0.39f, 0.69f, 0.035f, 0.095f, () => Show(ScreenMode.Register));
            MakeButton(root.transform, "استعادة كلمة المرور", 0.70f, 0.92f, 0.035f, 0.095f, () => Show(ScreenMode.Recovery));
            Show(ScreenMode.SignIn);
        }

        private void Show(ScreenMode next)
        {
            mode = next;
            titleText.text = next == ScreenMode.SignIn ? "تسجيل الدخول" :
                next == ScreenMode.Register ? "إنشاء حساب جديد" : "استعادة كلمة المرور";
            nameInput.gameObject.SetActive(next == ScreenMode.Register);
            passwordInput.gameObject.SetActive(next != ScreenMode.Recovery);
            confirmInput.gameObject.SetActive(next == ScreenMode.Register);
            primaryButton.GetComponentInChildren<Text>().text =
                next == ScreenMode.SignIn ? "تسجيل الدخول" :
                next == ScreenMode.Register ? "إنشاء الحساب" : "إرسال رابط الاستعادة";
            messageText.text = "خدمة الحسابات غير متصلة. لن يتم إنشاء حساب وهمي أو تسجيل دخول محلي.";
        }

        private void EnterGuest()
        {
            session.EnterGuest();
            HalaAccountProfile guest = session.Profile;
            messageText.text = "دخلت كضيف. التقدم والرصيد غير محفوظين على خادم.";
            root.SetActive(false);
            if (OnGuestEntered != null) OnGuestEntered(guest);
        }

        private void Submit()
        {
            string email = emailInput.text == null ? "" : emailInput.text.Trim();
            string password = passwordInput.text;
            if (!HalaAccountValidation.IsValidEmail(email))
            {
                messageText.text = "أدخل بريداً إلكترونياً صحيحاً.";
                return;
            }

            if (mode == ScreenMode.Recovery)
            {
                auth.RequestPasswordRecovery(email, ShowResult);
                return;
            }

            if (!HalaAccountValidation.IsValidPassword(password))
            {
                messageText.text = "كلمة المرور يجب أن تتكون من 8 أحرف على الأقل.";
                return;
            }

            HalaAuthRequest request = new HalaAuthRequest { Email = email, Password = password };
            if (mode == ScreenMode.Register)
            {
                string name = nameInput.text == null ? "" : nameInput.text.Trim();
                if (!HalaAccountValidation.IsValidDisplayName(name))
                {
                    messageText.text = "اسم اللاعب يجب أن يكون بين 3 و24 حرفاً.";
                    return;
                }
                if (password != confirmInput.text)
                {
                    messageText.text = "كلمتا المرور غير متطابقتين.";
                    return;
                }
                request.DisplayName = name;
                auth.Register(request, ShowResult);
                return;
            }

            auth.SignIn(request, ShowResult);
        }

        private void ShowResult(HalaAuthResult result)
        {
            messageText.text = result == null
                ? "تعذر إكمال الطلب."
                : result.UserMessage;
        }

        private static InputField MakeInput(Transform parent, string placeholder, InputField.ContentType type)
        {
            GameObject field = new GameObject("Input_" + placeholder, typeof(RectTransform), typeof(Image), typeof(InputField));
            field.transform.SetParent(parent, false);
            field.GetComponent<Image>().color = new Color32(42, 38, 34, 255);
            InputField input = field.GetComponent<InputField>();
            input.contentType = type;
            Text value = MakeText(field.transform, "", 23, HalaDesignTokens.WarmWhite);
            Place(value.rectTransform, 0.04f, 0.05f, 0.96f, 0.95f);
            Text hint = MakeText(field.transform, placeholder, 20, HalaDesignTokens.SecondaryText);
            Place(hint.rectTransform, 0.04f, 0.05f, 0.96f, 0.95f);
            input.textComponent = value;
            input.placeholder = hint;
            input.targetGraphic = field.GetComponent<Image>();
            return input;
        }

        private static Text MakeText(Transform parent, string value, int size, Color color)
        {
            GameObject go = new GameObject("Text_" + value, typeof(RectTransform), typeof(Text));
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
            Text text = MakeText(go.transform, label, 18, HalaDesignTokens.WarmWhite);
            Place(text.rectTransform, 0.02f, 0.02f, 0.98f, 0.98f);
            return button;
        }

        private static void Place(RectTransform rect, float x0, float y0, float x1, float y1)
        {
            rect.anchorMin = new Vector2(x0, y0);
            rect.anchorMax = new Vector2(x1, y1);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}