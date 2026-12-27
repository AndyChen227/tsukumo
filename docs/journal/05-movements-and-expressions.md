<p align="right"><a href="05-movements-and-expressions.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [📓 Journal](README.md) › 💃 Step 5</sub>

# 💃 Step 5 · Movements and expressions

<sub>Dec 26 to 27, 2026 · [← Step 4](04-public-repo-and-samples.md) · Next: typed chat</sub>

| 🧑 I decided and checked | 🤖 Claude did |
| --- | --- |
| What counts as done. Asked for clean groundwork with interfaces, so that others can build on it later. After seeing the first version, raised two points: she was still too big, and her movements were choppy and unnatural. Chose three quarters of the size. After seeing the second version, raised three more: her arms were held in a strange way, the movements should be more natural and there should be more of them, and an expression must not be a face only, the body has to take part. After seeing the third version, raised two more: the hanging hands still did not look natural and should become hands on the hips, and the clothes of my own character bulged at the belly. After seeing the fourth version, asked for one list in the menu instead of two. After seeing the fifth version, made clear what I had really meant: with an expression that stays on her face and movements that can be played at any time, she ends up "waving while angry", which is eerie. So no more expressions that stay, every entry a movement of its own, and a face that can change within a movement. Also asked for faces and movements that look natural, neither stiff nor overdone. Accepted it on my own desktop | Looked at what the three models contain, wrote the code for bones, movements, expressions and the menu, checked every movement with series of screenshots, and measured the frame rate to find the cause of the choppiness. For the third version: rewrote the groundwork for posing, made her stand naturally, gave every expression a body, and brought the movements up to eleven. For the fourth version: made hands on the hips her ordinary way of standing, gave the arms a slower weight of their own, and found and smoothed the bulge in the clothes of my character. For the fifth version: put movements and expressions into one list in the menu. For the sixth version: took away the expression that stays, rewrote the six expressions as movements that are played once from beginning to end, let every movement decide what is on her face, and used measurements to find and remove four jerks in the movements |

## 🎯 Goal

Up to the last step she stood on the desktop like a statue: no blinking, no breathing, always the same face.

**Done when**: she blinks, breathes and stretches, and her expression can be changed. For the sample characters and for my own character.

I added one more wish: this project is open source, so the groundwork should be clean and have **interfaces**, so that other people can later add their own movements and features right on top.

## 🔨 What was done

1. **First, look at what the models contain.** The three models differ a lot:

   | | Sample characters A and C | My own character |
   | --- | --- | --- |
   | Bones | A full human skeleton, fingers included | A full human skeleton, fingers included |
   | Animations in the file | None | None |
   | Expressions | 14 groups of face shapes stored in the model | None. The face is a "sticker sheet", and a new expression means another picture |
   | Hair that swings | Settings come with the model | No settings |

2. **Decision: movements are code, not movement files.** None of the three models brings animations. Many free movement files on the web may not be passed on, and this repository is public. Movements worked out by code do not have that problem, and they work for any human-shaped model.
3. **One way to turn bones**: first came a layer called `CharacterBones`, so that "head 10 degrees forward" is the same sentence for all three models. See [Movements](../features/movements.md).
4. **Blinking, breathing, stretching**: added one at a time, each checked with a series of screenshots.
5. **One way to change the face**: the rest of the app only says a name such as `happy`. Two completely different kinds of faces each carry it out. See [Expressions](../features/expressions.md).
6. **Headroom for the window**: the window used to be only a little taller than she is, so hands above the head would have been cut off. Now there is 20% more window above her. Her size, place and look must not change because of that, so the screenshots were compared once more afterwards.
7. **Right-click menu**: stretch, change expression, quit. See [Right-click menu](../features/right-click-menu.md).
8. **The first version went onto my desktop.** After looking at it I raised two points: she is still a bit big, and the movements are stiff and look choppy, not continuous.
9. **Second version**: three quarters of the size, the cause of the choppiness found and fixed, and the movements redone to look more natural.
10. **The second version went onto my desktop.** I raised three more points: her arms stick out to both sides at an angle, which looks strange. The movements should be more natural, and there should be more of them. And a complete expression is the face and the limbs moving together, not the face alone.
11. **Third version, groundwork first.** Changing a few numbers could not solve these three. The old `CharacterBones` could only "turn this bone by so many degrees". Legs leaned while staying straight, and a hand could not be put at a given place. In the new one the feet are fixed first and the app works out how the knees bend. A hand can be told "go in front of the mouth" and the arm follows. And every movement is mixed in by a weight, so it can start at any time and be taken over at any time.
12. **Standing, bodies for the expressions, eleven movements.** On the new groundwork the relaxed way of standing was made to look like a person. Then six expressions each got "a movement at that moment" and "a way of standing afterwards". Last, the movements went from one to eleven. Every little while she also picks a small one by herself.
13. **The right-click menu followed.** With more movements, the menu now has two lists, "Movement" and "Expression". The menu asks the character "what can you do" anyway, so this took only a few lines.
14. **The third version went onto my desktop.** I raised two more points: the hanging hands still look a little unnatural, could she put both hands on her hips instead? And on my own character, the clothes bulge at the belly.
15. **Fourth version: hands on her hips.** Her ordinary way of standing became a posture like the ones the expressions have, so it is taken over and replaced in the same way. "Angry" used to be the one with fists on the hips, so it got a new posture. And the arms got a slower weight of their own, because every movement now starts with the hands on the hips. See [Hands on her hips](../features/movements.md#hands-on-her-hips).
16. **The bulge at the belly** turned out to be part of the model, not of the movements. It was smoothed for my character only. See problem 18.
17. **The fourth version went onto my desktop.** The way she stands was fine now. One point was left: "Movement" and "Expression" as two separate lists in the menu felt awkward to me, because there is not much difference between the two. They became one list.
18. **The fifth version went onto my desktop, and only then did I notice that I had not been clear.** One list still felt wrong, and the menu was not the reason: an expression stayed on her face while movements could be played at any time, so she could "wave while angry" or "shake her head while happy", which was eerie. What I wanted: no more expressions that stay, every entry a movement of its own, and a face that can change within a movement. This time I told Claude not to start yet. It said back what it had understood, and started only after I had confirmed it. I added one more wish: faces and movements should look natural, neither stiff nor overdone.
19. **The sixth version: only one kind of thing is left.** The groundwork no longer keeps "which expression she has right now". Happy, angry, sad, surprised, relaxed and wink were written anew as movements that are played once from beginning to end, after which she stands with her fists on her hips again. A posture has only one use left: the way she stands between two movements. The rest of the app now needs a single sentence, such as `character.Play("happy")`.
20. **Every movement got a face of its own.** A movement answers one more question: "what is on her face at this moment, and how much of it". The eleven everyday movements all got one too, and most of them use only a third to two thirds of a face. See [A face that changes](../features/expressions.md#a-face-that-changes).
21. **Measuring how smooth it is.** Claude wrote a small tool that is only there for measuring. It plays every movement in the app, notes where head, hands, elbows, hips and feet are 60 times per second, and works out the hardest jolt of each part. Where that number is very large, the picture shows a jerk. Four were found this way, see problems 23 and 24.
22. **The sixth version went onto my desktop.** The right-click menu now holds movements only, with no line between them and no tick.

<img src="../assets/compare-standing.en.png" alt="Three front views of sample character A. Left: the arms stick out straight to both sides. Middle: the arms hang beside the body, elbows a little bent. Right: both fists on the hips" width="85%">

<sub>How sample character A stands. Left: the second version. Middle: the third. Right: the fourth. The background is a plain test picture, not my desktop.</sub>

<img src="../assets/expressions.en.png" alt="Six full-body pictures of sample character A, each with a close-up of her face below: happy, angry, sad, surprised, relaxed, wink, each with a different pose and face" width="100%">

<sub>The six movements of sample character A that show a feeling, in the sixth version. One moment from each, with a close-up of her face below.</sub>

## 🧱 Problems, and 🔧 how they were solved

| | Problem | Solution |
| :-: | --- | --- |
| 1 | **Hands crossed above the head in the stretch**: the arms turned inwards while still going up, too early | They now go up first and only come together past the halfway point. This was seen in the series of screenshots |
| 2 | **Her breathing could not be seen**: measured, her outline changed by only 2 to 7 pixels in the picture that is drawn three times larger | Made it large enough to see |
| 3 | **Raised hands would leave the window**: the window was sized for her standing height | The window grows by 20% upwards only, and the camera's view grows upwards only, so her size and place stay the same. Compared with before the change, 945 of the 283,914 pixels on sample character A differ, all of them thin lines along her outline. She moves now, so a match down to the last pixel is not possible |
| 4 | **The menu would freeze her**: the Windows function that shows a menu waits until the menu closes. Written the most direct way, nobody would draw her while the menu is open | So another thread shows the menu, from the start. See [Right-click menu](../features/right-click-menu.md) |
| 5 | **The menu lost its connection to the app**: during trials in a copy of the project, every fresh build gave new scripts a new id, and the scene's link to the menu script broke | The id files (`.meta`) from the first build were stored in the real project. The ids no longer change |
| 6 | **It looked choppy** (my point) | See below |
| 7 | **The movements were stiff** (my point): in the stretch every part started and stopped at the same moment, she hardly moved while standing, and my own character's hair and skirt were rigid | Every part of the stretch now has its own timing. She got small restless movements while standing. `LooseBones` was written for models without their own settings, so that hair and skirts swing |
| 8 | **She was too big** (my point) | The window height went from 38% of the screen to 28.5%, which is three quarters of before |
| 9 | **Not fully verified**: while testing the menu, an Esc key press sent by a program did not close it. After one change this was not tested again, because I was using the computer at that time and a simulated key press could have landed in the window I was working in | A mouse click outside the menu closes it, and that was tested. Keyboard use is listed under "Limits" on that page |
| 10 | **Her arms looked like two sticks** (my point): the first two versions only turned the upper arms 72 degrees down from level. The arms were straight and stood 18 degrees away from the body each | Changed to follow a real person at ease: upper arms 10 degrees from the body, a little forward and turned inwards, elbows and fingers bent. See [The relaxed way of standing](../features/movements.md#the-relaxed-way-of-standing) |
| 11 | **Only the face changed** (my point): an angry face on a body that stood there as if nothing had happened, like a mask | Every expression got two things: a movement done once when it appears, and a way of standing while it lasts. Angry is a stamp and fists on the hips, surprised is a fright and then a hand over the mouth. The sixth version made one movement from beginning to end out of the two, see problem 20 and [Body and face say the same thing](../features/expressions.md#body-and-face-say-the-same-thing) |
| 12 | **Too few movements** (my point): only the stretch, and that only every few minutes | Eleven now. She picks one of six of them by herself every 8 to 20 seconds |
| 13 | **Legs leaned over stiffly when her weight moved**: the knees could not bend, so the second version moved the hips by only 1.6 cm, which hardly showed | The feet are now fixed first and the legs worked out from there. The hips can move 3 cm, and the knee of the leg that carries nothing relaxes by itself. The bow, the crouch, the hop and the stamp all rely on this. See [Feet stay put, knees bend by themselves](../features/movements.md#feet-stay-put-knees-bend-by-themselves) |
| 14 | **The hand travelled like a zombie's**: on the way from hanging down to "over the mouth", the first draft blended the arm's angles step by step, and the hand first stuck straight out to the front | Now the **place** of the hand moves along a line and the arm is worked out again in every frame. The line bulges a little outwards, so the hand does not pass through the body |
| 15 | **Several poses in the first draft were wrong**, all seen in the series of screenshots: angry had the arms sticking out again, surprised held the forearms level in front of her, the wink hand covered the eye, and in the hop the arms flew out like in a jumping jack | Fixed one by one: fists on the hips for angry, a fright followed by a hand over the mouth for surprised, the two-finger hand moved outwards and down, and only a small lift of the arms in the hop. After every change, sample characters A and C and my own character were looked at from the front and from the side |
| 16 | **Hanging hands still looked unnatural** (my point) | Both fists now rest on her hips. This is not built into the pose every frame starts from. It is the posture of the expression `neutral`, so the other expressions take over from it by themselves, and anyone can replace it with one line of code. In the sixth version no expression stays any more, and it became "the way she stands between two movements", which can still be replaced with one line of code |
| 17 | **With the hands on the hips, movements started wrong**: every movement describes its arms starting from hanging down. In the stretch the fists first dropped from the hips and then went up. And "angry" looked like standing normally, because it used to be fists on the hips | Arms got a weight of their own that joins more slowly, 0.45 seconds instead of 0.25, and a movement can set its own time. The stretch takes a full second, so the hands rise straight from the hips. Angry now leans forward with the elbows pulled back. Two earlier drafts for angry were dropped after looking at the screenshots: stiff arms with clenched fists looked like the two sticks of problem 10 again, and crossed arms pushed the hands of sample character A through her sleeves |
| 18 | **The clothes of my own character bulged at the belly** (my point): close-ups showed the bump even while she did not move at all. So it was not the movements. The model itself has a rolled fold above the hem, with dark crease lines drawn on it | When the app loads this one character, it gives her a smoothed copy of that part of her surface: the fold is pulled flat between the waist and the hem, and the crease lines get the colour of the cloth around them. The model file stays as it is. This code is kept with my private character and is not in the repository |
| 19 | **Two lists in the menu felt awkward** (my point): by now an expression also moves her body and a movement can change her face, so having to choose between "Movement" and "Expression" first no longer matched what I saw | One list. Movements come first. Below a line follow the expressions, which stay until the next one is picked, and the current one keeps its tick. This was changed again later, see problem 20 |
| 20 | **An expression and a movement could be on at the same time, which was eerie** (my point): with "angry" picked, a click on "wave" made her wave with a stern face | No expression stays any more. Every movement brings the face that goes with it, and when it is over her face is the everyday one again. Only one kind of thing is left in the menu, so it needs neither the line nor the tick. See [Expressions](../features/expressions.md) and [Why one list](../features/right-click-menu.md#why-one-list) |
| 21 | **My words were misread the first time**: I said "put movements and expressions together", and Claude took it as "make one list out of the two in the menu". Only when it was done did it turn out that I had meant something else | The second time, Claude first said back in its own words what it had understood, and started only after my "yes, that's it" |
| 22 | **Two poses were wrong in the first draft of the sixth version**, both seen in the series of screenshots: in "happy" the two fists crossed in front of her chest, and in "surprised" the hand hid her open mouth | In "happy" both fists are now held side by side under her chin. For "surprised" a new way of holding the hand was written: below her chin, so that her mouth stays in view |
| 23 | **An elbow whipped half a turn**: my own character has a movement in which both hands go from her hips up beside her head, and the number measured there was more than twenty times that of the other movements. The reason: the hand travelled in a straight line, and the line from the hip to above the head leads right through the shoulder | From one place to another a hand now goes in an arc through the front, with its elbow low. This was changed in the groundwork, so every movement got it. See [From one place to another](../features/movements.md#from-one-place-to-another) |
| 24 | **Three more jerks**: an arm snapped straight when the hands went behind her back, at the end of the sway a hand jumped by 3 cm, and the hop took off too abruptly. Fixing the first one took a detour: after the first attempt, five other movements that had been fine had jerks of their own | An arm slows down when it is nearly straight. Between two places a hand takes the average by their weights. The hop begins with a push that gets faster and faster, and the landing is the same backwards. After every change, all movements were measured again |
| 25 | **Faces and movements should look natural, not overdone** (my point) | Most faces use only a third to two thirds. The head shake got smaller and slower. "Happy" and "surprised" used to have a tiny jump off the ground that looked like floating, and it became a rise on tiptoe with the toes on the ground |

### Problem 6 in detail

"Choppy" can have several causes, and each needs a completely different fix. So: measure first, then change.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    q["It looks choppy"] --> a{"Is the time between<br>two pictures even?"}
    a -- "uneven" --> b["Something slows the app<br>down now and then:<br>find out which step"]
    a -- "even" --> c{"How many pictures<br>per second?"}
    c -- "only 30" --> d["The limit is too low"]
    c -- "60 or more" --> e["The movement itself<br>is the problem"]
```

Claude temporarily added a small piece of code that exists only for measuring. It notes how long passes between every two pictures. Measured on my desktop with the same app plus that code, 6 seconds per setting:

| Setting | Pictures per second | Time between two, without the most extreme 1% |
| --- | :-: | :-: |
| The app as it was: limit 30 | 30.0 | 32.8 to 33.8 ms |
| Limit changed to 60 | 60.0 | 16.1 to 17.1 ms |
| Limit changed to 120 | 120.0 | 8.1 to 8.5 ms |
| Following the screen, one picture per refresh | 119.8 | 5.8 to 11.1 ms |
| Following the screen, one picture per two refreshes | 54.9 | 2.0 to 35.0 ms |

What this shows:

- The app is not struggling at all. With the limit at 120 it draws a steady 120. So drawing, reading back the silhouette and checking that the window is on top were not the cause.
- The cause was the limit of 30. It was added in step 3 to save power: 30 pictures per second while the mouse is not on her. As long as she did not move, nobody could tell. Once she moved, it showed.
- The two "following the screen" settings were uneven, so they were not used. The choice was a fixed limit of 60: even, and the share of the processor only went from about 0.9% to 1.4%.

So both paths of the diagram were taken: first the limit went to 60, then the movement itself was reworked (problem 7).

One more thing happened on the way: part of what I saw when I said "choppy" were test programs. They saved a screenshot to disk in every frame and were very slow because of that. The real app was not that slow, but 30 really was too few.

## 💡 What I learned

- 📏 Measure first, then change. "Choppy" had several possible causes, and the numbers pointed at one right away.
- 🎞️ Smoothness has two parts: how many pictures per second, and how the movement itself is designed. Fixing only one is not enough.
- 🎭 The trick that makes a movement look alive is **staggering**: no two parts start at the same moment, and no two stop at the same moment.
- 🔌 An interface makes two completely different things look the same from outside. A third kind can be added later without touching anything else.
- 🖥️ Size and feel have to be judged on the real desktop. A size that looked right in test screenshots was still too big there.
- 🔁 A change that "should not alter the look", such as a taller window, still gets compared with the earlier screenshots.
- 🧍 An expression belongs to the whole body. A face alone looks like a mask, however well it is made. Once the body takes part, even a simple movement looks like a mood of her own.
- 🦵 For legs and hands, "say where the end should be" works much better than "say how far each joint turns". This is called inverse kinematics.
- 🧱 Some problems cannot be solved by tuning numbers. The first two versions kept adjusting angles. Once the groundwork was replaced, standing, expressions and movements were all quick to write.
- 👀 A pose has to be looked at from the front and from the side, on every model. A hand that looks fine from the front may already be inside the body when seen from the side.
- 🔍 When something looks wrong, first find out where it comes from. The bulge at the belly looked like a fault of the movement, but it was in the model. One close-up of her standing completely still settled that.
- 🗣️ When a sentence can be read in two ways, say back what you understood before you start. "Put them together" can mean the menu, and it can mean how she behaves. One misreading cost a whole version.
- 🎯 What looks wrong is not always where the reason is. The menu felt awkward because underneath there were two kinds of things, movements and expressions that stay. With only one kind underneath, the menu fell into place by itself.
- 📐 Smoothness can be measured too. How hard the hardest jolt of each part is: one number points to the jerk, faster than looking through screenshots one by one, and it misses nothing.
- 🧪 After fixing one place, measure everything again. The fix for the arm that snapped straight broke five other movements the first time.
- 🤏 A face that holds back looks more like a person. A third to two thirds of an expression looks more natural than all of it.
- 🧩 A default should be made of the same parts as everything else. "Hands on the hips" is an ordinary posture, so all the movements and the interface for others kept working with it. The only new part was the slower weight for the arms.

## 📂 Where to look

- [`unity/Assets/Tsukumo/Characters/`](../../unity/Assets/Tsukumo/Characters): `Character.cs`, `CharacterBones.cs`, `Movement.cs`, `Movements.cs`, `Emotions.cs`, `Poses.cs`, `LooseBones.cs`, `IFace.cs`, `VrmFace.cs`
- [`unity/Assets/Tsukumo/Desktop/`](../../unity/Assets/Tsukumo/Desktop): `CharacterMenu.cs`, `NativeMenu.cs`, and `headroom` and `frameRate` in `DesktopCompanion.cs`
- Features: [Movements](../features/movements.md), [Expressions](../features/expressions.md), [Right-click menu](../features/right-click-menu.md)
- Commits: `Add movements, expressions and a right-click menu`, `Describe movements, expressions and the menu`, `Stand naturally, and show expressions with the whole body`, `Describe the natural stance, body expressions and the new movements`, `Keep the map of the parts narrow`, `Rest both hands on her hips while she stands`, `Describe the hands on her hips and the slower arms`, `Put movements and expressions into one list in the menu`, `Describe the one list in the right-click menu`, `Make every expression a movement of its own, with a face that changes`, `Describe movements that bring their own face`
