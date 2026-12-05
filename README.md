# Hideout Posters

**Put your own pictures on your hideout walls.** Every image you drop in a folder becomes a real poster item sold by Ragman, and you can hang them anywhere in your hideout, light them up, and even find them on walls during raids.

Version **0.7.6** · SPT **4.1.6** · Client (BepInEx) + server mod

![Hideout Posters](images/poster.png)

---

## ⚠️ Range Day has moved to Training Day

Older versions of Hideout Posters (0.5.x beta) included **Range Day**, a shooting range game mode. Range Day is now a **separate mod** called **Training Day**, fully rewritten.

- Hideout Posters is now a **pure poster mod**: no more shooting range features, no more bullet holes on posters.
- Posters can no longer be hung on the shooting range targets.
- If you want the shooting range challenges, install **Training Day**. The two mods work together, and each one also works on its own.
- Your old Range Day progress is picked up automatically by Training Day.

### What changed since the old 0.5.x version

If you used the previous version on the Forge (0.5.22), here is what is **gone** from Hideout Posters:

- **Range Day** (challenges, ranks, rewards, mystery cards, Arsenal) → moved to **Training Day**.
- **Range TVs** (color picture, spotter scope zoom, ammo card) and the **range night mode** → moved to **Training Day**.
- **Shooting your posters**: no more **bullet holes** on posters, and posters no longer **fall** after too much damage.
- **Posters on the shooting range targets**: not possible anymore.
- **Included images and card backs**: the mod ships with **no images** now, only yours.
- The related F12 settings (bullet hole size, poster falls after damage, range TVs, night mode, Range Day rewards and language) are removed.

Everything else is still here, plus new features: show / hide posters at Ragman live, hide locked posters, a smoother poster window for big collections.

> **To the player who reported FPS drops with 1,500+ images on the Forge:** thank you, everything you asked for is done. The poster window now stays smooth with very big collections, and locked posters can be hidden. Both have been tested in game in 0.7.6.

---

## Features

### Any image becomes a poster
- One `.png`, `.jpg`, `.jpeg` or `.gif` file = one poster, named after the file.
- **No images are included**: the mod only uses the pictures you put in its folder.
- **Animated GIF** posters.
- **Stickers**: transparent PNGs are cut out along their shape. Images in the `Stickers` sub-folder (created automatically) always become stickers.
- **Real proportions**: portrait, landscape or square.
- Sub-folders become **categories** in the poster window.

### Real poster items
- Every poster is **sold by Ragman** for 1,000 ₽, with an **inventory icon showing your picture**.
- Hang them with the hideout **customization menu**, like the game's own posters.
- You can hide your posters from Ragman's shop at any time (applies right away, no restart).

### Free placement (P)
Press **P** to open the poster window, pick a poster, then hang it **anywhere** in your hideout: walls, pillars, ceilings.

- **Poster window**: thumbnails, search, sort, categories, **favorites**, an **On the wall** tab with all your hung posters, rename, size slider, reload and open folder buttons. It stays smooth even with very big collections (1,500+ images).
- **Size** with the mouse wheel (SHIFT for fine steps), **rotate** with R / T or CTRL + wheel, **straighten** with the middle mouse button.
- **16 fixings**: pins, tape, nails, staples, binder clips, magnets, duct tape, clothespins, hanging string, washi tape, chewing gum, bolts…
- **Curled corners** for a real paper look.
- **15 light styles**: backlit, lamp, neon, broken neon, string lights, blinking neon, light frame, faulty neon, rainbow neon, pulse neon, chase frame, UV blacklight, horror uplight, police neon, fire glow.
- **12 light colors**: multicolor, warm white, cold white, Christmas, red, orange, yellow, green, cyan, blue, purple, pink.
- **Edit** a hung poster (Y), switch its **light on / off** (O), or **all the lights** of the hideout (SHIFT + O), **take it down** (Delete).
- Press **H** while placing to see all the keys.

### Posters in raids
Your posters appear **at random on walls during raids**, around you as you explore (12 per raid by default).

### Collection mode (optional)
A challenge mode: your posters start **locked**. Find them on walls during raids and **tear them down** (Delete) to unlock them for good. Locked posters can be hidden in the poster window.

---

## Installation

1. Close the game and the SPT server.
2. Extract the zip into your SPT folder and merge the folders:
   - Client: `BepInEx/plugins/HideoutPosters.Client.dll`
   - Server: `SPT_Runtime/user/mods/HideoutPosters/`
3. Start the SPT server, then the game.
4. Put your images in `BepInEx/config/HideoutPosters/` (created on first launch), then **restart the SPT server** so Ragman sells the new posters. Images of 1,000 px or more look best.

Both parts (server + client) are required. No dependencies.

To update, extract the new zip over the old one: your posters and settings are kept.

---

## Settings (F12)

| Section | Setting | Default | What it does |
|---|---|---|---|
| Poster | Size | 1 | Size of all posters (0.25 to 4). Each image also remembers its own size. |
| Poster | Show pictures as item icons | On | Your picture as the item icon at Ragman and in your stash. |
| Poster | Show posters at Ragman | On | Show or hide your posters in Ragman's shop, right away. |
| Poster | Max image size (px) | 1536 | Bigger images are shrunk when loaded (512 to 4096). Faster loading, less video memory. Your files are not changed. |
| Poster | Bug report | Off | Click when a poster looks wrong: writes its full state to `BepInEx/LogOutput.log`. |
| Look | Light power | 1 | Strength of all poster lights (0 = off, 3 = max). |
| Look | Blinking speed | 1 | Speed of blinking neons, police lights and chasing lights (0.25 to 2). |
| Look | Fixings | Random | How free and raid posters hold: Random, Pins, Tape, None. |
| Look | Curled corner | On | One corner sometimes comes unstuck from the wall. |
| In raid | Posters in raids | On | Your posters appear on walls during raids. |
| In raid | Posters per raid | 12 | How many posters per raid (1 to 50). |
| Collection | Collection mode | Off | Posters start locked; find them in raids to unlock them. |
| Collection | Take poster key | Delete | Tear down a poster in raid (collection mode). |

**Free placement keys** (all can be changed in F12): placement mode **P**, hang **Enter**, next / previous image **→ / ←**, take down **Delete**, back to the list **Backspace**, rotate **R / T**, straighten **middle mouse button**, light **L** (SHIFT + L: color), fixings **G** (SHIFT + G: curled corner), edit **Y**, light switch **O** (SHIFT + O: all lights), keys help **H**.

---

## Performance

- Images are shrunk to 1536 px when loaded (setting above): less video memory, faster hideout loading.
- Poster lights are switched off when they are far from you.
- The poster window loads thumbnails one by one, so it stays smooth with very big collections.
- In raid, posters are only put up out of your sight, a few at a time, and stop once the limit is reached.

---

## Save files and reset

All files are in `BepInEx/config/`:

| File | Content |
|---|---|
| `HideoutPosters/` | Your images |
| `HideoutPosters_placed.txt` | Your free posters on the walls |
| `HideoutPosters_sizes.txt` | Size of each image |
| `HideoutPosters_favorites.txt` | Your favorites |
| `HideoutPosters_recent.txt` | Recently used posters |
| `HideoutPosters_unlocked.txt` | Unlocked posters (collection mode) |
| `praedlab.hideoutposters.cfg` | Your settings |

- **Take down all free posters**: delete `HideoutPosters_placed.txt` (game closed).
- **Reset the collection**: delete `HideoutPosters_unlocked.txt`.
- **Reset the settings**: delete the `.cfg` file.
- **Remove an image**: delete it from the folder and restart the SPT server. This is safe.

---

## ⚠️ Before uninstalling

Posters are real items. **Take down and sell all your poster items before removing the mod**, otherwise your profile may fail to load. Removing an *image* (not the mod) is safe.

---

## Tested on

Tested on a **fresh SPT 4.1.6 profile**.

## Disclaimer

Hideout Posters is a standalone mod made by one person, in my free time. I can't test every mod combination: **I'm not responsible for crashes, conflicts with other mods or lost saves**. Back up your profile before installing any mod.

## Bugs and feedback

Click **Bug report** in F12, then send `BepInEx/LogOutput.log` through a GitHub issue.

## Credits

Mod by **PraED_TV** (PraED-lab). License: MIT.
