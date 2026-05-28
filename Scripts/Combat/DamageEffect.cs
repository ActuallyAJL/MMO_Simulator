using Godot;

/// <summary>
/// An ability effect that deals damage to the target.
/// Damage = BaseDamage + (chosen stat * StatScaling).
/// </summary>
[GlobalClass]
public partial class DamageEffect : AbilityEffect
{
    public enum ScalingStat { Strength, Dexterity, Intellect }

    [Export] public float       BaseDamage      { get; set; } = 20f;
    [Export] public float       StatScaling     { get; set; } = 1.0f;
    [Export] public ScalingStat StatScalingType { get; set; } = ScalingStat.Strength;

    public override void Apply(Node3D caster, Node3D target)
    {
        if (target == null) return;

        // Resolve caster stat value
        var casterStats = GetStats(caster);
        float statValue = StatScalingType switch
        {
            ScalingStat.Strength  => casterStats?.Strength  ?? 10,
            ScalingStat.Dexterity => casterStats?.Dexterity ?? 10,
            ScalingStat.Intellect => casterStats?.Intellect ?? 10,
            _                     => 10
        };

        float damage = BaseDamage + statValue * StatScaling;
        GetStats(target)?.TakeDamage(damage);
    }

    private static CharacterStats GetStats(Node3D node) => node switch
    {
        Player p => p.Stats,
        Enemy  e => e.Stats,
        _        => null
    };
}
