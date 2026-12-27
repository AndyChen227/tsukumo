using UnityEngine;

namespace Tsukumo.Characters
{
    // The everyday movements every character knows from the start. In all of
    // them, no two parts of the body start or stop at the same moment, and her
    // face takes part: that is what keeps a movement from looking like a machine.
    public static class Movements
    {
        public const string Stretch = "stretch", Wave = "wave", Nod = "nod", Shake = "shake", Bow = "bow", Hop = "hop",
            LookAround = "look around", Tiptoe = "tiptoe", Neck = "neck", Sway = "sway", Yawn = "yawn";

        public static void AddTo(Character character)
        {
            character.AddMovement(Wave, new WaveMovement());
            character.AddMovement(Nod, new NodMovement());
            character.AddMovement(Shake, new ShakeMovement());
            character.AddMovement(Bow, new BowMovement());
            character.AddMovement(Hop, new HopMovement());
            character.AddMovement(Stretch, new StretchMovement());
            character.AddMovement(LookAround, new LookAroundMovement());
            character.AddMovement(Tiptoe, new TiptoeMovement());
            character.AddMovement(Neck, new NeckMovement());
            character.AddMovement(Sway, new SwayMovement());
            character.AddMovement(Yawn, new YawnMovement());
        }
    }

    // The way she stands between movements: both fists on her hips.
    public sealed class HandsOnHipsPosture : Posture
    {
        public override void Pose(CharacterBones bones, float time)
        {
            Poses.HandOnHip(bones, true, 1f);
            Poses.HandOnHip(bones, false, 1f);
        }
    }

    // Her right hand goes up beside her head and waves. She smiles, and for a
    // moment in the middle her eyes smile shut.
    public sealed class WaveMovement : Movement
    {
        public override float Seconds => 3f;
        public override float ArmsJoin => 0.55f;

        public override void Pose(CharacterBones bones, float time)
        {
            // On the way up the elbow bends first and the arm turns outwards after
            // it; on the way down it is the other way round. So the hand passes in
            // front of her, as it does when a person lifts and drops an arm.
            float up = Hold(time, 0f, 0.58f, 2.3f, 2.9f);
            float bent = Hold(time, 0f, 0.46f, 2.35f, 2.9f);
            float turned = Hold(time, 0.15f, 0.62f, 2.2f, 2.7f);
            float waving = Hold(time, 0.45f, 0.75f, 2f, 2.35f);
            float late = waving * Swing(time, 0.58f, 2.3f); // the hand follows the arm a little late, and so does her body
            bones.Arm(false, 10f * up, 38f * up, -115f * turned, 110f * bent + 17f * waving * Swing(time, 0.5f, 2.3f));
            bones.Turn(HumanBodyBones.RightHand, 0f, 14f * late, 0f);
            float open = 1f - 0.8f * up;
            bones.Fingers(false, open, open, open, open);
            // She comes up on her toes for a moment as the hand goes up.
            bones.Tiptoe(8f * Bump(time, 0.1f, 0.45f, 1f));
            bones.MoveHips(-0.008f * up, 0f, 0f);
            bones.Turn(HumanBodyBones.Spine, 0f, 0f, 2f * up);
            bones.Turn(HumanBodyBones.Chest, 0f, 0f, 0.8f * late);
            bones.Turn(HumanBodyBones.Head, 0f, 0f, -6f * Spring(time, 0.15f, 0.9f) * (1f - Ease(time, 2.1f, 2.7f)) + 1.5f * late);
        }

        public override (string, float) Face(float time) => (Expressions.Happy, 0.65f * Hold(time, 0.1f, 0.45f, 2.2f, 2.8f));

        public override float EyesClosed(float time) => Hold(time, 1f, 1.15f, 1.55f, 1.75f);
    }

    // Two nods, the second one smaller. Her eyes close on the first.
    public sealed class NodMovement : Movement
    {
        public override float Seconds => 1.2f;

        public override void Pose(CharacterBones bones, float time)
        {
            // The neck starts, the head follows a moment later.
            float neck = Bump(time, 0f, 0.19f, 0.46f) + 0.65f * Bump(time, 0.43f, 0.64f, 1.05f);
            float head = Bump(time, 0.03f, 0.23f, 0.5f) + 0.65f * Bump(time, 0.46f, 0.68f, 1.1f);
            bones.MoveHips(0f, -0.004f * neck, 0f);
            bones.Turn(HumanBodyBones.Chest, 1.5f * neck, 0f, 0f);
            bones.Turn(HumanBodyBones.Neck, 6f * neck, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, 9f * head, 0f, 0f);
        }

        public override (string, float) Face(float time) => (Expressions.Happy, 0.35f * Hold(time, 0.05f, 0.3f, 0.8f, 1.15f));

        public override float EyesClosed(float time) => 0.9f * Bump(time, 0.08f, 0.22f, 0.42f);
    }

    // Shakes her head with her eyes shut and a little frown. The swings get smaller.
    public sealed class ShakeMovement : Movement
    {
        public override float Seconds => 1.8f;

        public override void Pose(CharacterBones bones, float time)
        {
            float neck = Turned(time), head = Turned(time - 0.05f);
            float down = Hold(time, 0.05f, 0.3f, 1.2f, 1.7f);
            bones.Turn(HumanBodyBones.Chest, 0f, -1.5f * neck, 0f);
            bones.Turn(HumanBodyBones.Neck, 1.5f * down, 7f * neck, 0f);
            bones.Turn(HumanBodyBones.Head, 2.5f * down, 11f * head, 0f);
        }

        static float Turned(float time) => Swing(time, 0.1f, 1.6f) * Hold(time, 0.1f, 0.35f, 0.6f, 1.65f);

        public override (string, float) Face(float time) => (Expressions.Angry, 0.3f * Hold(time, 0.05f, 0.3f, 1.2f, 1.65f));

        public override float EyesClosed(float time) => 0.9f * Hold(time, 0.15f, 0.3f, 1.1f, 1.3f);
    }

    // The hips go back as the body goes forward, or she would fall over.
    // When she is up again she smiles.
    public sealed class BowMovement : Movement
    {
        public override float Seconds => 3.2f;

        public override void Pose(CharacterBones bones, float time)
        {
            float bow = Hold(time, 0f, 0.8f, 1.6f, 2.5f);
            float head = Hold(time, 0.1f, 0.9f, 1.75f, 2.6f);
            bones.MoveHips(0f, 0f, -0.05f * bow);
            bones.Turn(HumanBodyBones.Hips, 10f * bow, 0f, 0f);
            bones.Turn(HumanBodyBones.Spine, 12f * bow, 0f, 0f);
            bones.Turn(HumanBodyBones.Chest, 10f * bow, 0f, 0f);
            bones.Turn(HumanBodyBones.Neck, 3f * head, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, 5f * head, 0f, 0f);
            // The arms keep hanging straight down while the body leans, hands loose.
            bones.Arm(true, 30f * bow, -2f * bow, 25f * bow, 6f * bow);
            bones.Arm(false, 30f * bow, -2f * bow, 25f * bow, 6f * bow);
            bones.Fingers(1f);
            bones.Turn(HumanBodyBones.Head, 0f, 0f, 3f * Bump(time, 2.2f, 2.6f, 3.1f));
        }

        public override (string, float) Face(float time) => (Expressions.Happy, 0.45f * Hold(time, 2.05f, 2.4f, 2.7f, 3.15f));

        public override float EyesClosed(float time) => Hold(time, 0.4f, 0.7f, 1.7f, 2f);
    }

    // A hop: she crouches, pushes off, flies and catches the landing. In the
    // push her legs stretch and her heels lift faster and faster, so that she
    // leaves the ground at the speed she flies with. Landing is the same backwards.
    public sealed class HopMovement : Movement
    {
        const float Push = 0.2f, Off = 0.44f, Down = 0.78f, Caught = 1.02f;

        public override float Seconds => 1.55f;

        public override void Pose(CharacterBones bones, float time)
        {
            float push = Mathf.Clamp01((time - Push) / (Off - Push)), slowing = 1f - Mathf.Clamp01((time - Down) / (Caught - Down));
            push *= push;
            float caught = 1f - slowing * slowing;
            float crouch = Ease(time, 0f, Push) * (1f - push);
            float land = caught * (1f - Ease(time, Caught, 1.5f));
            float flight = Mathf.Clamp01((time - Off) / (Down - Off)), air = 4f * flight * (1f - flight);

            bones.MoveHips(0f, -0.05f * crouch - 0.045f * land, 0f);
            bones.Jump(0.065f * air);
            bones.Tiptoe(28f * (time < Off ? push : 1f - caught));
            bones.Turn(HumanBodyBones.Spine, 4f * crouch + 3f * land - 3f * air, 0f, 0f);
            // The arms go back as she crouches and lift away from her in the air.
            float swing = Hold(time, Push, Off + 0.08f, Down - 0.06f, Caught + 0.1f);
            for (int side = 0; side < 2; side++)
                bones.Arm(side == 0, 5f * swing - 14f * crouch - 6f * land, 15f * swing + 4f * land, 0f, 12f * crouch + 6f * swing + 10f * land);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -5f * swing + 2f * land);
            bones.Turn(HumanBodyBones.Head, -4f * air + 4f * land, 0f, 0f);
        }

        public override (string, float) Face(float time) => (Expressions.Happy, 0.65f * Hold(time, 0.05f, 0.35f, 1.1f, 1.5f));

        // She squeezes her eyes shut for a moment as she lands.
        public override float EyesClosed(float time) => 0.8f * Bump(time, Down - 0.04f, Down + 0.1f, Down + 0.38f);
    }

    // A small dip, then the arms go up over the front and she rises on tiptoe,
    // leans to both sides, lets the arms fall in a wide arc and breathes out.
    // Her eyes are shut while she stretches; she opens them with a content little smile.
    public sealed class StretchMovement : Movement
    {
        public override float Seconds => 6.4f;
        public override float ByHerself => 1f;
        public override float ArmsJoin => 1f; // hands that rest on her hips rise straight from there

        public override void Pose(CharacterBones bones, float time)
        {
            float dip = Bump(time, 0f, 0.3f, 0.8f);
            float rise = Hold(time, 0.7f, 2.1f, 3.9f, 4.9f);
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
                float swing = 5f * Mathf.Exp(-3f * (late - 5.2f)) * Mathf.Sin((late - 5.2f) * 9f) * Hold(late, 5.2f, 5.3f, 6f, 6.3f);
                float twist = 65f * Ease(up, 0.55f, 1f) * (1f - Ease(down, 0f, 0.5f));
                bones.Arm(side == 0, 168f * high, 4f * high + 14f * wide - swing, twist, -8f * high + 60f * passing);
            }
            bones.Fingers(1f - Hold(time, 0.9f, 1.9f, 4.1f, 5f));
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, 4f * dip - 15f * Hold(time, 0.6f, 1.9f, 3.8f, 4.7f) + 3f * sigh);
            bones.Tiptoe(22f * Hold(time, 1.1f, 2.2f, 3.7f, 4.5f));
            bones.MoveHips(0.012f * lean, -0.015f * dip, 0f);
            bones.Turn(HumanBodyBones.Spine, 2f * dip - 4f * rise + 2.5f * sigh, 0f, 5f * lean);
            bones.Turn(HumanBodyBones.Chest, 2f * dip - 6f * rise + 3f * sigh, 0f, 5f * lean);
            // The head follows the body a little later.
            float head = Hold(time, 0.9f, 2.3f, 4.1f, 5.1f);
            float headLean = head * Mathf.Sin(Mathf.InverseLerp(2.05f, 4.25f, time) * 2f * Mathf.PI);
            bones.Turn(HumanBodyBones.Neck, 3f * dip - 5f * head + 4f * sigh, 0f, 2f * headLean);
            bones.Turn(HumanBodyBones.Head, 4f * dip - 8f * head + 5f * sigh, 0f, 4f * headLean);
        }

        public override (string, float) Face(float time) =>
            (Expressions.Relaxed, 0.35f * Hold(time, 0.6f, 1.2f, 4.5f, 4.9f) + 0.65f * Bump(time, 4.6f, 5.2f, 6.3f));

        public override float EyesClosed(float time) => Hold(time, 0.6f, 1f, 4.9f, 5.3f);
    }

    // Looks to one side, then to the other, a little curious. The head leads,
    // the chest follows, and she blinks each time she turns.
    public sealed class LookAroundMovement : Movement
    {
        public override float Seconds => 5f;
        public override float ByHerself => 4f;

        public override void Pose(CharacterBones bones, float time)
        {
            float head = Look(time), body = Look(time - 0.25f);
            bones.MoveHips(0.012f * body, 0f, 0f);
            bones.Turn(HumanBodyBones.Spine, 0f, 4f * body, 0f);
            bones.Turn(HumanBodyBones.Chest, 0f, 5f * body, 0f);
            bones.Turn(HumanBodyBones.Neck, -1f * Mathf.Abs(head), 9f * head, -1f * head);
            bones.Turn(HumanBodyBones.Head, -2f * Mathf.Abs(head), 17f * head, -2f * head);
        }

        // 1 while she looks to her right, -1 to her left.
        static float Look(float time) => Ease(time, 0.2f, 0.9f) - 2f * Ease(time, 1.9f, 2.9f) + Ease(time, 3.8f, 4.7f);

        public override (string, float) Face(float time) => (Expressions.Surprised, 0.3f * Hold(time, 0.2f, 0.7f, 3.9f, 4.6f));

        public override float EyesClosed(float time) => Blink(time, 1.9f) + Blink(time, 3.8f);
    }

    // Rocks up on her toes, twice.
    public sealed class TiptoeMovement : Movement
    {
        public override float Seconds => 2.6f;
        public override float ByHerself => 3f;

        public override void Pose(CharacterBones bones, float time)
        {
            float up = Bump(time, 0.1f, 0.55f, 1.15f) + 0.8f * Bump(time, 1.25f, 1.7f, 2.4f);
            float late = Bump(time, 0.2f, 0.7f, 1.3f) + 0.8f * Bump(time, 1.35f, 1.85f, 2.55f);
            bones.Tiptoe(22f * up);
            bones.Turn(HumanBodyBones.Chest, -2f * up, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, -3f * late, 0f, 0f);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -3f * up);
            // Arms that hang go back a little; hands that rest somewhere stay there.
            bones.TurnBoth(HumanBodyBones.LeftUpperArm, 10f * late, 0f, -3f * late);
            bones.TurnBoth(HumanBodyBones.LeftLowerArm, 0f, -6f * late, 0f);
        }

        public override (string, float) Face(float time) => (Expressions.Happy, 0.35f * Hold(time, 0.2f, 0.6f, 2f, 2.5f));
    }

    // Tilts her head to one shoulder, then to the other, eyes closed.
    public sealed class NeckMovement : Movement
    {
        public override float Seconds => 5f;
        public override float ByHerself => 2f;

        public override void Pose(CharacterBones bones, float time)
        {
            float tilt = Ease(time, 0.3f, 1.2f) - 2f * Ease(time, 1.9f, 3f) + Ease(time, 3.7f, 4.6f);
            bones.Turn(HumanBodyBones.Neck, 0f, 0f, 8f * tilt);
            bones.Turn(HumanBodyBones.Head, 0f, 0f, 10f * tilt);
            bones.Turn(HumanBodyBones.Chest, 0f, 0f, -2f * tilt);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, 2f * Mathf.Abs(tilt));
        }

        public override (string, float) Face(float time) => (Expressions.Relaxed, 0.4f * Hold(time, 0.4f, 1f, 4.4f, 4.9f));

        public override float EyesClosed(float time) => Hold(time, 0.3f, 0.6f, 4.3f, 4.6f);
    }

    // Hands behind her back, swaying from one foot to the other with a small
    // smile. In the middle she closes her eyes for a while.
    public sealed class SwayMovement : Movement
    {
        public override float Seconds => 6.5f;
        public override float ByHerself => 3f;
        public override float ArmsJoin => 0.9f;  // her hands slide from her hips to her back, unhurried
        public override float ArmsLeave => 1f;

        public override void Pose(CharacterBones bones, float time)
        {
            float held = Hold(time, 0f, 0.9f, 5.5f, 6.4f);
            float sway = Swing(time, 0.9f, 0.4f) * Hold(time, 0.9f, 1.5f, 5.2f, 5.9f);
            float late = Swing(time, 1.15f, 0.4f) * Hold(time, 0.9f, 1.5f, 5.2f, 5.9f);
            Poses.HandsBehindBack(bones, 1f);
            bones.MoveHips(0.02f * sway, 0f, 0f);
            bones.Turn(HumanBodyBones.Hips, 0f, 0f, 3f * sway);
            bones.Turn(HumanBodyBones.Spine, 0f, 0f, -2f * sway);
            bones.Turn(HumanBodyBones.Chest, -3f * held, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, 0f, 0f, 4f * late);
        }

        public override (string, float) Face(float time) => (Expressions.Happy, 0.45f * Hold(time, 0.5f, 1.2f, 5.4f, 6.2f));

        public override float EyesClosed(float time) => Hold(time, 2.3f, 2.6f, 3.6f, 3.9f);
    }

    // A hand over her mouth, head back. Her eyes get heavy first, then shut,
    // and afterwards she blinks twice.
    public sealed class YawnMovement : Movement
    {
        public override float Seconds => 4.4f;
        public override float ByHerself => 2f;
        public override float ArmsJoin => 0.8f;
        public override float ArmsLeave => 1.1f;

        public override void Pose(CharacterBones bones, float time)
        {
            float breath = Hold(time, 0.5f, 1.7f, 2.4f, 3.4f);
            Poses.HandOverMouth(bones, false, 1f);
            bones.Turn(HumanBodyBones.Spine, -2f * breath, 0f, 0f);
            bones.Turn(HumanBodyBones.Chest, -5f * breath, 0f, 0f);
            bones.Turn(HumanBodyBones.Neck, -3f * breath, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, -7f * breath, 0f, 3f * breath);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -5f * breath);
        }

        public override (string, float) Face(float time) => (Expressions.Relaxed, 0.35f * Bump(time, 3.3f, 3.7f, 4.35f));

        public override float EyesClosed(float time) =>
            0.5f * Hold(time, 0.2f, 0.6f, 3.1f, 3.4f) + 0.5f * Hold(time, 0.7f, 1f, 2.9f, 3.2f) + Blink(time, 3.6f) + Blink(time, 3.95f);
    }
}
