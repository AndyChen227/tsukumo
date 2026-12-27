<p align="right"><a href="movements.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [⚙️ Features](README.md) › 💃 Movements</sub>

# 💃 Movements

## 👀 What it does

She is not a picture stuck onto the desktop. As long as the app runs, she keeps moving:

- **Breathing**: her chest rises and falls once every 4 seconds.
- **Blinking**: every 2 to 6 seconds, and now and then twice in a row.
- **Standing like a person**: both fists rest on her hips. She rests on one leg for a while and then changes to the other.
- **Finding something to do**: every 8 to 20 seconds she does a small movement by herself, such as looking around, rocking on her toes or yawning.
- **Seventeen movements to pick from**: click one in the [right-click menu](right-click-menu.md) and she plays it right away, from beginning to end, and then stands with her fists on her hips again. Eleven are everyday movements, the other six show a feeling: happy, angry, sad, surprised, relaxed and wink.
- **Face and body together in every movement**: she smiles while she waves, and shakes her head with her eyes shut and a slight frown. Her face can change in the middle of a movement. See [Expressions](expressions.md).
- **Hair and skirt** swing after the body.

<img src="../assets/movements.en.png" alt="One moment from each of the eleven everyday movements of sample character A: wave, nod, shake, bow, hop, stretch, look around, tiptoe, neck, sway, yawn" width="100%">

<sub>The eleven everyday movements of sample character A, one moment from each, saved from the running app. The six that show a feeling are on the [Expressions](expressions.md) page.</sub>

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

This is not part of the pose above. It is a **posture**: the way she stands between two movements. Every movement begins there and ends there. Two things follow from that:

- A movement that says nothing about the arms leaves the fists where they are: when she looks around, rocks on her toes or rolls her neck, they stay on her hips. A movement that needs a hand takes it from the hip and puts it back afterwards: in the wave, the left fist stays on the hip while the right hand waves.
- The posture can be changed with one line of code, see [Changing the way she stands](#-changing-the-way-she-stands).

The fists are not placed with angles. Each wrist is put at a place measured from the hip bone: 15 cm to the side, 10 cm up and 2 cm to the front. So when her weight goes from one leg to the other and the hips move and tilt, the fists go along. How that works is described under [Putting a hand somewhere](#putting-a-hand-somewhere).

### What happens in one frame

A **frame** is one picture of the animation. The app draws 60 of them per second. For every frame, [`Character`](../../unity/Assets/Tsukumo/Characters/Character.cs) works out the pose from the beginning:

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    a["Back to the relaxed<br>way of standing"] --> b["Add the way she stands<br>between movements:<br>fists on her hips"]
    b --> c["Add the movement<br>she is doing"]
    c --> d["Add breathing"]
    d --> e["Add the restlessness<br>of standing"]
    e --> f["Work out how knees and<br>elbows bend, and write the<br>result to the model's bones"]
    f --> g["Hair and skirt<br>swing after it"]
    g --> h["Face and<br>eyelids"]
```

Every layer **adds** a little on top of the one before. That is why she still breathes while she stretches, and why a blink never interrupts anything else.

### Breathing

Breathing in is quicker than breathing out: one breath takes 4 seconds, 1.6 in and 2.4 out. While she breathes in, her chest leans back by 2.6 degrees, her shoulders rise a little, and her head turns a little the other way. That last part matters: without it her face would bob up and down with her chest, and it would look like nodding.

### Blinking

<img src="../assets/blink.png" alt="Five close-ups of the eyes of sample character A: open, almost shut, shut, opening, open" width="90%">

<sub>Sample character A blinking once. The numbers are milliseconds since the start; 1 second = 1000 milliseconds.</sub>

Closing is quick, opening is slower: shut within 0.08 seconds, shut for 0.05, open again within 0.14. The next blink comes at a random moment 2 to 6 seconds later, and with a chance of 15% she blinks again right away. With a fixed pause it would look like a metronome after a while.

She also blinks at the very start of every movement. People often blink when they begin to move, and this blink also covers the moment her face starts to change.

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

So whoever writes a movement only says "hips 3 cm to the right", "hips 5 cm down" or "right foot 7 cm up", and the legs follow:

- When her weight moves, the leg that carries her is almost straight and the knee of the other one relaxes.
- In the bow the hips go back by 5 cm, or she would fall forward.
- Before a hop she crouches, and she crouches again to catch the landing.
- The angry stamp is the right foot going 7 cm up and down again.

Two more safeguards: a leg cannot get longer, so the hips come down when they are too far from a foot. And the soles stay flat on the ground, except on tiptoe.

### Putting a hand somewhere

Arms are normally posed with angles. Some poses are hard to describe that way, such as "a hand over her mouth": where the hand has to be depends on where the head is right now. For those, arms use the same trick as legs: **say where the hand should be, and the arm follows**.

The place is measured from a bone, and it is the wrist that goes there. For example: "right wrist 13 cm in front of the head bone, 10 cm below it and 4 cm to the outside". The head bone sits at the top of the neck, so the wrist arrives just below and in front of the chin, and the palm covers the mouth. Because the place is measured from the head, the hand follows the head when she leans it back to yawn.

The app also has to be told roughly where the elbow should point, because with the hand in one place the elbow can still point outwards or downwards.

A few ways of holding the hands are kept in [`Poses.cs`](../../unity/Assets/Tsukumo/Characters/Poses.cs) and shared by several movements:

| Name | What it is | Used by |
| --- | --- | --- |
| `HandsBehindBack` | Both hands meet behind her, low on the back | The sway |
| `HandOnHip` | A fist on the hip, elbow out to the side. How far the elbow is pulled back can be set | The way she stands most of the day. In "angry" the elbows are pulled back. In "sad" and "relaxed" the hands slip off her hips, which is its weight going down to 0 slowly |
| `HandOverMouth` | An open hand in front of her mouth, palm towards her face | The yawn |
| `HandBelowChin` | An open hand held up below her chin, palm towards her, so that her mouth stays in view | "Surprised" |

### From one place to another

Her hands are usually on her hips, and many movements want them somewhere else: in front of her mouth, below her chin, behind her back. How a hand travels is looked after by the app, and whoever writes a movement does not have to think about it. There are three rules, and each one removes a kind of jerk:

| Case | Left alone | What happens now |
| --- | --- | --- |
| The two places are measured from different bones, such as from her hip to beside her face | The hand goes in a straight line. The line from the hip to above the head leads right through the shoulder, and the elbow whips half a turn in an instant | The hand goes in an arc through the front, 10 cm further forward at the halfway point, and the elbow stays low meanwhile |
| The two places are measured from the same bone, such as pulling the elbows back with the fists on her hips | At the moment the weight of one place reaches 0, the hand jumps a little | The two places are averaged by their weights. The weights change bit by bit, so the hand slides over bit by bit |
| The place is too far away and the arm is about to be straight, such as hands going behind her back | The arm snaps straight and the elbow stops with a jerk | When the place is further away than nine tenths of the arm's length, the app pulls it in a little, and more the further away it is. The arm only ever comes close to straight, slowly |

Besides, on its way from where it hangs to a place, a hand swings out a little so that it does not pass through the body.

### How movements join

A movement with a beginning and an end is a [`Movement`](../../unity/Assets/Tsukumo/Characters/Movement.cs): a small piece of code that answers "where is each part at second t, and what is on her face". It only deals with the parts it needs and leaves the rest as they are.

Every movement is mixed in with a **weight** between 0 and 1:

- During the first 0.25 seconds the weight rises from 0 to 1, and during the last 0.35 seconds it falls back to 0. So a movement can start from any way of standing, and it ends smoothly in that way of standing again.
- Arms, hands and fingers have a weight of their own, and it is slower: 0.45 seconds to join and 0.6 seconds to leave. Her hands usually rest somewhere, on her hips for example, while a movement describes its arms starting from hanging down. If the arms joined as fast as the rest of the body, the fists would first drop from the hips and only then go where the movement wants them. With the slower weight they go there in one line. A movement can set both times itself: the stretch takes a full second to join, so the hands rise straight from the hips. "Surprised" takes only 0.3 seconds to join but 1.1 seconds to leave, because a fright is quick and getting over it is slow.
- The face goes by the movement's weight too: it appears as the movement fades in and is taken back as it fades out. See [Expressions](expressions.md#how-the-face-follows-a-movement).
- **She does one movement at a time.** When another one arrives while she is doing one, the old one makes way within 0.3 seconds, without a jump, and her face changes to that of the new one.
- When the way she stands is changed, one posture hands over to the next within 0.6 seconds.

### The seventeen movements

| Name in the menu | Name in code | Length | By herself? |
| --- | --- | :-: | --- |
| Wave | `wave` | 3 s | Only when asked |
| Nod | `nod` | 1.2 s | Only when asked |
| Shake | `shake` | 1.8 s | Only when asked |
| Bow | `bow` | 3.2 s | Only when asked |
| Hop | `hop` | 1.55 s | Only when asked |
| Stretch | `stretch` | 6.4 s | 1 point, the rarest |
| Look around | `look around` | 5 s | 4 points, the most common |
| Tiptoe | `tiptoe` | 2.6 s | 3 points |
| Neck | `neck` | 5 s | 2 points |
| Sway | `sway` | 6.5 s | 3 points |
| Yawn | `yawn` | 4.4 s | 2 points |
| Happy | `happy` | 3.8 s | Only when asked |
| Angry | `angry` | 3.6 s | Only when asked |
| Sad | `sad` | 4.6 s | Only when asked |
| Surprised | `surprised` | 3.2 s | Only when asked |
| Relaxed | `relaxed` | 4.8 s | Only when asked |
| Wink | `wink` | 2.8 s | Only when asked |

The first eleven are everyday movements. The last six show a feeling. What face and body do in them is described on the [Expressions](expressions.md) page.

**What she does by herself**: after each thing she does, she waits 8 to 20 seconds and then picks one of the movements above that have points. The more points, the better the chance. The six movements with points have 15 points together. So each time the chance is 4 in 15 for looking around and 1 in 15 for the stretch. That works out to a stretch a little less than every 5 minutes on average.

She never plays a feeling by herself: turning angry or sad for no reason would look odd. And while she is doing a movement, she does not start another one by herself.

### The stretch

The stretch serves here to show how a movement is designed. It is 6.4 seconds long:

<img src="../assets/stretch.png" alt="Ten moments of sample character A stretching: fists on her hips, hands rising in front, hands above the head on tiptoe, leaning to both sides, arms falling in a wide arc, fists on her hips again. Her eyes are shut while her hands are up" width="100%">

<sub>Sample character A stretching once, saved from the running app every little while. The numbers are seconds since the start.</sub>

<img src="../assets/timeline.en.svg" alt="A timetable with twelve rows: when arms, shoulders, back, head, fingers, heels, eyes, the smile and so on move between 0 and 6.4 seconds. Every row starts and ends at a different time" width="100%">

The most important thing in this timetable: **no two parts start at the same moment, and no two stop at the same moment**. The hands go first, the shoulders follow, then the back, the head, the heels. On the way down they are staggered again. If all parts moved and stopped together, it would look like a machine. The other movements are written by the same rule.

Her face is in this timetable too, on the same clock as her body: her eyes shut while the hands are still on their way up, and the smile is only a hint during the stretch and clearest when she opens her eyes and breathes out.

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

These numbers were measured on my PC with sample character A, 6 seconds each time. The first row was measured with the second version. The other two were measured with the current one, twice each:

| | Pictures per second | Time between two (median) | Longest time between two | Share of one processor thread |
| --- | :-: | :-: | :-: | :-: |
| Before: limit 30 | 30.0 | 33.3 ms | 33.6 ms | 16% |
| Now: limit 60, standing | 60.1 and 59.9 | 16.7 ms | 21.9 and 24.2 ms | 30% and 29% |
| Now: limit 60, stretching | 60.0 and 60.0 | 16.7 ms | 17.0 and 17.9 ms | 27% and 28% |

In each of the two standing runs, one picture came 5 to 8 ms later than usual. All the other times between pictures were even.

My PC's processor has 22 **threads**, which can be thought of as 22 workbenches that work at the same time. The app uses about three tenths of one of them, about 1.3% of the whole machine. This share moves by a few points from one measurement to the next, because other programs run on the PC at the same time. The version before this one measured 31% to 36%, this one 27% to 30%. That difference is within what the numbers move by anyway, so it does not show which version needs less. What it does show: working out a face for every movement and an arc for the hands has not made the app work hard.

## 🔌 Adding a movement of your own

A new movement takes two steps. The shrug below was tried in the real app.

**1. Write a `Movement`**: say how long it is, where each part is at second `time`, and what is on her face.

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

    // A small smile while her shoulders are up.
    public override (string, float) Face(float time) => (Expressions.Happy, 0.4f * Bump(time, 0f, 0.5f, 1.6f));
}
```

**2. Hand it to the character** under a name:

```csharp
character.AddMovement("shrug", new ShrugMovement());
character.Play("shrug");
```

<img src="../assets/shrug.png" alt="Six moments of sample character A running the code above: fists on her hips, shoulders up with both hands spread to the sides and a small smile, down again, fists back on her hips" width="100%">

<sub>What these less than twenty lines look like on sample character A. Fading in and out, taking her hands off her hips and putting them back, the blink at the start, breathing and the swing of her hair did not have to be written.</sub>

Here `character` is the `Character` component on the model. `FindObjectOfType<Character>()` finds it. Once added, the movement also shows up in the [right-click menu](right-click-menu.md) by itself.

Besides its length and what the body does, a movement can say five more things. None of them is required:

| What you write | Meaning |
| --- | --- |
| `Face(time)` | The expression on her face at this moment, and how much of it. See [A face that changes](expressions.md#a-face-that-changes) |
| `EyesClosed(time)` | How far the eyes are shut at this moment: 0 is open, 1 is shut |
| `ByHerself` | The points for doing it by herself. 0 means only when asked |
| `ArmsJoin` | How many seconds her arms take to join in. 0.45 unless you say otherwise, see [How movements join](#how-movements-join) |
| `ArmsLeave` | How many seconds her arms take to leave. 0.6 unless you say otherwise |

What `CharacterBones` offers:

| What you write | Meaning |
| --- | --- |
| `Turn(bone, x, y, z)` | Turn one bone by this many more degrees. x bows forward, y turns to her right, z tilts to her left |
| `TurnBoth(left bone, x, y, z)` | The same on both sides, mirrored |
| `Arm(left or right, raise, spread, twist, elbow)` | Place one arm, counted from hanging down. A raise of 90 points it forward, 180 above the head. A hand that rested somewhere lets go |
| `Hand(left or right, near which bone, offset, elbow direction, weight)` | Put the wrist this far from that bone, and the arm follows. A weight of 0 does nothing, 1 puts it fully there. For a hand that should go straight there from where it rested, keep the weight at 1 all the time and leave the way to `ArmsJoin` and `ArmsLeave` |
| `Fingers(curl)` | 1 is a relaxed hand, 0 a flat one, 4 a fist. Fingers can also be set one by one |
| `MoveHips(right, up, forward)` | Move the hips, in metres. The feet stay where they are and the knees bend by themselves |
| `Foot(left or right, right, up, forward)` | Move one foot away from where it stands |
| `Jump(height)` | Lift the whole body off the ground |
| `Tiptoe(degrees)` | Rise on tiptoe. The toes stay where they are |

Six small helpers for timing can be used directly inside a `Movement`:

| What you write | Meaning |
| --- | --- |
| `Ease(time, from, to)` | Goes smoothly from 0 to 1 between these two moments |
| `Bump(time, from, peak, to)` | Goes from 0 up to 1 and back to 0 |
| `Hold(time, from, full, until, to)` | Goes from 0 up to 1, stays there for a while and goes back to 0 |
| `Spring(time, from, to)` | Goes from 0 to 1 like `Ease`, but a little too far and back again, the way something with weight comes to rest |
| `Swing(time, from, per second)` | Swings back and forth between -1 and 1 |
| `Blink(time, at)` | One blink, for use in `EyesClosed` |

## 🔌 Changing the way she stands

The way she stands between two movements can be changed too. Write a `Posture` and hand it to `Stance`. The example below was tried in the real app:

```csharp
using Tsukumo.Characters;
using UnityEngine;

public sealed class ProudPosture : Posture
{
    public override void Pose(CharacterBones bones, float time)
    {
        Poses.HandOnHip(bones, true, 1f);                 // left fist on the hip
        bones.Turn(HumanBodyBones.Chest, -4f, 0f, 0f);    // chest out
        bones.Turn(HumanBodyBones.Head, -5f, 0f, 0f);     // chin up
    }
}
```

```csharp
character.Stance = new ProudPosture();   // one fist on the hip and her chest out from now on
character.Stance = null;                 // no posture: her arms hang
```

The old posture hands over to the new one within 0.6 seconds, and movements begin and end in the new one just the same. In a posture, `time` counts the seconds since the posture began, which is enough for small changes such as "tap a foot every few seconds".

## ⚠️ Limits

- Movements are written as code. Complicated ones such as walking or dancing would be very hard to write this way. They need recorded animations, which are not supported yet.
- She only stands on the spot. A foot can lift and she can jump, but she does not walk away.
- The hands do not know where her body and clothes are. Hand places are measured from bones and were checked on sample characters A and C and on my own character. On a model with a much larger head or a very wide skirt a hand may sink in, and then the numbers in `Poses.cs` need changing.
- She does one movement at a time. A new one takes over from the old one, so she cannot wave and bow at once.
- The movements were written for standing with her fists on her hips. With another posture they still play, but "angry", "sad", "relaxed" and "surprised" use the fist on the hip, so in these her hands go to her hips first.
- `LooseBones` does not know where the body is, so in very large movements hair may pass through the body.
- The frame rate is a fixed 60. It does not follow the screen's refresh rate.

## 📂 Where the code is

| File | Place | What it does |
| --- | --- | --- |
| [`Character.cs`](../../unity/Assets/Tsukumo/Characters/Character.cs) | `Update` | The "one frame" diagram above |
| | `Breathe`, `Blink`, `Fidget` | Breathing, blinking, the restlessness of standing |
| | `Play`, `AddMovement`, `MovementNames` | Start a movement, add a new one, the movements she knows |
| | `Stance`, `StandAs` | The way she stands between movements, and mixing it into the pose by its weight |
| | `DoSomething` | Picks a movement for her to do by herself |
| [`CharacterBones.cs`](../../unity/Assets/Tsukumo/Characters/CharacterBones.cs) | `Stand` | The relaxed way of standing |
| | `Turn`, `Arm`, `Fingers` | Pose bones with angles |
| | `MoveHips`, `Foot`, `Jump`, `Tiptoe`, `Hand` | Say where the end is, and the joints are worked out |
| | `Mark`, `Blend` | Mix a movement in by its weight, with a weight of their own for the arms |
| | `Apply`, `Bend`, `ReachOut` | Work out knees and elbows and write the result to the model. The arc a hand travels in is here too |
| [`Movement.cs`](../../unity/Assets/Tsukumo/Characters/Movement.cs) | `Movement`, `Posture` | What all movements, and all postures, have in common |
| | `Ease`, `Bump`, `Hold`, `Spring`, `Swing`, `Blink` | The helpers for timing |
| [`Movements.cs`](../../unity/Assets/Tsukumo/Characters/Movements.cs) | `WaveMovement` to `YawnMovement` | The eleven everyday movements |
| | `HandsOnHipsPosture` | The way she stands most of the day |
| [`Emotions.cs`](../../unity/Assets/Tsukumo/Characters/Emotions.cs) | `HappyMovement` to `WinkMovement` | The six movements that show a feeling |
| [`Poses.cs`](../../unity/Assets/Tsukumo/Characters/Poses.cs) | `Poses` | Ways of holding the hands that several movements share |
| [`LooseBones.cs`](../../unity/Assets/Tsukumo/Characters/LooseBones.cs) | `Update` | Hair and skirts that swing |
| [`CharacterLoader.cs`](../../unity/Assets/Tsukumo/Characters/CharacterLoader.cs) | `BringToLife`, `armsDown` | Gives a freshly loaded model all of this |
| [`DesktopCompanion.cs`](../../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) | `frameRate` | How many pictures per second |
