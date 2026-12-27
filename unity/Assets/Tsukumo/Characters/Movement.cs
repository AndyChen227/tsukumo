using UnityEngine;

namespace Tsukumo.Characters
{
    // What movements and postures have in common: small helpers for timing.
    public abstract class Motion
    {
        // Goes from 0 to 1 between two moments, starting and ending gently.
        protected static float Ease(float time, float from, float to) =>
            Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, time));

        // Goes from 0 up to 1 at the peak and back to 0 at the end.
        protected static float Bump(float time, float from, float peak, float to) =>
            Ease(time, from, peak) * (1f - Ease(time, peak, to));

        // Rises from 0 to 1 between 'from' and 'full', stays, and falls back
        // to 0 between 'until' and 'to'.
        protected static float Hold(float time, float from, float full, float until, float to) =>
            Ease(time, from, full) * (1f - Ease(time, until, to));

        // Like Ease, but it gets there early, goes a tenth too far and swings
        // back: the way something with weight comes to rest.
        protected static float Spring(float time, float from, float to)
        {
            float t = Mathf.InverseLerp(from, to, time);
            return t >= 1f ? 1f : 1f - Mathf.Exp(-6f * t) * (Mathf.Cos(8f * t) + 0.75f * Mathf.Sin(8f * t));
        }

        // Swings between -1 and 1, beginning at 'from' with 0.
        protected static float Swing(float time, float from, float perSecond) =>
            Mathf.Sin((time - from) * perSecond * 2f * Mathf.PI);

        // A blink that begins at 'at': shut quickly, open a little slower.
        protected static float Blink(float time, float at) => Bump(time, at, at + 0.07f, at + 0.22f);
    }

    // Something she does from beginning to end, with her body and her face:
    // a wave, a yawn, being happy for a moment. When it is over she stands as
    // before. To add one, write a class like those in Movements.cs and hand it
    // to Character.AddMovement.
    public abstract class Movement : Motion
    {
        public abstract float Seconds { get; }

        // Called every frame while it plays. Change only the parts of the body
        // the movement needs. It fades in and out by itself, so it may start
        // from any way of standing.
        public abstract void Pose(CharacterBones bones, float time);

        // Her face at this moment: the name of an expression and how much of
        // it. 0.3 is a hint, 0.6 shows clearly, 1 is all the face can do. A
        // little is usually enough. (null, 0) is her everyday face.
        public virtual (string name, float amount) Face(float time) => (null, 0f);

        // 0 is open, 0.5 half shut, 1 shut.
        public virtual float EyesClosed(float time) => 0f;

        // How often she does this by herself while she stands around. 0: only
        // when asked. A movement with 2 comes twice as often as one with 1.
        public virtual float ByHerself => 0f;

        // Seconds her arms take to join in at the beginning and to leave at the
        // end, a little longer than the rest of her body. Hands that rest
        // somewhere, on her hips for example, go straight from there to where
        // the movement wants them, and straight back. A jolt needs less time,
        // a slow movement can take more.
        public virtual float ArmsJoin => 0.45f;
        public virtual float ArmsLeave => 0.6f;
    }

    // A way of standing between movements, such as both hands on her hips.
    // To change how she stands, write a class like HandsOnHipsPosture and set
    // Character.Stance.
    public abstract class Posture : Motion
    {
        // Called every frame. time counts from the moment the posture began.
        // It fades in and out by itself.
        public abstract void Pose(CharacterBones bones, float time);
    }
}
