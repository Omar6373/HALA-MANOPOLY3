using System;

namespace HalaManopoly.Social
{
    /// <summary>All social data and friendship mutations must be authorized by the backend.</summary>
    public interface IHalaSocialService
    {
        void GetMyProfile(Action<HalaSocialResult> completed);
        void UpdateMyProfile(HalaProfileUpdateRequest request, Action<HalaSocialResult> completed);
        void SearchPlayers(HalaPlayerSearchRequest request, Action<HalaSocialResult> completed);
        void GetFriends(Action<HalaSocialResult> completed);
        void GetIncomingRequests(Action<HalaSocialResult> completed);
        void GetOutgoingRequests(Action<HalaSocialResult> completed);
        void SendFriendRequest(HalaSocialActionRequest request, Action<HalaSocialResult> completed);
        void AcceptFriendRequest(HalaSocialActionRequest request, Action<HalaSocialResult> completed);
        void RejectFriendRequest(HalaSocialActionRequest request, Action<HalaSocialResult> completed);
        void CancelFriendRequest(HalaSocialActionRequest request, Action<HalaSocialResult> completed);
        void RemoveFriend(HalaSocialActionRequest request, Action<HalaSocialResult> completed);
    }

    /// <summary>Until a real API adapter is configured, every operation reports unavailable.</summary>
    public sealed class HalaSocialServiceUnavailable : IHalaSocialService
    {
        private static HalaSocialResult Unavailable()
        {
            return new HalaSocialResult
            {
                Success = false,
                ErrorCode = "SOCIAL_API_NOT_CONFIGURED",
                UserMessage = "خدمة الأصدقاء غير متصلة بالخادم حالياً. لم يتم تحميل بيانات وهمية."
            };
        }

        private static void Complete(Action<HalaSocialResult> callback)
        {
            if (callback != null) callback(Unavailable());
        }

        public void GetMyProfile(Action<HalaSocialResult> completed) { Complete(completed); }
        public void UpdateMyProfile(HalaProfileUpdateRequest request, Action<HalaSocialResult> completed) { Complete(completed); }
        public void SearchPlayers(HalaPlayerSearchRequest request, Action<HalaSocialResult> completed) { Complete(completed); }
        public void GetFriends(Action<HalaSocialResult> completed) { Complete(completed); }
        public void GetIncomingRequests(Action<HalaSocialResult> completed) { Complete(completed); }
        public void GetOutgoingRequests(Action<HalaSocialResult> completed) { Complete(completed); }
        public void SendFriendRequest(HalaSocialActionRequest request, Action<HalaSocialResult> completed) { Complete(completed); }
        public void AcceptFriendRequest(HalaSocialActionRequest request, Action<HalaSocialResult> completed) { Complete(completed); }
        public void RejectFriendRequest(HalaSocialActionRequest request, Action<HalaSocialResult> completed) { Complete(completed); }
        public void CancelFriendRequest(HalaSocialActionRequest request, Action<HalaSocialResult> completed) { Complete(completed); }
        public void RemoveFriend(HalaSocialActionRequest request, Action<HalaSocialResult> completed) { Complete(completed); }
    }
}