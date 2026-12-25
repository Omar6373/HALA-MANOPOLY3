using System;
using UnityEngine;

namespace HalaManopoly.Foundation
{
    /// <summary>Canonical product-level identifiers and constraints shared by UI and gameplay.</summary>
    public enum HalaGameId { Manopoly, Domino, Chess, Table }
    public enum HalaSectionId { Games, Rooms, Friends, Events }

    [Serializable]
    public sealed class HalaGameDefinition
    {
        public HalaGameId Id;
        public string ArabicName;
        public string EnglishName;
        public int[] AllowedPlayerCounts;
        public bool SupportsSpectating;

        public HalaGameDefinition(HalaGameId id, string ar, string en, int[] counts, bool spectating)
        {
            Id = id;
            ArabicName = ar;
            EnglishName = en;
            AllowedPlayerCounts = counts;
            SupportsSpectating = spectating;
        }

        public bool AllowsPlayerCount(int count)
        {
            if (AllowedPlayerCounts == null) return false;
            for (int i = 0; i < AllowedPlayerCounts.Length; i++)
                if (AllowedPlayerCounts[i] == count) return true;
            return false;
        }
    }

    public static class HalaProductDefinition
    {
        public const string ProductName = "HALA MANOPOLY";
        public const string StudioName = "ASHURIAN STUDIO";
        public const int MatchmakingTimeoutSeconds = 120;
        public const int DefaultRoomMicrophoneSeats = 10;
        public const int MaximumRoomMicrophoneSeats = 20;
        public const int MaximumRoomModerators = 7;
        public const int MaximumRoomCoOwners = 1;

        private static readonly HalaGameDefinition[] Games =
        {
            new HalaGameDefinition(HalaGameId.Manopoly, "مانوبولي", "MANOPOLY", new[] { 2, 4 }, false),
            new HalaGameDefinition(HalaGameId.Domino, "دومينو", "DOMINO", new[] { 2, 4 }, false),
            new HalaGameDefinition(HalaGameId.Chess, "شطرنج", "CHESS", new[] { 2 }, true),
            new HalaGameDefinition(HalaGameId.Table, "طاولي", "TABLE", new[] { 2 }, true)
        };

        public static HalaGameDefinition[] GetGames()
        {
            return (HalaGameDefinition[])Games.Clone();
        }

        public static bool TryGetGame(HalaGameId id, out HalaGameDefinition definition)
        {
            for (int i = 0; i < Games.Length; i++)
            {
                if (Games[i].Id != id) continue;
                definition = Games[i];
                return true;
            }

            definition = null;
            return false;
        }
    }
}