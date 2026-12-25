using UnityEngine;
using UnityEngine.UI;
using HalaManopoly.Foundation;

namespace HalaManopoly.Rooms
{
    /// <summary>Room interior shell. Seat occupancy, role permissions and moderation targets come only from server snapshots.</summary>
    public sealed class HalaRoomInteriorScreen : MonoBehaviour
    {
        private GameObject root;
        private RectTransform seatLayer;
        private RectTransform memberLayer;
        private Text roomTitle;
        private Text status;
        private HalaRoomDetail detail;
        private string roomId;
        private bool seatLockMode;
        private readonly IHalaRoomService service = new HalaRoomServiceUnavailable();

        public static HalaRoomInteriorScreen Open(Transform parent, string id)
        {
            HalaRoomInteriorScreen existing = FindObjectOfType<HalaRoomInteriorScreen>();
            if (existing != null)
            {
                existing.roomId = id;
                existing.root.SetActive(true);
                existing.Load();
                return existing;
            }
            GameObject go = new GameObject("HALA Room Interior");
            go.transform.SetParent(parent, false);
            HalaRoomInteriorScreen screen = go.AddComponent<HalaRoomInteriorScreen>();
            screen.roomId = id;
            screen.Build();
            screen.Load();
            return screen;
        }

        private void Build()
        {
            root = new GameObject("RoomInteriorOverlay", typeof(RectTransform), typeof(Image));
            root.transform.SetParent(transform, false);
            Stretch(root.GetComponent<RectTransform>());
            root.GetComponent<Image>().color = new Color32(13, 13, 14, 255);

            roomTitle = MakeText(root.transform, "الغرفة الصوتية", 30, HalaDesignTokens.MetallicGold);
            Place(roomTitle.rectTransform, 0.05f, 0.91f, 0.95f, 0.98f);

            MakeButton(root.transform, "الأعضاء", 0.72f, 0.96f, 0.84f, 0.90f, LoadMembers);
            MakeButton(root.transform, "قفل المقاعد", 0.30f, 0.42f, 0.84f, 0.90f, ToggleSeatLockMode);
            MakeButton(root.transform, "تحديث", 0.42f, 0.68f, 0.84f, 0.90f, Load);
            MakeButton(root.transform, "مغادرة الغرفة", 0.04f, 0.30f, 0.84f, 0.90f, LeaveRoom);

            seatLayer = MakePanel("MicrophoneSeats", root.transform, new Color32(20, 19, 18, 255));
            Place(seatLayer, 0.03f, 0.31f, 0.97f, 0.82f);

            memberLayer = MakePanel("MemberList", root.transform, new Color32(25, 23, 21, 255));
            Place(memberLayer, 0.05f, 0.31f, 0.95f, 0.82f);
            memberLayer.gameObject.SetActive(false);

            Text chatHeader = MakeText(root.transform, "المحادثة النصية", 21, HalaDesignTokens.MetallicGold);
            Place(chatHeader.rectTransform, 0.05f, 0.245f, 0.95f, 0.30f);
            Text chatPlaceholder = MakeText(root.transform, "تظهر رسائل الغرفة هنا بعد ربط خدمة المحادثة.", 17, HalaDesignTokens.SecondaryText);
            Place(chatPlaceholder.rectTransform, 0.05f, 0.08f, 0.95f, 0.24f);

            status = MakeText(root.transform, "جارٍ الاتصال بالغرفة...", 16, HalaDesignTokens.WarmWhite);
            Place(status.rectTransform, 0.05f, 0.02f, 0.95f, 0.075f);
        }

        private void Load()
        {
            if (string.IsNullOrWhiteSpace(roomId)) { status.text = "رقم الغرفة غير متوفر."; return; }
            status.text = "جارٍ تحميل تفاصيل الغرفة...";
            service.GetRoomDetail(new HalaRoomActionRequest { RoomId = roomId }, result =>
            {
                if (result == null || !result.Success || result.Detail == null)
                {
                    status.text = result == null ? "تعذر الاتصال بالخادم." : result.UserMessage;
                    return;
                }
                detail = result.Detail;
                roomTitle.text = detail.Summary == null ? "الغرفة الصوتية" : detail.Summary.Name;
                RenderSeats();
                status.text = "تم تحميل بيانات الغرفة من الخادم.";
            });
        }

        private void RenderSeats()
        {
            Clear(seatLayer);
            int seatCount = detail != null && detail.Seats != null ? detail.Seats.Length : 0;
            if (seatCount == 0)
            {
                Text empty = MakeText(seatLayer, "لا توجد بيانات مقاعد من الخادم.", 20, HalaDesignTokens.SecondaryText);
                Stretch(empty.rectTransform);
                return;
            }
            for (int i = 0; i < seatCount; i++)
            {
                HalaRoomSeat seat = detail.Seats[i];
                if (seat == null) continue;
                int perSide = (seatCount + 1) / 2;
                bool left = i < perSide;
                int row = left ? i : i - perSide;
                float rowStep = perSide > 1 ? 0.90f / perSide : 0.90f;
                float yTop = 0.97f - row * rowStep;
                float yBottom = yTop - Mathf.Min(0.13f, rowStep * 0.82f);

                // Parenthesis-shaped seat arcs: the left arc bows left and the right arc mirrors it.
                float arcPosition = perSide > 1 ? row / (float)(perSide - 1) : 0.5f;
                float arcBulge = Mathf.Sin(arcPosition * Mathf.PI);
                float seatWidth = perSide > 5 ? 0.20f : 0.24f;
                float centerX = left
                    ? Mathf.Lerp(0.22f, 0.12f, arcBulge)
                    : Mathf.Lerp(0.78f, 0.88f, arcBulge);
                float x0 = centerX - seatWidth * 0.5f;
                float x1 = centerX + seatWidth * 0.5f;
                string label = seat.State == HalaRoomSeatState.Locked ? "🔒 مقعد مقفل" :
                    seat.State == HalaRoomSeatState.Empty ? "＋ مقعد فارغ" :
                    seat.Occupant == null ? "مقعد مشغول" :
                    seat.Occupant.DisplayName + (seat.Occupant.IsSpeaking ? "\nيتحدث الآن" : "");
                Color color = seat.State == HalaRoomSeatState.Locked ? new Color32(48, 39, 28, 255) :
                    seat.State == HalaRoomSeatState.Occupied ? new Color32(65, 47, 33, 255) :
                    new Color32(35, 34, 31, 255);
                Button button = MakeButton(seatLayer, label, x0, x1, yBottom, yTop, () => OnSeatPressed(seat));
                button.GetComponent<Image>().color = color;
            }
            Text center = MakeText(seatLayer, "HALA MANOPOLY", 23, HalaDesignTokens.MetallicGold);
            Place(center.rectTransform, 0.30f, 0.42f, 0.70f, 0.62f);
            Text subtitle = MakeText(seatLayer, "منطقة المقاعد الصوتية", 16, HalaDesignTokens.SecondaryText);
            Place(subtitle.rectTransform, 0.30f, 0.35f, 0.70f, 0.43f);
        }

        private void OnSeatPressed(HalaRoomSeat seat)
        {
            if (seat == null || detail == null) return;
            if (seat.State == HalaRoomSeatState.Occupied && seat.Occupant != null)
            {
                if (seat.Occupant.IsCurrentPlayer)
                {
                    service.LeaveMicrophoneSeat(new HalaRoomSeatActionRequest { RoomId = roomId, SeatIndex = seat.SeatIndex }, OnAction);
                    return;
                }
                ShowMemberActions(seat.Occupant);
                return;
            }
            if (seat.State == HalaRoomSeatState.Locked)
            {
                if (detail.MyPermissions == null || !detail.MyPermissions.CanLockSeats)
                { status.text = "هذا المقعد مقفل."; return; }
                service.SetMicrophoneSeatLock(new HalaRoomSeatActionRequest { RoomId = roomId, SeatIndex = seat.SeatIndex, Lock = false }, OnAction);
                return;
            }
            if (seatLockMode)
            {
                if (detail.MyPermissions == null || !detail.MyPermissions.CanLockSeats)
                { status.text = "لا تملك صلاحية قفل المقاعد."; return; }
                service.SetMicrophoneSeatLock(new HalaRoomSeatActionRequest { RoomId = roomId, SeatIndex = seat.SeatIndex, Lock = true }, OnAction);
                return;
            }
            service.TakeMicrophoneSeat(new HalaRoomSeatActionRequest { RoomId = roomId, SeatIndex = seat.SeatIndex }, OnAction);
        }

        private void ToggleSeatLockMode()
        {
            if (detail == null || detail.MyPermissions == null || !detail.MyPermissions.CanLockSeats)
            {
                status.text = "لا تملك صلاحية إدارة قفل المقاعد.";
                return;
            }
            seatLockMode = !seatLockMode;
            status.text = seatLockMode ? "وضع قفل المقاعد مفعّل؛ اختر مقعداً فارغاً." : "تم إيقاف وضع قفل المقاعد.";
        }

        private void LoadMembers()
        {
            if (memberLayer == null) return;
            memberLayer.gameObject.SetActive(true);
            RenderMembers();
        }

        private void RenderMembers()
        {
            Clear(memberLayer);
            Text heading = MakeText(memberLayer, "أعضاء الغرفة", 25, HalaDesignTokens.MetallicGold);
            Place(heading.rectTransform, 0.05f, 0.88f, 0.95f, 0.98f);
            if (detail == null || detail.Members == null || detail.Members.Length == 0)
            {
                Text empty = MakeText(memberLayer, "لا توجد قائمة أعضاء متاحة.", 19, HalaDesignTokens.SecondaryText);
                Place(empty.rectTransform, 0.05f, 0.42f, 0.95f, 0.72f);
            }
            else
            {
                for (int i = 0; i < detail.Members.Length && i < 9; i++)
                {
                    HalaRoomMember member = detail.Members[i];
                    if (member == null) continue;
                    float top = 0.86f - i * 0.085f;
                    Text row = MakeText(memberLayer, member.DisplayName + "  •  " + RoleLabel(member.Role) + "  •  " + member.PlayerId, 16, HalaDesignTokens.WarmWhite);
                    Place(row.rectTransform, 0.03f, top - 0.07f, 0.97f, top);
                    HalaRoomMember captured = member;
                    if (CanManage(captured))
                        MakeButton(memberLayer, "إدارة", 0.76f, 0.96f, top - 0.075f, top - 0.015f, () => ShowMemberActions(captured));
                }
            }
            MakeButton(memberLayer, "رجوع للمقاعد", 0.28f, 0.72f, 0.02f, 0.10f, () => memberLayer.gameObject.SetActive(false));
        }

        private bool CanManage(HalaRoomMember member)
        {
            if (member == null || detail == null || detail.MyPermissions == null) return false;
            if (member.Role == HalaRoomRole.Owner) return false;
            return detail.MyPermissions.CanMute || detail.MyPermissions.CanKick || detail.MyPermissions.CanBan || detail.MyPermissions.CanManageRoles;
        }

        private void ShowMemberActions(HalaRoomMember member)
        {
            if (member == null || detail == null || detail.MyPermissions == null) { status.text = "بيانات الصلاحيات غير متاحة."; return; }
            if (!CanManage(member)) { status.text = member.DisplayName + " — " + RoleLabel(member.Role); return; }
            ShowModerationMenu(member);
        }

        private void ShowModerationMenu(HalaRoomMember member)
        {
            Clear(memberLayer);
            memberLayer.gameObject.SetActive(true);
            Text heading = MakeText(memberLayer, "إدارة العضو: " + member.DisplayName, 22, HalaDesignTokens.MetallicGold);
            Place(heading.rectTransform, 0.05f, 0.78f, 0.95f, 0.95f);
            float y = 0.62f;
            if (detail.MyPermissions.CanMute)
            {
                MakeButton(memberLayer, "كتم", 0.18f, 0.82f, y, y + 0.09f, () => SendModeration(member, HalaRoomModerationAction.Mute, 0));
                y -= 0.12f;
            }
            if (detail.MyPermissions.CanKick)
            {
                MakeButton(memberLayer, "طرد من الغرفة", 0.18f, 0.82f, y, y + 0.09f, () => SendModeration(member, HalaRoomModerationAction.Kick, 0));
                y -= 0.12f;
            }
            if (detail.MyPermissions.CanBan)
            {
                int duration = detail.MyPermissions.IsRoomOwner ? 0 : 7200;
                HalaRoomModerationAction action = detail.MyPermissions.IsRoomOwner ?
                    HalaRoomModerationAction.PermanentBan : HalaRoomModerationAction.TemporaryBan;
                MakeButton(memberLayer, detail.MyPermissions.IsRoomOwner ? "حظر دائم" : "حظر لمدة ساعتين",
                    0.18f, 0.82f, y, y + 0.09f, () => SendModeration(member, action, duration));
                y -= 0.12f;
            }
            if (detail.MyPermissions.CanManageRoles && member.Role == HalaRoomRole.Member)
            {
                MakeButton(memberLayer, "تعيين مشرف", 0.18f, 0.82f, y, y + 0.09f,
                    () => SendModeration(member, HalaRoomModerationAction.AssignModerator, 0));
                y -= 0.12f;
            }
            if (detail.MyPermissions.CanManageRoles && member.Role == HalaRoomRole.Moderator)
            {
                MakeButton(memberLayer, "إزالة صلاحية المشرف", 0.18f, 0.82f, y, y + 0.09f,
                    () => SendModeration(member, HalaRoomModerationAction.RemoveModerator, 0));
                y -= 0.12f;
            }
            if (detail.MyPermissions.IsRoomOwner && member.Role == HalaRoomRole.Member)
            {
                MakeButton(memberLayer, "تعيين مساعد مالك", 0.18f, 0.82f, y, y + 0.09f,
                    () => SendModeration(member, HalaRoomModerationAction.AssignCoOwner, 0));
                y -= 0.12f;
            }
            if (detail.MyPermissions.IsRoomOwner && member.Role == HalaRoomRole.CoOwner)
            {
                MakeButton(memberLayer, "إزالة مساعد المالك", 0.18f, 0.82f, y, y + 0.09f,
                    () => SendModeration(member, HalaRoomModerationAction.RemoveCoOwner, 0));
            }
            MakeButton(memberLayer, "إغلاق", 0.28f, 0.72f, 0.04f, 0.13f, () => RenderMembers());
        }

        private void SendModeration(HalaRoomMember member, HalaRoomModerationAction action, int duration)
        {
            service.ModerateMember(new HalaRoomMemberActionRequest
            {
                RoomId = roomId,
                TargetPlayerId = member.PlayerId,
                Action = action,
                DurationSeconds = duration
            }, OnAction);
        }

        private void OnAction(HalaRoomResult result)
        {
            status.text = result == null ? "تعذر الاتصال." : result.UserMessage;
            if (result != null && result.Success) Load();
        }

        private void LeaveRoom()
        {
            service.LeaveRoom(new HalaRoomActionRequest { RoomId = roomId }, result =>
            {
                status.text = result == null ? "تعذر الاتصال." : result.UserMessage;
                if (result != null && result.Success) root.SetActive(false);
            });
        }

        private static string RoleLabel(HalaRoomRole role)
        {
            switch (role)
            {
                case HalaRoomRole.Owner: return "المالك";
                case HalaRoomRole.CoOwner: return "مساعد المالك";
                case HalaRoomRole.Moderator: return "مشرف";
                default: return "عضو";
            }
        }

        private static void Clear(Transform target)
        {
            for (int i = target.childCount - 1; i >= 0; i--) Destroy(target.GetChild(i).gameObject);
        }

        private static RectTransform MakePanel(string name, Transform parent, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            return go.GetComponent<RectTransform>();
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
            go.GetComponent<Image>().color = new Color32(70, 48, 31, 255);
            Button button = go.GetComponent<Button>();
            button.targetGraphic = go.GetComponent<Image>();
            button.onClick.AddListener(action);
            Text text = MakeText(go.transform, label, 15, HalaDesignTokens.WarmWhite);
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