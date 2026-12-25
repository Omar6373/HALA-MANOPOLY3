using System;

namespace HalaManopoly.Rooms
{
    /// <summary>Room listings, ownership, membership and permissions are authoritative server data.</summary>
    public interface IHalaRoomService
    {
        void SearchRooms(HalaRoomSearchRequest request, Action<HalaRoomResult> completed);
        void GetMyRoom(Action<HalaRoomResult> completed);
        void CreateRoom(HalaRoomCreateRequest request, Action<HalaRoomResult> completed);
        void JoinRoom(HalaRoomActionRequest request, Action<HalaRoomResult> completed);
        void LeaveRoom(HalaRoomActionRequest request, Action<HalaRoomResult> completed);
        void GetAgents(Action<HalaRoomResult> completed);
        void GetRoomDetail(HalaRoomActionRequest request, Action<HalaRoomDetailResult> completed);
        void TakeMicrophoneSeat(HalaRoomSeatActionRequest request, Action<HalaRoomResult> completed);
        void LeaveMicrophoneSeat(HalaRoomSeatActionRequest request, Action<HalaRoomResult> completed);
        void SetMicrophoneSeatLock(HalaRoomSeatActionRequest request, Action<HalaRoomResult> completed);
        void ModerateMember(HalaRoomMemberActionRequest request, Action<HalaRoomResult> completed);
    }

    public sealed class HalaRoomServiceUnavailable : IHalaRoomService
    {
        private static HalaRoomResult Unavailable()
        {
            return new HalaRoomResult
            {
                Success = false,
                ErrorCode = "ROOM_API_NOT_CONFIGURED",
                UserMessage = "خدمة الغرف غير متصلة بالخادم حالياً. لا توجد غرف تجريبية للعرض."
            };
        }

        private static void Complete(Action<HalaRoomResult> callback)
        {
            if (callback != null) callback(Unavailable());
        }

        public void SearchRooms(HalaRoomSearchRequest request, Action<HalaRoomResult> completed) { Complete(completed); }
        public void GetMyRoom(Action<HalaRoomResult> completed) { Complete(completed); }
        public void CreateRoom(HalaRoomCreateRequest request, Action<HalaRoomResult> completed) { Complete(completed); }
        public void JoinRoom(HalaRoomActionRequest request, Action<HalaRoomResult> completed) { Complete(completed); }
        public void LeaveRoom(HalaRoomActionRequest request, Action<HalaRoomResult> completed) { Complete(completed); }
        public void GetAgents(Action<HalaRoomResult> completed) { Complete(completed); }
        public void GetRoomDetail(HalaRoomActionRequest request, Action<HalaRoomDetailResult> completed)
        {
            if (completed != null) completed(new HalaRoomDetailResult { Success = false, ErrorCode = "ROOM_API_NOT_CONFIGURED", UserMessage = "خدمة الغرف غير متصلة بالخادم." });
        }
        public void TakeMicrophoneSeat(HalaRoomSeatActionRequest request, Action<HalaRoomResult> completed) { Complete(completed); }
        public void LeaveMicrophoneSeat(HalaRoomSeatActionRequest request, Action<HalaRoomResult> completed) { Complete(completed); }
        public void SetMicrophoneSeatLock(HalaRoomSeatActionRequest request, Action<HalaRoomResult> completed) { Complete(completed); }
        public void ModerateMember(HalaRoomMemberActionRequest request, Action<HalaRoomResult> completed) { Complete(completed); }
    }
}