<p align="right"><a href="movements.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [⚙️ Features](README.md) › 💃 Movements</sub>

# 💃 Movements

## 👀 What it does

She is not a picture stuck onto the desktop. As long as the app runs, she keeps moving:

- **Breathing**: her chest rises and falls once every 4 seconds.
- **Blinking**: every 2 to 6 seconds, and now and then twice in a row.
- **Standing like a person**: both fists rest on her hips. She rests on one leg for a while and then changes to the other.
- **Finding something to do**: every 8 to 20 seconds she does a small movement by herself, such as looking around, rocking on her toes or yawning.
- **Eleven movements to pick from**: under "Movement" in the [right-click menu](right-click-menu.md) she does any of them right away.
- **Her body follows her expression**: when angry she stamps her foot and leans towards you, when sad her head hangs and her hands leave her hips. See [Expressions](expressions.md).
- **Hair and skirt** swing after the body.

<img src="../assets/movements.en.png" alt="One moment from each of the eleven movements of sample character A: wave, nod, shake, bow, hop, stretch, look around, tiptoe, neck, sway, yawn" width="100%">

<sub>The eleven movements sample character A knows, one moment from the middle of each, saved from the running app.</sub>

None of this is a recorded animation file. The app works it all out again for every frame. That is why it works for any human-shaped model, and why the repository needs no movement files made by others.

## 🧠 How it works

### Bones: what makes a model move

Inside a 3D character there is an invisible skeleton of **bones**: spine, neck, head, upper arm, lower arm, fingers and so on. Turn a bone, and the part of the body attached to it moves along. "Lower her head" really means "turn the head bone by some angle".

The trouble is that every model stores its bones in its own way. The same "raise the left arm by 30 degrees" can mean turning in completely different directions in two models.

[`CharacterBones`](../../unity/Assets/Tsukumo/Characters/CharacterBones.cs) makes this the same for all of them. Its rules:

- Every angle counts from the **T-pose**: standing with both arms straight out. Nearly all human-shaped models are made in this pose.
- Directions are the character's own: x is to her right, y is up, z is the way she faces.
- Lengths are written for a person of ordinary height, in metres. For a smaller or taller character the app scales them by the length of her legs.

So whoever writes a movement only says "head 10 degrees forward" and does not have to care which way this model's bones point. The same code works for sample characters A and C and for my own character.

There are two ways to describe a pose, and this project uses both:

| Way | Example | Used for | Proper name |
| --- | --- | --- | --- |
| Say how far each bone turns | "Head 10 degrees forward" | Spine, neck, head, shoulders, arms, fingers | **Forward kinematics** (FK) |
| Say where the end has to be, and let the app work out the joints | "The feet stay where they are", "right hand in front of the mouth" | Both legs, and whenever a hand has to be at a certain place | **Inverse kinematics** (IK) |

### The relaxed way of standing

Every frame starts from the same pose: a person standing at ease, arms hanging.

<img src="../assets/compare-standing.en.png" alt="Three front views of sample character A. Left: the arms stick out straight to both sides. Middle: the arms hang beside the body, elbows a little bent, hands at the front of the thighs. Right: both fists on the hips, elbows out to the sides" width="90%">

<sub>Sample character A. Left: the first two versions of this step. Middle: the relaxed way of standing, where every frame starts. Right: how she stands now, with her [hands on her hips](#hands-on-her-hips).</sub>

The first two versions did only one thing: they turned both upper arms 72 degrees down from level. The arms were straight and stood 18 degrees away from the body each, as if she were holding two sticks. Nobody stands like that. The relaxed pose follows a real person in four ways:

| What changed | Value |
| --- | --- |
| Upper arms hang lower | Turned down by 80 degrees, which leaves 10 degrees to the body. Each character can have its own value, see `armsDown` in `CharacterLoader` |
| Upper arms a little to the front | 4 degrees |
| Upper arms turned inwards around themselves | 25 degrees. With that, a bent elbow brings the forearm forward and a little inwards, and the hand ends up at the front of the thigh |
| Elbows and fingers bent | Elbows 22 degrees, every finger joint 16 degrees |

### Hands on her hips

Arms that only hang still looked a little lifeless on the desktop. So most of the day she stands like this: **both fists on her hips**, elbows out to the sides.

This is not part of the pose above. It is a **posture**: a way of standing that belongs to an expression, the same kind of thing that makes her head hang while she is sad. See [Expressions](expressions.md#the-body-is-part-of-the-expression). Hands on the hips is simply the posture of the expression `neutral`. Three things follow from that:

- When her expression changes, the hands leave the hips by themselves. While she is sad, her arms hang. When she is calm again, the fists go back.
- A movement that says nothing about the arms leaves the fists where they are: when she looks around, rocks on her toes or rolls her neck, they stay on her hips. A movement that needs a hand takes it from the hip and puts it back afterwards: in the wave, the left fist stays on the hip while the right hand waves.
- It can be changed with one line of code, see [Giving an expression a body](expressions.md#-giving-an-expression-a-body). This line takes the posture away, and her arms hang again:

```csharp
character.Embody("neutral", null, null);
```

The fists are not placed with angles. Each wrist is put at a place measured from the hip bone: 15 cm to the side, 10 cm up and 2 cm to the front. So when her weight goes from one leg to the other and the hips move and tilt, the fists go along. How that works is described under [Putting a hand somewhere](#putting-a-hand-somewhere).

### What happens in one frame

A **frame** is one picture of the animation. The app draws 60 of them per second. For every frame, [`Character`](../../unity/Assets/Tsukumo/Characters/Character.cs) works out the pose from the beginning:

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    a["Back to the relaxed<br>way of standing"] --> b["Add the posture of the<br>current expression, while<br>the last one fades out"]
    b --> c["Add the movement<br>she is doing"]
    c --> d["Add breathing"]
    d --> e["Add the restlessness<br>of standing"]
    e --> f["Work out how knees and<br>elbows bend, and write the<br>result to the model's bones"]
    f --> g["Hair and skirt<br>swing after it"]
    g --> h["Expression<br>and eyelids"]
```

Every layer **adds** a little on top of the one before. That is why she still breathes while she stretches, and why a blink never interrupts anything else.

### Breathing

Breathing in is quicker than breathing out: one breath takes 4 seconds, 1.6 in and 2.4 out. While she breathes in, her chest leans back by 2.6 degrees, her shoulders rise a little, and her head turns a little the other way. That last part matters: without it her face would bob up and down with her chest, and it would look like nodding.

### Blinking

<img src="../assets/blink.png" alt="Five close-ups of the eyes of sample character A: open, almost shut, shut, opening, open" width="90%">

<sub>Sample character A blinking once. The numbers are milliseconds since the start; 1 second = 1000 milliseconds.</sub>

Closing is quick, opening is slower: shut within 0.08 seconds, shut for 0.05, open again within 0.14. The next blink comes at a random moment 2 to 6 seconds later, and with a chance of 15% she blinks again right away. With a fixed pause it would look like a metronome after a while.

### The restlessness of standing

No real person stands completely still. The app imitates this with a few **numbers that wander slowly**: each drifts smoothly between -1 and 1 and never repeats. The proper name for such numbers is **Perlin noise**.

The most visible one **moves her weight**. Someone who stands for a while does not keep the weight evenly on both legs. They rest on one leg and change to the other after a while. So does she:

| Part of the body | Moves at most |
| --- | --- |
| Hips move over the leg that carries her | 3 cm |
| Hips tilt, the side that carries nothing drops | 4 degrees |
| Upper body leans back the other way | 4.4 degrees |
| Knee of the leg that carries nothing | Bends by itself. How far is worked out, see the next section |
| Head turning left and right | 5 degrees |
| Head nodding, head tilting | 2.5 degrees, 3.2 degrees |
| Upper arms, elbows, while the arms hang | 2 degrees, 3 degrees |

Each part has a number of its own, and each number drifts at its own speed, so the parts do not move together. Fists that rest on her hips go along with the hips.

<img src="../assets/standing.en.png" alt="Two moments of sample character A standing with her fists on her hips, and a picture with both silhouettes laid over each other: the blue and the orange silhouette are clearly apart, the feet are in the same place" width="80%">

<sub>Sample character A standing, two moments about 10 seconds apart. In the middle both silhouettes are laid over each other: blue is the earlier one, orange the later one. The feet did not move. The body went from one leg to the other.</sub>

### Feet stay put, knees bend by themselves

If the hips simply moved sideways while both legs stayed straight, the feet would slide over the floor. So the legs work the other way round: **fix the feet first, then work out the legs**.

<img src="../assets/legs.en.svg" alt="Three small figures seen from the side: standing, hips 12 cm lower, hips lower and further back. The feet of all three are in the same place and the knees are bent differently. Legend: known are the place of the foot, the place of the hips and the lengths of thigh and shin; worked out is the place of the knee" width="100%">

The app knows three things: where the foot stands, where the hips are right now, and how long thigh and shin are. Thigh, shin and the line from the hip to the ankle make a triangle. With all three sides known, the shape of the triangle is fixed, and there is only one place the knee can be. This is the inverse kinematics from the table above.

So whoever writes a movement only says "hips 3 cm to the right", "hips 5 cm down" or "right foot 8 cm up", and the legs follow:

- When her weight moves, the leg that carries her is almost straight and the knee of the other one relaxes.
- In the bow the hips go back by 5 cm, or she would fall forward.
- Before a hop she crouches, and she crouches again to catch the landing.
- The angry stamp is the right foot going 8 cm up and down again.

Two more safeguards: a leg cannot get longer, so the hips come down when they are too far from a foot. And the soles stay flat on the ground, except on tiptoe.

### Putting a hand somewhere

Arms are normally posed with angles. Some poses are hard to describe that way, such as "a hand over her mouth": where the hand has to be depends on where the head is right now. For those, arms use the same trick as legs: **say where the hand should be, and the arm follows**.

The place is measured from a bone, and it is the wrist that goes there. For example: "right wrist 13 cm in front of the head bone, 10 cm below it and 4 cm to the outside". The head bone sits at the top of the neck, so the wrist arrives just below and in front of the chin, and the palm covers the mouth. Because the place is measured from the head, the hand follows the head when she leans it back to yawn.

The app also has to be told roughly where the elbow should point, because with the hand in one place the elbow can still point outwards or downwards.

A few ways of holding the hands are kept in [`Poses.cs`](../../unity/Assets/Tsukumo/Characters/Poses.cs) and shared by several movements:

| Name | What it is | Used by |
| --- | --- | --- |
| `HandsBehindBack` | Both hands meet behind her, low on the back | The sway, the way she stands when relaxed |
| `HandOnHip` | A fist on the hip, elbow out to the side. How far the elbow is pulled back can be set | The way she stands most of the day, the way she stands when angry, the other hand in the wink |
| `HandOverMouth` | A hand in front of her mouth, palm towards her face | The yawn, the way she stands when surprised |

On its way from where it hangs to that place, the hand follows a line that bulges a little outwards, so it does not pass through the body.

### How movements join

A movement with a beginning and an end is a [`Movement`](../../unity/Assets/Tsukumo/Characters/Movement.cs): a small piece of code that answers "where is each part at second t". It only deals with the parts it needs and leaves the rest as they are.

Every movement is mixed in with a **weight** between 0 and 1:

- During the first 0.25 seconds the weight rises from 0 to 1, and during the last 0.35 seconds it falls back to 0. So a movement can start from any way of standing, and it ends smoothly in whatever way she stands at that moment.
- Arms, hands and fingers have a weight of their own, and it is slower: 0.45 seconds to join and 0.6 seconds to leave. Her hands usually rest somewhere, on her hips for example, while a movement describes its arms starting from hanging down. If the arms joined as fast as the rest of the body, the fists would first drop from the hips and only then go where the movement wants them. With the slower weight they go there in one line. A movement can set its own time: the stretch takes a full second, so the hands rise straight from the hips, and the fright takes only 0.25 seconds.
- When another movement arrives while she is doing one, the old one makes way within 0.3 seconds, without a jump.
- The postures of expressions are mixed in the same way. When the expression changes, one posture hands over to the next within 0.6 seconds.

Some movements bring a face along: while she waves or hops, she smiles.

### What she does by herself

After each thing she does, she waits 8 to 20 seconds and then picks one of the movements below that have points. The more points, the better the chance.

| Name in the menu | Name in code | Length | By herself? |
| --- | --- | :-: | --- |
| Wave | `wave` | 2.9 s | Only when asked |
| Nod | `nod` | 1.15 s | Only when asked |
| Shake | `shake` | 1.5 s | Only when asked |
| Bow | `bow` | 2.6 s | Only when asked |
| Hop | `hop` | 1.3 s | Only when asked |
| Stretch | `stretch` | 6.4 s | 1 point, the rarest |
| Look around | `look around` | 5 s | 4 points, the most common |
| Tiptoe | `tiptoe` | 2.6 s | 3 points |
| Neck | `neck` | 5 s | 2 points |
| Sway | `sway` | 6.5 s | 3 points |
| Yawn | `yawn` | 4.2 s | 2 points |

The six movements with points have 15 points together. So each time the chance is 4 in 15 for looking around and 1 in 15 for the stretch. That works out to a stretch a little less than every 5 minutes on average.

In two cases she does not start anything by herself: while she is doing another movement, and while the posture of her current expression does not go with fidgeting. When she is sad, she does not suddenly rock on her toes.

### The stretch

The longest of the eleven is the stretch, at 6.4 seconds. It serves here to show how a movement is designed:

<img src="../assets/stretch.png" alt="Ten moments of sample character A stretching: fists on her hips, hands rising in front, hands above the head on tiptoe, leaning to both sides, arms falling in a wide arc, fists on her hips again" width="100%">

<sub>Sample character A stretching once, saved from the running app every little while. The numbers are seconds since the start.</sub>

<img src="../assets/timeline.en.svg" alt="A timetable with eleven rows: when arms, shoulders, back, head, fingers, heels, eyes and so on move between 0 and 6.4 seconds. Every row starts and ends at a different time" width="100%">

The most important thing in this timetable: **no two parts start at the same moment, and no two stop at the same moment**. The hands go first, the shoulders follow, then the back, the head, the heels. On the way down they are staggered again. If all parts moved and stopped together, it would look like a machine. The other ten movements are written by the same rule.

Three more details make it look like a person:

- **Easing**: every part starts slowly, is fastest in the middle and stops slowly, instead of moving at one speed.
- **A small move the other way first**: before the hands go up, the body dips a little.
- **Something left over after the stop**: when the arms are down again, they do not freeze. They swing a little, less each time, before the fists go back to her hips.

On tiptoe the heels lift by 22 degrees. Each foot turns around its toes and the whole body rises with the heels, so the toes stay where they are.

### Hair and skirts that swing

The sample characters are VRM files. Such a model brings its own settings for "which bones are loose", and the UniVRM plugin makes them swing.

Models without such settings use [`LooseBones`](../../unity/Assets/Tsukumo/Characters/LooseBones.cs). It does only three things to every loose bone:

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    a["Keep moving as fast<br>as in the last frame"] --> b["Get pulled back to where<br>the body holds it"]
    b --> c["Keep the same length"]
```

The first step makes it lag behind, the second brings it back in the end, the third keeps hair from getting longer. Together they make hair fly out when the body moves and swing back afterwards.

### 60 pictures per second

In the first version the app drew only 30 pictures per second while the mouse was not on her, to save power. The time between pictures was even, but 30 is too few for slow, continuous movement, and the single steps could be seen. Now it is a fixed 60.

These numbers were measured on my PC with sample character A, 6 seconds each time. The first row was measured with the second version, the other two with the current one:

| | Pictures per second | Time between two (median) | Longest time between two | Share of one processor thread |
| --- | :-: | :-: | :-: | :-: |
| Before: limit 30 | 30.0 | 33.3 ms | 33.6 ms | 16% |
| Now: limit 60, standing | 60.0 | 16.7 ms | 17.2 ms | 33% |
| Now: limit 60, stretching | 60.0 | 16.7 ms | 17.2 ms | 31% |

My PC's processor has 22 **threads**, which can be thought of as 22 workbenches that work at the same time. The app uses about a third of one of them, about 1.5% of the whole machine. This share moves by a few points from one measurement to the next, because other programs run on the PC at the same time: a second measurement gave 36% and 34%. Working out legs and hands "the other way round" adds some arithmetic to every frame, but too little to stand out from that.

## 🔌 Adding a movement of your own

A new movement takes two steps. The shrug below was tried in the real app.

**1. Write a `Movement`**: say how long it is, and where each part is at second `time`.

```csharp
using Tsukumo.Characters;
using UnityEngine;

public sealed class ShrugMovement : Movement
{
    public override float Seconds => 1.6f;

    public override void Pose(CharacterBones bones, float time)
    {
        float up = Bump(time, 0f, 0.5f, 1.6f);   // from 0 up to 1 and back to 0
        bones.TurnBoth(HumanBodyBones.LeftShoulder, 0f, 0f, -12f * up);   // both shoulders up
        bones.Arm(true, 5f * up, 12f * up, -60f * up, 40f * up);          // forearms out to the sides
        bones.Arm(false, 5f * up, 12f * up, -60f * up, 40f * up);
        bones.Turn(HumanBodyBones.Head, 0f, 0f, 6f * up);                 // head a little to one side
    }
}
```

**2. Hand it to the character** under a name:

```csharp
character.AddMovement("shrug", new ShrugMovement());
character.Play("shrug");
```

<img src="../assets/shrug.png" alt="Six moments of sample character A running the code above: fists on her hips, shoulders up with both hands spread to the sides, down again, fists back on her hips" width="100%">

<sub>What these few lines look like on sample character A. Fading in and out, taking her hands off her hips and putting them back, breathing and the swing of her hair did not have to be written.</sub>

Here `character` is the `Character` component on the model. `FindObjectOfType<Character>()` finds it. Once added, the movement also shows up in the [right-click menu](right-click-menu.md) by itself.

A movement can say four more things. None of them is required:

| What you write | Meaning |
| --- | --- |
| `EyesClosed(time)` | How far the eyes are shut at this moment: 0 is open, 1 is shut |
| `Face` | The expression on her face while it plays, such as `Expressions.Happy` |
| `ByHerself` | The points for doing it by herself. 0 means only when asked |
| `ArmsJoin` | How many seconds her arms take to join in. 0.45 unless you say otherwise, see [How movements join](#how-movements-join) |

What `CharacterBones` offers:

| What you write | Meaning |
| --- | --- |
| `Turn(bone, x, y, z)` | Turn one bone by this many more degrees. x bows forward, y turns to her right, z tilts to her left |
| `TurnBoth(left bone, x, y, z)` | The same on both sides, mirrored |
| `Arm(left or right, raise, spread, twist, elbow)` | Place one arm, counted from hanging down. A raise of 90 points it forward, 180 above the head. A hand that rested somewhere lets go |
| `Hand(left or right, near which bone, offset, elbow direction, weight)` | Put the wrist this far from that bone, and the arm follows. A weight of 0 does nothing, 1 puts it fully there |
| `Fingers(curl)` | 1 is a relaxed hand, 0 a flat one, 4 a fist. Fingers can also be set one by one |
| `MoveHips(right, up, forward)` | Move the hips, in metres. The feet stay where they are and the knees bend by themselves |
| `Foot(left or right, right, up, forward)` | Move one foot away from where it stands |
| `Jump(height)` | Lift the whole body off the ground |
| `Tiptoe(degrees)` | Rise on tiptoe. The toes stay where they are |

Three small helpers for timing can be used directly inside a `Movement`:

| What you write | Meaning |
| --- | --- |
| `Ease(time, from, to)` | Goes smoothly from 0 to 1 between these two moments |
| `Bump(time, from, peak, to)` | Goes from 0 up to 1 and back to 0 |
| `Swing(time, from, per second)` | Swings back and forth between -1 and 1 |

To give an **expression** a body movement of your own, see [Expressions](expressions.md#-giving-an-expression-a-body).

## ⚠️ Limits

- Movements are written as code. Complicated ones such as walking or dancing would be very hard to write this way. They need recorded animations, which are not supported yet.
- She only stands on the spot. A foot can lift and she can jump, but she does not walk away.
- The hands do not know where her body and clothes are. Hand places are measured from bones and were checked on sample characters A and C and on my own character. On a model with a much larger head or a very wide skirt a hand may sink in, and then the numbers in `Poses.cs` need changing.
- There is one movement with a beginning and an end at a time. A new one takes over from the old one, so she cannot wave and bow at once.
- `LooseBones` does not know where the body is, so in very large movements hair may pass through the body.
- The frame rate is a fixed 60. It does not follow the screen's refresh rate.

## 📂 Where the code is

| File | Place | What it does |
| --- | --- | --- |
| [`Character.cs`](../../unity/Assets/Tsukumo/Characters/Character.cs) | `Update` | The "one frame" diagram above |
| | `Breathe`, `Blink`, `Fidget` | Breathing, blinking, the restlessness of standing |
| | `Play`, `AddMovement` | Start a movement, add a new one |
| | `DoSomething` | Picks a movement for her to do by herself |
| [`CharacterBones.cs`](../../unity/Assets/Tsukumo/Characters/CharacterBones.cs) | `Stand` | The relaxed way of standing |
| | `Turn`, `Arm`, `Fingers` | Pose bones with angles |
| | `MoveHips`, `Foot`, `Jump`, `Tiptoe`, `Hand` | Say where the end is, and the joints are worked out |
| | `Mark`, `Blend` | Mix a movement in by its weight, with a weight of their own for the arms |
| | `Apply`, `Bend`, `ReachOut` | Work out knees and elbows and write the result to the model |
| [`Movement.cs`](../../unity/Assets/Tsukumo/Characters/Movement.cs) | `Movement`, `Posture` | What all movements, and all postures, have in common |
| | `Ease`, `Bump`, `Swing` | The helpers for timing |
| [`Movements.cs`](../../unity/Assets/Tsukumo/Characters/Movements.cs) | `WaveMovement` to `YawnMovement` | The eleven movements |
| [`Poses.cs`](../../unity/Assets/Tsukumo/Characters/Poses.cs) | `Poses` | Ways of holding the hands that several movements share |
| [`Emotions.cs`](../../unity/Assets/Tsukumo/Characters/Emotions.cs) | `HandsOnHipsPosture` | The way she stands most of the day |
| [`LooseBones.cs`](../../unity/Assets/Tsukumo/Characters/LooseBones.cs) | `Update` | Hair and skirts that swing |
| [`CharacterLoader.cs`](../../unity/Assets/Tsukumo/Characters/CharacterLoader.cs) | `BringToLife`, `armsDown` | Gives a freshly loaded model all of this |
| [`DesktopCompanion.cs`](../../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) | `frameRate` | How many pictures per second |
