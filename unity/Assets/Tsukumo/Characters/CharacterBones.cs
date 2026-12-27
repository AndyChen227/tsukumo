using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tsukumo.Characters
{
    // Poses the body of any human-shaped model in the same way. Models store
    // their bones with all kinds of directions; here every bone counts from the
    // T-pose (arms straight out) and uses the character's own directions:
    // x = to her right, y = up, z = the way she faces. Lengths are metres for a
    // person of ordinary height and are scaled for smaller or taller characters.
    //
    // Arms, spine and head are turned by angles. Legs are different: the feet
    // stay where they stand and the legs bend as much as the hips ask for. A
    // hand can also be told where to be, and the arm works out how to get there.
    public sealed class CharacterBones
    {
        // A relaxed arm hangs a little to the front, turned inwards, elbow and fingers bent.
        const float RestRaise = 4f, RestTwist = 25f, RestElbow = 22f, RestFingers = 16f;
        const float OrdinaryLeg = 0.8f;
        // How far a hand swings to the front on its way from one place to another, in
        // metres, how much its elbow drops meanwhile, and the part of an arm's
        // length from which it stretches softly.
        const float TravelArc = 0.1f, ElbowLow = 0.9f, SoftFrom = 0.9f;

        sealed class Bone { public Transform transform; public Quaternion local, rest; }

        // Two bones in a row with a joint between them: a leg, or an arm.
        sealed class Limb
        {
            public Bone upper, lower, end;
            public Vector3 upperWay, lowerWay, bendsTo; // where the bones point in the T-pose, and where the joint goes
            public Vector3 endRest, toesRest;           // legs only: where ankle and toes stand
            public float upperLength, lowerLength;
        }

        // Where a hand should be, measured from another bone. weight 0: the arm just hangs.
        struct Reach
        {
            public HumanBodyBones near;
            public Vector3 offset, elbow;
            public float weight;

            public bool Same(Reach other) => near == other.near && offset == other.offset && elbow == other.elbow && weight == other.weight;
        }

        // Everything a pose consists of. Mark and Blend copy it as a whole.
        sealed class Pose
        {
            public Quaternion[] turns;
            public Vector3 hips;
            public float tiptoe;
            public readonly Vector3[] feet = new Vector3[2];
            public readonly Reach[] hands = new Reach[2];
            public readonly Reach[] leaving = new Reach[2]; // the place a hand is on its way from

            public void CopyTo(Pose other)
            {
                turns.CopyTo(other.turns, 0);
                other.hips = hips;
                other.tiptoe = tiptoe;
                feet.CopyTo(other.feet, 0);
                hands.CopyTo(other.hands, 0);
                leaving.CopyTo(other.leaving, 0);
            }
        }

        readonly List<Bone> bones = new List<Bone>();
        readonly Dictionary<HumanBodyBones, int> numbers = new Dictionary<HumanBodyBones, int>();
        readonly HashSet<int> solved = new HashSet<int>(); // leg bones: Apply places them, turns do not
        readonly HashSet<int> armParts = new HashSet<int>(); // upper arms, forearms, hands and fingers
        readonly Limb[] legs = new Limb[2], arms = new Limb[2];
        readonly Vector3[] ankles = new Vector3[2];
        readonly Transform root;
        readonly Bone hips;
        readonly Vector3 hipsRest;
        readonly float armsDown, scale = 1f;
        readonly Pose pose, marked;

        // Call while the model stands in its T-pose. find returns null for bones it lacks.
        // armsDown: how far the arms can hang down before they touch her clothes, 90 is straight down.
        public CharacterBones(Transform root, Func<HumanBodyBones, Transform> find, float armsDown)
        {
            this.root = root;
            this.armsDown = armsDown;
            for (var id = HumanBodyBones.Hips; id < HumanBodyBones.LastBone; id++)
            {
                Transform t = find(id);
                if (t == null) continue;
                numbers[id] = bones.Count;
                if (id >= HumanBodyBones.LeftUpperArm && id <= HumanBodyBones.RightHand || id >= HumanBodyBones.LeftThumbProximal && id <= HumanBodyBones.RightLittleDistal)
                    armParts.Add(bones.Count);
                bones.Add(new Bone { transform = t, local = t.localRotation, rest = Quaternion.Inverse(root.rotation) * t.rotation });
            }
            hips = Get(HumanBodyBones.Hips);
            hipsRest = Place(hips);
            for (int side = 0; side < 2; side++)
            {
                legs[side] = FindLimb(HumanBodyBones.LeftUpperLeg + side, HumanBodyBones.LeftLowerLeg + side, HumanBodyBones.LeftFoot + side, Vector3.forward);
                arms[side] = FindLimb(HumanBodyBones.LeftUpperArm + side, HumanBodyBones.LeftLowerArm + side, HumanBodyBones.LeftHand + side, Vector3.back);
                Limb leg = legs[side];
                if (leg == null) continue;
                Bone toes = Get(HumanBodyBones.LeftToes + side);
                leg.toesRest = toes != null ? Place(toes) : leg.endRest;
                solved.UnionWith(new[] { numbers[HumanBodyBones.LeftUpperLeg + side], numbers[HumanBodyBones.LeftLowerLeg + side], numbers[HumanBodyBones.LeftFoot + side] });
                scale = (leg.upperLength + leg.lowerLength) / OrdinaryLeg;
            }
            pose = new Pose { turns = new Quaternion[bones.Count] };
            marked = new Pose { turns = new Quaternion[bones.Count] };
            Stand();
        }

        // Back to standing like a relaxed person. Every frame starts here.
        public void Stand()
        {
            for (int i = 0; i < pose.turns.Length; i++) pose.turns[i] = Quaternion.identity;
            pose.hips = pose.feet[0] = pose.feet[1] = Vector3.zero;
            pose.tiptoe = 0f;
            pose.hands[0] = pose.hands[1] = pose.leaving[0] = pose.leaving[1] = default;
            Arm(true, 0f, 0f, 0f, 0f);
            Arm(false, 0f, 0f, 0f, 0f);
            Fingers(1f);
        }

        // Adds a turn, in degrees around the character's x, y and z directions:
        // x bows forward, y turns to her right, z tilts to her left.
        // Legs cannot be turned; use MoveHips, Foot and Tiptoe for them.
        public void Turn(HumanBodyBones id, float x, float y, float z)
        {
            if (numbers.TryGetValue(id, out int i)) pose.turns[i] = Quaternion.Euler(x, y, z) * pose.turns[i];
        }

        // The same turn on both sides of the body, mirrored. Pass the left bone.
        public void TurnBoth(HumanBodyBones left, float x, float y, float z)
        {
            Turn(left, x, y, z);
            Turn(RightOf(left), x, -y, -z);
        }

        // Places one arm, starting from hanging down. raise: 90 points it forward,
        // 180 up, negative to the back. spread: away from the body. twist turns
        // the upper arm around itself: at 0 the elbow bends to the front, at 65
        // inwards, at -115 outwards. elbow: degrees it bends more than a relaxed arm.
        // An arm that Hand had placed before is let go.
        public void Arm(bool left, float raise, float spread, float twist, float elbow)
        {
            float mirror = left ? 1f : -1f;
            pose.hands[left ? 0 : 1].weight = 0f;
            if (numbers.TryGetValue(left ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm, out int upper))
                pose.turns[upper] = Quaternion.AngleAxis(-RestRaise - raise, Vector3.right)
                    * Quaternion.AngleAxis(mirror * (armsDown - spread), Vector3.forward)
                    * Quaternion.AngleAxis(RestTwist + twist, Vector3.right);
            if (numbers.TryGetValue(left ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm, out int lower))
                pose.turns[lower] = Quaternion.AngleAxis(mirror * Mathf.Max(0f, RestElbow + elbow), Vector3.up);
        }

        // Puts one hand at a place measured from another bone, for example 10 cm
        // in front of the head; the arm follows. offset counts in that bone's own
        // directions, with x pointing away from the middle of the body on both
        // sides. elbow: the direction the elbow should point to, x again outwards.
        // weight goes from 0 (arm as Arm left it) to 1 (hand is there).
        public void Hand(bool left, HumanBodyBones near, Vector3 offset, Vector3 elbow, float weight)
        {
            float mirror = left ? -1f : 1f;
            ref Reach reach = ref pose.hands[left ? 0 : 1];
            reach.near = near;
            reach.offset = new Vector3(mirror * offset.x, offset.y, offset.z);
            reach.elbow = new Vector3(mirror * elbow.x, elbow.y, elbow.z);
            reach.weight = Mathf.Clamp01(weight);
        }

        // 1 is a relaxed hand, 0 a flat one, 4 a fist. Thumbs stay as they are.
        public void Fingers(float curl)
        {
            Fingers(true, curl, curl, curl, curl);
            Fingers(false, curl, curl, curl, curl);
        }

        // The same for one hand, finger by finger.
        public void Fingers(bool left, float index, float middle, float ring, float little)
        {
            HumanBodyBones first = left ? HumanBodyBones.LeftIndexProximal : HumanBodyBones.RightIndexProximal;
            for (int i = 0; i < 12; i++)
            {
                float curl = i < 3 ? index : i < 6 ? middle : i < 9 ? ring : little;
                if (numbers.TryGetValue(first + i, out int bone))
                    pose.turns[bone] = Quaternion.AngleAxis((left ? 1f : -1f) * RestFingers * curl, Vector3.forward);
            }
        }

        // Moves the hips; the feet stay where they are and the knees bend if they have to.
        public void MoveHips(float right, float up, float forward) => pose.hips += new Vector3(right, up, forward);

        // Moves one foot away from where it stands.
        public void Foot(bool left, float right, float up, float forward) => pose.feet[left ? 0 : 1] += new Vector3(right, up, forward);

        // Lifts the whole body off the ground.
        public void Jump(float height)
        {
            MoveHips(0f, height, 0f);
            Foot(true, 0f, height, 0f);
            Foot(false, 0f, height, 0f);
        }

        // Lifts the heels, in degrees; the toes stay where they are.
        public void Tiptoe(float degrees) => pose.tiptoe += degrees;

        // Remembers the pose as it is now. After more changes, Blend(0.3) keeps
        // 30% of them: this is how a movement fades in and out.
        public void Mark() => pose.CopyTo(marked);

        public void Blend(float weight) => Blend(weight, weight);

        // The same with a weight of their own for arms, hands and fingers, so
        // that they can join a movement later than the rest of the body.
        public void Blend(float weight, float arms)
        {
            weight = Mathf.Clamp01(weight);
            arms = Mathf.Clamp01(arms);
            for (int i = 0; i < pose.turns.Length; i++)
                pose.turns[i] = Quaternion.Slerp(marked.turns[i], pose.turns[i], armParts.Contains(i) ? arms : weight);
            pose.hips = Vector3.Lerp(marked.hips, pose.hips, weight);
            pose.tiptoe = Mathf.Lerp(marked.tiptoe, pose.tiptoe, weight);
            for (int side = 0; side < 2; side++)
            {
                pose.feet[side] = Vector3.Lerp(marked.feet[side], pose.feet[side], weight);

                Reach before = marked.hands[side], now = pose.hands[side];
                if (now.Same(before)) continue;
                pose.leaving[side].weight *= 1f - arms;
                if (now.weight <= 0f)
                {
                    // The hand was let go: it leaves its place bit by bit.
                    now = before;
                    now.weight *= 1f - arms;
                }
                else if (before.weight > 0f && before.near == now.near)
                {
                    // Another place near the same bone: the hand slides over. A place
                    // that is only asked for a little pulls only a little.
                    float old = before.weight * (1f - arms), fresh = now.weight * arms;
                    float share = fresh / (old + fresh);
                    now.offset = Vector3.Lerp(before.offset, now.offset, share);
                    now.elbow = Vector3.Lerp(before.elbow, now.elbow, share);
                    now.weight = old + fresh;
                }
                else
                {
                    // A new place, measured from another bone: the hand travels from the old one.
                    now.weight *= arms;
                    if (before.weight > 0f)
                    {
                        before.weight *= 1f - arms;
                        pose.leaving[side] = before;
                    }
                }
                pose.hands[side] = now;
            }
        }

        // Writes the pose to the model.
        public void Apply()
        {
            // Rising on tiptoe turns each foot around its toes; the body goes up with the heels.
            Quaternion heelsUp = Quaternion.Euler(pose.tiptoe, 0f, 0f);
            Vector3 rise = Vector3.zero;
            for (int side = 0; side < 2; side++)
            {
                Limb leg = legs[side];
                if (leg == null) continue;
                Vector3 heel = heelsUp * (leg.endRest - leg.toesRest);
                rise = heel - (leg.endRest - leg.toesRest);
                ankles[side] = leg.toesRest + heel + pose.feet[side] * scale;
            }

            Vector3 hipsAt = hipsRest + rise + pose.hips * scale;
            hips.transform.position = root.TransformPoint(hipsAt);
            for (int i = 0; i < bones.Count; i++)
                if (!solved.Contains(i))
                    bones[i].transform.localRotation = bones[i].local * Quaternion.Inverse(bones[i].rest) * pose.turns[i] * bones[i].rest;

            // A leg cannot get longer: where the hips are too far from a foot, they come down.
            float tooFar = 0f;
            for (int side = 0; side < 2; side++)
                if (legs[side] != null)
                {
                    Vector3 line = Place(legs[side].upper) - ankles[side];
                    float over = line.magnitude - (legs[side].upperLength + legs[side].lowerLength) * 0.999f;
                    if (over > 0f) tooFar = Mathf.Max(tooFar, over / Mathf.Max(0.5f, line.normalized.y));
                }
            if (tooFar > 0f) hips.transform.position = root.TransformPoint(hipsAt + Vector3.down * tooFar);

            for (int side = 0; side < 2; side++)
            {
                Limb leg = legs[side];
                if (leg != null)
                {
                    Bend(leg, ankles[side], Vector3.forward);
                    // The sole stays flat on the ground, whatever the leg does.
                    leg.end.transform.rotation = root.rotation * heelsUp * pose.turns[numbers[HumanBodyBones.LeftFoot + side]] * leg.end.rest;
                    if (numbers.TryGetValue(HumanBodyBones.LeftToes + side, out int toes))
                        bones[toes].transform.rotation = root.rotation * pose.turns[toes] * bones[toes].rest;
                }
                if (arms[side] != null) ReachOut(arms[side], side);
            }
        }

        // Brings a hand to the place it was asked to be. While the weight is
        // between 0 and 1, the hand is on a line from where the arm would
        // hang to that place, so it travels there the way a real hand does.
        void ReachOut(Limb arm, int side)
        {
            Vector3 target = Vector3.zero, elbow = Vector3.zero;
            float weight = 0f;
            Add(pose.hands[side], ref target, ref elbow, ref weight);
            Add(pose.leaving[side], ref target, ref elbow, ref weight);
            if (weight <= 0f) return;
            target /= weight;
            // From one place to another, from her hip to her face for example, the
            // hand goes in an arc through the front and the elbow stays low. A
            // straight line would lead through her shoulder, and the elbow would
            // whip around.
            if (pose.leaving[side].weight > 0f)
            {
                float onTheWay = Mathf.Sin(pose.hands[side].weight / weight * Mathf.PI) * Mathf.Min(weight, 1f);
                target += Vector3.forward * (TravelArc * scale * onTheWay);
                elbow += Vector3.down * (ElbowLow * weight * onTheWay);
            }
            weight = Mathf.Min(weight, 1f);

            Vector3 shoulder = Place(arm.upper), hangs = Place(arm.end);
            // An arm that reaches for something too far away would snap straight, and
            // its elbow would stop with a jerk. So over the last tenth of the arm's
            // length the place comes closer the further away it is.
            Vector3 line = target - shoulder;
            float longest = (arm.upperLength + arm.lowerLength) * 0.999f, nearlyStraight = longest * SoftFrom, far = line.magnitude;
            if (far > nearlyStraight)
                target = shoulder + line / far * (nearlyStraight + (longest - nearlyStraight) * (1f - Mathf.Exp(-(far - nearlyStraight) / (longest - nearlyStraight))));
            Vector3 elbowHangs = Across(Place(arm.lower) - shoulder, (hangs - shoulder).normalized);
            // On the way, the hand swings out a little so that it does not go through the body.
            Vector3 around = Vector3.right * ((side == 0 ? -0.04f : 0.04f) * scale * Mathf.Sin(weight * Mathf.PI));
            Bend(arm, Vector3.Lerp(hangs, target, weight) + around, Vector3.Slerp(elbowHangs, elbow.normalized, weight));
        }

        void Add(Reach reach, ref Vector3 target, ref Vector3 elbow, ref float weight)
        {
            if (reach.weight <= 0f || !numbers.TryGetValue(reach.near, out int near)) return;
            // The bone the hand stays near may itself be turned; the offset turns with it.
            Quaternion turned = Quaternion.Inverse(root.rotation) * bones[near].transform.rotation * Quaternion.Inverse(bones[near].rest);
            target += (Place(bones[near]) + turned * reach.offset * scale) * reach.weight;
            elbow += turned * reach.elbow.normalized * reach.weight;
            weight += reach.weight;
        }

        // Turns the two bones of a limb so that its end arrives at 'target' and the
        // joint in the middle points to 'pole'. Everything in the character's space.
        void Bend(Limb limb, Vector3 target, Vector3 pole)
        {
            Vector3 start = Place(limb.upper);
            Vector3 line = target - start;
            float longest = (limb.upperLength + limb.lowerLength) * 0.999f;
            float reach = Mathf.Clamp(line.magnitude, Mathf.Abs(limb.upperLength - limb.lowerLength) * 1.001f, longest);
            Vector3 along = line.normalized;
            Vector3 side = Across(pole, along);
            // The triangle start - joint - end has three known sides.
            float cos = (limb.upperLength * limb.upperLength + reach * reach - limb.lowerLength * limb.lowerLength) / (2f * limb.upperLength * reach);
            Vector3 joint = start + (along * cos + side * Mathf.Sqrt(Mathf.Max(0f, 1f - cos * cos))) * limb.upperLength;
            Vector3 end = start + along * reach;
            Point(limb.upper, limb.upperWay, limb.bendsTo, joint - start, side);
            Point(limb.lower, limb.lowerWay, limb.bendsTo, end - joint, side);
        }

        // Turns a bone that pointed along 'was' in the T-pose so that it points along 'now'.
        // The second pair of directions fixes how it is twisted around itself.
        void Point(Bone bone, Vector3 was, Vector3 wasSide, Vector3 now, Vector3 nowSide)
        {
            Quaternion turn = Quaternion.LookRotation(Across(nowSide, now.normalized), now)
                * Quaternion.Inverse(Quaternion.LookRotation(Across(wasSide, was), was));
            bone.transform.rotation = root.rotation * turn * bone.rest;
        }

        // The part of 'direction' that is at a right angle to 'axis', one unit long.
        static Vector3 Across(Vector3 direction, Vector3 axis)
        {
            Vector3 across = direction - axis * Vector3.Dot(direction, axis);
            return across.sqrMagnitude > 1e-8f ? across.normalized : Vector3.Cross(axis, Vector3.right).normalized;
        }

        Limb FindLimb(HumanBodyBones upper, HumanBodyBones lower, HumanBodyBones end, Vector3 bendsTo)
        {
            Bone a = Get(upper), b = Get(lower), c = Get(end);
            if (a == null || b == null || c == null) return null;
            Vector3 first = Place(b) - Place(a), second = Place(c) - Place(b);
            return new Limb
            {
                upper = a, lower = b, end = c, bendsTo = bendsTo, endRest = Place(c),
                upperWay = first.normalized, lowerWay = second.normalized,
                upperLength = first.magnitude, lowerLength = second.magnitude,
            };
        }

        Bone Get(HumanBodyBones id) => numbers.TryGetValue(id, out int i) ? bones[i] : null;

        // Where a bone is right now, in the character's space.
        Vector3 Place(Bone bone) => root.InverseTransformPoint(bone.transform.position);

        // Unity numbers the right side after the left: next to it, fingers 15 later.
        static HumanBodyBones RightOf(HumanBodyBones left) =>
            left + (left >= HumanBodyBones.LeftThumbProximal ? 15 : 1);
    }
}
