using UnityEngine;

namespace Tsukumo.Characters
{
    // The movements every character knows from the start. In all of them, no
    // two parts of the body start or stop at the same moment: that is what
    // keeps a movement from looking like a machine.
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

    // Her right hand goes up beside her head and waves.
    public sealed class WaveMovement : Movement
    {
        public override float Seconds => 2.9f;
        public override string Face => Expressions.Happy;

        public override void Pose(CharacterBones bones, float time)
        {
            // On the way up the elbow bends first and the arm turns outwards after
            // it; on the way down it is the other way round. So the hand passes in
            // front of her, as it does when a person lifts and drops an arm.
            float up = Ease(time, 0f, 0.5f) * (1f - Ease(time, 2.25f, 2.85f));
            float bent = Ease(time, 0f, 0.4f) * (1f - Ease(time, 2.3f, 2.85f));
            float turned = Ease(time, 0.15f, 0.55f) * (1f - Ease(time, 2.15f, 2.65f));
            float waving = Ease(time, 0.4f, 0.7f) * (1f - Ease(time, 2f, 2.3f));
            bones.Arm(false, 10f * up, 38f * up, -115f * turned, 110f * bent + 17f * waving * Swing(time, 0.5f, 2.3f));
            bones.Turn(HumanBodyBones.RightHand, 0f, 14f * waving * Swing(time, 0.58f, 2.3f), 0f); // the hand follows the arm a little late
            float open = 1f - 0.8f * up;
            bones.Fingers(false, open, open, open, open);
            bones.MoveHips(-0.008f * up, 0f, 0f);
            bones.Turn(HumanBodyBones.Spine, 0f, 0f, 2f * up);
            bones.Turn(HumanBodyBones.Head, 0f, 0f, -5f * Ease(time, 0.15f, 0.7f) * (1f - Ease(time, 2.1f, 2.7f)));
        }
    }

    public sealed class NodMovement : Movement
    {
        public override float Seconds => 1.15f;

        public override void Pose(CharacterBones bones, float time)
        {
            float dip = Bump(time, 0f, 0.22f, 0.5f) + 0.7f * Bump(time, 0.45f, 0.68f, 1.1f);
            bones.Turn(HumanBodyBones.Chest, 1.5f * dip, 0f, 0f);
            bones.Turn(HumanBodyBones.Neck, 6f * dip, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, 9f * dip, 0f, 0f);
        }
    }

    public sealed class ShakeMovement : Movement
    {
        public override float Seconds => 1.5f;

        public override void Pose(CharacterBones bones, float time)
        {
            float turn = Swing(time, 0.1f, 1.9f) * Ease(time, 0.1f, 0.3f) * (1f - Ease(time, 1f, 1.4f));
            bones.Turn(HumanBodyBones.Chest, 0f, -2f * turn, 0f);
            bones.Turn(HumanBodyBones.Neck, 0f, 8f * turn, 0f);
            bones.Turn(HumanBodyBones.Head, 0f, 14f * turn, 0f);
        }
    }

    // The hips go back as the body goes forward, or she would fall over.
    public sealed class BowMovement : Movement
    {
        public override float Seconds => 2.6f;

        public override void Pose(CharacterBones bones, float time)
        {
            float bow = Ease(time, 0f, 0.8f) * (1f - Ease(time, 1.6f, 2.5f));
            float head = Ease(time, 0.1f, 0.9f) * (1f - Ease(time, 1.75f, 2.6f));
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
        }

        public override float EyesClosed(float time) => Ease(time, 0.5f, 0.8f) * (1f - Ease(time, 1.6f, 1.9f));
    }

    // Down, up into the air, and down again to catch the landing.
    public sealed class HopMovement : Movement
    {
        public override float Seconds => 1.3f;
        public override string Face => Expressions.Happy;

        public override void Pose(CharacterBones bones, float time)
        {
            float down = Bump(time, 0f, 0.2f, 0.34f), land = Bump(time, 0.7f, 0.82f, 1.2f);
            float flight = Mathf.Clamp01((time - 0.3f) / 0.42f), air = 4f * flight * (1f - flight);
            bones.MoveHips(0f, -0.05f * down - 0.04f * land, 0f);
            bones.Jump(0.07f * air);
            bones.Tiptoe(28f * air);
            bones.Turn(HumanBodyBones.Spine, 4f * down + 3f * land - 3f * air, 0f, 0f);
            // The arms go back as she crouches and lift away from her in the air.
            float swing = Ease(time, 0.2f, 0.5f) * (1f - Ease(time, 0.7f, 1.1f));
            for (int side = 0; side < 2; side++)
                bones.Arm(side == 0, 5f * swing - 14f * down - 6f * land, 15f * swing + 4f * land, 0f, 12f * down + 6f * swing + 10f * land);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -5f * swing + 2f * land);
            bones.Turn(HumanBodyBones.Head, -4f * air + 4f * land, 0f, 0f);
        }
    }

    // A small dip, then the arms go up over the front and she rises on tiptoe,
    // leans to both sides, lets the arms fall in a wide arc and breathes out.
    public sealed class StretchMovement : Movement
    {
        public override float Seconds => 6.4f;
        public override float ByHerself => 1f;
        public override float ArmsJoin => 1f; // hands that rest on her hips rise straight from there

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
                float twist = 65f * Ease(up, 0.55f, 1f) * (1f - Ease(down, 0f, 0.5f));
                bones.Arm(side == 0, 168f * high, 4f * high + 14f * wide - swing, twist, -8f * high + 60f * passing);
            }
            bones.Fingers(1f - Ease(time, 0.9f, 1.9f) * (1f - Ease(time, 4.1f, 5f)));
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, 4f * dip - 15f * Ease(time, 0.6f, 1.9f) * (1f - Ease(time, 3.8f, 4.7f)) + 3f * sigh);
            bones.Tiptoe(22f * Ease(time, 1.1f, 2.2f) * (1f - Ease(time, 3.7f, 4.5f)));
            bones.MoveHips(0.012f * lean, -0.015f * dip, 0f);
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

    // Looks to one side, then to the other. The eyes lead, the chest follows.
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

        public override float EyesClosed(float time) => Ease(time, 0.3f, 0.6f) * (1f - Ease(time, 4.3f, 4.6f));
    }

    // Hands behind her back, swaying from one foot to the other.
    public sealed class SwayMovement : Movement
    {
        public override float Seconds => 6.5f;
        public override float ByHerself => 3f;

        public override void Pose(CharacterBones bones, float time)
        {
            float held = Ease(time, 0f, 0.9f) * (1f - Ease(time, 5.5f, 6.4f));
            float sway = Swing(time, 0.9f, 0.4f) * Ease(time, 0.9f, 1.5f) * (1f - Ease(time, 5.2f, 5.9f));
            float late = Swing(time, 1.15f, 0.4f) * Ease(time, 0.9f, 1.5f) * (1f - Ease(time, 5.2f, 5.9f));
            Poses.HandsBehindBack(bones, held);
            bones.MoveHips(0.02f * sway, 0f, 0f);
            bones.Turn(HumanBodyBones.Hips, 0f, 0f, 3f * sway);
            bones.Turn(HumanBodyBones.Spine, 0f, 0f, -2f * sway);
            bones.Turn(HumanBodyBones.Chest, -3f * held, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, 0f, 0f, 4f * late);
        }
    }

    // A hand over her mouth, head back, eyes shut.
    public sealed class YawnMovement : Movement
    {
        public override float Seconds => 4.2f;
        public override float ByHerself => 2f;

        public override void Pose(CharacterBones bones, float time)
        {
            float hand = Ease(time, 0f, 0.8f) * (1f - Ease(time, 3.1f, 4.1f));
            float breath = Ease(time, 0.5f, 1.7f) * (1f - Ease(time, 2.4f, 3.4f));
            Poses.HandOverMouth(bones, false, hand);
            bones.Turn(HumanBodyBones.Spine, -2f * breath, 0f, 0f);
            bones.Turn(HumanBodyBones.Chest, -5f * breath, 0f, 0f);
            bones.Turn(HumanBodyBones.Neck, -3f * breath, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, -7f * breath, 0f, 3f * breath);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -5f * breath);
        }

        public override float EyesClosed(float time) => Ease(time, 0.6f, 1f) * (1f - Ease(time, 3f, 3.4f));
    }
}
