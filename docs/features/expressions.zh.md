<p align="right"><a href="expressions.md"><img src="../assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../../README.zh.md) › [📘 文档](../README.zh.md) › [⚙️ 功能详解](README.zh.md) › 😊 表情</sub>

# 😊 表情

## 👀 它做什么

她可以换表情。程序的其他部分只需要说出一个**名字**：

```csharp
character.Show("happy");        // 一直开心，直到下一次换
character.Show("surprised", 3); // 惊讶 3 秒，然后自己变回平静
```

<img src="../assets/expressions.zh.png" alt="示例角色 A 的七张脸部特写：平静、开心、生气、难过、惊讶、放松、眨单眼" width="100%">

<sub>示例角色 A 的七种表情，从运行中的程序里保存出来。</sub>

| 代码里的名字 | 意思 |
| --- | --- |
| `neutral` | 平静，也就是平常的脸 |
| `happy`、`angry`、`sad`、`surprised`、`relaxed` | 开心、生气、难过、惊讶、放松 |
| `wink` | 眨单眼 |

现在可以在[右键菜单](right-click-menu.zh.md)里手动换。以后她聊天、主动开口时，会用同样的方式自己换表情。

换的时候不是“啪”地一下切过去：旧表情先用 0.12 秒淡出，新表情再用 0.12 秒淡入。换了表情之后她照样会[眨眼](movements.zh.md)。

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

其他的一切，包括淡入淡出、眨眼、右键菜单，都会直接用上这张新脸。

## ⚠️ 限制

- 同一时间只能有一个表情，不能把“生气”和“惊讶”混在一起。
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
| [`Character.cs`](../../unity/Assets/Tsukumo/Characters/Character.cs) | `Show` | 换表情 |
| | `UpdateFace` | 淡出，再淡入 |
| | `ExpressionNames` | 这个角色会哪些表情 |
| [`CharacterLoader.cs`](../../unity/Assets/Tsukumo/Characters/CharacterLoader.cs) | `BringToLife` | 给读进来的模型配上它那种脸 |
