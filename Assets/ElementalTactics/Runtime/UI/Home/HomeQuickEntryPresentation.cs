using System;
using UnityEngine;
using UnityEngine.UI;

namespace ElementalTactics
{
    public static class HomeQuickEntryPresentation
    {
        public static Button Build(Transform root, bool daily, Action open)
            => Build(root, daily, false, open);

        public static Button BuildTutorial(Transform root, Action open)
            => Build(root, false, true, open);

        private static Button Build(Transform root, bool daily, bool tutorial, Action open)
        {
            string name = tutorial ? "Tutorial Entry" : daily ? "Daily Challenge Entry" : "Leaderboard Entry";
            var position = new Vector2(tutorial ? 280 : daily ? 0 : -280, -246);
            var size = new Vector2(260, 128);
            var accent = PrototypeUI.Hex(tutorial ? "C5BBEE" : daily ? "87D8DE" : "E4C786");
            var panel = PrototypeUI.Panel(name, root, position, size,
                PrototypeUI.Hex(tutorial ? "393956" : daily ? "165154" : "32454A"));
            panel.raycastTarget = true;
            var button = panel.gameObject.AddComponent<Button>();
            button.targetGraphic = panel;
            ParkLayout.Style(button,panel.color);
            UiAudioFeedback.Bind(button);
            button.onClick.AddListener(() => open());
            var icon = JourneyPresentation.Panel("Icon Plate", panel.transform, new Vector2(-76, 0), new Vector2(46, 46),
                PrototypeUI.Hex(tutorial ? "363B59" : daily ? "18414D" : "283B45"),
                PrototypeUI.Hex(tutorial ? "6F698F" : daily ? "426E78" : "726748"));
            if (tutorial) Guidebook(icon.transform, accent);
            else if (daily) Calendar(icon.transform, accent);
            else MapPresentation.Art("Ranking Crown", icon.transform, "Crown", Vector2.zero, new Vector2(33, 26), accent);
            string title = tutorial ? TutorialRun.Active ? "继续教程" : "新手教程" : daily ? "每日挑战" : "排行榜";
            string subtitle = tutorial ? TutorialRun.Active ? "返回新手试炼" : "刀哥带你入门" : daily ? "今日试炼" : "最高分排名";
            JourneyPresentation.Label("Label", panel.transform, title, new Vector2(20, 15), new Vector2(130, 38), 26,
                PrototypeUI.Hex("F4EDD9"), true);
            JourneyPresentation.Label("Entry Subtitle", panel.transform, subtitle, new Vector2(20, -19), new Vector2(130, 28), 18,
                PrototypeUI.Hex(tutorial ? "B8B4D0" : daily ? "99C1C6" : "B6B6A5"));
            JourneyPresentation.Label("Entry Arrow", panel.transform, "›", new Vector2(99, 0), new Vector2(18, 34), 26, accent,
                false, TextAnchor.MiddleCenter);
            return button;
        }

        private static void Guidebook(Transform parent, Color accent)
        {
            var book = MainHubController.Art(parent, "Tutorial Guidebook", MainHubArt.Motif.Book,
                new Vector2(-2, -3), new Vector2(39, 37), accent);
            book.raycastTarget = false;
            var ink = PrototypeUI.Hex("363B59");
            for (int index = 0; index < 4; index++)
            {
                bool rightPage = index >= 2;
                var line = PrototypeUI.Panel("Tutorial Page Line " + index, parent,
                    new Vector2(rightPage ? 6 : -10, 2 - index % 2 * 6), new Vector2(7, 1.6f), ink);
                line.transform.localRotation = Quaternion.Euler(0, 0, rightPage ? 13 : -13);
            }
            var star = PrototypeUI.Rect("Tutorial Guiding Star", parent, new Vector2(12, 13), new Vector2(14, 14));
            PrototypeUI.Panel("Star Halo", star, Vector2.zero, new Vector2(12, 12), ink)
                .transform.localRotation = Quaternion.Euler(0, 0, 45);
            PrototypeUI.Panel("Star Vertical", star, Vector2.zero, new Vector2(2.5f, 13), PrototypeUI.Hex("F4EDD9"));
            PrototypeUI.Panel("Star Horizontal", star, Vector2.zero, new Vector2(10, 2.5f), PrototypeUI.Hex("F4EDD9"));
            PrototypeUI.Panel("Star Center", star, Vector2.zero, new Vector2(4, 4), accent)
                .transform.localRotation = Quaternion.Euler(0, 0, 45);
        }

        private static void Calendar(Transform parent, Color accent)
        {
            var frame = PrototypeUI.Rect("Calendar Icon", parent, new Vector2(0, -1), new Vector2(29, 27));
            PrototypeUI.Border(frame, new Vector2(34, 32), accent);
            PrototypeUI.Panel("Calendar Header", frame, new Vector2(0, 6), new Vector2(28, 2), accent);
            PrototypeUI.Panel("Calendar Binding Left", frame, new Vector2(-8, 14), new Vector2(3, 8), accent);
            PrototypeUI.Panel("Calendar Binding Right", frame, new Vector2(8, 14), new Vector2(3, 8), accent);
            for (int index = 0; index < 4; index++)
                PrototypeUI.Panel("Calendar Day " + index, frame, new Vector2(-6 + index % 2 * 12, 0 - index / 2 * 8),
                    new Vector2(5, 4), index == 3 ? PrototypeUI.Hex("F4EDD9") : accent);
        }
    }
}
