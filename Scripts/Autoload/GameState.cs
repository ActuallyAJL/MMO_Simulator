using Godot;

/// <summary>
/// Autoload singleton for global game state.
/// Registered in Project > Project Settings > Autoload as "GameState".
/// </summary>
public partial class GameState : Node
{
    public static GameState Instance { get; private set; }

    /// <summary>Emitted whenever the player's current target changes (including cleared to null).</summary>
    [Signal]
    public delegate void TargetChangedEventHandler();

    private Node3D _currentTarget;

    /// <summary>
    /// The enemy (or other entity) currently targeted by the player.
    /// Set to null to clear the target.
    /// </summary>
    public Node3D CurrentTarget
    {
        get => _currentTarget;
        set
        {
            if (_currentTarget == value) return;
            _currentTarget = value;
            EmitSignal(SignalName.TargetChanged);
        }
    }

    public override void _Ready()
    {
        Instance = this;
    }
}
