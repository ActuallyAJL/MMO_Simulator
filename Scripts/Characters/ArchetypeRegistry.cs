using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace MMOSimulator
{
    /// <summary>
    /// Static registry for all 18 archetype definitions (6 families × 3 armor weights).
    ///
    /// Stat design intent:
    ///   Fighter families lean on Strength and Stamina.
    ///   Rogue families lean on Dexterity, with secondary splits between Strength and Intellect.
    ///   Mage families lean heavily on Intellect and Mana, trading physical stats.
    ///   Light armor: more mobility potential, less staying power.
    ///   Heavy armor: more staying power, less burst / mobility.
    ///   All stats TBD as the full stat system develops — these are placeholder starting points.
    /// </summary>
    public static class ArchetypeRegistry
    {
        // ── Full table ─────────────────────────────────────────────────────────

        private static readonly List<ArchetypeDefinition> _all = new()
        {
            // ── CHAOS (Fighter — reckless, volatile, high damage) ──────────────

            new(ArchetypeFamily.Chaos, ArmorWeight.Light, ArchetypeGroup.Fighter,
                "Madman",
                "A frenetic skirmisher who hits hard and ignores consequences.",
                strengthBonus: 4, dexterityBonus: 2, intellectBonus: -2, staminaBonus: -2,
                maxHealthBonus: -10f, maxManaBonus: -10f),

            new(ArchetypeFamily.Chaos, ArmorWeight.Medium, ArchetypeGroup.Fighter,
                "Drunkard",
                "Unpredictable brawler — dangerous to enemies, occasionally to allies.",
                strengthBonus: 4, dexterityBonus: 0, intellectBonus: -2, staminaBonus: 2,
                maxHealthBonus: 10f),

            new(ArchetypeFamily.Chaos, ArmorWeight.Heavy, ArchetypeGroup.Fighter,
                "Juggernaut",
                "An unstoppable force of destruction. Slow, massive, and difficult to kill.",
                strengthBonus: 5, dexterityBonus: -2, intellectBonus: -3, staminaBonus: 5,
                maxHealthBonus: 30f, maxManaBonus: -20f),

            // ── SOLDIER (Fighter — disciplined, controlled, reliable) ──────────

            new(ArchetypeFamily.Soldier, ArmorWeight.Light, ArchetypeGroup.Fighter,
                "Spartan",
                "A mobile fighter who picks engagements and punishes overextension.",
                strengthBonus: 2, dexterityBonus: 3, intellectBonus: 0, staminaBonus: 0),

            new(ArchetypeFamily.Soldier, ArmorWeight.Medium, ArchetypeGroup.Fighter,
                "Gladiator",
                "A versatile arena fighter with a toolkit for every situation.",
                strengthBonus: 3, dexterityBonus: 1, intellectBonus: 0, staminaBonus: 2,
                maxHealthBonus: 10f),

            new(ArchetypeFamily.Soldier, ArmorWeight.Heavy, ArchetypeGroup.Fighter,
                "Champion",
                "The guild's front line — built to hold, protect, and outlast.",
                strengthBonus: 3, dexterityBonus: 0, intellectBonus: 0, staminaBonus: 4,
                maxHealthBonus: 20f),

            // ── SHADOW (Rogue — stealth, burst, precision) ─────────────────────

            new(ArchetypeFamily.Shadow, ArmorWeight.Light, ArchetypeGroup.Rogue,
                "Shinobi",
                "A pure assassin — fastest kill in the guild, first to die if caught.",
                strengthBonus: 1, dexterityBonus: 5, intellectBonus: 0, staminaBonus: -2,
                maxHealthBonus: -10f),

            new(ArchetypeFamily.Shadow, ArmorWeight.Medium, ArchetypeGroup.Rogue,
                "Saboteur",
                "A utility rogue with a knack for traps, devices, and disruption.",
                strengthBonus: 0, dexterityBonus: 4, intellectBonus: 2, staminaBonus: 0),

            new(ArchetypeFamily.Shadow, ArmorWeight.Heavy, ArchetypeGroup.Rogue,
                "Vandal",
                "A bruiser who hits from the shadows then stays to finish the job.",
                strengthBonus: 3, dexterityBonus: 2, intellectBonus: -2, staminaBonus: 2,
                maxHealthBonus: 10f),

            // ── HUNTER (Rogue — mobile, patient, nature-aware) ─────────────────

            new(ArchetypeFamily.Hunter, ArmorWeight.Light, ArchetypeGroup.Rogue,
                "Cryptozoologist",
                "A wilderness tracker who understands monsters better than anyone.",
                strengthBonus: -1, dexterityBonus: 4, intellectBonus: 3, staminaBonus: -1),

            new(ArchetypeFamily.Hunter, ArmorWeight.Medium, ArchetypeGroup.Rogue,
                "Poacher",
                "A practical, no-nonsense ranger who gets results without fuss.",
                strengthBonus: 1, dexterityBonus: 4, intellectBonus: 1, staminaBonus: 0),

            new(ArchetypeFamily.Hunter, ArmorWeight.Heavy, ArchetypeGroup.Rogue,
                "Warden",
                "A rugged survivalist — harder to kill than most fighters, harder to find than most rogues.",
                strengthBonus: 1, dexterityBonus: 2, intellectBonus: 1, staminaBonus: 3,
                maxHealthBonus: 15f),

            // ── ORDER (Mage — healing, support, divine authority) ──────────────

            new(ArchetypeFamily.Order, ArmorWeight.Light, ArchetypeGroup.Mage,
                "Missionary",
                "A devoted healer with almost nothing else going on offensively.",
                strengthBonus: -3, dexterityBonus: 0, intellectBonus: 5, staminaBonus: 0,
                maxManaBonus: 30f),

            new(ArchetypeFamily.Order, ArmorWeight.Medium, ArchetypeGroup.Mage,
                "Judge",
                "A divine warrior — not the best healer, not the best fighter, but capable of both.",
                strengthBonus: 2, dexterityBonus: 0, intellectBonus: 3, staminaBonus: 1,
                maxManaBonus: 15f),

            new(ArchetypeFamily.Order, ArmorWeight.Heavy, ArchetypeGroup.Mage,
                "Inquisitor",
                "A battle-priest who wears heavy plate and judges with fire. Feared in dungeons.",
                strengthBonus: 3, dexterityBonus: -1, intellectBonus: 2, staminaBonus: 3,
                maxHealthBonus: 20f, maxManaBonus: 10f),

            // ── ARCANE (Mage — raw damage, unstable, glass cannon) ─────────────

            new(ArchetypeFamily.Arcane, ArmorWeight.Light, ArchetypeGroup.Mage,
                "Occultist",
                "The highest damage ceiling in the game. Survives nothing. Kills everything.",
                strengthBonus: -4, dexterityBonus: 1, intellectBonus: 6, staminaBonus: -2,
                maxHealthBonus: -15f, maxManaBonus: 40f),

            new(ArchetypeFamily.Arcane, ArmorWeight.Medium, ArchetypeGroup.Mage,
                "Exorcist",
                "An agile caster who moves through a fight like water and burns like fire.",
                strengthBonus: -1, dexterityBonus: 2, intellectBonus: 5, staminaBonus: -1,
                maxManaBonus: 25f),

            new(ArchetypeFamily.Arcane, ArmorWeight.Heavy, ArchetypeGroup.Mage,
                "Thaumaturge",
                "A durable arcane scholar — slower to cast, harder to kill, deeper reserves.",
                strengthBonus: -1, dexterityBonus: -1, intellectBonus: 4, staminaBonus: 3,
                maxHealthBonus: 10f, maxManaBonus: 20f),
        };

        // ── Public API ─────────────────────────────────────────────────────────

        /// <summary>All 18 definitions, in declaration order.</summary>
        public static ReadOnlyCollection<ArchetypeDefinition> All { get; }
            = _all.AsReadOnly();

        /// <summary>
        /// Returns the definition for the given family + armor weight combination,
        /// or null if not found (should never happen with valid inputs).
        /// </summary>
        public static ArchetypeDefinition Get(ArchetypeFamily family, ArmorWeight weight)
        {
            foreach (var def in _all)
                if (def.Family == family && def.Weight == weight)
                    return def;
            return null;
        }

        /// <summary>All definitions belonging to a single family (3 results).</summary>
        public static IEnumerable<ArchetypeDefinition> GetFamily(ArchetypeFamily family)
        {
            foreach (var def in _all)
                if (def.Family == family)
                    yield return def;
        }

        /// <summary>All definitions belonging to a broad group (6 results).</summary>
        public static IEnumerable<ArchetypeDefinition> GetGroup(ArchetypeGroup group)
        {
            foreach (var def in _all)
                if (def.Group == group)
                    yield return def;
        }
    }
}
