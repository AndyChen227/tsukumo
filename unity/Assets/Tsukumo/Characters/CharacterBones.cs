using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tsukumo.Characters
{
    // Turns the bones of any human-shaped model in the same way. Models store
    // their bones with all kinds of directions; here every bone counts from the
    // T-pose (arms straight out) and uses the character's own directions:
    // x = to her right, y = up, z = the way she faces.
    public sealed class CharacterBones
    {
        const float RelaxedElbow = 12f, RelaxedFingers = 16f;

        sealed class Bone { public Transform transform; public Quaternion local, rest, turn; }

        readonly Dictionary<HumanBodyBones, Bone> bones = new Dictionary<HumanBodyBones, Bone>();
        readonly Transform root, hips;
        readonly Vector3 hipsRest, toesToHeel;
        readonly float armsDown, legLength;
        float tiptoe, shift;

        // Call while the model stands in its T-pose. find returns null for bones it lacks.
        public CharacterBones(Transform root, Func<HumanBodyBones, Transform> find, float armsDown)
        {
            this.root = root;
            this.armsDown = armsDown;
            for (var id = HumanBodyBones.Hips; id < HumanBodyBones.LastBone; id++)
            {
                Transform t = find(id);
                if (t != null)
                    bones[id] = new Bone { transform = t, local = t.localRotation, rest = Quaternion.Inverse(root.rotation) * t.rotation };
            }
            hips = find(HumanBodyBones.Hips);
            hipsRest = root.InverseTransformPoint(hips.position);
            Transform leg = find(HumanBodyBones.LeftUpperLeg), foot = find(HumanBodyBones.LeftFoot), toes = find(HumanBodyBones.LeftToes);
            if (leg != null && foot != null) legLength = root.InverseTransformVector(foot.position - leg.position).magnitude;
            if (foot != null && toes != null) toesToHeel = root.InverseTransformVector(foot.position - toes.position);
            Stand();
        }

        // Back to standing like a relaxed person: arms hanging, elbows and fingers
        // a little bent. Every frame starts here.
        public void Stand()
        {
            foreach (Bone bone in bones.Values) bone.turn = Quaternion.identity;
            tiptoe = shift = 0f;
            Arm(true, 0f, 0f, 0f, 0f);
            Arm(false, 0f, 0f, 0f, 0f);
            Fingers(1f);
        }

        // Adds a turn, in degrees around the character's x, y and z directions.
        public void Turn(HumanBodyBones id, float x, float y, float z)
        {
            if (bones.TryGetValue(id, out Bone bone)) bone.turn = Quaternion.Euler(x, y, z) * bone.turn;
        }

        // The same turn on both sides of the body, mirrored. Pass the left bone.
        public void TurnBoth(HumanBodyBones left, float x, float y, float z)
        {
            Turn(left, x, y, z);
            Turn(RightOf(left), x, -y, -z);
        }

        // Places one arm, starting from hanging down. raise: 90 points it forward,
        // 180 up. close: brings it nearer to the middle of the body, negative
        // spreads it. twist turns the upper arm around itself, so the elbow bends
        // inwards at 90. elbow: degrees it bends more than a relaxed arm.
        public void Arm(bool left, float raise, float close, float twist, float elbow)
        {
            float mirror = left ? 1f : -1f;
            if (bones.TryGetValue(left ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm, out Bone upper))
                upper.turn = Quaternion.AngleAxis(-raise, Vector3.right)
                    * Quaternion.AngleAxis(mirror * (armsDown + close), Vector3.forward)
                    * Quaternion.AngleAxis(twist, Vector3.right);
            if (bones.TryGetValue(left ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm, out Bone lower))
                lower.turn = Quaternion.AngleAxis(mirror * (RelaxedElbow + elbow), Vector3.up);
        }

        // 1 is a relaxed hand, 0 a flat one, 4 nearly a fist. Thumbs stay as they are.
        public void Fingers(float curl)
        {
            for (var id = HumanBodyBones.LeftIndexProximal; id <= HumanBodyBones.LeftLittleDistal; id++)
            {
                if (bones.TryGetValue(id, out Bone left)) left.turn = Quaternion.AngleAxis(RelaxedFingers * curl, Vector3.forward);
                if (bones.TryGetValue(RightOf(id), out Bone right)) right.turn = Quaternion.AngleAxis(-RelaxedFingers * curl, Vector3.forward);
            }
        }

        // Lifts the heels, in degrees; the toes stay where they are.
        public void Tiptoe(float degrees)
        {
            if (toesToHeel != Vector3.zero) tiptoe = degrees;
        }

        // Moves the hips to her right, in metres; the feet stay where they are.
        // This is how weight goes from one leg to the other.
        public void Shift(float metres)
        {
            if (legLength > 0f) shift += metres;
        }

        public void Apply()
        {
            // Both legs lean the same way and the feet turn back, so the soles stay flat.
            float lean = legLength > 0f ? Mathf.Atan2(shift, legLength) * Mathf.Rad2Deg : 0f;
            Turn(HumanBodyBones.LeftUpperLeg, 0f, 0f, -lean);
            Turn(HumanBodyBones.RightUpperLeg, 0f, 0f, -lean);
            Turn(HumanBodyBones.LeftFoot, tiptoe, 0f, lean);
            Turn(HumanBodyBones.RightFoot, tiptoe, 0f, lean);
            TurnBoth(HumanBodyBones.LeftToes, -tiptoe, 0f, 0f);

            Vector3 heel = Quaternion.Euler(tiptoe, 0f, 0f) * toesToHeel - toesToHeel;
            var side = new Vector3(shift, legLength * (Mathf.Cos(lean * Mathf.Deg2Rad) - 1f), 0f);
            hips.position = root.TransformPoint(hipsRest + heel + side);
            foreach (Bone bone in bones.Values)
                bone.transform.localRotation = bone.local * Quaternion.Inverse(bone.rest) * bone.turn * bone.rest;
        }

        // Unity numbers the right side after the left: next to it, fingers 15 later.
        static HumanBodyBones RightOf(HumanBodyBones left) =>
            left + (left >= HumanBodyBones.LeftThumbProximal ? 15 : 1);
    }
}
