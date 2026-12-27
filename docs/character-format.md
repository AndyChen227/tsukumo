<p align="right"><a href="character-format.zh.md"><img src="assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../README.md) › [📘 Docs](README.md) › 🎭 Character folders</sub>

# 🎭 Character folders

> 🚧 Today the program reads `name`, `defaultOutfit` and the outfit's `model.vrm`. Personality, tone and `lines.json` are for the chat, which is not built yet.

One folder is one character. You choose the names and the number of outfits; there are no fixed categories.

```text
characters/
  my-character/
    character.json      name, personality, way of speaking
    lines.json          ready-made lines
    outfits/
      everyday/         one folder per outfit, any name
        model.vrm
      pajamas/
        model.vrm
```

`character.json`:

```json
{
  "name": "Mochi",
  "personality": "Proud, but secretly caring",
  "tone": "Short sentences, a little teasing",
  "defaultOutfit": "everyday"
}
```

`lines.json` groups lines by the moment they are for:

```json
{
  "greeting": ["Oh, you are back."],
  "idle": ["You have been staring at that for a while."]
}
```

The field names for the chat may still change. Models are in the VRM format, which [VRoid Studio](https://vroid.com/en/studio) can export. New character folders are ignored by git until someone adds them on purpose, so a model you may not share is not uploaded by accident.
