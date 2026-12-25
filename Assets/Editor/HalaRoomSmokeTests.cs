using System;
using HalaManopoly.Rooms;
using UnityEditor;
using UnityEngine;

namespace HalaManopoly.EditorTests
{
    /// <summary>
    /// Lightweight, dependency-free smoke tests for room rules.
    /// Run from Unity: HALA > Run Room Smoke Tests.
    /// </summary>
    public static class HalaRoomSmokeTests
    {
        [MenuItem("HALA/Run Room Smoke Tests")]
        public static void Run()
        {
            int passed = 0;
            try
            {
                AssertEqual(50, HalaRoomRules.GetCapacityForLevel(10), "Level 10 capacity");
                AssertEqual(150, HalaRoomRules.GetCapacityForLevel(20), "Level 20 capacity");
                AssertEqual(250, HalaRoomRules.GetCapacityForLevel(25), "Level 25 capacity");
                AssertEqual(500, HalaRoomRules.GetCapacityForLevel(35), "Level 35 capacity");
                AssertEqual(1000, HalaRoomRules.GetCapacityForLevel(40), "Level 40 capacity");
                AssertEqual(50000, HalaRoomRules.GetCapacityForLevel(60), "Level 60 capacity");
                passed++;

                AssertEqual(10, HalaRoomRules.GetMicrophoneSeatsForLevel(49), "Default microphone seats");
                AssertEqual(20, HalaRoomRules.GetMicrophoneSeatsForLevel(50), "Level 50 microphone seats");
                passed++;

                AssertTrue(HalaRoomRules.ValidateCreateRequest(new HalaRoomCreateRequest
                {
                    Name = "اختبار الغرفة",
                    Visibility = HalaRoomVisibility.Public,
                    Category = HalaRoomCategory.GeneralChat,
                    Language = HalaRoomLanguage.Arabic
                }, out _), "Valid public room request");
                passed++;

                AssertFalse(HalaRoomRules.ValidateCreateRequest(new HalaRoomCreateRequest
                {
                    Name = "غ",
                    Visibility = HalaRoomVisibility.Public
                }, out _), "Reject short room name");
                passed++;

                AssertFalse(HalaRoomRules.ValidateCreateRequest(new HalaRoomCreateRequest
                {
                    Name = "غرفة خاصة",
                    Visibility = HalaRoomVisibility.Private,
                    Password = ""
                }, out _), "Reject private room without password");
                passed++;

                AssertFalse(HalaRoomRules.ValidateCreateRequest(new HalaRoomCreateRequest
                {
                    Name = "غرفة اختبار",
                    Visibility = HalaRoomVisibility.Public,
                    Tags = new string('x', HalaRoomRules.MaximumTagsCharacters + 1)
                }, out _), "Reject tags over 500 characters");
                passed++;

                AssertFalse(HalaRoomRules.ValidateCreateRequest(new HalaRoomCreateRequest
                {
                    Name = "غرفة اختبار",
                    Visibility = HalaRoomVisibility.Public,
                    Rules = new string('x', HalaRoomRules.MaximumRulesCharacters + 1)
                }, out _), "Reject rules over 1000 characters");
                passed++;

                AssertEqual(0, (int)HalaRoomTab.Discover, "Discover tab index");
                AssertEqual(1, (int)HalaRoomTab.Trending, "Trending tab index");
                AssertEqual(2, (int)HalaRoomTab.Suggested, "Suggested tab index");
                AssertEqual(3, (int)HalaRoomTab.MyRoom, "My Room tab index");
                AssertEqual(4, (int)HalaRoomTab.Agents, "Agents tab index");
                passed++;

                AssertEqual("التعارف", HalaRoomRules.CategoryLabel(HalaRoomCategory.MeetingPeople), "Meeting People label");
                AssertEqual("محادثات", HalaRoomRules.CategoryLabel(HalaRoomCategory.Conversations), "Conversations label");
                AssertEqual("کوردی", HalaRoomRules.LanguageLabel(HalaRoomLanguage.SoraniKurdish), "Sorani label");
                passed++;

                Debug.Log("[HALA TESTS] PASS — " + passed + " smoke-test groups completed.");
            }
            catch (Exception exception)
            {
                Debug.LogError("[HALA TESTS] FAIL — " + exception.Message + "\n" + exception.StackTrace);
                throw;
            }
        }

        private static void AssertTrue(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label + " failed: expected true.");
        }

        private static void AssertFalse(bool condition, string label)
        {
            if (condition) throw new InvalidOperationException(label + " failed: expected false.");
        }

        private static void AssertEqual<T>(T expected, T actual, string label)
        {
            if (!Equals(expected, actual))
                throw new InvalidOperationException(label + " failed: expected " + expected + ", got " + actual + ".");
        }
    }
}
