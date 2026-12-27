using UnityEngine;

namespace Tsukumo.Characters
{
    // A movement with a beginning and an end. To add one, write a class like
    // StretchMovement and hand it to Character.AddMovement.
    public abstract class Movement
    {
        public abstract float Seconds { get; }

        // Called every frame while it plays, after the character was put back to
        // standing. Has to look like standing at time 0 and at time Seconds.
        public abstract void Pose(CharacterBones bones, float time);

        // 0 is open, 1 is shut.
        public virtual float EyesClosed(float time) => 0f;

        // Goes from 0 to 1 between two moments, starting and ending gently.
        protected static float Ease(float time, float from, float to) =>
            Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, time));

        // Goes from 0 up to 1 at the peak and back to 0 at the end.
        protected static float Bump(float time, float from, float peak, float to) =>
            Ease(time, from, peak) * (1f - Ease(time, peak, to));
    }

    // A small dip, then the arms go up over the front and she rises on tiptoe,
    // leans to both sides, lets the arms fall in a wide arc and breathes out.
    // No two parts start or stop at the same moment: that is what keeps a
    // movement from looking like a machine.
    public sealed class StretchMovement : Movement
    {
        public override float Seconds => 6.4f;

        public override void Pose(CharacterBones bones, float time)
        {
            float dip = Bump(time, 0f, 0.3f, 0.8f);
            float rise = Ease(time, 0.7f, 2.1f) * (1f - Ease(time, 3.9f, 4.9f));
            float lean = rise * Mathf.Sin(Mathf.InverseLerp(1.9f, 4.1f, time) * 2f * Mathf.PI);
            float sigh = Bump(time, 4.5f, 5.1f, 6.3f);

            for (int side = 0; side < 2; side++)
            {
                float late = time - 0.07f * side; // one arm a moment after the other
                float up = Ease(late, 0.3f, 1.8f), down = Ease(late, 3.9f, 5.2f);
                float high = up * (1f - down);
                float passing = Mathf.Pow(Mathf.Sin(up * Mathf.PI), 2f);   // elbows bend on the way up
                float wide = Mathf.Sin(down * Mathf.PI);                   // and the arms fall in a wide arc
                // When they are down again they swing a little before they hang still.
                float swing = 5f * Mathf.Exp(-3f * (late - 5.2f)) * Mathf.Sin((late - 5.2f) * 9f) * Ease(late, 5.2f, 5.3f) * (1f - Ease(late, 6f, 6.3f));
                bones.Arm(side == 0, 172f * high, 5f * high - 14f * wide + swing, 90f * Ease(up, 0.55f, 1f) * (1f - Ease(down, 0f, 0.5f)), 2f * high + 60f * passing);
            }
            bones.Fingers(1f - Ease(time, 0.9f, 1.9f) * (1f - Ease(time, 4.1f, 5f)));
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, 4f * dip - 15f * Ease(time, 0.6f, 1.9f) * (1f - Ease(time, 3.8f, 4.7f)) + 3f * sigh);
            bones.Tiptoe(22f * Ease(time, 1.1f, 2.2f) * (1f - Ease(time, 3.7f, 4.5f)));
            bones.Shift(0.012f * lean);
            bones.Turn(HumanBodyBones.Spine, 2f * dip - 4f * rise + 2.5f * sigh, 0f, 5f * lean);
            bones.Turn(HumanBodyBones.Chest, 2f * dip - 6f * rise + 3f * sigh, 0f, 5f * lean);
            // The head follows the body a little later.
            float head = Ease(time, 0.9f, 2.3f) * (1f - Ease(time, 4.1f, 5.1f));
            float headLean = head * Mathf.Sin(Mathf.InverseLerp(2.05f, 4.25f, time) * 2f * Mathf.PI);
            bones.Turn(HumanBodyBones.Neck, 3f * dip - 5f * head + 4f * sigh, 0f, 2f * headLean);
            bones.Turn(HumanBodyBones.Head, 4f * dip - 8f * head + 5f * sigh, 0f, 4f * headLean);
        }

        public override float EyesClosed(float time) => Ease(time, 0.6f, 1f) * (1f - Ease(time, 4.9f, 5.2f));
    }
}
