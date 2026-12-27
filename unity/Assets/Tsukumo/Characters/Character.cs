using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Tsukumo.Characters
{
    // The character as the rest of the app sees her. Other features only need:
    //   character.Show("happy");      change her face
    //   character.Play("stretch");    let her move
    // Breathing, blinking, small restless movements and a stretch now and then
    // happen by themselves.
    [DisallowMultipleComponent]
    public sealed class Character : MonoBehaviour
    {
        public const string Stretch = "stretch";
        const float FadeSeconds = 0.12f;

        [Tooltip("Seconds between two blinks, shortest and longest.")]
        public Vector2 blinkPause = new Vector2(2f, 6f);
        [Tooltip("Seconds between two stretches she does by herself, shortest and longest.")]
        public Vector2 stretchPause = new Vector2(240f, 480f);
        [Tooltip("Length of one breath in seconds.")]
        [Min(1f)] public float breathSeconds = 4f;

        readonly Dictionary<string, Movement> movements = new Dictionary<string, Movement> { [Stretch] = new StretchMovement() };
        CharacterBones bones;
        LooseBones loose;
        IFace face;
        string shown = Expressions.Neutral;
        float amount, showUntil, blinkAt, stretchAt, movementTime, randomStart;
        Movement movement;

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
            randomStart = Random.Range(0f, 1000f); // so that she does not start every day the same way
            blinkAt = Time.time + Random.Range(blinkPause.x, blinkPause.y);
            stretchAt = Time.time + Random.Range(stretchPause.x, stretchPause.y);
            Update();
        }

        // Changes her face, for some seconds or (0) until the next change.
        // Returns false if this character does not have that expression.
        public bool Show(string expression, float seconds = 0f)
        {
            if (!ExpressionNames.Contains(expression)) return false;
            Expression = expression;
            showUntil = seconds > 0f ? Time.time + seconds : float.PositiveInfinity;
            return true;
        }

        // Starts a movement. Returns false if it is unknown or she is still busy with one.
        public bool Play(string name)
        {
            if (movement != null || !movements.TryGetValue(name, out Movement next)) return false;
            movement = next;
            movementTime = 0f;
            return true;
        }

        public void AddMovement(string name, Movement added) => movements[name] = added;

        void Update()
        {
            if (bones == null) return;
            if (Time.time >= stretchAt)
            {
                Play(Stretch);
                stretchAt = Time.time + Random.Range(stretchPause.x, stretchPause.y);
            }
            bones.Stand();
            float eyesClosed = Blink();
            if (movement != null)
            {
                movementTime += Time.deltaTime;
                if (movementTime >= movement.Seconds) movement = null;
                else
                {
                    movement.Pose(bones, movementTime);
                    eyesClosed = Mathf.Max(eyesClosed, movement.EyesClosed(movementTime));
                }
            }
            Breathe();
            Fidget();
            bones.Apply();
            loose?.Update(Time.deltaTime);
            UpdateFace(eyesClosed);
        }

        // Fades the old expression out first, then the new one in.
        void UpdateFace(float eyesClosed)
        {
            if (Time.time >= showUntil) Show(Expressions.Neutral);
            if (shown != Expression && amount <= 0f) shown = Expression;
            float target = shown == Expression && shown != Expressions.Neutral ? 1f : 0f;
            amount = Mathf.MoveTowards(amount, target, Time.deltaTime / FadeSeconds);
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

        // Nobody stands perfectly still: the weight goes from one leg to the
        // other, the head looks around a little, the arms hang loosely.
        void Fidget()
        {
            float weight = Wander(0.05f, 1f);
            bones.Shift(0.016f * weight);
            bones.Turn(HumanBodyBones.Spine, 0f, 1.5f * Wander(0.06f, 2f), 1.2f * weight);
            bones.Turn(HumanBodyBones.Chest, 0f, 0f, 0.6f * weight);

            float turn = 5f * Wander(0.09f, 3f), nod = 2.5f * Wander(0.11f, 4f), tilt = 2f * Wander(0.07f, 5f) - 1.2f * weight;
            bones.Turn(HumanBodyBones.Neck, 0.4f * nod, 0.4f * turn, 0.4f * tilt);
            bones.Turn(HumanBodyBones.Head, 0.6f * nod, 0.6f * turn, 0.6f * tilt);

            bones.Turn(HumanBodyBones.LeftUpperArm, 2f * Wander(0.13f, 6f), 0f, 1.5f * Wander(0.1f, 7f));
            bones.Turn(HumanBodyBones.RightUpperArm, 2f * Wander(0.12f, 8f), 0f, 1.5f * Wander(0.11f, 9f));
            bones.Turn(HumanBodyBones.LeftLowerArm, 0f, 3f * Wander(0.15f, 10f), 0f);
            bones.Turn(HumanBodyBones.RightLowerArm, 0f, 3f * Wander(0.14f, 11f), 0f);
        }

        // A number that drifts between -1 and 1 and never repeats exactly.
        // speed: about how many times per second it changes direction.
        float Wander(float speed, float which) =>
            Mathf.Clamp(Mathf.PerlinNoise((Time.time + randomStart) * speed, which * 7.3f) * 4f - 2f, -1f, 1f);
    }
}
