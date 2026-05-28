using Godot;

/// <summary>
/// An ability effect that heals the caster (or an explicit target).
/// Heal = HealAmount + (Intellect * StatScaling).
/// </summary>
[GlobalClass]
public partial class HealEffect : AbilityEffect
{
    [Export] public float HealAmount   { get; set; } = 30f;
    [Export] public float StatScaling  { get; set; } = 0.5f;

    public override void Apply(Node3D caster, Node3D target)
    {
        // Heal the caster — heals are always self-cast in this initial design.
        // Pass in an explicit target later if group heals are needed.
        var stats = caster switch
        {
            Player p => p.Stats,
            Enemy  e => e.Stats,
            _        => null
        };

        if (stats == null) return;

        float intellect = (caster is Player player) ? player.Stats.Intellect : 10;
        float amount    = HealAmount + intellect * StatScaling;
        stats.Heal(amount);
    }
}
