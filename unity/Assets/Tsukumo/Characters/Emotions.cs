using UnityEngine;

namespace Tsukumo.Characters
{
    // Movements that show a feeling. Each one is played from beginning to end
    // like any other movement: her face and her body tell it together, and
    // then she stands as before. Nothing here stays on.
    public static class Emotions
    {
        public static void AddTo(Character character)
        {
            character.AddMovement(Expressions.Happy, new HappyMovement());
            character.AddMovement(Expressions.Angry, new AngryMovement());
            character.AddMovement(Expressions.Sad, new SadMovement());
            character.AddMovement(Expressions.Surprised, new SurprisedMovement());
            character.AddMovement(Expressions.Relaxed, new RelaxedMovement());
            character.AddMovement(Expressions.Wink, new WinkMovement());
        }
    }

    // Happy: her face lights up, she bounces twice on her toes with both
    // fists under her chin, then sways with her eyes smiling shut.
    public sealed class HappyMovement : Movement
    {
        public override float Seconds => 3.8f;
        public override float ArmsJoin => 0.55f;

        public override void Pose(CharacterBones bones, float time)
        {
            float dip = Bump(time, 0.05f, 0.2f, 0.36f);
            float first = Bump(time, 0.3f, 0.5f, 0.8f), second = Bump(time, 0.82f, 1f, 1.3f);
            float land = Bump(time, 0.68f, 0.8f, 0.96f) + 0.7f * Bump(time, 1.2f, 1.32f, 1.55f);
            float fists = Hold(time, 0.1f, 0.58f, 2.9f, 3.6f);
            float swaying = Hold(time, 1.4f, 1.8f, 2.8f, 3.3f);
            float sway = swaying * Swing(time, 1.4f, 0.7f), late = swaying * Swing(time, 1.55f, 0.7f);

            // Her toes stay on the ground: only the heels go up.
            bones.MoveHips(0.016f * sway, -0.02f * dip - 0.012f * land, 0f);
            bones.Tiptoe(24f * first + 16f * second);
            bones.Turn(HumanBodyBones.Hips, 0f, 0f, 2.5f * sway);
            bones.Turn(HumanBodyBones.Spine, -1.5f * fists, 0f, -2f * sway);
            bones.Turn(HumanBodyBones.Chest, -2.5f * fists, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, -3f * fists + 3f * land, 0f, 5f * late + 4f * (first - second));
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -4f * (first + second));
            // Both fists come up under her chin and bob with each bounce.
            float bob = 6f * (first + second) - 6f * land;
            for (int side = 0; side < 2; side++)
                bones.Arm(side == 0, 28f * fists, 9f * fists, 2f * fists, (110f + bob) * fists);
            bones.Fingers(1f + 2.5f * fists);
        }

        // A laugh while she bounces, a smile for the rest.
        public override (string, float) Face(float time) =>
            (Expressions.Happy, 0.65f * Hold(time, 0.05f, 0.3f, 3f, 3.6f) + 0.3f * Hold(time, 0.3f, 0.45f, 1.15f, 1.35f));

        public override float EyesClosed(float time) => Hold(time, 1.5f, 1.7f, 2.6f, 2.85f);
    }

    // Angry: she stamps her foot and leans towards you, then turns her face
    // away with her eyes shut, taps her foot, and peeks back.
    public sealed class AngryMovement : Movement
    {
        public override float Seconds => 3.6f;

        public override void Pose(CharacterBones bones, float time)
        {
            float lift = Bump(time, 0.2f, 0.42f, 0.54f), hit = Bump(time, 0.5f, 0.6f, 1f);
            float lean = Hold(time, 0.1f, 0.6f, 1f, 1.5f);
            float away = Hold(time, 1f, 1.45f, 2.5f, 3.1f);
            float huff = Bump(time, 1.05f, 1.3f, 1.9f);
            float elbows = Hold(time, 0.1f, 0.5f, 2.9f, 3.5f);
            float tap = Bump(time, 1.75f, 1.83f, 1.95f) + Bump(time, 2.05f, 2.13f, 2.25f);

            // Her hands stay on her hips, but she pulls her elbows back and her shoulders up.
            Poses.HandOnHip(bones, true, 1f, 0.6f + 0.4f * elbows);
            Poses.HandOnHip(bones, false, 1f, 0.6f + 0.4f * elbows);
            bones.Foot(false, 0f, 0.07f * lift, 0.02f * lift);
            bones.Foot(true, 0f, 0.02f * tap, 0f);
            bones.MoveHips(-0.018f * lift, -0.022f * hit, -0.02f * lean);
            bones.Turn(HumanBodyBones.Spine, 6f * lean + 2f * hit - 2f * away, 0f, 0f);
            bones.Turn(HumanBodyBones.Chest, 4f * lean - 3f * away, 4f * away, 0f);
            bones.Turn(HumanBodyBones.Neck, -3f * lean - 2f * away, 7f * away, 0f);
            bones.Turn(HumanBodyBones.Head, 3f * hit - 5f * away, 15f * away, -3f * away);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -4f * lean - 4f * huff);
        }

        public override (string, float) Face(float time) => (Expressions.Angry, 0.65f * Hold(time, 0.1f, 0.35f, 2.9f, 3.4f));

        // Shut while she looks away, half open when she peeks back.
        public override float EyesClosed(float time) => Hold(time, 1.15f, 1.35f, 2.35f, 2.55f) + 0.45f * Hold(time, 2.4f, 2.55f, 2.9f, 3.2f);
    }

    // Sad: she breathes in, lets it out as a long sigh, and sinks: head and
    // shoulders hang and her hands slip off her hips. Then she pulls herself together.
    public sealed class SadMovement : Movement
    {
        public override float Seconds => 4.6f;

        public override void Pose(CharacterBones bones, float time)
        {
            float breath = Bump(time, 0.1f, 0.7f, 1.5f);
            float droop = Hold(time, 0.8f, 1.9f, 3.4f, 4.3f);
            float again = Bump(time, 2.3f, 2.7f, 3.3f);       // a second, smaller sigh
            float hang = Hold(time, 0.9f, 1.8f, 3.4f, 4.2f);

            bones.MoveHips(0f, -0.012f * droop, -0.008f * droop);
            bones.Turn(HumanBodyBones.Spine, 4f * droop, 0f, 0f);
            bones.Turn(HumanBodyBones.Chest, -4f * breath + 6f * droop - 2f * again, 0f, 0f);
            bones.Turn(HumanBodyBones.Neck, 6f * droop, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, -2f * breath + 11f * droop + 2f * again, 0f, 3f * droop);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 5f * droop, -4f * breath + 4f * droop - 2f * again);
            for (int side = 0; side < 2; side++)
            {
                bones.Arm(side == 0, 3f, -3f, 8f, -10f);
                Poses.HandOnHip(bones, side == 0, 1f - hang);
            }
        }

        public override (string, float) Face(float time) => (Expressions.Sad, 0.35f * Hold(time, 0.1f, 0.5f, 3.7f, 4.3f) + 0.3f * Hold(time, 0.9f, 1.6f, 3.3f, 3.8f));

        // Her eyes close with the sigh and stay half shut while she looks down.
        public override float EyesClosed(float time) => 0.45f * Hold(time, 0.9f, 1.4f, 3.3f, 3.8f) + 0.45f * Bump(time, 1.1f, 1.6f, 2.3f);
    }

    // Surprised: she starts back and a hand flies up below her chin. She
    // blinks twice as if she could not believe it, leans in for a look, and
    // then has to smile.
    public sealed class SurprisedMovement : Movement
    {
        public override float Seconds => 3.2f;
        public override float ArmsJoin => 0.3f;   // a fright is quick
        public override float ArmsLeave => 1.1f;  // the hand sinks slowly

        public override void Pose(CharacterBones bones, float time)
        {
            float jolt = Hold(time, 0f, 0.1f, 0.5f, 1.4f);
            float closer = Bump(time, 0.9f, 1.5f, 2.4f);      // then she leans in to have a look

            bones.Tiptoe(10f * Bump(time, 0f, 0.1f, 0.5f));
            bones.MoveHips(0f, 0f, -0.015f * jolt + 0.008f * closer);
            bones.Turn(HumanBodyBones.Spine, -3f * jolt + 2f * closer, 0f, 0f);
            bones.Turn(HumanBodyBones.Chest, -4f * jolt + 2f * closer, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, -3f * jolt + 2f * closer, 0f, 4f * closer);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -6f * jolt);
            Poses.HandOnHip(bones, true, 1f, 0.6f + 0.3f * jolt);
            Poses.HandBelowChin(bones, false, 1f);
        }

        public override (string, float) Face(float time) => time < 2.05f
            ? (Expressions.Surprised, 0.7f * Hold(time, 0f, 0.1f, 1.7f, 2.05f))
            : (Expressions.Happy, 0.4f * Hold(time, 2.05f, 2.4f, 2.7f, 3.1f));

        public override float EyesClosed(float time) => Blink(time, 1f) + Blink(time, 1.32f);
    }

    // Relaxed: one deep breath with her eyes shut. As she lets it out her
    // shoulders drop, her hands slip off her hips and her weight goes onto one leg.
    public sealed class RelaxedMovement : Movement
    {
        public override float Seconds => 4.8f;

        public override void Pose(CharacterBones bones, float time)
        {
            float breath = Hold(time, 0.1f, 1.4f, 1.6f, 2.8f);
            float loose = Hold(time, 1.7f, 2.7f, 3.7f, 4.6f);
            float hang = Hold(time, 1.6f, 2.5f, 3.6f, 4.4f);
            // The arms swing a little when they fall.
            float swing = 4f * Mathf.Exp(-2.5f * Mathf.Max(0f, time - 2.5f)) * Mathf.Sin((time - 2.5f) * 7f) * Hold(time, 2.4f, 2.6f, 3.4f, 3.8f);

            bones.MoveHips(-0.016f * loose, -0.006f * loose, 0f);
            bones.Tiptoe(4f * breath);
            bones.Turn(HumanBodyBones.Hips, 0f, 0f, -2.5f * loose);
            bones.Turn(HumanBodyBones.Spine, -2f * breath + 1.5f * loose, 0f, 2f * loose);
            bones.Turn(HumanBodyBones.Chest, -5f * breath + 2f * loose, 0f, 0f);
            bones.Turn(HumanBodyBones.Neck, -2f * breath, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, -5f * breath + 3f * loose, 0f, -4f * loose);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -6f * breath + 3f * loose);
            for (int side = 0; side < 2; side++)
            {
                bones.Arm(side == 0, swing, 0f, 0f, 0f);
                Poses.HandOnHip(bones, side == 0, 1f - hang);
            }
        }

        public override (string, float) Face(float time) => (Expressions.Relaxed, 0.65f * Hold(time, 0.2f, 0.8f, 3.9f, 4.5f));

        public override float EyesClosed(float time) => Hold(time, 0.3f, 0.7f, 3f, 3.4f);
    }

    // Wink: two fingers go up beside her eye, her head tilts towards them, she
    // winks, and a smile stays for a moment. The other hand keeps to her hip.
    public sealed class WinkMovement : Movement
    {
        public override float Seconds => 2.8f;
        public override float ArmsJoin => 0.5f;
        public override float ArmsLeave => 0.8f;

        public override void Pose(CharacterBones bones, float time)
        {
            float lean = Hold(time, 0.1f, 0.55f, 1.7f, 2.5f);
            float tilt = Spring(time, 0.15f, 0.9f) * (1f - Ease(time, 1.7f, 2.5f));

            bones.Hand(false, HumanBodyBones.Head, new Vector3(0.17f, -0.04f, 0.08f), new Vector3(0.5f, -1f, 0.2f), 1f);
            bones.Turn(HumanBodyBones.RightHand, 0f, 25f, 0f); // fingers straight up
            bones.Fingers(false, 0f, 0f, 4f, 4f);
            bones.Tiptoe(7f * Bump(time, 0.45f, 0.62f, 0.95f));
            bones.MoveHips(0.012f * lean, 0f, 0f);
            bones.Turn(HumanBodyBones.Hips, 0f, 0f, 2f * lean);
            bones.Turn(HumanBodyBones.Spine, 0f, 0f, -3f * lean);
            bones.Turn(HumanBodyBones.Head, 0f, 0f, -7f * tilt);
        }

        public override (string, float) Face(float time) => time < 1.35f
            ? (Expressions.Wink, Hold(time, 0.45f, 0.6f, 1.15f, 1.35f))
            : (Expressions.Happy, 0.5f * Hold(time, 1.35f, 1.6f, 2f, 2.6f));
    }

    // For an expression that has no movement of its own: she shows it for a
    // moment and tilts her head a little.
    public sealed class FaceMovement : Movement
    {
        readonly string expression;

        public FaceMovement(string expression) => this.expression = expression;

        public override float Seconds => 2.6f;

        public override void Pose(CharacterBones bones, float time)
        {
            float tilt = Spring(time, 0.1f, 0.8f) * (1f - Ease(time, 1.8f, 2.5f));
            bones.Turn(HumanBodyBones.Chest, -1.5f * tilt, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, -1.5f * tilt, 0f, 4f * tilt);
        }

        public override (string, float) Face(float time) => (expression, 0.7f * Hold(time, 0.05f, 0.35f, 1.8f, 2.4f));
    }
}
