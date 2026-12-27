using System.Collections.Generic;
using Tsukumo.Characters;
using UnityEngine;

namespace Tsukumo.Desktop
{
    // Right-click on her body: a menu with everything she can do right now.
    // It lists what the character offers, so new expressions and movements
    // show up here without any change to this file.
    [RequireComponent(typeof(DesktopCompanion)), DisallowMultipleComponent]
    public sealed class CharacterMenu : MonoBehaviour
    {
        // A name that is missing here is shown as it is.
        static readonly Dictionary<string, string> Chinese = new Dictionary<string, string>
        {
            ["Movement"] = "动作", ["Expression"] = "表情", ["Quit"] = "退出",
            [Movements.Wave] = "招手", [Movements.Nod] = "点头", [Movements.Shake] = "摇头", [Movements.Bow] = "鞠躬",
            [Movements.Hop] = "跳一下", [Movements.Stretch] = "伸懒腰", [Movements.LookAround] = "东张西望",
            [Movements.Tiptoe] = "踮踮脚", [Movements.Neck] = "活动脖子", [Movements.Sway] = "背着手晃一晃", [Movements.Yawn] = "打哈欠",
            [Expressions.Neutral] = "平静", [Expressions.Happy] = "开心", [Expressions.Angry] = "生气",
            [Expressions.Sad] = "难过", [Expressions.Surprised] = "惊讶", [Expressions.Relaxed] = "放松",
            [Expressions.Wink] = "眨单眼",
        };

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        void OnEnable() => GetComponent<DesktopCompanion>().MenuRequested += Open;
        void OnDisable() => GetComponent<DesktopCompanion>().MenuRequested -= Open;
        void Update() => NativeMenu.RunChosen();

        static void Open()
        {
            var character = FindObjectOfType<Character>();
            var menu = new NativeMenu();
            if (character != null)
            {
                var moves = new NativeMenu();
                foreach (string name in character.MovementNames)
                    moves.Add(Label(name), () => character.Play(name));
                menu.Add(Label("Movement"), moves);
                var faces = new NativeMenu();
                foreach (string name in character.ExpressionNames)
                    faces.Add(Label(name), () => character.Show(name), name == character.Expression);
                menu.Add(Label("Expression"), faces);
                menu.AddLine();
            }
            menu.Add(Label("Quit"), Application.Quit);
            menu.Open();
        }
#endif

        // Chinese on a Chinese Windows, otherwise English.
        static string Label(string name)
        {
            SystemLanguage language = Application.systemLanguage;
            bool chinese = language == SystemLanguage.Chinese || language == SystemLanguage.ChineseSimplified
                || language == SystemLanguage.ChineseTraditional;
            if (chinese && Chinese.TryGetValue(name, out string text)) return text;
            return char.ToUpperInvariant(name[0]) + name.Substring(1);
        }
    }
}
