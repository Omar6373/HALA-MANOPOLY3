using System;

namespace HalaManopoly.Rooms
{
    public enum HalaRoomRole { Member, Moderator, CoOwner, Owner }
    public enum HalaRoomSeatState { Empty, Occupied, Locked }
    public enum HalaRoomModerationAction { Mute, Kick, TemporaryBan, PermanentBan, AssignModerator, RemoveModerator, AssignCoOwner, RemoveCoOwner }

    [Serializable]
    public sealed class HalaRoomMember
    {
        public string PlayerId;
        public string DisplayName;
        public string AvatarUri;
        public string FrameId;
        public HalaRoomRole Role;
        public bool IsOnMicrophone;
        public bool IsSpeaking;
        public bool IsOnline;
        public bool IsCurrentPlayer;
    }

    [Serializable]
    public sealed class HalaRoomSeat
    {
        public int SeatIndex;
        public HalaRoomSeatState State;
        public HalaRoomMember Occupant;
    }

    [Serializable]
    public sealed class HalaRoomPermissions
    {
        public bool CanMute;
        public bool CanKick;
        public bool CanBan;
        public bool CanManageRoles;
        public bool CanLockSeats;
        public bool CanSendAnnouncement;
        public bool IsRoomOwner;
    }

    [Serializable]
    public sealed class HalaRoomDetail
    {
        public HalaRoomSummary Summary;
        public HalaRoomSeat[] Seats;
        public HalaRoomMember[] Members;
        public HalaRoomPermissions MyPermissions;
        public string[] BlockedWords;
        public bool HasAcceptedRules;
    }

    [Serializable]
    public sealed class HalaRoomDetailResult
    {
        public bool Success;
        public string ErrorCode;
        public string UserMessage;
        public HalaRoomDetail Detail;
    }

    [Serializable]
    public sealed class HalaRoomMemberActionRequest
    {
        public string RoomId;
        public string TargetPlayerId;
        public HalaRoomModerationAction Action;
        public int DurationSeconds;
    }

    [Serializable]
    public sealed class HalaRoomSeatActionRequest
    {
        public string RoomId;
        public int SeatIndex;
        public bool Lock;
    }
}