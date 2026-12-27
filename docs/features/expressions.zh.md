<p align="right"><a href="expressions.md"><img src="../assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../../README.zh.md) › [📘 文档](../README.zh.md) › [⚙️ 功能详解](README.zh.md) › 😊 表情</sub>

# 😊 表情

## 👀 它做什么

她可以换表情。一个表情不只是一张脸：**脸、换表情那一刻的动作、之后的站法**，三样是一起变的。程序的其他部分只需要说出一个**名字**：

```csharp
character.Show("happy");        // 一直开心，直到下一次换
character.Show("surprised", 3); // 惊讶 3 秒，然后自己变回平静
```

<img src="../assets/expressions.zh.png" alt="示例角色 A 的七张全身图：平静时双手叉腰，开心时双手握拳举起，生气时叉着腰跺右脚，难过时垂着头、手臂也垂着，惊讶时一只手捂着嘴，放松时背着手，眨单眼时在脸旁比出两根手指、另一只手叉着腰" width="100%">

<sub>示例角色 A 的七种表情，从运行中的程序里保存出来。</sub>

| 代码里的名字 | 脸 | 换过去的那一刻 | 之后怎么站 |
| --- | --- | --- | --- |
| `neutral` | 平静，平常的脸 | | 双手叉腰。她平时就是这样站的 |
| `happy` | 开心 | 握拳举起双手，蹦两下 | 手臂放松地垂在两边，轻轻地左右晃 |
| `angry` | 生气 | 跺一下右脚，把脸别过去“哼”一声 | 叉着腰向你倾过来，手肘往后收，肩膀耸起。隔一会儿用脚尖点两下地 |
| `sad` | 难过 | 长长地叹一口气 | 垂着头，肩膀向前塌，手臂垂下来 |
| `surprised` | 惊讶 | 向后一缩，双手抬起 | 一只手捂着嘴 |
| `relaxed` | 放松 | 深吸一口气 | 背着手，重心靠在一条腿上 |
| `wink` | 眨单眼 | | 头歪向一边，在睁着的那只眼睛旁比出两根手指，另一只手叉着腰 |

现在可以在[右键菜单](right-click-menu.zh.md)里手动换。以后她聊天、主动开口时，会用同样的方式自己换表情。

换的时候不是“啪”地一下切过去：旧的脸先用 0.12 秒淡出，新的脸再用 0.12 秒淡入，站法用 0.6 秒交接。换了表情之后她照样会[眨眼和呼吸](movements.zh.md)。

## 🧠 原理

### 一个名字，两种脸

不同的模型，做表情的办法完全不一样。如果程序的每个地方都要知道“这个模型的脸是怎么回事”，以后每加一种模型，就得把所有地方都改一遍。

所以中间加了一层约定，程序员把它叫做**接口**（interface）：不管是哪种脸，都必须听得懂同一句话，“显示叫这个名字的表情”。至于怎么做到，是每种脸自己的事。

<img src="../assets/faces.zh.svg" alt="左边是一句 Show(&quot;happy&quot;)，分出两个箭头。第一种脸：形状从平静一点点变成笑脸。第二种脸：从一排画好的小脸里选出笑脸那一格" width="100%">

**第一种：改变形状。** 示例角色是这一种。模型文件里除了平常的脸，还存着几张“变了形的脸”，比如嘴角上扬的、眉毛下压的。程序可以在 0% 和 100% 之间任意混合，所以表情可以平滑地出现。这些存好的形状叫**形态键**（blend shape），VRM 格式把它们整理成了有名字的表情。对应的代码是 [`VrmFace`](../../unity/Assets/Tsukumo/Characters/VrmFace.cs)。

**第二种：换一张图。** 我自己的角色是这一种。她的眼睛和嘴各是一小块平的面片，上面贴着一张大图里的一格，那张大图像一整张表情贴纸。面片上的每个点都记着“我对应图上的哪个位置”，这组数字叫**贴图坐标**（UV）。把这组数字整体挪一格，面片上显示的就是另一张画。眼睛和嘴是分开的两块，所以可以自由搭配。这种脸眨眼时，是把眼睛那一块依次换成“半闭”和“闭上”两格。

这两种脸在程序其他部分看来没有任何区别。

### 每种脸要会的两件事

接口本身很短，全部内容就是这些：

```csharp
public interface IFace
{
    // 这张脸会哪些表情。“平静”人人都会，不用列出来。
    IReadOnlyList<string> Names { get; }

    // 每一帧都会被叫到。amount：0 是平静，1 是完整的表情。
    // eyesClosed：0 是睁开，1 是闭上。眨眼就是从这里传进来的。
    void Apply(string name, float amount, float eyesClosed);
}
```

### 淡出，再淡入

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    a["旧表情<br>100%"] -- "0.12 秒" --> b["平静<br>0%"]
    b -- "0.12 秒" --> c["新表情<br>100%"]
```

[`Character`](../../unity/Assets/Tsukumo/Characters/Character.cs) 只记两样东西：现在显示的是哪个表情，显示了百分之多少。有人要求换表情时，它先把百分比降到 0，换成新的名字，再升回 100%。

贴图没法显示“半张”，所以第二种脸是在过渡到一半的那一刻直接换格子。

### 身体也是表情的一部分

只有脸在变的时候，她看起来像戴了一张面具：脸在生气，身体却若无其事地站着。真人的情绪是全身的，所以每个表情在身体上有两样东西：

| | 是什么 | 持续多久 | 代码里叫 |
| --- | --- | --- | --- |
| 那一刻的动作 | 表情刚出现时做一次，比如跺脚 | 1.5 到 2.6 秒 | `Movement`，和[动作](movements.zh.md)那一页里的是同一种东西 |
| 之后的站法 | 表情持续期间一直保持，比如垂着头 | 和表情一样久 | `Posture` |

<img src="../assets/angry.png" alt="从斜侧面看示例角色 A 变成生气的五个瞬间：叉着腰站直，抬起右脚，脚跺下去同时身体前倾，把脸别开，身体前倾、手肘向后收" width="80%">

<sub>从斜侧面看示例角色 A 从平静变成生气。数字是从开始算起的秒数。手一直叉在腰上没有离开，变的是手周围的一切：跺脚、身体前倾、手肘往后收。</sub>

<img src="../assets/surprised.png" alt="示例角色 A 变成惊讶的五个瞬间：张嘴，双手猛地抬到脸旁，手开始放下，右手抬向嘴边，右手捂住嘴" width="80%">

<sub>示例角色 A 从平静变成惊讶。先是吓一跳，第一下过去之后才把手捂到嘴上。</sub>

“平静”也有站法：[双手叉腰](movements.zh.md#双手叉腰)。所以“平静”并不是“没有站法”，它是和其他几种并列的一种，也可以像其他几种一样换掉。

这两样是怎么和呼吸、眨眼、别的动作混在一起的，见[动作是怎么接上的](movements.zh.md#动作是怎么接上的)。有三种站法（生气、难过、眨单眼）标了“不适合乱动”，这时她不会自己去东张西望或踮脚。

哪个表情配什么身体，全部写在 [`Emotions.cs`](../../unity/Assets/Tsukumo/Characters/Emotions.cs) 这一个文件里。身体这一半和脸是怎么做出来的没有关系，所以两种脸的模型用的是同一套。

### 表情和眨眼不打架

眨眼是[动作](movements.zh.md)那边算出来的，然后作为“眼睛闭了多少”交给脸。有些表情本身就闭着眼，比如示例角色的开心是笑得眯起眼。这时再叠加眨眼，眼皮会闭过头，所以 `VrmFace` 在这些表情下会把眨眼减弱。

### 名字从哪来

VRM 模型自带的表情名字由 UniVRM 读出来。旧版的 VRM 文件用的是另一套名字（比如 `joy`、`sorrow`），UniVRM 会把它们换成新版的名字（`happy`、`sad`）。

一个模型也可以带上面七个之外的表情。程序会把它们原样列出来，右键菜单里也会出现，不需要改代码。

## 🔌 支持另一种脸

如果你的模型用的是第三种办法，只需要写一个新的类，做到上面那两件事。下面是骨架，不是完整的程序：

```csharp
using System.Collections.Generic;
using Tsukumo.Characters;

public sealed class MyFace : IFace
{
    public IReadOnlyList<string> Names { get; } = new[] { Expressions.Happy, Expressions.Sad };

    public void Apply(string name, float amount, float eyesClosed)
    {
        // 在这里改模型：显示 name 这个表情的 amount 这么多，
        // 并让眼睛闭上 eyesClosed 这么多。
    }
}
```

然后在读入模型的地方，把它连同骨骼一起交给角色：

```csharp
model.AddComponent<Character>().Set(bones, new MyFace());
```

其他的一切，包括淡入淡出、眨眼、身体的动作、右键菜单，都会直接用上这张新脸。

## 🔌 给表情配上身体

想换掉某个表情的身体动作，或者给模型自带的、七个之外的表情配上身体，用 `Embody`。下面的例子是在程序里实际试过的，它把“开心”换成了一个得意的版本：先耸肩摊手，然后一只手叉着腰站着。

**1. 写一个 `Posture`**，说明表情持续期间她怎么站：

```csharp
using Tsukumo.Characters;
using UnityEngine;

public sealed class ProudPosture : Posture
{
    public override void Pose(CharacterBones bones, float time)
    {
        Poses.HandOnHip(bones, true, 1f);                 // 左手握拳叉在腰上
        bones.Turn(HumanBodyBones.Chest, -4f, 0f, 0f);    // 挺胸
        bones.Turn(HumanBodyBones.Head, -5f, 0f, 0f);     // 抬下巴
    }
}
```

**2. 告诉角色**这个表情配哪个动作、哪种站法。`ShrugMovement` 就是[动作](movements.zh.md#-加一个自己的动作)那一页里的例子：

```csharp
character.Embody("happy", new ShrugMovement(), new ProudPosture());
```

两样都可以不给，写 `null` 就行。站法里的 `time` 是从这个站法开始算起的秒数，可以用它做出“隔几秒点一下脚”这样的小变化。如果这种站法不适合乱动，再加一行 `public override bool Restless => false;`。

她平时的站法就是 `neutral` 的站法，换法完全一样。下面这两行也都在程序里实际试过：

```csharp
character.Embody("neutral", null, new ProudPosture());   // 从此平时就一只手叉着腰
character.Embody("neutral", null, null);                 // 不要站法：手臂自然下垂
```

## ⚠️ 限制

- 同一时间只能有一个表情，不能把“生气”和“惊讶”混在一起。
- 身体动作是照着七个约定的名字配的。模型自带的其他表情只有脸会变，除非用 `Embody` 给它配上。
- “眨单眼”和“平静”没有配那一刻的动作，只有站法。
- 说话时嘴还不会动，因为她现在还不会说话。
- 每个模型会的表情不一样。要求一个它没有的表情时，`Show` 会返回“不行”，脸保持不变。
- 示例角色的“眨单眼”用的是模型里“闭左眼”那个形状。
- 第二种脸的代码没有放进仓库，因为它是照着我那一个不公开的模型写的。仓库里公开的是接口和第一种脸。

## 📂 代码在哪

| 文件 | 位置 | 做什么 |
| --- | --- | --- |
| [`IFace.cs`](../../unity/Assets/Tsukumo/Characters/IFace.cs) | `IFace` | 每种脸都要会的两件事 |
| | `Expressions` | 约定好的七个名字 |
| [`VrmFace.cs`](../../unity/Assets/Tsukumo/Characters/VrmFace.cs) | `VrmFace` | VRM 模型的脸 |
| [`Character.cs`](../../unity/Assets/Tsukumo/Characters/Character.cs) | `Show` | 换表情：脸、动作、站法一起换 |
| | `Embody` | 给一个表情配上动作和站法 |
| | `UpdateFace` | 脸的淡出和淡入 |
| | `StandAs` | 把站法按比重混进姿势里 |
| | `ExpressionNames` | 这个角色会哪些表情 |
| [`Emotions.cs`](../../unity/Assets/Tsukumo/Characters/Emotions.cs) | `Emotions.AddTo` | 七个约定的表情各配什么身体 |
| | `HandsOnHipsPosture` 到 `WinkPosture` | 那些动作和站法本身 |
| [`Movement.cs`](../../unity/Assets/Tsukumo/Characters/Movement.cs) | `Posture` | 所有站法的共同样子 |
| [`CharacterLoader.cs`](../../unity/Assets/Tsukumo/Characters/CharacterLoader.cs) | `BringToLife` | 给读进来的模型配上它那种脸 |
