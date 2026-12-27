using UnityEngine;

namespace Tsukumo.Characters
{
    // An expression is more than a face. For each of the usual expressions,
    // this file holds what the body does: a movement at the moment it begins,
    // and a way of standing for as long as it lasts.
    public static class Emotions
    {
        public static void AddTo(Character character)
        {
            character.Embody(Expressions.Neutral, null, new HandsOnHipsPosture());
            character.Embody(Expressions.Happy, new CheerMovement(), new HappyPosture());
            character.Embody(Expressions.Angry, new StompMovement(), new AngryPosture());
            character.Embody(Expressions.Sad, new SighMovement(), new SadPosture());
            character.Embody(Expressions.Surprised, new StartleMovement(), new SurprisedPosture());
            character.Embody(Expressions.Relaxed, new DeepBreathMovement(), new RelaxedPosture());
            character.Embody(Expressions.Wink, null, new WinkPosture());
        }
    }

    // Neutral, the way she stands most of the day: both fists on her hips.
    public sealed class HandsOnHipsPosture : Posture
    {
        public override void Pose(CharacterBones bones, float time)
        {
            Poses.HandOnHip(bones, true, 1f);
            Poses.HandOnHip(bones, false, 1f);
        }
    }

    // Happy: two little jumps with both fists up, then she sways lightly.
    public sealed class CheerMovement : Movement
    {
        public override float Seconds => 1.9f;

        public override void Pose(CharacterBones bones, float time)
        {
            float ready = Bump(time, 0f, 0.14f, 0.3f);
            float first = Bump(time, 0.25f, 0.45f, 0.7f), second = Bump(time, 0.75f, 0.95f, 1.25f);
            float up = Ease(time, 0.15f, 0.5f) * (1f - Ease(time, 1.3f, 1.85f));
            bones.MoveHips(0f, -0.03f * ready, 0f);
            bones.Jump(0.03f * first + 0.02f * second);
            bones.Tiptoe(20f * first + 15f * second);
            for (int side = 0; side < 2; side++)
                bones.Arm(side == 0, 35f * up, 18f * up, -30f * up, (105f + 10f * (first + second)) * up);
            bones.Fingers(1f + 2.5f * up);
            bones.Turn(HumanBodyBones.Chest, -3f * up, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, -3f * up, 0f, 6f * (first - second));
        }
    }

    public sealed class HappyPosture : Posture
    {
        public override void Pose(CharacterBones bones, float time)
        {
            // Sways from one foot to the other and dips a little at each end.
            float sway = Mathf.Sin(time * 2.6f), late = Mathf.Sin(time * 2.6f - 0.6f);
            bones.MoveHips(0.016f * sway, -0.007f * sway * sway, 0f);
            bones.Turn(HumanBodyBones.Hips, 0f, 0f, 2.5f * sway);
            bones.Turn(HumanBodyBones.Spine, -1.5f, 0f, -2f * sway);
            bones.Turn(HumanBodyBones.Chest, -2.5f, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, -2f, 0f, 4f * late);
            bones.Arm(true, -4f + 7f * late, 2f, 0f, 6f + 5f * late);
            bones.Arm(false, -4f - 7f * late, 2f, 0f, 6f - 5f * late);
        }
    }

    // Angry: stamps her foot, then leans towards you with her fists on her hips.
    public sealed class StompMovement : Movement
    {
        public override float Seconds => 1.6f;

        public override void Pose(CharacterBones bones, float time)
        {
            float lift = Bump(time, 0.15f, 0.4f, 0.52f), hit = Bump(time, 0.48f, 0.58f, 0.95f);
            float huff = Bump(time, 0.7f, 1f, 1.5f);
            bones.Foot(false, 0f, 0.08f * lift, 0.02f * lift);
            bones.MoveHips(-0.02f * lift, -0.025f * hit, 0f);
            bones.Turn(HumanBodyBones.Spine, 3f * hit, 0f, 0f);
            bones.Turn(HumanBodyBones.Chest, 2f * hit - 2f * huff, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, 5f * hit - 4f * huff, 14f * huff, 0f); // turns her face away for a moment
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -4f * hit);
        }

        public override float EyesClosed(float time) => Bump(time, 0.75f, 0.95f, 1.4f);
    }

    public sealed class AngryPosture : Posture
    {
        public override void Pose(CharacterBones bones, float time)
        {
            // Her hands stay on her hips, but she leans forward, pulls her elbows
            // back and her shoulders up.
            Poses.HandOnHip(bones, true, 1f, 1f);
            Poses.HandOnHip(bones, false, 1f, 1f);
            bones.MoveHips(0f, 0f, -0.025f);
            bones.Turn(HumanBodyBones.Spine, 6f, 0f, 0f);
            bones.Turn(HumanBodyBones.Chest, 5f, 0f, 0f);
            bones.Turn(HumanBodyBones.Neck, -3f, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, 2f, 0f, 0f);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -5f);
            // Taps her foot twice, every few seconds.
            float beat = Mathf.Repeat(time, 2.6f);
            bones.Foot(true, 0f, 0.02f * (Bump(beat, 1.6f, 1.68f, 1.8f) + Bump(beat, 1.9f, 1.98f, 2.1f)), 0f);
        }

        public override bool Restless => false;
    }

    // Sad: a long sigh, then head and shoulders hang.
    public sealed class SighMovement : Movement
    {
        public override float Seconds => 2.4f;

        public override void Pose(CharacterBones bones, float time)
        {
            float breath = Bump(time, 0.1f, 0.8f, 1.7f), after = Bump(time, 0.9f, 1.6f, 2.4f);
            bones.Turn(HumanBodyBones.Chest, -4f * breath + 3f * after, 0f, 0f);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -4f * breath + 2f * after);
            bones.Turn(HumanBodyBones.Head, -3f * breath + 3f * after, 5f * Swing(time, 1f, 0.8f) * after, 0f);
        }

        public override float EyesClosed(float time) => 0.8f * Bump(time, 0.6f, 1.1f, 2f);
    }

    public sealed class SadPosture : Posture
    {
        public override void Pose(CharacterBones bones, float time)
        {
            bones.MoveHips(0f, -0.012f, -0.008f);
            bones.Turn(HumanBodyBones.Spine, 4f, 0f, 0f);
            bones.Turn(HumanBodyBones.Chest, 6f, 0f, 0f);
            bones.Turn(HumanBodyBones.Neck, 7f, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, 12f, 0f, 3f);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 5f, 4f);
            bones.Arm(true, 3f, -3f, 8f, -10f);
            bones.Arm(false, 3f, -3f, 8f, -10f);
        }

        public override bool Restless => false;
    }

    // Surprised: she starts back with both hands up, then holds a hand over her mouth.
    public sealed class StartleMovement : Movement
    {
        public override float Seconds => 1.5f;
        public override float ArmsJoin => 0.25f; // a fright is quick

        public override void Pose(CharacterBones bones, float time)
        {
            float jolt = Ease(time, 0f, 0.12f) * (1f - Ease(time, 0.75f, 1.45f));
            bones.Tiptoe(12f * Bump(time, 0f, 0.12f, 0.55f));
            bones.MoveHips(0f, 0f, -0.015f * jolt);
            bones.Turn(HumanBodyBones.Spine, -3f * jolt, 0f, 0f);
            bones.Turn(HumanBodyBones.Chest, -5f * jolt, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, -4f * jolt, 0f, 0f);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -7f * jolt);
            for (int side = 0; side < 2; side++)
            {
                // The elbows bend before the arms lift, and stay bent while they sink.
                float late = time - 0.03f * side;
                float bent = Ease(late, 0f, 0.1f) * (1f - Ease(late, 0.95f, 1.45f));
                float lifted = Ease(late, 0.03f, 0.16f) * (1f - Ease(late, 0.75f, 1.25f));
                bones.Arm(side == 0, 30f * lifted, 22f * lifted, -20f * lifted, 95f * bent);
            }
            bones.Fingers(1f - jolt);
        }
    }

    public sealed class SurprisedPosture : Posture
    {
        public override void Pose(CharacterBones bones, float time)
        {
            // The hand goes to her mouth once the first fright is over.
            Poses.HandOverMouth(bones, false, Ease(time, 0.9f, 1.5f));
            bones.MoveHips(0f, 0f, -0.006f);
            bones.Turn(HumanBodyBones.Chest, -3f, 0f, 0f);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -3f);
        }
    }

    // Relaxed: one deep breath, then hands behind her back, weight on one leg.
    public sealed class DeepBreathMovement : Movement
    {
        public override float Seconds => 2.6f;

        public override void Pose(CharacterBones bones, float time)
        {
            float breath = Bump(time, 0.1f, 1f, 2.2f);
            bones.Turn(HumanBodyBones.Spine, -2f * breath, 0f, 0f);
            bones.Turn(HumanBodyBones.Chest, -5f * breath, 0f, 0f);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -5f * breath);
            bones.Turn(HumanBodyBones.Head, -4f * Bump(time, 0.2f, 1.1f, 2.4f), 0f, 0f);
        }

        public override float EyesClosed(float time) => Ease(time, 0.2f, 0.5f) * (1f - Ease(time, 1.6f, 2f));
    }

    public sealed class RelaxedPosture : Posture
    {
        public override void Pose(CharacterBones bones, float time)
        {
            Poses.HandsBehindBack(bones, 1f);
            bones.MoveHips(-0.02f + 0.006f * Mathf.Sin(time * 0.9f), 0f, 0f);
            bones.Turn(HumanBodyBones.Hips, 0f, 0f, -3f);
            bones.Turn(HumanBodyBones.Spine, 0f, 0f, 2.2f);
            bones.Turn(HumanBodyBones.Chest, -2f, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, 0f, 0f, -3f);
        }
    }

    // Wink: two fingers beside the open eye, head tilted towards them, the other hand on her hip.
    public sealed class WinkPosture : Posture
    {
        public override void Pose(CharacterBones bones, float time)
        {
            Poses.HandOnHip(bones, true, 1f);
            bones.Hand(false, HumanBodyBones.Head, new Vector3(0.17f, -0.04f, 0.08f), new Vector3(0.5f, -1f, 0.2f), 1f);
            bones.Turn(HumanBodyBones.RightHand, 0f, 25f, 0f); // fingers straight up
            bones.Fingers(false, 0f, 0f, 4f, 4f);
            bones.MoveHips(0.012f, 0f, 0f);
            bones.Turn(HumanBodyBones.Hips, 0f, 0f, 2f);
            bones.Turn(HumanBodyBones.Spine, 0f, 0f, -3f);
            bones.Turn(HumanBodyBones.Head, 0f, 0f, -7f);
        }

        public override bool Restless => false;
    }
}
