using UnityEngine;

namespace Tsukumo.Characters
{
    // Ways of holding the hands that more than one movement uses.
    // weight goes from 0 (not at all) to 1 (fully).
    public static class Poses
    {
        // Both hands meet behind her, low on the back.
        public static void HandsBehindBack(CharacterBones bones, float weight)
        {
            for (int side = 0; side < 2; side++)
                bones.Hand(side == 0, HumanBodyBones.Hips, new Vector3(0.04f, -0.08f, -0.12f), new Vector3(0.6f, -0.3f, -0.8f), weight);
        }

        // A fist on the hip, elbow out to the side. back: how far the elbow is pulled to the back.
        public static void HandOnHip(CharacterBones bones, bool left, float weight, float back = 0.6f)
        {
            bones.Hand(left, HumanBodyBones.Hips, new Vector3(0.15f, 0.1f, 0.02f), new Vector3(1f, -0.1f, -back), weight);
            float curl = Mathf.Lerp(1f, 4f, weight);
            bones.Fingers(left, curl, curl, curl, curl);
        }

        // An open hand in front of her mouth, palm towards her face.
        public static void HandOverMouth(CharacterBones bones, bool left, float weight)
        {
            bones.Hand(left, HumanBodyBones.Head, new Vector3(0.04f, -0.1f, 0.13f), new Vector3(0.5f, -1f, 0.1f), weight);
            bones.Turn(left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand, 90f * weight, 0f, 0f);
            bones.Fingers(left, 1f, 1f, 1f, 1f);
        }

        // An open hand held up below her chin, palm towards her: "oh!". Her mouth stays in view.
        public static void HandBelowChin(CharacterBones bones, bool left, float weight)
        {
            bones.Hand(left, HumanBodyBones.Head, new Vector3(0.05f, -0.17f, 0.12f), new Vector3(0.5f, -1f, 0.1f), weight);
            bones.Turn(left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand, 90f * weight, 0f, 0f);
            bones.Fingers(left, 1f, 1f, 1f, 1f);
        }
    }
}
