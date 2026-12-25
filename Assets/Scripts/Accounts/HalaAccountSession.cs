using System;
using System.Guid;

namespace HalaManopoly.Accounts
{
    /// <summary>In-memory session state only. Tokens and credentials belong in a secure backend SDK.</summary>
    public sealed class HalaAccountSession
    {
        public HalaAuthenticationState State { get; private set; }
        public HalaAccountProfile Profile { get; private set; }
        public event Action Changed;

        public bool IsSignedIn
        {
            get { return State == HalaAuthenticationState.SignedIn && Profile != null && Profile.HasValidIdentity && !Profile.IsGuest; }
        }

        public bool IsGuest
        {
            get { return State == HalaAuthenticationState.Guest && Profile != null && Profile.IsGuest; }
        }

        public void EnterGuest()
        {
            Profile = new HalaAccountProfile
            {
                IsGuest = true,
                PlayerId = "guest-" + Guid.NewGuid().ToString("N").Substring(0, 10),
                DisplayName = "زائر",
                PlayerLevel = 1,
                GoldBalance = 0,
                JewelBalance = 0,
                VipStatus = "None",
                AlFakherLevel = 0
            };
            State = HalaAuthenticationState.Guest;
            Notify();
        }

        public HalaAccountSession()
        {
            State = HalaAuthenticationState.SignedOut;
        }

        public void SetPending(HalaAuthenticationState state)
        {
            State = state;
            Notify();
        }

        public bool Apply(HalaAuthResult result)
        {
            if (result == null || !result.Success || result.Profile == null || !result.Profile.HasValidIdentity || result.Profile.IsGuest)
            {
                State = HalaAuthenticationState.Failed;
                Profile = null;
                Notify();
                return false;
            }

            Profile = result.Profile;
            State = HalaAuthenticationState.SignedIn;
            Notify();
            return true;
        }

        public void Clear()
        {
            Profile = null;
            State = HalaAuthenticationState.SignedOut;
            Notify();
        }

        private void Notify()
        {
            if (Changed != null) Changed();
        }
    }
}