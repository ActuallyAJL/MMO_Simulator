# Simulated Player Design

## Overview

Every guild member (and the player character) has two layers. The **Character** layer is the MMO sheet —
archetype, armor weight, stats, abilities. The **Simulated Player** layer is the person sitting behind
that character — their personality, preferences, and decision-making style.

This document covers the Simulated Player layer: what traits it has, how those traits are generated,
how they express in-game, and how the player-as-guild-leader encounters and manages them.

---

## Why This Layer Exists

In a real MMO, two Inquisitors in the same raid play completely differently — because there are two
different people at the keyboards. One is cautious and rule-following; the other is reckless but
talented. One shows up early; the other is chronically late but never misses a kill shot. The social
texture of guild life comes from those differences, not from character sheets.

Simulated Player traits exist to reproduce that texture in a single-player game. The goal is not to
simulate psychology accurately — it's to make each roster member *feel* like a person.

---

## Trait Axes

Each Simulated Player has a set of trait axes, each a continuous value (0.0–1.0) with named poles.
The axes are designed to be observable through in-game behavior, not just stat labels.

### Combat Traits

| Axis | Low End (0.0) | High End (1.0) | Behavioral Expression |
|------|--------------|----------------|----------------------|
| **Aggression** | Cautious | Reckless | How early they engage, how willing to overtank threat |
| **Focus** | Scattered | Locked-in | How consistently they execute the optimal rotation |
| **Risk Tolerance** | Conservative | Gambler | Willingness to attempt high-risk high-reward plays |
| **Composure** | Rattled | Unflappable | Performance degradation under pressure (boss mechanics, low HP) |
| **Adaptability** | Creature of habit | Flexible | How quickly they adjust to unexpected situations mid-fight |

### Social Traits

| Axis | Low End (0.0) | High End (1.0) | Behavioral Expression |
|------|--------------|----------------|----------------------|
| **Warmth** | Cold / transactional | Friendly / chatty | Chat messages, welcome-wagon behavior toward new recruits |
| **Loyalty** | Mercenary | Devoted | Resistance to poaching by rival guilds; morale effect of conflict |
| **Conflict Style** | Avoider | Confrontational | How they react to being criticized, benched, or in disagreement |
| **Ego** | Self-effacing | Prideful | Sensitivity to being outperformed, passed over for loot, or demoted |
| **Social Energy** | Introvert | Extrovert | How much they seek interaction vs. prefer to solo quietly |

### Reliability Traits

| Axis | Low End (0.0) | High End (1.0) | Behavioral Expression |
|------|--------------|----------------|----------------------|
| **Consistency** | Erratic | Dependable | Variance in performance run-to-run; show-up rate |
| **Punctuality** | Chronically late | Always early | Arrival time relative to scheduled raid start |
| **Follow-through** | Drops tasks | Completes everything | Abandonment rate on assigned quests/duties |
| **Coachability** | Defensive | Receptive | How effectively they respond to feedback and assignment changes |

### Playstyle Traits

| Axis | Low End (0.0) | High End (1.0) | Behavioral Expression |
|------|--------------|----------------|----------------------|
| **Optimization Drive** | Plays for fun | Min-maxer | Tendency to self-optimize, research builds, request better gear |
| **Content Preference** | Casual / social | Progression-focused | Motivation by story/world vs. clear times and rankings |
| **Leadership Appetite** | Prefers to follow | Wants to lead | Tendency to take initiative, friction when not given authority |
| **Learning Curve** | Quick study | Slow but steady | How fast they improve with repeated exposure to content |

---

## Generation

Simulated Player traits are generated procedurally, but with intentional skewing to avoid
bland averages:

- **Archetype affinity**: Certain archetypes attract certain personality distributions. Juggernaut
  players skew higher in Aggression and Ego. Cryptozoologist players skew toward curiosity and
  low Social Energy. These are tendencies, not guarantees — exceptions are what make rosters
  interesting.

- **Trait clustering**: Traits that correlate in real life cluster in generation. High Aggression
  tends to co-occur with high Risk Tolerance. High Warmth tends to co-occur with high Loyalty.
  But the correlation is loose — a warm, friendly player can still be mercenary about guild-hopping.

- **Defining flaws**: Each Simulated Player gets at least one trait in an extreme range (below 0.15
  or above 0.85). This is the thing that makes them memorable. A player with exceptional Focus
  but catastrophically low Adaptability will be your best single-target DPS until a mechanic
  changes and they fall apart. That's the story.

- **Hidden vs. visible**: Most traits start partially hidden. The player-as-guild-leader discovers
  them through observation, not a stat screen. Punctuality is obvious immediately. Composure
  only reveals itself in a wipe scenario.

---

## Behavioral Expression

Traits don't sit in a data model — they drive observable behavior across every game system.

### In Combat (Automated Mode)

When a guild member runs content without direct player control:

- **Aggression** × archetype = engagement distance and threat management style
- **Focus** = deviation from optimal ability rotation; frequency of "mistakes" under automation
- **Composure** = performance multiplier when HP drops below 30%, or when a mechanic hits
- **Risk Tolerance** = likelihood to attempt a risky save (resurrection during combat, last-second heal)
- **Adaptability** = how quickly their AI re-routes when a plan fails mid-pull

### In the Guild

Between content runs, guild members exist in the social layer:

- **Warmth** + **Social Energy** = frequency and tone of chat messages; welcoming new recruits
- **Loyalty** = passive resistance to external recruitment pressure (rival guilds poaching)
- **Ego** + **Conflict Style** = how they react to loot decisions, benching, or being outperformed
- **Punctuality** + **Consistency** = show-up behavior for scheduled raids
- **Leadership Appetite** = friction if they're not given a visible role as the guild scales

### In the Automation Layer

As the guild grows, the player delegates more. Simulated Player traits affect what can be automated:

- High **Coachability** + high **Optimization Drive** = reliable in fully automated content
- High **Ego** + low **Coachability** = needs occasional direct attention or morale degrades
- High **Follow-through** = can be trusted with long-running quests without check-ins
- Low **Adaptability** = automation scripts need more conditional branches; they break on novelty

---

## The Player Discovers, Not Reads

The key design constraint: **the player never sees a Simulated Player's raw trait values as numbers.**

Instead, they encounter behavior and draw conclusions:

- "Drengar always shows up 10 minutes before raid time." → High Punctuality
- "Venya hit 95% parse on a perfect fight. Then the boss did something unexpected and she completely
  fell apart." → High Focus, Low Adaptability
- "Three rival guilds have tried to recruit Koss. He's ignored all of them." → High Loyalty

The player can unlock a **Roster Notes** system where they manually tag members with their own
observations. This is the emotional labor of being a guild leader — you have to *pay attention*
to your people.

An optional late-game **Officer Role** system lets trusted high-Coachability members surface trait
observations to the player automatically, as a delegation mechanic.

---

## Trait Interaction: The Archetype × Simulated Player Space

The same archetype plays completely differently depending on who's running it.

| Member | Archetype | Key Traits | Combat Behavior |
|--------|-----------|------------|-----------------|
| Venya | Inquisitor (Heavy Mage) | Focus 0.9, Adaptability 0.1 | Best sustained DPS in the guild, catastrophic on mechanic-heavy fights |
| Aldric | Inquisitor (Heavy Mage) | Focus 0.5, Adaptability 0.8, Aggression 0.8 | Inconsistent rotation, but saves wipes and adapts in real-time |
| Drengar | Juggernaut (Heavy Fighter) | Aggression 0.95, Composure 0.3 | Pulls before the healer is ready. Every. Single. Time. |
| Sorren | Juggernaut (Heavy Fighter) | Aggression 0.2, Composure 0.9 | Incredibly patient tank — boring to watch, never dies |

This table illustrates the design goal: the roster feels like real people who happen to share a
character sheet.

---

## Integration with Guild Leadership

The Simulated Player layer creates the *management problems* the player solves:

- **Benching**: A player with high Ego will react badly. The player-as-GM has to decide whether
  the performance gain from benching is worth the morale hit and potential departure.
- **Loot drama**: Giving gear to a low-Loyalty member who then leaves is a classic MMO story. The
  game can recreate this.
- **The reckless DPS**: Drengar's aggression is a liability in progression content. But he's also
  your highest damage dealer. Do you bench him, work around him, or invest in coaching?
- **Quiet contributors**: High Warmth, low Social Energy members do a lot of invisible guild glue
  work. Their departure (if neglected) creates a social vacuum others notice.

---

## Open Questions

- Should trait values be fixed at generation or drift over time (shaped by experiences in the guild)?
- How does the player intentionally develop members — is there a mentorship mechanic?
- What are the triggers for a member voluntarily leaving? (Morale floor? Rival guild offer? Being
  benched too many times?)
- Does the player-character's Simulated Player layer have traits too, or is the player exempt?
- How does the "first time in an MMO" framing interact with Simulated Player personalities — are
  some members veterans and some newcomers, with different trait profiles?
- Should there be named relationship bonds between specific members (friends, rivals, former
  guildmates) that create emergent drama independent of individual traits?

---

## Implementation Notes (for when we build this)

The Simulated Player system is a data model first — nothing needs to be rendered or played until
the guild management UI exists. Suggested build order:

1. `SimulatedPlayerProfile` resource class — holds all trait axes as floats, plus a name/backstory seed
2. `GuildMember` class — wraps CharacterStats + SimulatedPlayerProfile
3. Procedural generation system for trait profiles with archetype affinity tables
4. Behavioral adapters — functions that translate trait values into concrete decisions per system
   (combat AI parameters, availability roll, morale delta calculations)
5. Guild social layer — the between-content state where personalities express and relationships evolve
6. Player-facing observability — the Roster Notes system, behavior indicators, event log

Start with 1–3 as pure data. The vertical slice only needs the behavior to be *there*, not visible.
The player discovering it through play is the design — not the UI that exposes it.
