<p align="right"><a href="README.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › ⚙️ 4 · Features</sub>

# ⚙️ 4 · Features, one by one

Every feature has its own page, and every page has the same three parts:

| | Part | The question it answers |
| :-: | --- | --- |
| 👀 | What it does | What do I see as a user? |
| 🧠 | How it works | What is the idea behind it? With a picture |
| 📂 | Where the code is | Which file and which function? |

## ✅ Built and tested

| | Feature | In one sentence |
| :-: | --- | --- |
| 🪟 | [Transparent window](transparent-window.md) | Only the character is visible. No frame, no background |
| 🪜 | [Smooth edges](smooth-edges.md) | Her outline has no stair steps and no pale fringe |
| 🖱️ | [Mouse and dragging](mouse-and-dragging.md) | She can be grabbed by the body. Clicks beside her reach the app behind |
| 📍 | [Where she stands](position-and-screens.md) | Bottom right with her feet on the taskbar, always on top, the same size on every screen |
| 🎭 | [Loading a character](character-loading.md) | The app reads a character folder when it starts |
| 💃 | [Movements](movements.md) | She breathes, blinks, stands like a person, knows seventeen movements and does small ones by herself |
| 😊 | [Expressions](expressions.md) | Every movement brings a face of its own that can change on the way, whatever kind of face the model has |
| 📋 | [Right-click menu](right-click-menu.md) | A right-click on her: click a movement and she plays it once, or quit |
| 📦 | [Building the app](building-the-app.md) | One menu click turns the project into an app you can double-click |

How they connect:

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    build["📦 Building the app"] --> start(["The app starts"])
    start --> load["🎭 Loading a character"]
    start --> win["🪟 Transparent window"]
    load --> move["💃 Movements"]
    load --> face["😊 Expressions"]
    win --> edges["🪜 Smooth edges"]
    win --> place["📍 Where she stands"]
    edges --> mouse["🖱️ Mouse and dragging"]
    place --> mouse
    mouse --> menu["📋 Right-click menu"]
    move --> menu
    face --> menu
```

## ⏳ Planned, not built

These have no page yet, because there is nothing to explain yet. A page is written when the feature is accepted. The order is in the [project plan](../plan.md).

| | Feature | Stage |
| :-: | --- | :-: |
| 💬 | Typed chat with a speech bubble | 1 |
| 🗯️ | Starting a conversation by herself | 1 |
| 🔀 | Switching characters and outfits while the app runs | 1 |
| ⏰ | Reminders and a homework list | 2 |
| 🤫 | Knowing when to speak | 4 |
| 🥤 | Hardware, for example a coaster that senses drinking | 5 |
