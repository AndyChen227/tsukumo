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

        // Swings between -1 and 1, beginning at 'from' with 0.
        protected static float Swing(float time, float from, float perSecond) =>
            Mathf.Sin((time - from) * perSecond * 2f * Mathf.PI);
    }

    // A movement with a beginning and an end, such as a wave. To add one, write
    // a class like those in Movements.cs and hand it to Character.AddMovement.
    public abstract class Movement : Motion
    {
        public abstract float Seconds { get; }

        // Called every frame while it plays. Change only the parts of the body
        // the movement needs. It fades in and out by itself, so it may start
        // from any way of standing.
        public abstract void Pose(CharacterBones bones, float time);

        // 0 is open, 1 is shut.
        public virtual float EyesClosed(float time) => 0f;

        // The expression she shows while it plays. null leaves her face as it is.
        public virtual string Face => null;

        // How often she does this by herself while she stands around. 0: only
        // when asked. A movement with 2 comes twice as often as one with 1.
        public virtual float ByHerself => 0f;
    }

    // A way of standing that lasts as long as an expression does: drooping
    // while she is sad, hands behind her back while she is relaxed. To add one,
    // write a class like those in Emotions.cs and hand it to Character.Embody.
    public abstract class Posture : Motion
    {
        // Called every frame. time counts from the moment the posture began.
        // It fades in and out by itself.
        public abstract void Pose(CharacterBones bones, float time);

        // false: in this posture she does not start movements by herself.
        public virtual bool Restless => true;
    }
}
