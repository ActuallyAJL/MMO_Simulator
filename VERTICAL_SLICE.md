# Vertical Slice — Core MMO Mechanics

This document tracks the implementation plan for the foundational mechanics of MMO Simulator.
The goal is a playable vertical slice that captures the feel of a 90s MMO: a character in a world,
moving around, fighting enemies, gaining experience, and leveling up.

---

## Implementation Order

The order matters. Each layer depends on the one before it.

---

### 1. Scene & World Foundation
**Goal:** A basic isometric scene with a ground plane, correct camera angle, and lighting.

**Why first:** Everything else — movement, combat, UI — lives inside this scene. Getting the
perspective and scale right early prevents painful rework later.

**Godot approach:**
- Create a new 3D scene with a `Node3D` root
- Add a `MeshInstance3D` (plane) as the ground, or use a `GridMap` for tileability
- Set camera to 45° isometric angle (roughly 30–45° pitch, 45° yaw)
- Add a `DirectionalLight3D` for basic lighting

---

### 2. Player Character Node
**Goal:** A player-controlled character exists in the world with a visible representation.

**Why second:** Can't build movement or combat without a player object to attach them to.

**Godot approach:**
- Create a `CharacterBody3D` scene (res://Characters/Player/Player.tscn)
- Add a placeholder mesh (capsule or imported sprite billboard)
- Attach a C# script `Player.cs`
- Instance the player scene into the world scene

---

### 3. Click-to-Move Navigation
**Goal:** Left-clicking the ground moves the player to that position via pathfinding.

**Why third:** This is the primary input system. Once it works, the world feels interactive.

**Godot approach:**
- Add a `NavigationRegion3D` to the world scene, bake a nav mesh on the ground
- Add a `NavigationAgent3D` to the player
- On left mouse click: raycast from camera through cursor to find world position
- Pass target position to `NavigationAgent3D`, move player along path each `_PhysicsProcess` frame
- Rotate player to face direction of travel

---

### 4. Camera Follow System
**Goal:** The isometric camera smoothly follows the player as they move.

**Why fourth:** Navigation is confusing without a following camera.

**Godot approach:**
- Parent a `Camera3D` to a `Node3D` offset node that follows the player position
- Use `Lerp` on position for smooth tracking
- Lock rotation — the player should never be able to rotate the camera (classic MMO feel)

---

### 5. Character Stats System
**Goal:** A reusable data structure for Health, Mana, and core attributes.

**Why fifth:** Stats underpin combat, UI, and leveling. Define them once, use them everywhere.

**Godot approach:**
- Create a `CharacterStats` C# class (or Godot `Resource` subclass)
- Fields: `MaxHealth`, `CurrentHealth`, `MaxMana`, `CurrentMana`, `Level`
- Attributes: `Strength`, `Dexterity`, `Intellect`, `Stamina`
- Methods: `TakeDamage()`, `Heal()`, `UseMana()`, `RestoreMana()`
- Emit signals on change (`HealthChanged`, `ManaChanged`, `Died`)
- Player and enemies both use this class

---

### 6. Basic HUD
**Goal:** Health bar, mana bar, and character frame visible on screen, wired to player stats.

**Why sixth:** Once stats exist, visualizing them is essential for playtesting combat.

**Godot approach:**
- Create a `CanvasLayer` scene for the HUD
- Use `TextureProgressBar` or `ProgressBar` nodes for health/mana
- Subscribe to `HealthChanged` / `ManaChanged` signals from the player's stats
- Add a character portrait placeholder

---

### 7. Basic Enemy
**Goal:** A simple enemy that idles, detects the player, walks toward them, and attacks.

**Why seventh:** Can't build combat without something to fight.

**Godot approach:**
- Create a `CharacterBody3D` scene (res://Characters/Enemy/Enemy.tscn)
- Reuse `CharacterStats` resource
- Simple state machine: `Idle → Aggro → Attack → Dead`
- Use `Area3D` for aggro detection radius
- Basic melee: deal damage to player on attack timer if in range

---

### 8. Targeting System
**Goal:** Clicking an enemy selects it as the current target. A target frame shows their name and health.

**Why eighth:** Targeting is the bridge between the player and combat — classic MMO interaction.

**Godot approach:**
- Add a `GameState` autoload singleton to hold `CurrentTarget`
- On left click: check if a click hits an enemy (via `Area3D` or raycast)
- If it hits an enemy, set `GameState.CurrentTarget`
- Add a target frame UI panel to the HUD that binds to `CurrentTarget`'s stats signals

---

### 9. Auto-Attack
**Goal:** When an enemy is targeted and in range, the player automatically attacks on a timer.

**Why ninth:** Auto-attack is the heartbeat of 90s MMO combat. It runs constantly in the background
while the player manages abilities.

**Godot approach:**
- In `Player.cs`, track a `Timer` for auto-attack interval (e.g. 2 seconds)
- Each tick: if `CurrentTarget` is set and within melee range, deal damage via `TakeDamage()`
- Damage formula: base weapon damage + Strength modifier, with a simple hit/miss roll
- Play a basic swing animation or visual cue

---

### 10. Abilities & Hotbar
**Goal:** The player has a set of abilities they can cast on their target using number keys 1–9.

**Why tenth:** Auto-attack alone is passive. Abilities give the player active decisions to make.

**Godot approach:**
- Create an `Ability` Resource class: `Name`, `Icon`, `ManaCost`, `Cooldown`, `Range`, `Effect`
- `Effect` can be a delegate or a base class with subclasses (`DamageEffect`, `HealEffect`, etc.)
- Hotbar UI: 9 slots along the bottom, each displays the ability icon and cooldown overlay
- On keypress 1–9: fire the ability in that slot against `CurrentTarget`
- Validate range, mana cost, and cooldown before casting

---

### 11. Experience & Leveling
**Goal:** Enemies award XP on death. Accumulating XP triggers level-ups that improve stats.

**Why eleventh:** The core feedback loop of every RPG. Without it, there's no sense of progression.

**Godot approach:**
- Add `ExperienceReward` value to enemy stats
- When enemy dies, emit an `EnemyDied` signal carrying XP value
- Player's `CharacterStats` tracks `CurrentXP` and `XPToNextLevel` (classic formula: `level * 100`)
- On level-up: increment `Level`, increase `MaxHealth`/`MaxMana`/attributes by formula
- Add an XP bar to the HUD (thin bar along the bottom — classic WoW placement)

---

### 12. Visual Feedback
**Goal:** The game feels alive and responsive through visual and audio cues.

**Why last:** Polish belongs after systems are working. But this transforms a prototype into
something that *feels* like an MMO.

**Godot approach:**
- Floating damage numbers: spawn a `Label3D` at hit position, animate it upward, fade out
- Level-up effect: brief golden particle burst and screen flash
- Ability cast: simple particle emitter or sprite animation at cast point
- Death: enemy ragdoll or fade-out effect

---

## Implementation Status

All 12 items above are implemented. The project runs from `Scenes/World/World.tscn`.

To open in Godot: File → Open Project → select the project folder → press F5 to run.

First build: Godot will compile the C# project automatically on first run (requires .NET SDK installed).

---

## What Comes After This Slice

Once all 12 items above are working, the game has a playable core. From there:

- Inventory & loot system
- Multiple enemy types and a basic dungeon
- Guild member NPCs (the core of MMO Simulator's unique loop)
- Async scheduling and mission system
