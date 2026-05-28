using Godot;

/// <summary>
/// Spawns a short-lived 3D text label that floats upward and fades out.
/// Usage: var ft = new FloatingText(); scene.AddChild(ft);
///         ft.GlobalPosition = hitPos; ft.Display("42", Colors.Yellow);
/// </summary>
public partial class FloatingText : Node3D
{
    private Label3D _label;

    public override void _Ready()
    {
        // Build the Label3D in code — no .tscn needed.
        _label = new Label3D
        {
            FontSize  = 28,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            NoDepthTest = true,
            RenderPriority = 1,
        };
        AddChild(_label);
    }

    /// <summary>Set text and colour, then animate upward + fade.</summary>
    public void Display(string text, Color color)
    {
        _label.Text     = text;
        _label.Modulate = color;

        var tween = CreateTween();
        tween.SetParallel(true);

        // Float upward
        tween.TweenProperty(this, "position:y", Position.Y + 2f, 1.2f)
             .SetEase(Tween.EaseType.Out)
             .SetTrans(Tween.TransitionType.Cubic);

        // Fade out (starts at 0.4 s)
        tween.TweenProperty(_label, "modulate:a", 0f, 0.8f)
             .SetDelay(0.4f);

        // Self-destruct when done
        tween.Chain().TweenCallback(Callable.From(QueueFree));
    }
}
