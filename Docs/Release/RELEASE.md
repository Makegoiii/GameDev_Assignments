# Assignment 14–15 · Release Sprint — what is done, what you still do by hand

Code and assets are in the project. Run **Tools → Assignment 14-15 → Build Release Pass** after cloning
(Player settings, locales kk/ru/en, the "UI" table, the Kazakh font asset, Settings buttons),
then **Tools → Assignment 14-15 → Check Release** — it lists every rule that is still broken.

## A · Ads + privacy

| Done in code | File |
|---|---|
| Google Mobile Ads 11.7.0 (OpenUPM) + test App IDs in `Assets/GoogleMobileAds/Resources` | `Packages/manifest.json` |
| Only Google **test** ad units; a dev build with real IDs logs an error; unit test checks it | `Assets/Script/Ads/AdUnitIds.cs` |
| UMP consent on every launch **before** any ad request; EEA debug geography in dev builds | `Assets/Script/Ads/ConsentFlow.cs` |
| Rewarded: “+1 life (ad)” on the death screen, only if loaded, once per level; life given **only in the `Show(reward)` callback** | `Assets/Script/Release/DeathScreen.cs`, `AdService.cs` |
| Interstitial: only after the results screen, ≥ 180 s after ANY full-screen ad | `LevelRunner.GoNextAfterDelay`, `AdCooldown.cs` |
| Banner: main menu + win screen only, destroyed when a level loads | `Assets/Script/Release/AdPlacements.cs` |
| Settings → Privacy policy (opens the URL) and Privacy options (shown only when UMP requires it) | `PrivacyButtons.cs` |
| Privacy policy page | `Docs/Release/privacy.html` |

**By hand**
1. Contact email magzhankydyrbai05@gmail.com is in `privacy.html` and `STORE_LISTING.md` (done).
2. Publish the policy (GitHub Pages, gh-pages branch):
   ```
   git switch --orphan gh-pages
   git checkout main -- Docs/Release/privacy.html && git mv Docs/Release/privacy.html privacy.html
   git commit -m "docs: privacy policy page" && git push -u origin gh-pages
   git switch -
   ```
   GitHub → Settings → Pages → Branch `gh-pages` / root. Check https://makegoiii.github.io/GameDev_Assignments/privacy.html opens.
3. AdMob → Privacy & messaging → create a European regulations message for the app.
4. On the phone: play, die, tap “+1 life (ad)”, **close the test ad after 2 s → no life**; watch to the end → revive.
   Never tap your own real ads.
5. To see the consent form from Almaty: copy the hashed device ID from logcat into
   `ConsentFlow.TEST_DEVICE_HASHED_IDS` (development builds only).

## B · Release build + performance

Player settings (set by the builder): company Makegoiii · product **7 Qaraqshy** · package `com.makegoiii.qaraqshy` ·
version 1.0.0 · min API 26 (≥ 24) · target API 36 · IL2CPP · ARM64.

**Keystore (by hand, your passwords):** Player → Android → Publishing Settings → Keystore Manager →
Create New → **In Dedicated Location** (outside this folder, e.g. `~/keys/qaraqshy.keystore`), alias `qaraqshy`, validity 50.
Keep two copies (cloud drive + USB). `.gitignore` already ignores `*.keystore`, `*.jks`.

**First install Android Build Support** (missing on this Mac): Unity Hub → Installs → 6000.6.0f1 → Add modules →
Android Build Support + OpenJDK + Android SDK & NDK Tools.

**Builds (one click, output in `Builds/`, git-ignored):** Tools → Assignment 14-15 →
- **Build QA APK (phones)** — install on the two phones (`adb install -r Builds/…-qa.apk`);
- **Build Profiler APK (Development + Autoconnect)** — for the Profiler screenshots;
- **Build Store AAB (bumps version code)** — signed `.aab`; needs the keystore and its passwords typed in this session.
If Android dependencies are missing: Assets → External Dependency Manager → Android Resolver → Force Resolve.

**Object pooling** (`Assets/Script/Pooling/`): `PrefabPool` = one `UnityEngine.Pool.ObjectPool` per prefab
(capacity 20, max 100). Pooled: rifle tracers (up to ~10/s while spraying — were `new GameObject` + `Destroy`),
enemy bullets, falling rocks / bombs / hearts, bomb explosion effects. `Destroy` → `PrefabPool.Despawn`, double release is guarded.

**Profiler before / after (by hand):**
1. *Before*: build commit `6dbe9ec` (A13, no pooling) from a second folder:
   `git worktree add ../qaraqshy-before 6dbe9ec`, open it in Unity, Development Build ✓ + Autoconnect Profiler ✓, Build and Run.
2. Window → Analysis → Profiler → CPU → Hierarchy → sort by **GC Alloc**, spray for 30 s on level 1.
   Screenshot the GC Alloc of `Shooter.TryShoot` / `HazardRain` + the GarbageCollector line.
3. *After*: the same on this build. Save as `Docs/Release/profiler_before.png`, `profiler_after.png`.

**Two phones:** install the release candidate `.apk`, play levels 1–2, die once, switch the language;
record a short clip on each phone. Fill the table:

| Check | Phone 1 (model, Android) | Phone 2 (model, Android) |
|---|---|---|
| Installs, starts, consent / ads | | |
| FPS on level 1 (FPS label) | | |
| Notch / safe area OK | | |
| kk / ru / en, no □ boxes | | |
| Rewarded closed early → no life | | |

Bug report template: `ID · title · device · build (version code) · steps · expected · actual · severity · status`.

## C · Store page + localization

- Store texts kk / ru / en, Data safety, IARC answers, ads declaration: `Docs/Release/STORE_LISTING.md` (all inside the limits).
- Localization package 1.5.14: locales kk (start) / ru / en, table **UI** with 46 keys (`Assets/Localization`).
  Scene texts use *Localize String Event*; texts built in code use `Loc.Get(key, englishFallback)`.
- Settings → ҚАЗ / РУС / ENG, remembered in PlayerPrefs `lang`.
- Font: `Assets/Fonts/LiberationSans kk-ru-en SDF` (Latin + Russian + ӘәҒғҚқҢңӨөҰұҮүҺһІі), first fallback of the default TMP font.
  **Check:** switch to ҚАЗ and open every screen — one □ means a missing glyph.
- Kazakh texts are in `Assets/Script/Editor/Release/ReleaseStrings.cs`: read them as a native speaker and fix, then re-run the builder.
- Icon 512 × 512 and feature graphic 1024 × 500: done in `Docs/Release/store/` (`Tools/store_gen/make_store_art.py`).
- **By hand:** 4+ screenshots — Play in the Editor with Game view 1920 × 1080, press **F12** on each level and on the
  Kazakh menu; files land in `Docs/Release/store/screen_N.png`.

Not graded here (final project): Firebase Analytics, three-phone matrix.
