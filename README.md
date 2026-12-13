# BakeLab AR × KELE

**ITD x DDA ASG1 · Made by Adam Clark and Isaiah Tsai**

BakeLab AR is a phone AR game supporting the Singapore Heritage Brand, KELE, in engaging consumers through a meaningful, gamified approach using AR. In the game, you bake KELE's golden pineapple balls or open-faced pineapple tarts on any real table. One phone is the **kitchen**: it places a 3D worktable with a bowl, pot, tray and oven. The **ingredients** are image cards: printed, or shown on friends' phones through our website. Point the camera at a card and its 3D ingredient appears. Drag it into the bowl, hold to stir the jam, then slide the tray into the oven and take it out in the golden zone. Finish quickly and cleanly and you earn up to 3 stars, a spot on the live leaderboard, a new page in your recipe book and, when signed in, a KELE voucher ($5 for your first bake, $3 for your first 3-star bake).

Behind the game is Firebase. Accounts work in the game and on the website, every bake is saved, the leaderboard and announcements update live, and friends can join your **live kitchen** from the website with a 4-character code. Their phone then shows the exact ingredient card you need next. KELE staff run everything from a live **admin dashboard** on the website.

Pineapple tarts are usually a Chinese New Year snack. KELE wants them to be a Singapore icon all year round, and to teach people what they're buying. BakeLab turns that into something you play, not just read.

| | |
|---|---|
| Live website (pantry, leaderboard, accounts, admin) | https://ajxit-itdxdda.web.app |
| Website repository | https://github.com/mxshiemellx/ITD-x-DDA-ASG1 |
| Game repository (this one) | https://github.com/adamjcc/ITD_DDA_ASG1 |
| Google Drive (APK, videos, walkthrough PDF) | https://tinyurl.com/itd-dda-asg1 |

This README is mainly for **DDA** (Firebase, the website and how the game talks to them), but it covers the AR game too. The **ITD** side (AR features, scenes, interactions and screenshots) is explained in more depth in the walkthrough PDF.

### Where to find things (DDA)
| What | Where |
|---|---|
| Every database read and write in the game | `Assets/_BakeLab/Scripts/Firebase/DataManager.cs` |
| Sign up, log in, forgot password, friendly auth errors | `Assets/_BakeLab/Scripts/Firebase/databaseScript.cs` |
| Live kitchen (real-time sync with the website) | `Assets/_BakeLab/Scripts/Firebase/KitchenSession.cs` |
| Data shapes saved to Firebase | `Assets/_BakeLab/Scripts/Data/FirebaseData.cs` |
| Security rules and sample data | `Firebase setup/bakelab-database-rules.json`, `Firebase setup/bakelab-database-import.json` |
| Website, admin dashboard and pantry | the website repository (`public/`) |

---

### README requirements (where each one is)
| Brief asks for | Module | Section |
|---|---|---|
| What content you are displaying | DDA | [Content displayed](#content-displayed) |
| What the application is catering for | DDA | [Who it's for](#who-its-for), [What they want](#what-they-want-and-how-bakelab-helps) |
| Documentation and research | DDA | [Research](#research), [Design process](#design-process), [Firebase structure](#firebase-structure-dda) |
| Wireframes / game flow | DDA | [Wireframes, mockups and game flow](#wireframes-mockups-and-game-flow) |
| External assets and libraries, attributed | DDA + ITD | [Technologies used](#technologies-used), [Credits](#credits) |
| Original artwork and assets | DDA | [Original assets](#original-assets-made-by-us) |
| Key controls and how to use it | ITD | [How to play (controls)](#how-to-play-controls) |
| Game cheats / hacks | ITD | [Tips](#tips) |
| Answer key / solutions | ITD | [Answer key](#answer-key-the-recipes) |
| How to run it, platforms and hardware | ITD | [Platforms, hardware and how to run](#platforms-hardware-and-how-to-run) |
| Limitations and bugs | ITD | [Known limitations and bugs](#known-limitations-and-bugs) |
| Testing | ITD + DDA | [Testing](#testing) |
| Proper .gitignore | DDA | The repo uses GitHub's Unity `.gitignore` (Library, Temp, Logs, builds are not committed) |

---

## Contents
- [Where to find things (DDA)](#where-to-find-things-dda)
- [README requirements (where each one is)](#readme-requirements-where-each-one-is)
- [Design process](#design-process)
  - [Research](#research)
  - [Who it's for](#who-its-for)
  - [What they want, and how BakeLab helps](#what-they-want-and-how-bakelab-helps)
  - [User stories](#user-stories)
  - [Wireframes, mockups and game flow](#wireframes-mockups-and-game-flow)
- [Content displayed](#content-displayed)
- [How to play (controls)](#how-to-play-controls)
  - [Answer key (the recipes)](#answer-key-the-recipes)
  - [Scoring](#scoring)
  - [Tips](#tips)
- [Features](#features)
  - [Existing features (ITD, AR)](#existing-features-itd-ar)
  - [Existing features (DDA, Firebase)](#existing-features-dda-firebase)
  - [Features left to implement](#features-left-to-implement)
- [Firebase structure (DDA)](#firebase-structure-dda)
- [Technologies used](#technologies-used)
- [Platforms, hardware and how to run](#platforms-hardware-and-how-to-run)
- [Testing](#testing)
  - [Known limitations and bugs](#known-limitations-and-bugs)
- [Credits](#credits)
  - [Content](#content)
  - [Media (models)](#media-models)
  - [Original assets (made by us)](#original-assets-made-by-us)
  - [Fonts](#fonts)
  - [Acknowledgements and Gen-AI use](#acknowledgements-and-gen-ai-use)

---

## Design process

### Research
- **The brand:** KELE started as a small bakery in Jurong West in 1983 and is now known for its pineapple tarts and balls in gold tins, with a well-known shop in Chinatown. Its owners have said they want pineapple tarts to be a year-round Singapore snack, not only a Chinese New Year one (Tatler Asia 2026, MustShareNews 2023, kele.sg).
- **The snack:** pineapple (*ong lai*, "prosperity comes") is a lucky food at Chinese New Year. Making the jam (pineapple, sugar, spices, cooked down and stirred) and the buttery pastry is a family activity, which is why BakeLab is social.
- **Existing AR food and brand apps:** most brand AR apps only show a 3D product to look at. We wanted players to *make* the product, so they learn the real steps, and we wanted it to work with cheap printed cards so a shop could hand them out.
- **Technical research:** AR Foundation image tracking needs high-contrast, non-repeating images, so each ingredient card is a bold photo with a border. Plane detection needs a textured table. Firebase Realtime Database suits the live kitchen because listeners update every phone within about a second.
- **Never getting stuck:** a player who doesn't know which card comes next stops having fun, so we added the "Add: Sugar + Spices" card, the guide arrow, "Egg (1 of 2)" counts and the 12-second scan tip.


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
- As a **player**, I want a real reward for finishing, so that I have a reason to visit a KELE shop after playing.
- As a **home baker**, I want to read the full recipe with real amounts before I play, so that I can bake it for real afterwards.
- As a **KELE admin**, I want to post an announcement that appears in the game straight away, so that I can promote things without an app update.
- As a **KELE counter staff member**, I want to look up a voucher code and mark it used, so that each voucher can only be spent once.
- As a **KELE admin**, I want to see who is baking right now and give other staff admin access, so that I can run the campaign without the Firebase console.

### Wireframes, mockups and game flow
- `Assessments/ASG1 - AR Experience/BakeLab_Mockups.html`: the full-colour mockups of every app screen and web page (design system, palette, type).
- `BakeLab UI Kit (generated)/`: the sprite kit used in Unity (rounded panels, pills, icons).
- Design doc: `2026-11-30-bakelab-kele-design.md`. Firebase and web spec: `2026-12-11-bakelab-firebase-and-web-spec.md`.

#### 1. App flow (BakeLab_UI → BakeLab_Main / BakeLab_View)
```
                 ┌──────────────── already signed in? skip ────────────────┐
                 │                                                          ▼
 App opens ─► Login page ─┬─ Log in ───────────────────────────────►  Main menu
                          ├─ Create an account (username, email, pw) ─►    │
                          ├─ Forgot password? (reset email)                │
                          └─ Continue as guest (nothing saved) ───────►    │
                                                                           │
   Main menu ─┬─ Recipe tabs: Pineapple balls │ Pineapple tarts  (sets RecipeChoice)
              ├─ See the full recipe ─► Recipe page ─► Start baking
              ├─ How to play (4 steps)
              ├─ Leaderboard (live, follows the chosen recipe)
              ├─ Recipe book ─► locked card / unlocked story ─► See it in AR (BakeLab_View)
              ├─ Profile ─► stats + 3 recent bakes ─► My KELE vouchers ─► voucher ─► Redeem x2
              ├─ Sign out
              └─ Start baking ─► BakeLab_Main
```

#### 2. One bake (BakeLab_Main), the game loop
```
 Find a table ─► tap ─► worktable placed ─► kitchen code made (signed in only)
      │
      ▼
 ┌─► step N card: "Add: Sugar + Spices" ─► scan card ─► 3D ingredient appears (+ arrow, "spotted!")
 │        │                                         │
 │        │                       drag into bowl or tap + Add
 │        │                         ├─ wrong one ─► bounce back, "nope", wrong drops +1
 │        │                         └─ right one ─► plop, bowl rises + changes colour, row ticks
 │        ▼
 │   step needs an action?
 │        ├─ "stir" ─► hold the button until the ring fills
 │        └─ "bake" ─► tray into oven socket ─► Take out in the gold zone
 │        ▼
 └── step done ("Step 2 done!", sparkle, chime) ── until step 6
      │
      ▼
 Results: stars pop in, time, right order, your best, helpers thanked, vouchers
      ├─ Bake again (reload scene)
      └─ Back to menu (BakeLab_UI, opens the main menu)
```

#### 3. How the data moves (DDA)
```
   Unity game (phone)                Firebase                     Website (any browser)
 ───────────────────────     ─────────────────────────     ──────────────────────────────
 Login / sign up       ───►  Auth (email + password)  ◄───  login.html, account.html
 players/{uid} created ───►  Realtime Database
 recipe loads          ◄───   recipes/{recipeId}       ◄───  admin: (read)  learn.html
 announcement banner   ◄───   config/announcement      ◄───  admin.html editor
 live kitchen pushes   ───►   kitchens/{CODE}          ◄──►  pantry (index.html#play)
 helper joined toast   ◄───   kitchens/{CODE}/helpers  ◄───  helper picks a name + card
 bake saved            ───►   bakes, players, leaderboard ─►  home leaderboard (live)
 vouchers earned       ───►   vouchers/{uid}           ◄──►  account page, admin Mark used
```

#### 4. Live kitchen, step by step
```
 Chef (Unity)                         kitchens/K7QM                     Helper (website)
 place table ── create ─────────────► { hostName, step:0, needed }
                                                         ◄────────── type "K7QM", name "Amy"
 toast "Amy joined!" ◄── helpers/abc ◄───────────────────────────── picks Butter card
 scan butter, it goes in ──────────► added: butter, step 3 ───────► card turns "Added ✓" + fact
 results ──────────────────────────► status: finished ────────────► "Bake finished: 3 stars"
 leave scene ──────────────────────► (deleted) ───────────────────► "The kitchen has closed"
```

#### 5. Screen wireframes (phone, portrait)
```
 LOGIN                      MAIN MENU                   RECIPE PAGE
 ┌───────────────────┐      ┌───────────────────┐       ┌───────────────────┐
 │  ( BakeLab logo ) │      │ Good to see you,  │       │ ← Golden pineapple│
 │     BakeLab       │      │ amy          (me) │       │   balls           │
 │ Bake KELE balls   │      │┌─────────────────┐│       │───────────────────│
 │ and tarts in AR   │      ││[Balls][Tarts]   ││       │ What you need     │
 ├───────────────────┤      ││Golden pineapple ││       │  • 250 g flour .. │
 │ Welcome, baker    │      ││balls  6 ingred. ││       │ Method            │
 │ [ Username     ]  │      ││[See full recipe]││       │  1. ...           │
 │ [ Email        ]  │      ││[ Start baking ▶]││       │ Tips              │
 │ [ Password     ]  │      │└─────────────────┘│       │  ...              │
 │ error  Forgot pw? │      │ Explore           │       │ Want the story?   │
 │ [    Log in  ▶ ]  │      │[How to][Leaderbd] │       │ → Recipe book     │
 │ [Create account]  │      │[Rec.bk][Profile ] │       │[  Start baking ▶ ]│
 │ [Continue guest]  │      │     Sign out      │       └───────────────────┘
 │ by Adam + Isaiah  │      │ BakeLab AR by ... │
 └───────────────────┘      └───────────────────┘

 AR HUD (BakeLab_Main)            STIR                     BAKE                    RESULTS
 ┌────────────────────────────┐   ┌──────────────────┐   ┌──────────────────┐   ┌──────────────────┐
 │ (II)(vol)  Step 2 of 6 0:42│   │                  │   │  oven + tray     │   │  Golden batch!   │
 │┌Golden pineapple┐┌K7QM · 1┐│   │                  │   │                  │   │ Baked with Amy.  │
 ││balls      2/6  │└────────┘│   │     ( ring )     │   │ raw |GOLD| burnt │   │   *   *   *      │
 ││✓ Prepare pine. │          │   │                  │   │      ▲ bar       │   │ 2:41  7/7  2:30  │
 ││● Cook the jam  │ 3D table,│   │ [ Hold to stir ] │   │ [  Take out  ]   │   │ time order best  │
 ││○ Rub in butter │ cards,   │   │                  │   │                  │   │ Saved! $8 KELE   │
 │└────────────────┘ arrow    │   │ lets go = pause  │   │ gold = 1, close  │   │ [ Bake again  ]  │
 │┌ Cook the jam ────────────┐│   │                  │   │ = 0.5, off = 0.2 │   │ [ Back to menu]  │
 ││ Add: Sugar + Spices, stir││   └──────────────────┘   └──────────────────┘   └──────────────────┘
 │└──────────────────────────┘│
 │[Ingredients]   (move)(hint)│
 └────────────────────────────┘

 RECIPE BOOK                SEE IT IN AR (View)        VOUCHERS
 ┌───────────────────┐      ┌───────────────────┐      ┌───────────────────┐
 │ < Recipe book     │      │ < Your pineapple  │      │ < My KELE vouchers│
 │                   │      │   tart            │      │                   │
 │ [ok] Golden balls │      │                   │      │ [$5] Ready        │
 │   read the story >│      │ big 3D tart on a  │      │   first batch     │
 │                   │      │ board, drag to    │      │                   │
 │ [lock] Open tarts │      │ turn it           │      │ [$3] Used 12 Dec  │
 │   bake to unlock  │      │                   │      │                   │
 │                   │      │ 3 bites to eat    │      │ detail: big code  │
 │ detail: story +   │      │                   │      │ KELE-7H3Q-9XPM    │
 │ [See it in AR]    │      │ [How it's made]   │      │ [Redeem] tap x2   │
 │                   │      │ [Take a bite]     │      │                   │
 └───────────────────┘      └───────────────────┘      └───────────────────┘
```

#### 6. Website wireframes
```
 HOME (index.html)                                  PANTRY (index.html#play, on a helper's phone)
 ┌─────────────────────────────────────────────┐    ┌───────────────────┐
 │ BakeLab × KELE   Learn  Play  Account  Login │    │ Kitchen K7QM      │
 ├─────────────────────────────────────────────┤    │ amy is baking     │
 │ Bake pineapple classics      ┌──────────┐    │    │ balls · step 3/6  │
 │ in AR, together              │ phone    │    │    │ Needed now:       │
 │ • six steps • stars • $5     │ mockup   │    │    │ ┌───────────────┐ │
 │ [Join a kitchen] [Learn]     └──────────┘    │    │ │ (BUTTER card, │ │
 ├─────────────────────────────────────────────┤    │ │  scan me)     │ │
 │ Leaderboard  [Balls][Tarts]                  │    │ └───────────────┘ │
 │ 1 amy ★★★ 2:41   2 ben ★★ 3:05  ...  (live)  │    │ Added ✓ + fact    │
 ├─────────────────────────────────────────────┤    │ [ ‹ swipe cards › ]│
 │ KELE story · Shop KELE                       │    └───────────────────┘
 │ Made by Adam Clark and Isaiah Tsai · GitHub  │
 └─────────────────────────────────────────────┘

 ADMIN DASHBOARD (admin.html)
 ┌───────────────────────────────────────────────────────────────┐
 │ Bakes today │ Avg stars │ Players │ Kitchens now │ Vouchers used│
 ├───────────────────────────────┬───────────────────────────────┤
 │ Kitchens baking now (live)    │ Announcement  [text   ] [Publish]│
 │ code chef step needed helpers │ Ingredient facts [edit] [Save] │
 ├───────────────────────────────┼───────────────────────────────┤
 │ Recent bakes + star chart     │ Voucher lookup [code] Mark used │
 ├───────────────────────────────┴───────────────────────────────┤
 │ Players: name, bakes, best ★, [Make admin]                     │
 └───────────────────────────────────────────────────────────────┘
```

---

## Content displayed
| Where | What the player sees | Comes from |
|---|---|---|
| Game menu | Greeting with your username, the two recipes, recipe info | `players/{uid}`, `Resources/Data` |
| Recipe page | The real home recipe: amounts, method, tips | `Resources/Data/recipe_card_{recipe}.json` |
| AR worktable | Bowl, pot, tray, oven; each step's title, instruction and checklist | `recipes/{recipeId}` (offline copy in the app) |
| Ingredient cards | 3D ingredient, its name and a fact about why it's used | `IngredientDefinition` assets, `ingredients/{id}` facts on the web |
| HUD | Step x of 6, timer, task list, live kitchen code and helpers, admin announcement | `RecipeController`, `kitchens/{CODE}`, `config` |
| Results | Stars, time, right order, your best, helpers' names, vouchers earned | the bake, `leaderboard/{recipeId}/{uid}`, `vouchers/{uid}` |
| Recipe book | Locked or unlocked recipes with the story: ingredients, why each step matters, KELE's history | `Resources/Data/recipe_book.json` |
| Leaderboard | Top 7 players for the chosen recipe | `leaderboard/{recipeId}` |
| Profile / vouchers | Total bakes, best stars, best time, 3 recent bakes, voucher codes | `players/{uid}`, `vouchers/{uid}` |
| Website | Live leaderboard, learn page, pantry cards for helpers, account page, admin dashboard | the same database |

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
| HUD | Pause (Resume, **Restart bake**, Back to menu), mute (speaker), Ingredients list, **Move table** (four arrows: tap it, then tap a surface to move the worktable; the bake carries on), Hint (repeats the current step). |
| Menu | **See the full recipe** on Today's recipe (real amounts and method), Recipe book, Leaderboard, Profile › **My KELE vouchers**. |
| Vouchers | Profile › My KELE vouchers › tap a voucher to show its code › at the counter tap **Redeem** twice (the second tap confirms). |
| Live kitchen | Signed in? The pill under the top bar shows your code, e.g. **Kitchen K7QM · 1 helper**. Friends type it on the website. |

### Answer key (the recipes)
**Golden pineapple balls** (the menu's *Pineapple balls* tab)
1. Prepare the pineapple: **Pineapple slice**
2. Cook the jam: **Sugar + Spices**, then hold to stir
3. Rub in the butter: **Flour + Butter**
4. Make the dough: **Egg (1 of 2)**
5. Egg wash: **Egg (2 of 2)** (scan the same egg card again)
6. Bake: tray into the oven, take it out in the **gold** zone

**Open-faced pineapple tarts** (the *Pineapple tarts* tab)
1. Cook the jam: **Pineapple slice + Sugar + Spices**, then hold to stir
2. Rub in the butter: **Flour (1 of 2) + Butter**
3. Make the pastry: **Egg (1 of 2)**
4. Cut the tart cases: **Flour (2 of 2)** (scan the same flour card again)
5. Fill and glaze: **Egg (2 of 2)**
6. Bake: tray into the oven, take it out in the **gold** zone

### Scoring
Start at 3 stars and lose one for each of: taking longer than 6 minutes, more than 2 wrong ingredients, or taking the tray out outside the golden zone. Everyone who finishes gets at least 1 star. Score = stars × 1000 + up to 600 bonus for speed (600 − seconds).

### Tips
- There are no cheats or debug shortcuts in the final build (the old Editor test tools were removed).
- Fastest 3 stars: follow the answer key, don't drop anything wrong, and tap Take out when the bar enters the gold band.
- In the Unity Editor, XR Simulation loads our test room (`_BakeLab/Simulation/BakeLabKitchenEnv`) with a table and all six ingredient cards, so the whole game can be played without a phone.

---

## Features

### Existing features (ITD, AR)
- **Two recipes**: pick **Pineapple balls** or **Pineapple tarts** with the tabs on the menu's recipe card. Each has its own six steps (the tarts cook all the jam in one stirred step, use flour twice and glaze the rims), its own tray model, recipe page, recipe book page, leaderboard and vouchers. The choice lives in `RecipeChoice` (a static class, so it survives the scene change).
- **Plane detection and placement**: tap to place a worktable that stays anchored as you walk around it.
- **Image tracking of 6 ingredient cards**: each card shows its own 3D ingredient with an info button.
- **Drag-and-drop baking**: XR Interaction Toolkit grab/drop into the bowl. Wrong drops are refused with a sound and a message.
- **Step-by-step HUD**: each step lists exactly what to add (e.g. "Sugar + Spices, then stir", "Egg (1 of 2)"). A guide arrow points to the next ingredient, and a small scan tip appears if no card is seen for 12 seconds.
- **Mini-games**: hold-to-stir ring for the jam, and an oven with a timing bar (raw / golden / burnt).
- **Food that changes**: the bowl fills and changes colour with each ingredient. Pale pineapple balls (or tarts with pale pastry and cooked jam) go into the oven and come out golden (or dark if burnt). Custom pineapple ball and tart models made in Blender.
- **Results**: stars pop in one by one, with time, right drops (e.g. 7/8), your best time for that recipe, a fanfare, and the helpers who joined.
- **Recipe book**: finishing a bake unlocks the recipe's page (saved per account, so a new account on the same phone starts locked): what each ingredient does, why each step matters, and KELE's story (*ong lai*, the 1983 Jurong West bakery, the gold tins). Recipes you haven't finished stay locked.
- **Recipe page**: "See the full recipe" on the menu opens the real home recipe (amounts, method, tips), readable before you play.
- **See it in AR** (`BakeLab_View` scene): from an unlocked recipe book page, "See it in AR" places a big golden pineapple ball (or tart) on a board on your table. Drag to turn it, open "How it's made" for the ingredients, the six steps and KELE's story, and take three bites to eat it, then tap the table to place another.
- **Move table and restart**: the four-arrow button moves the worktable to a new spot without losing progress. Pause › Restart bake starts again from placing the table.
- **Fresh AR session per scene**: every scene change goes through `SceneLoader.Go`, which restarts XR (`LoaderUtility`). Without it, the second AR scene in one run showed a black camera.
- **Polish**: sound effects with a mute button, pause, safe-area layout, keyboard-aware login, haptics on the stir step.

### Existing features (DDA, Firebase)
- **Accounts** (Firebase Auth, email + password) shared by the game and the website. Sign up needs a 3–16 character username and an 8+ character password. Friendly error messages. Guests can play but nothing is saved.
- **Profiles** (`players/{uid}`): username, total bakes, best stars, best time, best score and the 3 most recent bakes, shown on the Profile page and the website's account page.
- **Saving bakes**: every finished bake is written to `bakes/` and the player's profile in one multi-path update, and the **leaderboard** keeps each player's best.
- **Live leaderboard per recipe** (`leaderboard/{recipeId}`) in the game and on the website (tabs for balls and tarts). "New best?" is checked against your own row for that recipe.
- **Cloud recipe with offline fallback**: the recipe loads from `recipes/golden_ball` or `recipes/open_tart`. With no connection it falls back to the copy in the app within 5 seconds.
- **Live announcement**: the admin edits `config/announcement` and it appears in the game within a second (ValueChanged listener).
- **Live kitchen**: the game creates `kitchens/{CODE}` and keeps it updated (step, needed ingredients, what the camera sees). Website helpers join by code. The game counts helpers live, shows "Amy joined your kitchen!" by name, and thanks them on the results card ("Baked with Amy and Ben. Thanks, helpers!"), and the kitchen deletes itself when the bake ends or the app disconnects (`OnDisconnect`).
- **KELE vouchers** (`vouchers/{uid}/{id}`): saved after a signed-in bake, per recipe: `first_{recipe}` ($5, first finish of that recipe) and `stars3_{recipe}` ($3, first 3 stars on it), e.g. `first_open_tart`. Each has a code like `KELE-7H3Q-9XPM`. Players see them in the app and on the website's account page. Redeeming stamps `redeemedAt`. Bakes from before vouchers existed are caught up when the Vouchers page opens.
- **Admin dashboard** (`admin.html`): staff sign in, the page checks `admins/{uid}`, then shows live stats (bakes today, average stars, players, kitchens baking now, vouchers used), the live kitchens table (step, needed, helpers, clear stale), recent bakes with a star chart, the announcement editor, ingredient fact editing, a voucher lookup with Mark used / Undo, and the players list where admins can make other players admins.
- **Security rules**: players can only write their own profile and leaderboard row. Kitchens can only be created and updated by their host. Helpers can only add themselves, with a valid ingredient id. Each voucher id can only be created once, by its owner, with the right value, and only if the profile backs it up (`totalBakes ≥ 1` for $5, `bestStars = 3` for $3). The owner can stamp `redeemedAt` once. Only admins can read everyone's data, edit content, or add and remove admins.

### Features left to implement
- More recipes (KELE's other pineapple bakes). Adding one needs a recipe JSON, a recipe card, a book page and a tray model.
- KELE gold-tin packing step.
- Weekly leaderboards, and editing recipe steps from the admin dashboard.
- Real voucher redemption through KELE's point-of-sale (today staff mark codes used on the dashboard).

---

## Firebase structure (DDA)

```
players/{uid}         username, createdAt, totalBakes, bestStars, bestTimeSec, bestScore, lastBakeAt, recent/{id}
bakes/{id}            uid, username, recipeId, stars, timeSec, score, wrongDrops, helpers, kitchenCode, completedAt
leaderboard/{recipeId}/{uid}   username, bestStars, bestTimeSec, score   (recipeId = golden_ball or open_tart)
recipes/{recipeId}    name, enabled, steps[] {title, instruction, ingredients[], action}
ingredients/{id}      displayName, fact, order
config                announcement, announcementOn
kitchens/{CODE}       hostUid, hostName, status, step, stepTitle, needed, added, used, inView, helpers/{key}
vouchers/{uid}/{id}   title, value, code, recipeId, reason, earnedAt, redeemedAt
admins/{uid}          true
```
The full rules are in `Firebase setup/bakelab-database-rules.json`, and sample data is in `Firebase setup/bakelab-database-import.json` (sample players amy, ben and cai, both recipes, and our two admin accounts, AdminStaff11 and AdamJC123).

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
- **Open in Unity**: Unity 6000.3.13f1. Open `Assets/Scenes/BakeLab_UI.unity` (menu) and press Play. `BakeLab_Main` is the AR game and `BakeLab_View` is the "See it in AR" viewer.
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
| Recipe page | Menu › See the full recipe | Amounts, method and tips; Start baking opens the game |
| Tart recipe | Menu › Pineapple tarts tab › Start baking, follow the tart answer key | The checklist title says "Open-faced pineapple tarts", flour shows (1 of 2), six raw tarts go into the oven; the website's Tarts leaderboard tab updates live |
| See it in AR | Recipe book › Golden pineapple balls (or tarts) › See it in AR, tap a table | A big ball appears on a board; How it's made opens the story; three bites eat it and the place hint comes back; Back returns to the recipe book |
| Back after AR | After See it in AR, tap Back in the viewer, then the recipe book's back arrow | Returns to the recipe book, then the main menu |
| Unlocks per account | Finish a bake on one account, then sign in with a new account on the same phone | The new account's recipe book is still locked |
| Helper names | Join your kitchen from the website as "Amy" | Toast "Amy joined your kitchen!"; the results card says "Baked with Amy" |
| Fold the checklist | Tap anywhere on the "Pineapple tarts" title | The checklist folds to its header; tap again to open |
| Move table | Tap the four-arrow button, then tap another spot on the table | "Worktable moved." The same table (bowl contents, step) moves there |
| Restart | Pause › Restart bake | Back to "find a table", timer at 0:00, new kitchen code |
| First voucher | Finish a first bake signed in | Results show "You earned $5 in KELE vouchers!"; it appears in Profile › My KELE vouchers and on the website |
| Redeem | Open a voucher › Redeem › Redeem again | Shows "Used on …"; the dashboard shows it as used. Redeeming twice is refused by the rules |
| Admin check | Open `admin.html` with a non-admin account | "This account isn't a BakeLab admin." |
| Make admin | On the dashboard, Make admin on a player | They can open the dashboard; you can't remove your own access |

Tested in the Unity Editor (Play mode tests for the recipe, the stir and oven mini-games, saving, the live kitchen with the website on `localhost`, and every menu page). Phone testing follows `2026-12-11-bakelab-phone-build-checklist.md`. *Add the phone models and Android versions you tested on.*

### Known limitations and bugs
- Image tracking needs light: glossy paper, dim rooms and low screen brightness make cards hard to detect.
- AR plane detection struggles on plain white or shiny tables; patterned surfaces work best.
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
- Sound effects (generated with a Python script). There is no background music, so players hear the timers and cues clearly.
- Ingredient marker images and website photos: *add their source*.

### Fonts
- [Fraunces](https://fonts.google.com/specimen/Fraunces) and [Nunito](https://fonts.google.com/specimen/Nunito) in the game; [Bricolage Grotesque](https://fonts.google.com/specimen/Bricolage+Grotesque) and [DM Sans](https://fonts.google.com/specimen/DM+Sans) on the website (all SIL Open Font License).

### Acknowledgements and Gen-AI use
- KELE, for the inspiration and the story behind the tart.
- Our ITD and DDA lecturers, for the brief and feedback.
- **Claude (Anthropic)** was used as a tutor and assistant: planning, explaining concepts, reviewing code and acting as a learning assistant. We checked and tested everything, and made sure to use it to prioritise learning and explaining of difficult concepts, helping us in our growth.
