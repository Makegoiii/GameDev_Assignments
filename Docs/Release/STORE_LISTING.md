# 7 Qaraqshy — Google Play store page draft (A14-15, part C)

Everything up to the **Publish** button. Lengths measured (limits: name ≤ 30, short ≤ 80, full ≤ 4000):
kk 9 / 70 / 626 · ru 13 / 77 / 662 · en 10 / 78 / 676.

| Field | Value |
|---|---|
| Package | `com.makegoiii.qaraqshy` |
| Version | 1.0.0 (version code: see Player settings, +1 every upload) |
| Category | Game → Action |
| Contains ads | **Yes** (AdMob: banner in menus, interstitial between levels, rewarded “+1 life”) |
| In-app purchases | No |
| Contact email | magzhankydyrbai05@gmail.com |
| Privacy policy | https://makegoiii.github.io/GameDev_Assignments/privacy.html |
| Languages | kk (default) · ru · en |

## Texts

### kk — Қазақша
**Name:** 7 Қарақшы

**Short description:** Үш аренада жүгір, ат және тиын жина. Шығуды ашу үшін барлық жауды жең!

**Full description:**
7 Қарақшы — үшінші жақтан көрінетін экшн-ойын. Батыр иығының үстінен көресің, жүгіресің, секіресің және атасың.

• Үш түрлі арена: шөлдегі бекет (қала), қарлы база (лабиринт), түнгі зауыт (бөлмелер).
• Әр деңгейде үш жау: күзетші, мерген және шабуылшы. Барлығын жеңсең, шығу ашылады.
• Аспаннан тас, бомба және жүрек түседі: жалтар, емделу үшін жүректі ұста.
• CS сияқты ату: тұрғанда дәл, жүгіргенде шашыраңқы, 30 оқ, қайта оқтау.
• Ұпай, үздік нәтиже және деңгейлерді ашу телефонда сақталады.
• Үш тіл: қазақша, орысша, ағылшынша.
• Өлгеннен кейін жарнама көріп, +1 өмір алуға болады — тек өзің қаласаң.

Ойында жарнама бар.

### ru — Русский
**Name:** 7 Разбойников

**Short description:** Бегай, стреляй и собирай монеты на трёх аренах. Победи врагов и открой выход!

**Full description:**
7 Разбойников — экшен от третьего лица. Камера над плечом героя: бегай, прыгай и стреляй.

• Три разные арены: пустынный форпост (город), снежная база (лабиринт), ночная фабрика (комнаты).
• На каждом уровне три врага: патрульный, стрелок и штурмовик. Победи всех — откроется выход.
• С неба падают камни, бомбы и сердца: уворачивайся и лови сердца, чтобы лечиться.
• Стрельба как в CS: точно стоя, разброс в движении, 30 патронов и перезарядка.
• Очки, рекорды и открытые уровни сохраняются на телефоне.
• Три языка: казахский, русский, английский.
• После поражения можно посмотреть рекламу и получить +1 жизнь — только если сам захочешь.

В игре есть реклама.

### en — English
**Name:** 7 Qaraqshy

**Short description:** Run, shoot and grab coins in three arenas. Beat every bandit to open the exit!

**Full description:**
7 Qaraqshy is a third-person action game. The camera sits over the hero's shoulder: run, jump and shoot.

• Three different arenas: Desert Outpost (a town), Snow Base (a maze), Night Factory (warehouse rooms).
• Three enemies on every level: a patroller, a shooter and a rusher. Beat them all and the exit opens.
• Rocks, bombs and hearts fall from the sky: dodge, and catch hearts to heal.
• Shooting like CS: accurate when standing, spread when running, 30 rounds and reload.
• Score, best results and unlocked levels are saved on your phone.
• Three languages: Kazakh, Russian, English.
• After you lose you may watch an ad for +1 life — only if you want to.

Contains ads.

## Graphics (to make from the game)

| Asset | Rule | File | Status |
|---|---|---|---|
| App icon | 512 × 512, 32-bit PNG with alpha, ≤ 1024 KB | `Docs/Release/store/icon_512.png` | done (`Tools/store_gen/make_store_art.py`), also the Player icon |
| Feature graphic | 1024 × 500, JPEG or 24-bit PNG, no alpha | `Docs/Release/store/feature_1024x500.png` | done (same script) |
| Screenshots | 4+, landscape 16:9, 1920 × 1080 or more | `Docs/Release/store/screen_1..4_*.png` | done: 2560 × 1440, kk menu + levels 1–3 (`StoreShotRunner`, Mac dev build); more with **F12** |

Screenshot ideas: 1 desert town fight with tracers · 2 snow maze with the minimap-free third-person view ·
3 night factory with bloom on hit flash · 4 menu in Kazakh (shows ә ғ қ ң ө ұ ү һ і).
The same icon goes into Player → Android → Icon (Adaptive, Round, Legacy).

## Play Console answers (prepared, not sent)

**Ads declaration:** Yes, the app contains ads.

**Content rating (IARC questionnaire), expected answers:**
- Violence: yes — cartoon / fantasy violence against human-like enemies, no blood, no gore.
- Fear, sex, nudity, gambling, drugs, crude humour, profanity: no.
- Users interact / share location / buy digital goods: no.
- Expected result: PEGI 12 / ESRB Teen (the questionnaire decides).

**Target audience:** 13+ (not designed for children; this also keeps the app out of the Families policy).

**Data safety** (must match the privacy policy):

| Question | Answer |
|---|---|
| Does the app collect or share user data? | Yes (through the AdMob SDK) |
| Data types | Device or other IDs (advertising ID); Approximate location (from IP); App activity → app interactions; App info and performance → diagnostics |
| Collected / shared | Collected and shared with Google (ad network) |
| Purpose | Advertising or marketing; Analytics; Fraud prevention, security and compliance |
| Optional? | Required for ads; EEA/UK/CH players give consent first |
| Encrypted in transit | Yes |
| Can users ask for deletion? | Yes — uninstall deletes local data; contact email for anything else |
| Data the game itself sends | None (save file stays on the device) |
