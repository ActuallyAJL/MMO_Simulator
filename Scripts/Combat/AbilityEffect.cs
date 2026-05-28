using Godot;

/// <summary>
/// Base class for what an ability actually does when cast.
/// Subclass this to create damage, heal, buff, debuff, etc.
/// </summary>
public abstract partial class AbilityEffect : Resource
{
    /// <summary>
    /// Apply the effect. Caster is always valid; target may be null for self-cast abilities.
    /// </summary>
    public abstract void Apply(Node3D caster, Node3D target);
}
