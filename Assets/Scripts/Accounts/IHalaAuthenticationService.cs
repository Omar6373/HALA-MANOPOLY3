using System;

namespace HalaManopoly.Accounts
{
    /// <summary>
    /// Backend contract. Implement with the selected production identity provider.
    /// Do not store raw passwords locally or report success before the server confirms it.
    /// </summary>
    public interface IHalaAuthenticationService
    {
        void SignIn(HalaAuthRequest request, Action<HalaAuthResult> completed);
        void Register(HalaAuthRequest request, Action<HalaAuthResult> completed);
        void RequestPasswordRecovery(string email, Action<HalaAuthResult> completed);
        void SignOut(Action<HalaAuthResult> completed);
    }

    /// <summary>
    /// Deliberately unavailable adapter used until a real backend is selected and configured.
    /// It always fails closed; it never creates a local fake account.
    /// </summary>
    public sealed class HalaAuthenticationUnavailable : IHalaAuthenticationService
    {
        private static HalaAuthResult Unavailable()
        {
            return new HalaAuthResult
            {
                Success = false,
                ErrorCode = "AUTH_PROVIDER_NOT_CONFIGURED",
                UserMessage = "خدمة الحسابات غير متصلة حالياً. لم يتم إنشاء حساب أو تسجيل دخول."
            };
        }

        public void SignIn(HalaAuthRequest request, Action<HalaAuthResult> completed)
        {
            if (completed != null) completed(Unavailable());
        }

        public void Register(HalaAuthRequest request, Action<HalaAuthResult> completed)
        {
            if (completed != null) completed(Unavailable());
        }

        public void RequestPasswordRecovery(string email, Action<HalaAuthResult> completed)
        {
            if (completed != null) completed(Unavailable());
        }

        public void SignOut(Action<HalaAuthResult> completed)
        {
            if (completed != null) completed(Unavailable());
        }
    }
}