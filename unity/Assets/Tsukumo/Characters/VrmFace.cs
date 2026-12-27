using System.Collections.Generic;
using System.Linq;
using UniVRM10;

namespace Tsukumo.Characters
{
    // Faces of VRM models: the expressions are stored in the model file.
    public sealed class VrmFace : IFace
    {
        readonly Vrm10RuntimeExpression model;
        readonly Dictionary<string, ExpressionKey> keys = new Dictionary<string, ExpressionKey>();
        ExpressionKey? shown;

        public IReadOnlyList<string> Names { get; }

        public VrmFace(Vrm10Instance character)
        {
            model = character.Runtime.Expression;
            foreach (ExpressionKey key in model.ExpressionKeys)
                // Blinks, mouth shapes and eye directions are parts, not whole expressions.
                if (!key.IsProcedual && key.Preset != ExpressionPreset.neutral)
                    keys[key.Name.ToLowerInvariant()] = key;
            if (model.ExpressionKeys.Contains(ExpressionKey.BlinkLeft))
                keys[Expressions.Wink] = ExpressionKey.BlinkLeft;
            Names = keys.Keys.ToList();
        }

        public void Apply(string name, float amount, float eyesClosed)
        {
            if (shown.HasValue) model.SetWeight(shown.Value, 0f);
            shown = keys.TryGetValue(name, out ExpressionKey key) ? key : (ExpressionKey?)null;
            if (shown.HasValue) model.SetWeight(key, amount);
            // These already close an eye; blinking on top would push the lid too far.
            if (name == Expressions.Happy || name == Expressions.Wink) eyesClosed *= 1f - amount;
            model.SetWeight(ExpressionKey.Blink, eyesClosed);
        }
    }
}
