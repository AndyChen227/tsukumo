using System.Collections.Generic;
using UnityEngine;

namespace Tsukumo.Characters
{
    // Lets loose parts such as hair and skirts swing after the body. Every bone
    // is pulled back to where the body holds it, but it arrives late and goes a
    // little too far first. VRM models bring this with them and do not need it.
    public sealed class LooseBones
    {
        const float Step = 1f / 60f; // stiffness and drag are meant per 1/60 s

        sealed class Joint { public Transform bone; public Quaternion local; public Vector3 axis, tail, before; public float length; }

        readonly List<Joint> joints = new List<Joint>();
        readonly float stiffness, drag;
        float lastStep = Step;

        // roots: the first bone of every strand; the bones below each follow along.
        // stiffness: how hard a bone is pulled back, around 1. drag: 0 swings for long, 1 not at all.
        public LooseBones(IEnumerable<Transform> roots, float stiffness = 1f, float drag = 0.4f)
        {
            this.stiffness = stiffness;
            this.drag = drag;
            foreach (Transform strand in roots)
                foreach (Transform bone in strand.GetComponentsInChildren<Transform>()) // parents come first
                {
                    // The far end of a bone is where its child begins; the last bone gets 7 cm.
                    Vector3 end = bone.childCount > 0 ? bone.GetChild(0).localPosition : bone.InverseTransformVector(bone.position - bone.parent.position).normalized * 0.07f;
                    Vector3 tail = bone.TransformPoint(end);
                    joints.Add(new Joint { bone = bone, local = bone.localRotation, axis = end.normalized,
                        length = (tail - bone.position).magnitude, tail = tail, before = tail });
                }
        }

        // Call every frame, after the body was posed.
        public void Update(float seconds)
        {
            float step = Mathf.Clamp(seconds, Step / 4f, Step * 3f);
            float ratio = step / Step;
            float keep = Mathf.Pow(1f - drag, ratio) * step / lastStep;
            float pull = stiffness * Step * ratio * ratio;
            lastStep = step;
            foreach (Joint joint in joints)
            {
                Quaternion held = joint.bone.parent.rotation * joint.local;
                Vector3 from = joint.bone.position;
                Vector3 next = joint.tail + (joint.tail - joint.before) * keep   // keeps moving
                    + held * joint.axis * pull;                                  // is pulled back
                joint.before = joint.tail;
                joint.tail = from + (next - from).normalized * joint.length;     // cannot stretch
                joint.bone.rotation = Quaternion.FromToRotation(held * joint.axis, joint.tail - from) * held;
            }
        }
    }
}
