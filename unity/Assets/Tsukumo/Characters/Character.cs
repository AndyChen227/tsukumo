using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Tsukumo.Characters
{
    // The character as the rest of the app sees her. Other features only need:
    //   character.Show("happy");     her face changes, and her body shows it too
    //   character.Play("wave");      she does one movement
    // Breathing, blinking, shifting her weight and a small movement now and
    // then happen by themselves.
    [DisallowMultipleComponent]
    public sealed class Character : MonoBehaviour
    {
        const float FaceSeconds = 0.12f, PostureSeconds = 0.6f, FadeIn = 0.25f, FadeOut = 0.35f, CutSeconds = 0.3f;
        const float ArmsOut = 0.6f; // arms leave a movement more slowly than the rest of the body

        [Tooltip("Seconds between two blinks, shortest and longest.")]
        public Vector2 blinkPause = new Vector2(2f, 6f);
        [Tooltip("Seconds between two things she does by herself, shortest and longest.")]
        public Vector2 idlePause = new Vector2(8f, 20f);
        [Tooltip("Length of one breath in seconds.")]
        [Min(1f)] public float breathSeconds = 4f;

        // A movement that is running. cut counts the seconds since another one took over, or is -1.
        sealed class Playing { public Movement movement; public float time, cut = -1f; }

        readonly Dictionary<string, Movement> movements = new Dictionary<string, Movement>();
        readonly Dictionary<string, Movement> gestures = new Dictionary<string, Movement>();
        readonly Dictionary<string, Posture> postures = new Dictionary<string, Posture>();
        readonly List<Playing> playing = new List<Playing>();
        CharacterBones bones;
        LooseBones loose;
        IFace face;
        Posture posture, lastPosture;
        string shown = Expressions.Neutral;
        float amount, showUntil, blinkAt, idleAt, randomStart;
        float postureWeight, postureSince, lastWeight, lastSince;

        // The expression that was asked for last.
        public string Expression { get; private set; } = Expressions.Neutral;
        public IEnumerable<string> ExpressionNames => new[] { Expressions.Neutral }.Concat(face.Names);
        public IEnumerable<string> MovementNames => movements.Keys;

        // Whoever loads a model calls this once, while it stands in its T-pose.
        // loose: hair and other parts that should swing after the body, if any.
        public void Set(CharacterBones bones, IFace face, LooseBones loose = null)
        {
            this.bones = bones;
            this.face = face;
            this.loose = loose;
            Movements.AddTo(this);
            Emotions.AddTo(this);
            StandLike(Expression);
            postureWeight = 1f; // she is already standing that way when she appears
            randomStart = Random.Range(0f, 1000f); // so that she does not start every day the same way
            blinkAt = Time.time + Random.Range(blinkPause.x, blinkPause.y);
            idleAt = Time.time + Random.Range(idlePause.x, idlePause.y);
            Update();
        }

        // Changes her expression, for some seconds or (0) until the next change:
        // her face, the movement that belongs to it, and the way she stands.
        // Returns false if this character does not have that expression.
        public bool Show(string expression, float seconds = 0f)
        {
            if (!ExpressionNames.Contains(expression)) return false;
            Expression = expression;
            showUntil = seconds > 0f ? Time.time + seconds : float.PositiveInfinity;
            StandLike(expression);
            if (gestures.TryGetValue(expression, out Movement gesture)) Begin(gesture);
            return true;
        }

        // Starts a movement; one that is still running makes way for it.
        // Returns false if she does not know it.
        public bool Play(string name)
        {
            if (!movements.TryGetValue(name, out Movement next)) return false;
            Begin(next);
            return true;
        }

        // Teaches her a movement. It shows up in Play and in the menu.
        public void AddMovement(string name, Movement added) => movements[name] = added;

        // What her body does for an expression: a movement when it begins, and a
        // way of standing while it lasts. Either may be null. The way she stands
        // for "neutral" is the way she stands most of the day.
        public void Embody(string expression, Movement gesture, Posture standing)
        {
            if (gesture != null) gestures[expression] = gesture; else gestures.Remove(expression);
            if (standing != null) postures[expression] = standing; else postures.Remove(expression);
            if (expression == Expression) StandLike(expression);
        }

        // Changes softly to the way of standing that belongs to an expression.
        void StandLike(string expression)
        {
            postures.TryGetValue(expression, out Posture next);
            if (next == posture) return;
            lastPosture = posture; lastWeight = postureWeight; lastSince = postureSince;
            posture = next; postureWeight = 0f; postureSince = Time.time;
        }

        void Begin(Movement next)
        {
            foreach (Playing other in playing)
                if (other.cut < 0f) other.cut = 0f;
            playing.Add(new Playing { movement = next });
            idleAt = Time.time + next.Seconds + Random.Range(idlePause.x, idlePause.y);
        }

        void Update()
        {
            if (bones == null) return;
            float step = Time.deltaTime;
            if (Time.time >= showUntil) Show(Expressions.Neutral);
            if (Time.time >= idleAt) DoSomething();

            // Every frame builds the pose again, layer on layer.
            bones.Stand();
            lastWeight = Mathf.MoveTowards(lastWeight, 0f, step / PostureSeconds);
            postureWeight = Mathf.MoveTowards(postureWeight, 1f, step / PostureSeconds);
            StandAs(lastPosture, lastSince, lastWeight);
            StandAs(posture, postureSince, postureWeight);

            float eyesClosed = Blink();
            string wanted = Expression;
            for (int i = 0; i < playing.Count; i++)
            {
                Playing now = playing[i];
                Movement movement = now.movement;
                now.time += step;
                if (now.cut >= 0f) now.cut += step;
                if (now.time >= movement.Seconds || now.cut >= CutSeconds) { playing.RemoveAt(i--); continue; }
                float cut = now.cut < 0f ? 1f : Gently(1f - now.cut / CutSeconds);
                float weight = Gently(now.time / FadeIn) * Gently((movement.Seconds - now.time) / FadeOut) * cut;
                // Hands that rest somewhere, on her hips for example, take a moment
                // longer. So they go straight to where the movement wants them.
                float arms = Gently(now.time / movement.ArmsJoin) * Gently((movement.Seconds - now.time) / ArmsOut) * cut;
                bones.Mark();
                movement.Pose(bones, now.time);
                bones.Blend(weight, arms);
                eyesClosed = Mathf.Max(eyesClosed, movement.EyesClosed(now.time) * weight);
                if (movement.Face != null && now.cut < 0f && now.time < movement.Seconds - FadeOut) wanted = movement.Face;
            }
            Breathe();
            Fidget();
            bones.Apply();
            loose?.Update(step);
            UpdateFace(wanted, eyesClosed);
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
            if (playing.Count > 0 || (posture != null && !posture.Restless)) return;
            float pick = Random.value * movements.Values.Sum(m => m.ByHerself);
            foreach (Movement movement in movements.Values)
            {
                pick -= movement.ByHerself;
                if (movement.ByHerself > 0f && pick <= 0f) { Begin(movement); return; }
            }
        }

        // Fades the old expression out first, then the new one in.
        void UpdateFace(string wanted, float eyesClosed)
        {
            if (shown != wanted && amount <= 0f) shown = wanted;
            float target = shown == wanted && shown != Expressions.Neutral ? 1f : 0f;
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
