<p align="right"><a href="expressions.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [⚙️ Features](README.md) › 😊 Expressions</sub>

# 😊 Expressions

## 👀 What it does

She has no expression that stays on her face. Between two movements her face is the everyday one, and she only blinks. **An expression comes with a movement**: every [movement](movements.md) says what her face shows at each moment. When the movement is over, her face is the everyday one again.

<img src="../assets/wave-face.png" alt="Six moments of sample character A waving, each with a close-up of her face below: a blink at the start, a smile as the hand comes up, smiling while the raised hand waves, eyes smiling shut in the middle, eyes open again and still smiling, and at the end the fist is back on her hip and her face is the everyday one" width="90%">

<sub>Sample character A waving once, saved from the running app. The numbers are seconds since the start. In these 3 seconds her face changes several times.</sub>

So her face and her body always fit together. Before, she could be made "angry" first and then asked to wave, and she waved with a stern face, which looked wrong. Now every movement brings the face that goes with it.

Six of the seventeen movements are there to show a feeling. They are the same kind of thing as the wave or the yawn: played once from beginning to end, with face and body together, and then she stands with her fists on her hips again.

<img src="../assets/expressions.en.png" alt="Six full pictures of sample character A, each with a close-up of her face below. Happy: both fists under her chin, eyes smiling shut. Angry: fists on her hips, eyes shut and face turned away. Sad: head hanging, arms hanging. Surprised: one hand held up below her chin, eyes wide and mouth open. Relaxed: eyes shut, arms hanging. Wink: two fingers held up beside her face, one eye shut" width="100%">

<sub>The six movements of sample character A that show a feeling, one moment from each, saved from the running app.</sub>

| Name in the menu | Name in code | Length | What face and body do |
| --- | --- | :-: | --- |
| Happy | `happy` | 3.8 s | Her face lights up, both fists come up under her chin and she bounces twice on her toes. Then she sways with her eyes smiling shut |
| Angry | `angry` | 3.6 s | She stamps her right foot and leans towards you. Then she turns her face away with her eyes shut, taps her foot twice and peeks back with her eyes half open |
| Sad | `sad` | 4.6 s | She breathes in and lets it out as a long sigh. Head and shoulders sink, her hands slip off her hips and her eyes are half shut. Then she pulls herself together |
| Surprised | `surprised` | 3.2 s | She starts back and one hand flies up below her chin. She blinks twice as if she could not believe it, leans in for a look, and in the end has to smile |
| Relaxed | `relaxed` | 4.8 s | A deep breath with her eyes shut. As she lets it out her shoulders drop, her hands slip off her hips and her weight goes onto one leg |
| Wink | `wink` | 2.8 s | Two fingers go up beside her eye, her head tilts towards them, she winks, and a smile stays for a moment. The other fist keeps to her hip |

For now they are picked in the [right-click menu](right-click-menu.md). The rest of the app uses the same sentence, and this is how she will react later, when she chats or speaks up by herself:

```csharp
character.Play("happy");   // happy for a moment: face and body together, and after 3.8 seconds she stands as before
```

All of this is kept small. Most movements use only a third to two thirds of a face, see [A face that changes](#a-face-that-changes) below.

## 🧠 How it works

### A face that changes

Besides "where is the body at second t", every movement answers two questions about the face:

| Question | Answer | Its name in code |
| --- | --- | --- |
| What is on her face at this moment, and how much of it | The name of an expression and a number between 0 and 1 | `Face(time)` |
| How far are her eyes shut at this moment | 0 is open, 0.5 half shut, 1 shut | `EyesClosed(time)` |

"How much" follows this agreement:

| Number | Meaning | Used by |
| :-: | --- | --- |
| About 0.3 | A hint, just visible | The little smile in the nod and on tiptoe, the slight frown while she shakes her head, the bit of curiosity while she looks around |
| About 0.6 | Clear, but not overdone | The smile in the wave and the hop, "angry", "relaxed" and "surprised" |
| 1 | All this face can do | The moment the eye shuts in the wink, because a half-shut eye does not look like a wink. The two bounces in "happy" come close to it too |

Both answers depend on the time, so a face can change several times within one movement:

| Movement | How the face changes |
| --- | --- |
| Wave | She smiles for as long as her hand is up. Halfway, her eyes smile shut for about half a second |
| Bow | Eyes shut while she is down, with her everyday face. The smile comes only when she is up again |
| Stretch | Eyes shut, with a hint of ease. The smile is clearest when she opens her eyes |
| Yawn | Her eyelids get heavy first and then shut. Afterwards she blinks twice, and only then does her face relax |
| Surprised | First surprise, with two blinks in the middle. In the last second it turns into a smile |
| Wink | First the wink, then a smile |

<img src="../assets/surprised.png" alt="Six moments of sample character A playing surprised, each with a close-up of her face below: a blink at the start, then wide eyes and an open mouth with the right hand held up below her chin, kept until second 1.5, at second 2.3 the mouth is closed in a smile, and at the end the fist is back on her hip" width="90%">

<sub>Sample character A playing "surprised" once. Her eyes are shut in the first picture: that is the blink every movement starts with. The hand is held below her chin and not over her mouth, so that the open mouth can be seen.</sub>

### Body and face say the same thing

When only the face changed, she looked as if she wore a mask: an angry face on a body that stood there as if nothing had happened. A real person's mood shows in the whole body. So face and body are written in the same movement and run on the same clock:

<img src="../assets/angry.png" alt="Six moments of sample character A playing angry, seen from an angle: right foot lifted; the foot stamps down and she bends forward; the face turned away; still turned away; turning back; standing upright" width="90%">

<sub>Sample character A playing "angry" once, seen from an angle. Her fists never leave her hips. What changes is everything around them: the stamp, the lean forward, the elbows going back, the face turning away.</sub>

The body half has nothing to do with how the face is made, so models with either kind of face use the same movements.

### One name, two kinds of faces

Different models make expressions in completely different ways. If every movement had to know "how does this model's face work", every new kind of model would mean changing all the movements.

So there is an agreement in between, which programmers call an **interface**: whatever kind of face it is, it must understand the same sentence, "show this much of the expression with this name". How it does that is the face's own business.

<img src="../assets/faces.en.svg" alt="On the left a name and a number, happy and 0.6, with two arrows. Kind 1: the shape changes step by step from calm to a smile. Kind 2: the smiling square is picked from a row of drawn faces" width="100%">

**Kind 1: the shape changes.** The sample characters work like this. Besides the ordinary face, the model file stores a few "reshaped faces", for example one with the corners of the mouth up and one with the eyebrows down. The app can mix anywhere between 0% and 100%, so "how much" is simply the share that is mixed in. These stored shapes are called **blend shapes**, and the VRM format groups them into named expressions. The code for this is [`VrmFace`](../../unity/Assets/Tsukumo/Characters/VrmFace.cs).

**Kind 2: another picture is picked.** My own character works like this. Her eyes and her mouth are small flat patches, and each shows one square of a large picture that looks like a sheet of face stickers. Every point of a patch remembers "which spot of the picture belongs to me". These numbers are called **texture coordinates**, or UV. Shift them all by one square, and the patch shows a different drawing. Eyes and mouth are separate patches, so they can be combined freely. A drawing is finished and cannot be shown "at 60%", so this kind of face keeps three drawings of different strength for every name, a hint, a clear one and the full one, and picks one by the size of the number. To blink, it shows the "half shut" and the "shut" square one after the other.

To a movement the two kinds look exactly the same.

### The two things every face must do

The interface itself is short. This is all of it:

```csharp
public interface IFace
{
    // The names this face can show. "neutral" is always possible and not listed.
    IReadOnlyList<string> Names { get; }

    // Called every frame. amount: 0 is neutral, 1 is the full expression;
    // movements mostly ask for something in between. eyesClosed: 0 is
    // open, 1 is shut; this is how blinking and sleepy eyes arrive.
    void Apply(string name, float amount, float eyesClosed);
}
```

### How the face follows a movement

For every frame, [`Character`](../../unity/Assets/Tsukumo/Characters/Character.cs) asks the movement that is playing what is on her face now, and how much of it. Then it does three things:

1. **It multiplies by the movement's weight.** A movement fades in and out, see [How movements join](movements.md#how-movements-join). So the face fades in and out with it, and no movement has to look after its own beginning and end.
2. **It gets there step by step.** In every frame, "how much" moves only a small step towards what was asked for: from 0 to 1 takes 0.12 seconds. So even when the number a movement asks for changes all at once, the face does not jump.
3. **It takes the old name back first.** When a movement goes from one expression to another on the way, the old one comes down to 0 before the new name goes up:

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    a["The old expression<br>surprise at 70%, say"] -- "0.12 s at most" --> b["The everyday face"]
    b -- "0.12 s at most" --> c["The new expression<br>a smile at 40%, say"]
```

A picture cannot be shown "by half", so the second kind of face simply swaps squares at the moment the number crosses a certain line.

One more small trick: she blinks at the very start of every movement. People often blink when they begin to move, and this blink also covers the moment her face starts to change.

### Closed eyes in a movement, and everyday blinking

The eyes have two sources: the everyday [blink](movements.md#blinking) every few seconds, and what a movement asks for, such as eyes shut while she stretches or heavy eyelids in the yawn. Every frame takes whichever of the two is shut further and hands it to the face as "how far the eyes are shut". So she keeps blinking while she moves.

Some expressions close the eyes already. The sample characters' happy face smiles with the eyes squeezed shut. Closing the eyes on top of that would push the eyelids too far, so `VrmFace` weakens it for those expressions. This is where the "eyes smiling shut" in the middle of the wave come from: she smiles, and the movement asks for closed eyes as well.

### Where the names come from

Six names are agreed: `happy`, `angry`, `sad`, `surprised`, `relaxed` and `wink`. UniVRM reads the expression names that a VRM model brings along. Older VRM files use another set of names, such as `joy` and `sorrow`. UniVRM turns them into the newer ones, `happy` and `sad`.

A model may also bring expressions beyond these six. When the model is loaded, every expression that has no movement of the same name gets a very plain one by itself: the face is shown for 2.6 seconds and her head tilts a little. It appears in the right-click menu too, without any change to the code.

## 🔌 Supporting another kind of face

If your model does it in a third way, write one new class that does the two things above. This is an outline, not a finished program:

```csharp
using System.Collections.Generic;
using Tsukumo.Characters;

public sealed class MyFace : IFace
{
    public IReadOnlyList<string> Names { get; } = new[] { Expressions.Happy, Expressions.Sad };

    public void Apply(string name, float amount, float eyesClosed)
    {
        // Change the model here: show this much (amount) of the expression
        // called name, and shut the eyes this far (eyesClosed).
    }
}
```

Then, where the model is loaded, hand it to the character together with the bones:

```csharp
model.AddComponent<Character>().Set(bones, new MyFace());
```

Everything else, the fading, the blinking, all the movements and the right-click menu, uses the new face right away.

## 🔌 Giving a movement a face

One more answer in a movement of your own is all it takes. The line below is from the shrug example on the [Movements](movements.md#-adding-a-movement-of-your-own) page and was tried in the real app: a small smile while her shoulders are up.

```csharp
public override (string, float) Face(float time) => (Expressions.Happy, 0.4f * Bump(time, 0f, 0.5f, 1.6f));
```

To change the face on the way, answer by the time. This is how "surprised" is written:

```csharp
public override (string, float) Face(float time) => time < 2.05f
    ? (Expressions.Surprised, 0.7f * Hold(time, 0f, 0.1f, 1.7f, 2.05f))
    : (Expressions.Happy, 0.4f * Hold(time, 2.05f, 2.4f, 2.7f, 3.1f));
```

`Bump` and `Hold` are helpers for timing, see the [Movements](movements.md#-adding-a-movement-of-your-own) page. The name can be any expression the model brings along.

To give one of the model's own expressions a proper movement, add a movement under that name. It replaces the plain one the expression got by itself:

```csharp
character.AddMovement("the name of that expression in the model", new MyMovement());
```

## ⚠️ Limits

- No expression can be kept on. When a movement is over, her face is the everyday one again, and there is no way yet to keep her happy for longer.
- Only one expression is on her face at a time. "Angry" and "surprised" cannot be mixed. A movement can use two, one after the other.
- An expression a model brings along beyond the six agreed names only has the plain movement, unless you write one for it.
- The mouth does not move for speech yet, because she cannot speak yet.
- Not every model has every expression. When a movement asks for one the model lacks, the body plays it anyway and the face stays the everyday one.
- The sample characters' wink uses the model's "left eye shut" shape.
- The code for the second kind of face is not in the repository, because it was written for my one private model. What is public is the interface and the first kind.

## 📂 Where the code is

| File | Part | What it does |
| --- | --- | --- |
| [`Movement.cs`](../../unity/Assets/Tsukumo/Characters/Movement.cs) | `Face`, `EyesClosed` | The two answers every movement gives about the face |
| [`Character.cs`](../../unity/Assets/Tsukumo/Characters/Character.cs) | `Update` | Asks the playing movement every frame and multiplies the face by the movement's weight |
| | `UpdateFace` | Gets there step by step, and takes the old name back first |
| | `Begin` | The blink at the start of a movement |
| | `Set` | Gives every expression without a movement of the same name the plain one |
| [`IFace.cs`](../../unity/Assets/Tsukumo/Characters/IFace.cs) | `IFace` | The two things every face must do |
| | `Expressions` | The agreed names |
| [`VrmFace.cs`](../../unity/Assets/Tsukumo/Characters/VrmFace.cs) | `VrmFace` | Faces of VRM models |
| [`Emotions.cs`](../../unity/Assets/Tsukumo/Characters/Emotions.cs) | `HappyMovement` to `WinkMovement` | The six movements that show a feeling |
| | `FaceMovement` | The plain movement: shows one face for a while |
| [`Movements.cs`](../../unity/Assets/Tsukumo/Characters/Movements.cs) | `Face` and `EyesClosed` in each movement | The faces of the eleven everyday movements |
| [`CharacterLoader.cs`](../../unity/Assets/Tsukumo/Characters/CharacterLoader.cs) | `BringToLife` | Gives a loaded model its kind of face |
