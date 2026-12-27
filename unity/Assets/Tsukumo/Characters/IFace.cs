using System.Collections.Generic;

namespace Tsukumo.Characters
{
    // How one kind of model changes its face. The rest of the app only uses
    // names such as "happy" and never needs to know how the face does it.
    // To support another kind of model, write another class with these two.
    public interface IFace
    {
        // The names this face can show. "neutral" is always possible and not listed.
        IReadOnlyList<string> Names { get; }

        // Called every frame. amount: 0 is neutral, 1 is the full expression;
        // movements mostly ask for something in between. eyesClosed: 0 is
        // open, 1 is shut; this is how blinking and sleepy eyes arrive.
        void Apply(string name, float amount, float eyesClosed);
    }

    // Names every face should use when it has a matching expression.
    // A face may offer more names than these.
    public static class Expressions
    {
        public const string Neutral = "neutral", Happy = "happy", Angry = "angry", Sad = "sad",
            Surprised = "surprised", Relaxed = "relaxed", Wink = "wink";
    }
}
