using Godot;

/// <summary>
/// Data definition for a single ability (spell, attack, heal, etc.).
/// Create instances in code or as .tres resources in the editor.
/// </summary>
[GlobalClass]
public partial class Ability : Resource
{
    [Export] public string        AbilityName    { get; set; } = "Unnamed Ability";
    [Export] public float         ManaCost       { get; set; } = 10f;
    [Export] public float         Cooldown       { get; set; } = 0f;
    [Export] public float         Range          { get; set; } = 5f;
    [Export] public bool          RequiresTarget { get; set; } = true;
    [Export] public AbilityEffect Effect         { get; set; }

    // ── Cooldown tracking (runtime state, not saved) ───────────────────────────

    private float _cooldownRemaining;

    public bool  IsOnCooldown     => _cooldownRemaining > 0f;
    public float CooldownRemaining => _cooldownRemaining;

    /// <summary>0–1, where 1 = fully charged (not on cooldown).</summary>
    public float CooldownProgress  => Cooldown > 0f ? 1f - (_cooldownRemaining / Cooldown) : 1f;

    // ── Casting ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Attempt to cast. Returns false if on cooldown or target invalid.
    /// Does NOT check mana — the caller (Player) handles that.
    /// </summary>
    public bool Cast(Node3D caster, Node3D target)
    {
        if (IsOnCooldown) return false;
        if (RequiresTarget && target == null) return false;

        Effect?.Apply(caster, target);

        if (Cooldown > 0f)
            BeginCooldown(caster);

        return true;
    }

    private void BeginCooldown(Node3D caster)
    {
        _cooldownRemaining = Cooldown;

        // Drain cooldownRemaining to 0 over the cooldown duration using a tween.
        var tween = caster.CreateTween();
        tween.TweenMethod(
            Callable.From((float v) => _cooldownRemaining = v),
            Cooldown, 0f, Cooldown
        );
    }
}
