using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Tsukumo.Characters
{
    // The character as the rest of the app sees her. Other features only need:
    //   character.Play("wave");      she waves, with the face that belongs to it
    //   character.Play("happy");     she is happy for a moment, face and body
    // She does one thing at a time, and when it is over she stands as before.
    // Breathing, blinking, shifting her weight and a small movement now and
    // then happen by themselves.
    [DisallowMultipleComponent]
    public sealed class Character : MonoBehaviour
    {
        const float FaceSeconds = 0.12f, StanceSeconds = 0.6f, FadeIn = 0.25f, FadeOut = 0.35f, CutSeconds = 0.3f;

        [Tooltip("Seconds between two blinks, shortest and longest.")]
        public Vector2 blinkPause = new Vector2(2f, 6f);
        [Tooltip("Seconds between two things she does by herself, shortest and longest.")]
        public Vector2 idlePause = new Vector2(8f, 20f);
        [Tooltip("Length of one breath in seconds.")]
        [Min(1f)] public float breathSeconds = 4f;

        // A movement that is running. cut counts the seconds since another one took over, or is -1.
        sealed class Run { public string name; public Movement movement; public float time, cut = -1f; }

        readonly Dictionary<string, Movement> movements = new Dictionary<string, Movement>();
        readonly List<Run> running = new List<Run>();
        CharacterBones bones;
        LooseBones loose;
        IFace face;
        Posture stance = new HandsOnHipsPosture(), lastStance;
        string shown = Expressions.Neutral;
        float amount, blinkAt, idleAt, randomStart;
        float stanceWeight = 1f, stanceSince, lastWeight, lastSince;

        // Everything she can do, in the order it was added.
        public IEnumerable<string> MovementNames => movements.Keys;

        // What she is doing right now, or null while she just stands.
        public string Playing => running.LastOrDefault(run => run.cut < 0f)?.name;

        // The way she stands between movements; she changes to a new one
        // softly. null: her arms just hang.
        public Posture Stance
        {
            get => stance;
            set
            {
                if (value == stance) return;
                lastStance = stance; lastWeight = stanceWeight; lastSince = stanceSince;
                stance = value; stanceWeight = 0f; stanceSince = Time.time;
            }
        }

        // Whoever loads a model calls this once, while it stands in its T-pose.
        // loose: hair and other parts that should swing after the body, if any.
        public void Set(CharacterBones bones, IFace face, LooseBones loose = null)
        {
            this.bones = bones;
            this.face = face;
            this.loose = loose;
            Movements.AddTo(this);
            Emotions.AddTo(this);
            // An expression of this model that no movement uses gets a plain one,
            // so that everything her face can do can also be asked for.
            foreach (string name in face.Names)
                if (!movements.ContainsKey(name)) movements[name] = new FaceMovement(name);
            randomStart = Random.Range(0f, 1000f); // so that she does not start every day the same way
            blinkAt = Time.time + Random.Range(blinkPause.x, blinkPause.y);
            idleAt = Time.time + Random.Range(idlePause.x, idlePause.y);
            Update();
        }

        // Starts a movement; one that is still running makes way for it.
        // Returns false if she does not know it.
        public bool Play(string name)
        {
            if (!movements.TryGetValue(name, out Movement next)) return false;
            Begin(name, next);
            return true;
        }

        // Teaches her a movement, or replaces one she knows by that name.
        // It shows up in Play and in the menu.
        public void AddMovement(string name, Movement added) => movements[name] = added;

        void Begin(string name, Movement next)
        {
            foreach (Run other in running)
                if (other.cut < 0f) other.cut = 0f;
            running.Add(new Run { name = name, movement = next });
            idleAt = Time.time + next.Seconds + Random.Range(idlePause.x, idlePause.y);
            // People blink when they start to move. It also hides the moment her face changes.
            if (Time.time < blinkAt) blinkAt = Time.time;
        }

        void Update()
        {
            if (bones == null) return;
            float step = Time.deltaTime;
            if (Time.time >= idleAt) DoSomething();

            // Every frame builds the pose again, layer on layer.
            bones.Stand();
            lastWeight = Mathf.MoveTowards(lastWeight, 0f, step / StanceSeconds);
            stanceWeight = Mathf.MoveTowards(stanceWeight, 1f, step / StanceSeconds);
            StandAs(lastStance, lastSince, lastWeight);
            StandAs(stance, stanceSince, stanceWeight);

            float eyesClosed = Blink(), much = 0f;
            string wanted = Expressions.Neutral;
            for (int i = 0; i < running.Count; i++)
            {
                Run now = running[i];
                Movement movement = now.movement;
                now.time += step;
                if (now.cut >= 0f) now.cut += step;
                if (now.time >= movement.Seconds || now.cut >= CutSeconds) { running.RemoveAt(i--); continue; }
                float cut = now.cut < 0f ? 1f : Gently(1f - now.cut / CutSeconds);
                float weight = Gently(now.time / FadeIn) * Gently((movement.Seconds - now.time) / FadeOut) * cut;
                // Hands that rest somewhere, on her hips for example, take a moment
                // longer. So they go straight to where the movement wants them.
                float arms = Gently(now.time / movement.ArmsJoin) * Gently((movement.Seconds - now.time) / movement.ArmsLeave) * cut;
                bones.Mark();
                movement.Pose(bones, now.time);
                bones.Blend(weight, arms);
                eyesClosed = Mathf.Max(eyesClosed, movement.EyesClosed(now.time) * weight);
                // Her face belongs to the movement that has not been cut short.
                (string name, float value) = movement.Face(now.time);
                if (now.cut < 0f && name != null && value > 0f) { wanted = name; much = Mathf.Clamp01(value) * weight; }
            }
            Breathe();
            Fidget();
            bones.Apply();
            loose?.Update(step);
            UpdateFace(wanted, much, eyesClosed);
        }

        void StandAs(Posture standing, float since, float weight)
        {
            if (standing == null || weight <= 0f) return;
            bones.Mark();
            standing.Pose(bones, Time.time - since);
            bones.Blend(Gently(weight));
        }

        // Picks one of the movements she does by herself.
        void DoSomething()
        {
            idleAt = Time.time + Random.Range(idlePause.x, idlePause.y);
            if (running.Count > 0) return;
            float pick = Random.value * movements.Values.Sum(m => m.ByHerself);
            foreach (KeyValuePair<string, Movement> one in movements)
            {
                pick -= one.Value.ByHerself;
                if (one.Value.ByHerself > 0f && pick <= 0f) { Begin(one.Key, one.Value); return; }
            }
        }

        // Fades the old expression out first, then the new one in, as far as 'much' says.
        void UpdateFace(string wanted, float much, float eyesClosed)
        {
            if (shown != wanted && amount <= 0f) shown = wanted;
            float target = shown == wanted ? much : 0f;
            amount = Mathf.MoveTowards(amount, target, Time.deltaTime / FaceSeconds);
            face.Apply(shown, amount, eyesClosed);
        }

        // Shut within 0.08 s, stay shut briefly, open a little slower.
        float Blink()
        {
            float t = Time.time - blinkAt;
            if (t < 0f) return 0f;
            if (t < 0.08f) return t / 0.08f;
            if (t < 0.13f) return 1f;
            if (t < 0.27f) return 1f - (t - 0.13f) / 0.14f;
            bool again = Random.value < 0.15f; // sometimes twice in a row
            blinkAt = Time.time + (again ? 0.1f : Random.Range(blinkPause.x, blinkPause.y));
            return 0f;
        }

        // Breathing in is quicker than breathing out. The head turns the other
        // way, so the face stays level while the chest moves.
        void Breathe()
        {
            float phase = Mathf.Repeat(Time.time / breathSeconds, 1f);
            float breath = phase < 0.4f ? Mathf.SmoothStep(0f, 1f, phase / 0.4f) : Mathf.SmoothStep(1f, 0f, (phase - 0.4f) / 0.6f);
            bones.Turn(HumanBodyBones.Spine, 0.6f * breath, 0f, 0f);
            bones.Turn(HumanBodyBones.Chest, -2.6f * breath, 0f, 0f);
            bones.Turn(HumanBodyBones.Neck, 0.7f * breath, 0f, 0f);
            bones.Turn(HumanBodyBones.Head, 1.3f * breath, 0f, 0f);
            bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -3.5f * breath);
            bones.TurnBoth(HumanBodyBones.LeftUpperArm, 0f, 0f, 2.5f * breath);
        }

        // Nobody stands perfectly still. Her weight goes from one leg to the
        // other: the hips move over the leg that carries her, the other hip
        // drops and its knee bends, and the shoulders lean back the other way.
        // The head looks around a little and the arms hang loosely.
        void Fidget()
        {
            // She rests on one leg for a while and then changes to the other.
            float weight = Mathf.SmoothStep(-1f, 1f, Mathf.InverseLerp(-0.3f, 0.3f, Wander(0.06f, 1f)));
            bones.MoveHips(0.03f * weight, -0.004f, 0.004f * Wander(0.07f, 12f));
            bones.Turn(HumanBodyBones.Hips, 0f, 2f * Wander(0.06f, 2f), 4f * weight);
            bones.Turn(HumanBodyBones.Spine, 0f, 0f, -2.8f * weight);
            bones.Turn(HumanBodyBones.Chest, 0f, 1.5f * Wander(0.06f, 13f), -1.6f * weight);

            float turn = 5f * Wander(0.09f, 3f), nod = 2.5f * Wander(0.11f, 4f), tilt = 2f * Wander(0.07f, 5f) + 1.2f * weight;
            bones.Turn(HumanBodyBones.Neck, 0.4f * nod, 0.4f * turn, 0.4f * tilt);
            bones.Turn(HumanBodyBones.Head, 0.6f * nod, 0.6f * turn, 0.6f * tilt);

            bones.Turn(HumanBodyBones.LeftUpperArm, 2f * Wander(0.13f, 6f), 0f, 1.2f * Wander(0.1f, 7f));
            bones.Turn(HumanBodyBones.RightUpperArm, 2f * Wander(0.12f, 8f), 0f, 1.2f * Wander(0.11f, 9f));
            bones.Turn(HumanBodyBones.LeftLowerArm, 0f, 3f * Wander(0.15f, 10f), 0f);
            bones.Turn(HumanBodyBones.RightLowerArm, 0f, 3f * Wander(0.14f, 11f), 0f);
        }

        // A number that drifts between -1 and 1 and never repeats exactly.
        // speed: about how many times per second it changes direction.
        float Wander(float speed, float which) =>
            Mathf.Clamp(Mathf.PerlinNoise((Time.time + randomStart) * speed, which * 7.3f) * 4f - 2f, -1f, 1f);

        static float Gently(float t) => Mathf.SmoothStep(0f, 1f, t);
    }
}
