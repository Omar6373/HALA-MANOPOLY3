using System;

namespace HalaManopoly.Rooms
{
    public enum HalaRoomTab { Discover = 0, Trending = 1, Popular = Trending, Suggested = 2, MyRoom = 3, Agents = 4 }
    public enum HalaRoomCategory { GeneralChat = 0, Games = 1, MeetingPeople = 2, Dating = MeetingPeople, Competitions = 3, Conversations = 4, ChitChat = Conversations, Entertainment = 5 }
    public enum HalaRoomLanguage { Arabic, English, SoraniKurdish }
    public enum HalaRoomVisibility { Public, Private }
    public enum HalaRoomMembershipState { NotMember, Member, Owner, CoOwner, Moderator, Banned }

    [Serializable]
    public sealed class HalaRoomSummary
    {
        public string RoomId;
        public string OwnerPlayerId;
        public string Name;
        public string ImageUri;
        public string BackgroundId;
        public HalaRoomCategory Category;
        public HalaRoomLanguage Language;
        public bool IsPrivate;
        public bool IsHidden;
        public int MemberCount;
        public int Capacity;
        public int RoomLevel;
        public int OccupiedMicrophoneSeats;
        public int MicrophoneSeatCount;
        public bool HasFriendInside;
        public HalaRoomMembershipState Membership;
    }

    [Serializable]
    public sealed class HalaRoomCreateRequest
    {
        public string Name;
        public string ImageUri;
        public string BackgroundId;
        public HalaRoomVisibility Visibility;
        public string Password;
        public HalaRoomCategory Category;
        public HalaRoomLanguage Language;
        public string Description;
        public string Rules;
        public string Tags;
    }

    [Serializable]
    public sealed class HalaRoomSearchRequest
    {
        public string Query;
        public HalaRoomTab Tab;
        public HalaRoomCategory? Category;
        public HalaRoomLanguage? Language;
        public bool FriendsOnly;
        public int Limit;
        public string Cursor;
    }

    [Serializable]
    public sealed class HalaRoomActionRequest
    {
        public string RoomId;
        public string Password;
    }

    [Serializable]
    public sealed class HalaRoomResult
    {
        public bool Success;
        public string ErrorCode;
        public string UserMessage;
        public HalaRoomSummary[] Rooms;
        public HalaRoomSummary Room;
        public string NextCursor;
    }

    public static class HalaRoomRules
    {
        public const int DefaultSearchLimit = 20;
        public const int MaximumTagsCharacters = 500;
        public const int MaximumRulesCharacters = 1000;
        public const int DefaultMicrophoneSeats = 10;
        public const int MaximumMicrophoneSeats = 20;
        public const int MaximumInviteSeconds = 30;

        public static bool ValidateCreateRequest(HalaRoomCreateRequest request, out string error)
        {
            error = null;
            if (request == null) { error = "بيانات إنشاء الغرفة غير مكتملة."; return false; }
            if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length < 3 || request.Name.Trim().Length > 40)
            { error = "اسم الغرفة يجب أن يكون بين 3 و40 حرفاً."; return false; }
            if (request.Visibility == HalaRoomVisibility.Private && string.IsNullOrWhiteSpace(request.Password))
            { error = "الغرفة الخاصة تحتاج إلى كلمة مرور."; return false; }
            if (request.Tags != null && request.Tags.Length > MaximumTagsCharacters)
            { error = "الوسوم تتجاوز 500 حرف."; return false; }
            if (request.Rules != null && request.Rules.Length > MaximumRulesCharacters)
            { error = "قوانين الغرفة تتجاوز 1000 حرف."; return false; }
            return true;
        }

        public static int GetCapacityForLevel(int level)
        {
            if (level >= 60) return 50000;
            if (level >= 40) return 1000;
            if (level >= 35) return 500;
            if (level >= 25) return 250;
            if (level >= 20) return 150;
            if (level >= 10) return 50;
            return 0;
        }

        public static int GetMicrophoneSeatsForLevel(int level)
        {
            return level >= 50 ? MaximumMicrophoneSeats : DefaultMicrophoneSeats;
        }

        public static string CategoryLabel(HalaRoomCategory category)
        {
            switch (category)
            {
                case HalaRoomCategory.GeneralChat: return "دردشة عامة";
                case HalaRoomCategory.Games: return "ألعاب";
                case HalaRoomCategory.MeetingPeople: return "التعارف";
                case HalaRoomCategory.Competitions: return "مسابقات";
                case HalaRoomCategory.Conversations: return "محادثات";
                case HalaRoomCategory.Entertainment: return "ترفيه";
                default: return "غير محدد";
            }
        }

        public static string LanguageLabel(HalaRoomLanguage language)
        {
            switch (language)
            {
                case HalaRoomLanguage.Arabic: return "العربية";
                case HalaRoomLanguage.English: return "English";
                case HalaRoomLanguage.SoraniKurdish: return "کوردی";
                default: return "—";
            }
        }
    }
}