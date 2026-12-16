# Game Brief: BuildLife

## In your words
그림은 기본적인 내가원하는 컨샙이야
일단 기본적으로 캐릭터가 장착하고 있는것들은 화면에 구현되어서 장비를 바꾸거나하면 표시가 되어야함
장비마다 스킬이나 모션들이 달라야함
기본적인 마을이있고 광산, 벌목장, 던전, 신전등이 있어서 각 맵에 입장할수 있음
광산에서는 광석을캐고(각각 다른 등급을 가진 광물들 레벨이나 장비가 있어야 캘수있음)
벌목장도 광산과 같이 기본 재화를 획득할 수 있는 곳
광산과 벌목장에서 벌어온 재화로 마을을 건설하고 곡괭이나 도끼등을 제작하여 기본재화를 늘리거나
골드로 동료를 모집하여 광산, 벌목장에 배치하여 자동으로 재화를 획득
재료들을 모아서 던전 토벌을하고 아이템획득 및 판매를 통한 골드 수급 , 레벨상승

Quick answers (2026-12-16):
- 가장 먼저 만들 부분: 광산 채집+마을 건설
- 그림: 무료 에셋 팩을 찾아서 가져와 줘
- 던전에서 죽으면: 골드 일부 잃음
- 동료 자동 채집: 게임을 꺼도 쌓임
- 엔진과 원칙: Unity, Android 모바일, SOLID 원칙을 지키는 것이 대전제

**Pitch:** 광산과 숲에서 직접 재료를 캐서 내 마을을 키우고, 동료를 고용해 자동으로 돈을 벌며, 모은 재료로 던전을 토벌하는 2D 픽셀 액션 RPG.

**Genre:** 2D top-down pixel action RPG + town building + idle gathering

**Controls:** Touch, landscape *(guessed)*: left virtual joystick moves; right buttons for action (mine, chop, interact) and, later, attack and skills.

**Question:** Is the mine → build → better pickaxe → better ore loop satisfying for 10 minutes on its own, before combat exists?

**Hooks:** Ore and wood are graded, and a grade only opens with the right level and tool; hired companions keep gathering while the game is closed; what the character equips is visible on them and changes their skills and motions.

**Intent:** payoff builds (you said: build the town, unlock better tools)

## Look and references
- Look: bright 16×16 pixel art, top-down, chunky dark outlines; green village, warm-brown mine, grey-blue dungeon stone; every figure drawn, no plain shapes. Placeholder art: Kenney Tiny Town / Tiny Dungeon / Tiny Farm (CC0), in `Assets/Art/Kenney/`.
- References: the person's own concept screenshots (mood only: top-down pixel action, joystick + skill buttons, loot showers). No names, characters or art are taken from them.
- View: 2D · Camera: orthographic top-down, follows the player.

## First minute
The player starts in a small village beside a mine entrance and a broken-down workshop. They walk into the mine, tap the action button next to a copper rock, and it cracks into ore that flies into the bag. A brighter iron rock says "needs iron pickaxe". Back in the village, the workshop asks for 10 copper ore: they pay, it is built, and it offers an iron pickaxe — the first upgrade, and the reason to go back down.

## Challenge
From about minute 3, each next building or pickaxe costs more than one trip yields, so the player must choose what to build first. Higher-grade rocks take more hits and need a higher level and a better pickaxe. Combat pressure arrives later with the dungeon, where dying costs part of the gold carried.

## Core loop
- Enter the mine → mine graded ore (and, later, chop graded wood)
- Return to the village → build buildings and craft better tools
- Better tools and levels unlock higher-grade ore → go back for more
- Gold hires companions who gather automatically, even while the game is closed

## Goal & fail state
- A session feels complete when a new building or tool tier is unlocked.
- Gathering has no fail state; in the dungeon (later), death returns the player to the village and loses part of their gold.

## Features
- [ ] Village and mine scenes, walk between them through an entrance
- [ ] Graded ore rocks, gated by player level and pickaxe tier; mining gives ore and XP
- [ ] Inventory of resources and gold
- [ ] Build a workshop in the village with resources
- [ ] Craft pickaxe tiers at the workshop
- [ ] Hire a companion with gold and assign them to the mine; income accrues offline up to a cap
- [ ] Save and load progress on the device

## Your systems
- mine gathering · in the slice
- town building · in the slice
- tool crafting (pickaxe, axe) · in the slice
- companions with offline auto-gathering · thin stand-in
- lumber yard · later
- dungeon combat and loot · later
- equipment shown on the character · later
- per-equipment skills and motions · later
- selling items for gold · later
- player level-up · thin stand-in
- temple · later

## Keep
-

## Avoid
- Singletons, static global state and rules buried in MonoBehaviours (SOLID is a hard requirement)

## Out of scope
- Dungeon, combat, monsters and loot (build order step 5)
- Lumber yard (step 4, reuses the mine's gathering code)
- Equipment visuals, skills and motions (step 5)
- Temple (purpose not decided yet)
- Payments, ads, servers and multiplayer
- iOS (Android first)

## Build order
1. Village + mine scenes, ore mining with grades, inventory — goal: carry ore home; no way to lose
2. Workshop building + pickaxe crafting that unlocks higher grades
3. Companion hiring, mine assignment and offline income with a cap
4. Lumber yard on the same gathering system
5. Dungeon combat, gold loss on death, equipment visuals and per-equipment skills
6. Temple

---
**Kill condition:** if mining and building still feel like chores after two tuning rounds of costs and hit counts.

**Who it's for / what they feel:** mobile players who like growing something steadily, in short sessions, and feel progress every time they open the game.

**Games you love / don't:** the person's concept screenshots (top-down pixel action RPG with town and gathering).
