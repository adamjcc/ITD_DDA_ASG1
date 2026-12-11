# BakeLab AR × KELE

**ITD x DDA ASG1 · Made by Adam Clark and Isaiah Tsai**

BakeLab AR is a phone AR game where you bake KELE's golden pineapple balls on any real table. One phone is the **kitchen**: it places a 3D worktable with a bowl, pot, tray and oven. The **ingredients** are image cards: printed, or shown on friends' phones through our website. Point the camera at a card and its 3D ingredient appears. Drag it into the bowl, hold to stir the jam, then slide the tray into the oven and take it out in the golden zone. Finish quickly and cleanly and you earn up to 3 stars, a spot on the live leaderboard, and a new page in your recipe book.

Behind the game is Firebase. Accounts work in the game and on the website, every bake is saved, the leaderboard and announcements update live, and friends can join your **live kitchen** from the website with a 4-character code. Their phone then shows the exact ingredient card you need next.

Pineapple tarts are usually a Chinese New Year snack. KELE wants them to be a Singapore icon all year round, and to teach people what they're buying. BakeLab turns that into something you play, not just read.

| | |
|---|---|
| Website (pantry, leaderboard, accounts) | *add the hosted link* · code: https://github.com/mxshiemellx/ITD-x-DDA-ASG1 |
| Game repository | https://github.com/adamjcc/ITD_DDA_ASG1 |
| ITD video / DDA video | *add links* |

---

## Design process

### Who it's for
- **Families and friends** in Singapore who want a fun, social thing to do together, especially around Chinese New Year.
- **Tourists and KELE customers** who buy tarts as a souvenir and want to know how they're made.
- **KELE staff**, who want a live way to talk to players (announcements) and to see the game being played.

### What they want, and how BakeLab helps
Players want something quick, social and satisfying, not a cooking lesson. So each step takes a few seconds, everyone in the room has a job (holding up a card), and the learning is unlocked as a reward afterwards in the recipe book. Doing it in AR on a real table makes it feel like baking, and doesn't need a kitchen.

### User stories
- As a **player**, I want to place a worktable on my real table, so that the bake feels like it's happening in my home.
- As a **player**, I want each step to tell me exactly which ingredients go in (and how many), so that I never get stuck.
- As a **player**, I want stars, a time and a leaderboard, so that I have a reason to bake again and do better.
- As a **player**, I want to sign in once and have my bakes saved, so that I can see my progress on my profile and on the website.
- As a **guest**, I want to try the game without an account, so that I can see if I like it first.
- As a **friend**, I want to join the chef's kitchen from my phone's browser with a short code, so that I can help without installing anything.
- As a **curious player**, I want to unlock the story of a recipe after I bake it, so that I learn about the ingredients, the method and KELE.
- As a **KELE admin**, I want to post an announcement that appears in the game straight away, so that I can promote things without an app update.

### Wireframes, mockups and game flow
- `Assessments/ASG1 - AR Experience/BakeLab_Mockups.html`: every app screen and the web pages (design system, palette, type).
- `BakeLab UI Kit (generated)/`: the sprite kit used in Unity (rounded panels, pills, icons).
- Design doc: `2026-11-30-bakelab-kele-design.md`. Firebase and web spec: `2026-12-11-bakelab-firebase-and-web-spec.md`.

```
Splash ─► Login / Sign up / Guest ─► Main menu ─┬─► How to play
                                                ├─► Leaderboard (live, from Firebase)
                                                ├─► Recipe book (locked until you finish a bake)
                                                ├─► Profile (stats + recent bakes)
                                                └─► Start baking
                                                       │
     Place table ─► 1 Pineapple ─► 2 Sugar + Spices, hold to stir ─► 3 Flour + Butter
                 ─► 4 Egg (1 of 2) ─► 5 Egg (2 of 2) ─► 6 Tray into oven, take out when golden
                                                       │
                                          Results: stars, time, saved ─► Bake again / Menu
```

---

## How to play (controls)

| Action | How |
|---|---|
| Place the worktable | Move the phone slowly over a flat, patterned table until dots appear, then **tap once**. |
| See an ingredient | Point the camera at an ingredient card (printed, or on a friend's phone via the website). |
| Add an ingredient | **Drag** the 3D ingredient into the bowl, or tap its **+ Add** button. Wrong ingredient? It bounces back. |
| Learn about an ingredient | Tap the **(i)** next to it. |
| Stir the jam (step 2) | **Press and hold** the stir button until the ring fills (about 3 s). Letting go pauses it. |
| Bake (step 6) | **Grab the tray** and drop it into the oven. Tap **Take out** while the bar is in the gold zone. |
| HUD | Pause, mute (speaker), Ingredients list, Reset view (place the table again), Hint (repeats the current step). |
| Live kitchen | Signed in? The pill under the top bar shows your code, e.g. **Kitchen K7QM · 1 helper**. Friends type it on the website. |

### Answer key (the recipe)
1. Prepare the pineapple: **Pineapple slice**
2. Cook the jam: **Sugar + Spices**, then hold to stir
3. Rub in the butter: **Flour + Butter**
4. Make the dough: **Egg (1 of 2)**
5. Egg wash: **Egg (2 of 2)** (scan the same egg card again)
6. Bake: tray into the oven, take it out in the **gold** zone

### Scoring
Start at 3 stars and lose one for each of: taking longer than 6 minutes, more than 2 wrong ingredients, or taking the tray out outside the golden zone. Everyone who finishes gets at least 1 star. Score = stars × 1000 + up to 600 bonus for speed (600 − seconds).

### Cheats and debug tools (Unity Editor)
- `RecipeController` (on Managers) › right-click › **Debug: Start recipe** starts the recipe without placing a table. **Debug: TryAdd debugIngredient** adds the ingredient typed in *Debug Ingredient*.
- `RecipeController` › **Auto Complete Actions** skips the stir and bake mini-games.
- **Tools › BakeLab › Firebase self-test** checks the leaderboard, recipe, announcement and profile reads in the Editor.
- Fastest 3 stars: follow the answer key, don't drop anything wrong, and tap Take out when the bar enters the gold band.

---

## Features

### Existing features (ITD, AR)
- **Plane detection and placement**: tap to place a worktable that stays anchored as you walk around it.
- **Image tracking of 6 ingredient cards**: each card shows its own 3D ingredient with an info button.
- **Drag-and-drop baking**: XR Interaction Toolkit grab/drop into the bowl. Wrong drops are refused with a sound and a message.
- **Step-by-step HUD**: each step lists exactly what to add (e.g. "Sugar + Spices, then stir", "Egg (1 of 2)"). A guide arrow points to the next ingredient, and a small scan tip appears if no card is seen for 12 seconds.
- **Mini-games**: hold-to-stir ring for the jam, and an oven with a timing bar (raw / golden / burnt).
- **Food that changes**: the bowl fills and changes colour with each ingredient. Pale pineapple balls go into the oven and come out golden (or dark if burnt). Custom pineapple ball model made in Blender.
- **Results**: stars pop in one by one, with time, score and a fanfare.
- **Recipe book**: finishing a bake unlocks the recipe's page: what each ingredient does, why each step matters, and KELE's story (*ong lai*, the 1983 Jurong West bakery, the gold tins). Recipes you haven't finished stay locked.
- **Polish**: sound effects and music with a mute button, pause, safe-area layout, keyboard-aware login, haptics on the stir step.

### Existing features (DDA, Firebase)
- **Accounts** (Firebase Auth, email + password) shared by the game and the website. Sign up needs a 3–16 character username and an 8+ character password. Friendly error messages. Guests can play but nothing is saved.
- **Profiles** (`players/{uid}`): username, total bakes, best stars, best time, best score and the 3 most recent bakes, shown on the Profile page and the website's account page.
- **Saving bakes**: every finished bake is written to `bakes/` and the player's profile in one multi-path update, and the **leaderboard** keeps each player's best.
- **Live leaderboard** in the game and on the website.
- **Cloud recipe with offline fallback**: the recipe loads from `recipes/golden_ball`. With no connection it falls back to the copy in the app within 5 seconds.
- **Live announcement**: the admin edits `config/announcement` and it appears in the game within a second (ValueChanged listener).
- **Live kitchen**: the game creates `kitchens/{CODE}` and keeps it updated (step, needed ingredients, what the camera sees). Website helpers join by code. The game counts helpers live, and the kitchen deletes itself when the bake ends or the app disconnects (`OnDisconnect`).
- **Security rules**: players can only write their own profile and leaderboard row. Kitchens can only be created and updated by their host. Helpers can only add themselves, with a valid ingredient id.

### Features left to implement
- More recipes in the recipe book (the open-faced pineapple tart is shown as "coming soon").
- KELE gold-tin packing step and a "visit KELE" reward at the end.
- Weekly leaderboards and an admin page for editing recipes without the console.

---

## Firebase structure (DDA)

```
players/{uid}         username, createdAt, totalBakes, bestStars, bestTimeSec, bestScore, lastBakeAt, recent/{id}
bakes/{id}            uid, username, recipeId, stars, timeSec, score, wrongDrops, helpers, kitchenCode, completedAt
leaderboard/golden_ball/{uid}   username, bestStars, bestTimeSec, score
recipes/golden_ball   name, enabled, steps[] {title, instruction, ingredients[], action}
ingredients/{id}      displayName, fact, order
config                announcement, announcementOn
kitchens/{CODE}       hostUid, hostName, status, step, stepTitle, needed, added, used, inView, helpers/{key}
admins/{uid}          true
```
The full rules are in `Firebase setup/bakelab-database-rules.json`, and sample data is in `Firebase setup/bakelab-database-import.json`.

---

## Technologies used
- [Unity 6 (6000.3)](https://unity.com): game engine, with the Universal Render Pipeline for lighting on phones.
- [AR Foundation 6 + Google ARCore](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.0/manual/index.html): plane detection, anchors and image tracking.
- [XR Interaction Toolkit 3](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.0/manual/index.html): grabbing, dropping and the oven socket.
- [TextMeshPro](https://docs.unity3d.com/Manual/com.unity.textmeshpro.html): sharp UI text.
- [Firebase Unity SDK](https://firebase.google.com/docs/unity/setup): Authentication and Realtime Database in the game.
- [Firebase JavaScript SDK](https://firebase.google.com/docs/web/setup) and [Firebase Hosting](https://firebase.google.com/docs/hosting): the website (plain HTML, CSS and JavaScript modules).
- [glTFast](https://docs.unity3d.com/Packages/com.unity.cloud.gltfast@6.0/manual/index.html): importing `.glb` models.
- [Blender](https://www.blender.org): the custom pineapple ball and tart models.
- [Git and GitHub](https://github.com): version control.

---

## Platforms, hardware and how to run
- **Android phone with ARCore** ([supported devices](https://developers.google.com/ar/devices)) and *Google Play Services for AR* installed. The Minimum API Level is currently set to 34 (Android 14); lower it to 24 in Player Settings to support older phones.
- **Install**: copy `BakeLab.apk` to the phone and open it, or in Unity use File › Build Profiles › Android › Build And Run.
- **Ingredient cards**: print the 6 marker images on matte paper, or open the website on other phones, join the kitchen code and pick an ingredient. Turn their brightness up.
- **Open in Unity**: Unity 6000.3.13f1. Open `Assets/Scenes/BakeLab_UI.unity` (menu) and press Play. `BakeLab_Main` is the AR scene.
- **Website**: any modern browser. To run it locally, serve the `public/` folder (e.g. `python -m http.server`), or deploy with `firebase deploy`.

---

## Testing

| Scenario | Steps | Expected |
|---|---|---|
| Sign up | Sign up with a 2-character username, then a 6-character password, then valid details | Errors for the first two; then the menu greets you by name |
| Wrong password | Log in with a wrong password | "Email or password is incorrect." |
| Full bake | Follow the answer key | Each row ticks, the bowl fills, results show 3 stars and "Saved to your account!" |
| Wrong ingredient | Drag butter in during step 1 | Refused with a "nope" sound, counts as a wrong drop |
| Egg twice | Reach steps 4 and 5 | The HUD says "Egg (1 of 2)" then "Egg (2 of 2)" |
| Oven timing | Take the tray out too late | "Oops…", dark balls, one star fewer |
| Offline recipe | Airplane mode, start a bake | "Offline: using the built-in recipe" within 5 s, still playable |
| Live announcement | Change `config/announcement` while playing | The banner text changes within a second |
| Live kitchen | Start a bake signed in, join the code on the website, pick an ingredient | The pill says "1 helper". The website shows the step and "Needed now", then "Added ✓" with a fact. Leaving makes it 0 helpers again |
| Kitchen closes | Leave the results screen | The website says the kitchen has closed, and `kitchens/{CODE}` is gone |
| Recipe book | Open it before and after your first bake | Locked with a padlock, then unlocked with the full story |

Tested in the Unity Editor (Play mode tests for the recipe, the stir and oven mini-games, saving, the live kitchen with the website on `localhost`, and every menu page). Phone testing follows `2026-12-11-bakelab-phone-build-checklist.md`. *Add the phone models and Android versions you tested on.*

### Known limitations and bugs
- Image tracking needs light: glossy paper, dim rooms and low screen brightness make cards hard to detect.
- AR plane detection struggles on plain white or shiny tables; patterned surfaces work best.
- Only one recipe is playable for now.
- A new kitchen code is made for every bake, so helpers rejoin after "Bake again".
- Guests can't host a live kitchen (the database rules only let signed-in players create one).
- In the Unity Editor, Firebase sometimes logs a `NullReferenceException` in `FirebaseEditorDispatcher` when Play mode stops. It comes from inside the SDK and doesn't affect the game.

---

## Credits

### Content
- KELE's history and goals come from public interviews with its owners (Tatler Asia, 2026; MustShareNews, 2023) and kele.sg. BakeLab is a student concept, **not an official KELE product**, and the recipe is the traditional home method, not KELE's.

### Media (models)
- Butter, Bowl, Baking tray by Poly by Google [CC-BY] via Poly Pizza
- Food Kit and Lemon Half by Kenney (https://kenney.nl/assets/food-kit) [CC0]
- Salt Shaker by Jarlan Perez [CC-BY] via Poly Pizza
- Sack – Game Asset by Don Carson [CC-BY] via Poly Pizza
- Cutting Board by MilkAndBanana
- Cooking Pot by Quaternius
- Oven Solo by Zsky [CC-BY] via Poly Pizza
- Arrow by Vanessa Cao [CC-BY] via Poly Pizza

### Original assets (made by us)
- Pineapple ball and pineapple tart models and textures (Blender, scripted).
- UI kit sprites and icons, the bowl filling, tray balls and materials.
- Sound effects and music loop (generated with a Python script).
- Ingredient marker images and website photos: *add their source*.

### Fonts
- [Fraunces](https://fonts.google.com/specimen/Fraunces) and [Nunito](https://fonts.google.com/specimen/Nunito) in the game; [Bricolage Grotesque](https://fonts.google.com/specimen/Bricolage+Grotesque) and [DM Sans](https://fonts.google.com/specimen/DM+Sans) on the website (all SIL Open Font License).

### Acknowledgements and Gen-AI use
- KELE, for the inspiration and the story behind the tart.
- Our ITD and DDA lecturers, for the brief and feedback.
- **Claude (Anthropic)** was used as a tutor and assistant throughout: planning the design and roadmap, explaining Unity, AR Foundation and Firebase concepts, reviewing our code, writing parts of the later code and UI under deadline (explained line by line so we could present it), generating the sound effects and the pineapple ball model through scripts, and drafting this README. We checked and tested everything it produced.
