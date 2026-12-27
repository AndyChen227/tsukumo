<p align="right"><a href="character-format.md"><img src="assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../README.zh.md) › [📘 文档](README.zh.md) › 🎭 角色文件夹</sub>

# 🎭 角色文件夹

> 🚧 这是计划中的格式，程序现在还不会读取这些文件夹。

一个文件夹就是一个角色。衣服的名字和数量都由你决定，没有固定分类。

```text
characters/
  my-character/
    character.json      名字、性格、说话语气
    lines.json          现成的台词
    outfits/
      everyday/         每套衣服一个文件夹，名字随意
        model.vrm
      pajamas/
        model.vrm
```

`character.json`：

```json
{
  "name": "Mochi",
  "personality": "嘴硬心软",
  "tone": "句子短，带一点调侃",
  "defaultOutfit": "everyday"
}
```

`lines.json` 按使用的时机给台词分组：

```json
{
  "greeting": ["哦，你回来了。"],
  "idle": ["你盯着那个看了好一会儿了。"]
}
```

开发读取功能时，字段名可能会调整。新加的角色文件夹默认会被 git 忽略，要特意添加才会上传，避免把无权分享的模型误传上去。
