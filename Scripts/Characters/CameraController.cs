using Godot;

/// <summary>
/// Isometric camera rig.  This node follows the player smoothly; a Camera3D
/// child provides the actual view at a fixed isometric angle.
///
/// Attach this node to the scene.  The Camera3D is created as a child in _Ready().
/// The player is found automatically via the "player" group.
/// </summary>
public partial class CameraController : Node3D
{
    /// <summary>World-space offset from the player to the camera pivot.</summary>
    [Export] public Vector3 Offset      { get; set; } = new Vector3(0f, 15f, 10f);

    /// <summary>How quickly the camera catches up to the player (higher = snappier).</summary>
    [Export] public float   FollowSpeed { get; set; } = 8f;

    private Node3D _target;
    private Camera3D _camera;

    public override void _Ready()
    {
        // Build the Camera3D child in code.
        _camera = new Camera3D();
        _camera.Name = "Camera3D";

        // Classic isometric angle: look down and slightly forward.
        // Tweak RotationDegrees.X to taste (-50 = more overhead, -35 = more side-on).
        _camera.RotationDegrees = new Vector3(-55f, 0f, 0f);
        AddChild(_camera);

        // Defer player lookup so all nodes are in the tree first.
        CallDeferred(MethodName.FindPlayer);
    }

    private void FindPlayer()
    {
        _target = GetTree().GetFirstNodeInGroup("player") as Node3D;
        if (_target != null)
            GlobalPosition = _target.GlobalPosition + Offset;
    }

    public override void _Process(double delta)
    {
        if (_target == null || !IsInstanceValid(_target)) return;

        var desired = _target.GlobalPosition + Offset;
        GlobalPosition = GlobalPosition.Lerp(desired, (float)(FollowSpeed * delta));
    }
}
