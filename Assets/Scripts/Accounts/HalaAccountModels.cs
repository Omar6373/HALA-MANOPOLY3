using System;
using System.Text.RegularExpressions;

namespace HalaManopoly.Accounts
{
    public enum HalaAuthenticationState
    {
        SignedOut,
        Guest,
        SigningIn,
        Registering,
        SignedIn,
        RecoveringPassword,
        Failed
    }

    [Serializable]
    public sealed class HalaAccountProfile
    {
        public bool IsGuest;
        public string PlayerId;
        public string DisplayName;
        public string Email;
        public string AvatarUri;
        public string FrameId;
        public int PlayerLevel;
        public long GoldBalance;
        public long JewelBalance;
        public string VipStatus;
        public int AlFakherLevel;

        public bool HasValidIdentity
        {
            get { return !string.IsNullOrWhiteSpace(PlayerId) && !string.IsNullOrWhiteSpace(DisplayName); }
        }
    }

    [Serializable]
    public sealed class HalaAuthRequest
    {
        public string Email;
        public string Password;
        public string DisplayName;
    }

    [Serializable]
    public sealed class HalaAuthResult
    {
        public bool Success;
        public string ErrorCode;
        public string UserMessage;
        public HalaAccountProfile Profile;
    }

    public static class HalaAccountValidation
    {
        private static readonly Regex EmailPattern =
            new Regex(@"^[^\s@]+@[^\s@]+\.[^\s@]+$", RegexOptions.Compiled);

        public static bool IsValidEmail(string email)
        {
            return !string.IsNullOrWhiteSpace(email) && EmailPattern.IsMatch(email.Trim());
        }

        public static bool IsValidPassword(string password)
        {
            return !string.IsNullOrEmpty(password) && password.Length >= 8;
        }

        public static bool IsValidDisplayName(string displayName)
        {
            if (string.IsNullOrWhiteSpace(displayName)) return false;
            string value = displayName.Trim();
            return value.Length >= 3 && value.Length <= 24;
        }
    }
}