namespace MMOSimulator
{
    /// <summary>
    /// Immutable data record for one of the 18 archetype variants
    /// (6 families × 3 armor weights).
    ///
    /// Stat bonuses are flat offsets applied on top of base CharacterStats values
    /// at character creation. Negative values are intentional — archetypes create
    /// genuine trade-offs, not free upgrades.
    /// </summary>
    public sealed class ArchetypeDefinition
    {
        // ── Identity ───────────────────────────────────────────────────────────

        public ArchetypeFamily Family      { get; }
        public ArmorWeight     Weight      { get; }
        public ArchetypeGroup  Group       { get; }

        /// <summary>The subclass name (e.g. "Inquisitor", "Shinobi", "Juggernaut").</summary>
        public string SubclassName { get; }

        /// <summary>One-line flavour description.</summary>
        public string Description { get; }

        // ── Stat offsets ───────────────────────────────────────────────────────
        // Applied to CharacterStats during character initialisation.
        // Base stats in CharacterStats default to 10; pools to HP 100 / MP 50.

        public int   StrengthBonus  { get; }
        public int   DexterityBonus { get; }
        public int   IntellectBonus { get; }
        public int   StaminaBonus   { get; }
        public float MaxHealthBonus { get; }
        public float MaxManaBonus   { get; }

        // ── Constructor ────────────────────────────────────────────────────────

        public ArchetypeDefinition(
            ArchetypeFamily family,
            ArmorWeight     weight,
            ArchetypeGroup  group,
            string          subclassName,
            string          description,
            int             strengthBonus  = 0,
            int             dexterityBonus = 0,
            int             intellectBonus = 0,
            int             staminaBonus   = 0,
            float           maxHealthBonus = 0f,
            float           maxManaBonus   = 0f)
        {
            Family         = family;
            Weight         = weight;
            Group          = group;
            SubclassName   = subclassName;
            Description    = description;
            StrengthBonus  = strengthBonus;
            DexterityBonus = dexterityBonus;
            IntellectBonus = intellectBonus;
            StaminaBonus   = staminaBonus;
            MaxHealthBonus = maxHealthBonus;
            MaxManaBonus   = maxManaBonus;
        }

        // ── Helpers ────────────────────────────────────────────────────────────

        /// <summary>
        /// Apply this archetype's stat offsets to an existing CharacterStats instance.
        /// Call before Initialize() so pool maxima are set correctly before pools fill.
        /// </summary>
        public void ApplyTo(CharacterStats stats)
        {
            stats.Strength  += StrengthBonus;
            stats.Dexterity += DexterityBonus;
            stats.Intellect += IntellectBonus;
            stats.Stamina   += StaminaBonus;
            stats.MaxHealth += MaxHealthBonus;
            stats.MaxMana   += MaxManaBonus;
        }

        public override string ToString() => $"{SubclassName} ({Family} / {Weight})";
    }
}
