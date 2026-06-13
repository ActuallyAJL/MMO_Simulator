using Godot;
using MMOSimulator;

/// <summary>
/// Reusable stats block for any character (player or enemy).
/// Extend Resource so it can be saved/loaded as a .tres asset if needed.
/// Each character should create a fresh instance via new CharacterStats().
/// </summary>
[GlobalClass]
public partial class CharacterStats : Resource
{
    // ── Signals ────────────────────────────────────────────────────────────────

    /// <summary>Fired whenever current health changes. Args: current, max.</summary>
    [Signal] public delegate void HealthChangedEventHandler(float current, float max);

    /// <summary>Fired whenever current mana changes. Args: current, max.</summary>
    [Signal] public delegate void ManaChangedEventHandler(float current, float max);

    /// <summary>Fired when health reaches zero.</summary>
    [Signal] public delegate void DiedEventHandler();

    /// <summary>Fired on level-up. Arg: new level.</summary>
    [Signal] public delegate void LeveledUpEventHandler(int newLevel);

    /// <summary>Fired whenever XP changes. Args: current XP, XP needed for next level.</summary>
    [Signal] public delegate void ExperienceChangedEventHandler(int current, int toNext);

    // ── Exported properties (editable in the Godot inspector) ─────────────────

    [Export] public string CharacterName { get; set; } = "Unknown";
    [Export] public int    Level         { get; set; } = 1;
    [Export] public float  MaxHealth     { get; set; } = 100f;
    [Export] public float  MaxMana       { get; set; } = 50f;
    [Export] public int    Strength      { get; set; } = 10;
    [Export] public int    Dexterity     { get; set; } = 10;
    [Export] public int    Intellect     { get; set; } = 10;
    [Export] public int    Stamina       { get; set; } = 10;

    /// <summary>XP this character awards when killed.</summary>
    [Export] public int ExperienceReward { get; set; } = 30;

    // ── Archetype identity ─────────────────────────────────────────────────────
    // Set before calling Initialize(). Archetype stat bonuses are baked in during
    // initialization and do not stack if Initialize() is called more than once.

    /// <summary>Which of the six archetype families this character belongs to.</summary>
    public ArchetypeFamily? Archetype { get; set; } = null;

    /// <summary>The armor weight variant (Light / Medium / Heavy).</summary>
    public ArmorWeight? Weight { get; set; } = null;

    /// <summary>
    /// Convenience: returns the full ArchetypeDefinition for this character's
    /// family + weight combination, or null if no archetype has been set.
    /// </summary>
    public ArchetypeDefinition ArchetypeDefinition =>
        Archetype.HasValue && Weight.HasValue
            ? ArchetypeRegistry.Get(Archetype.Value, Weight.Value)
            : null;

    // ── Runtime state (not exported — changes constantly) ─────────────────────

    private float _currentHealth;
    private float _currentMana;
    private int   _currentExperience;
    private bool  _isDead;

    public float CurrentHealth    => _currentHealth;
    public float CurrentMana      => _currentMana;
    public int   CurrentExperience => _currentExperience;
    public int   ExperienceToNextLevel => Level * 100;
    public bool  IsDead            => _isDead;

    // ── Initialisation ─────────────────────────────────────────────────────────

    /// <summary>
    /// Must be called after construction to fill current values to their maxima.
    /// If an Archetype and Weight are set, their stat bonuses are applied once here
    /// before the pools are filled. Do not call Initialize() more than once.
    /// </summary>
    public void Initialize()
    {
        // Apply archetype stat offsets before filling pools.
        ArchetypeDefinition?.ApplyTo(this);

        _currentHealth     = MaxHealth;
        _currentMana       = MaxMana;
        _currentExperience = 0;
        _isDead            = false;
    }

    // ── Health ─────────────────────────────────────────────────────────────────

    public void TakeDamage(float amount)
    {
        if (_isDead) return;
        _currentHealth = Mathf.Clamp(_currentHealth - amount, 0f, MaxHealth);
        EmitSignal(SignalName.HealthChanged, _currentHealth, MaxHealth);

        if (_currentHealth <= 0f)
        {
            _isDead = true;
            EmitSignal(SignalName.Died);
        }
    }

    public void Heal(float amount)
    {
        if (_isDead) return;
        _currentHealth = Mathf.Clamp(_currentHealth + amount, 0f, MaxHealth);
        EmitSignal(SignalName.HealthChanged, _currentHealth, MaxHealth);
    }

    // ── Mana ───────────────────────────────────────────────────────────────────

    /// <summary>Returns false and does nothing if there is not enough mana.</summary>
    public bool UseMana(float amount)
    {
        if (_currentMana < amount) return false;
        _currentMana = Mathf.Clamp(_currentMana - amount, 0f, MaxMana);
        EmitSignal(SignalName.ManaChanged, _currentMana, MaxMana);
        return true;
    }

    public void RestoreMana(float amount)
    {
        _currentMana = Mathf.Clamp(_currentMana + amount, 0f, MaxMana);
        EmitSignal(SignalName.ManaChanged, _currentMana, MaxMana);
    }

    // ── Experience & Levelling ─────────────────────────────────────────────────

    public void AddExperience(int amount)
    {
        _currentExperience += amount;
        EmitSignal(SignalName.ExperienceChanged, _currentExperience, ExperienceToNextLevel);

        // Handle multiple level-ups at once (e.g. large XP reward)
        while (_currentExperience >= ExperienceToNextLevel)
        {
            _currentExperience -= ExperienceToNextLevel;
            LevelUp();
        }
    }

    private void LevelUp()
    {
        Level++;

        // Each level: grow base stats
        Stamina   += 2;
        Strength  += 1;
        Dexterity += 1;
        Intellect += 1;

        // Grow max pools
        MaxHealth += 20f + Stamina * 2f;
        MaxMana   += 10f + Intellect * 1f;

        // Full restore on level-up (classic MMO behaviour)
        _currentHealth = MaxHealth;
        _currentMana   = MaxMana;

        EmitSignal(SignalName.HealthChanged,    _currentHealth, MaxHealth);
        EmitSignal(SignalName.ManaChanged,      _currentMana,   MaxMana);
        EmitSignal(SignalName.LeveledUp,        Level);
        EmitSignal(SignalName.ExperienceChanged, _currentExperience, ExperienceToNextLevel);
    }
}
