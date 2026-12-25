using System;

namespace HalaManopoly.Social
{
    public enum HalaFriendshipState { None, OutgoingPending, IncomingPending, Friends, Blocked }
    public enum HalaPresenceState { Unknown, Online, InVoiceRoom, PlayingManopoly, PlayingChess, PlayingTable, PlayingDomino, Offline }

    [Serializable]
    public sealed class HalaPublicPlayer
    {
        public string PlayerId;
        public string DisplayName;
        public string AvatarUri;
        public string FrameId;
        public int PlayerLevel;
        public bool IsVerified;
        public bool IsGuest;
        public HalaPresenceState Presence;
        public string CurrentRoomName;
        public HalaFriendshipState Friendship;
    }

    [Serializable]
    public sealed class HalaFriendRequest
    {
        public string RequestId;
        public HalaPublicPlayer Player;
        public long CreatedAtUnix;
    }

    [Serializable]
    public sealed class HalaSocialResult
    {
        public bool Success;
        public string ErrorCode;
        public string UserMessage;
        public HalaPublicPlayer[] Players;
        public HalaFriendRequest[] Requests;
    }

    [Serializable]
    public sealed class HalaSocialActionRequest
    {
        public string TargetPlayerId;
        public string RequestId;
    }

    [Serializable]
    public sealed class HalaProfileUpdateRequest
    {
        public string DisplayName;
        public string AvatarUri;
        public string FrameId;
    }

    [Serializable]
    public sealed class HalaPlayerSearchRequest
    {
        public string Query;
        public int Limit;
        public string Cursor;
    }

    public static class HalaSocialRules
    {
        public const int DefaultSearchLimit = 20;
        public static bool CanSendFriendRequest(HalaPublicPlayer player)
        {
            return player != null && !player.IsGuest &&
                !string.IsNullOrWhiteSpace(player.PlayerId) &&
                player.Friendship == HalaFriendshipState.None;
        }

        public static bool CanWatch(HalaPresenceState presence)
        {
            return presence == HalaPresenceState.PlayingManopoly ||
                presence == HalaPresenceState.PlayingChess ||
                presence == HalaPresenceState.PlayingTable;
        }

        public static string PresenceLabel(HalaPublicPlayer player)
        {
            if (player == null) return "حالة غير معروفة";
            switch (player.Presence)
            {
                case HalaPresenceState.Online: return "متصل";
                case HalaPresenceState.InVoiceRoom:
                    return string.IsNullOrWhiteSpace(player.CurrentRoomName) ? "داخل غرفة صوتية" : "في غرفة: " + player.CurrentRoomName;
                case HalaPresenceState.PlayingManopoly: return "يلعب مانوبولي";
                case HalaPresenceState.PlayingChess: return "يلعب شطرنج";
                case HalaPresenceState.PlayingTable: return "يلعب طاولي";
                case HalaPresenceState.PlayingDomino: return "يلعب دومينو";
                case HalaPresenceState.Offline: return "غير متصل";
                default: return "الحالة غير متاحة";
            }
        }
    }
}