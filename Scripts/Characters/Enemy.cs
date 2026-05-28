using Godot;

/// <summary>
/// A basic enemy with a four-state AI: Idle → Aggro → Attack → Dead.
///
/// Collision layers:
///   Layer 4 (value 4) — enemy body
///   Mask  1 (value 1) — walks on the ground
///   Mask  2 (value 2) — pushes against the player
/// </summary>
public partial class Enemy : CharacterBody3D
{
    private enum State { Idle, Aggro, Attack, Dead }

    // ── Tuning ─────────────────────────────────────────────────────────────────
    [Export] public string EnemyName      { get; set; } = "Slime";
    [Export] public Color  BodyColor      { get; set; } = new Color(0.2f, 0.7f, 0.2f);
    [Export] public float  MoveSpeed      { get; set; } = 2.8f;
    [Export] public float  AggroRange     { get; set; } = 8f;
    [Export] public float  AttackRange    { get; set; } = 1.6f;
    [Export] public float  AttackInterval { get; set; } = 2.5f;
    [Export] public float  MaxHealthOverride { get; set; } = 0f;  // 0 = use default

    // ── Public state ───────────────────────────────────────────────────────────
    public CharacterStats Stats { get; private set; }

    // ── Private ────────────────────────────────────────────────────────────────
    private State             _state = State.Idle;
    private Player            _player;
    private NavigationAgent3D _navAgent;
    private Timer             _attackTimer;

    private const uint LayerGround  = 1;
    private const uint LayerPlayer  = 2;
    private const uint LayerEnemies = 4;

    // ── Lifecycle ──────────────────────────────────────────────────────────────

    public override void _Ready()
    {
        Stats = new CharacterStats
        {
            CharacterName   = EnemyName,
            MaxHealth       = MaxHealthOverride > 0f ? MaxHealthOverride : 60f,
            MaxMana         = 0f,
            Strength        = 8,
            Dexterity       = 6,
            Intellect        = 4,
            Stamina         = 8,
            ExperienceReward = 30
        };
        Stats.Initialize();
        Stats.Died += OnDied;

        CollisionLayer = LayerEnemies;
        CollisionMask  = LayerGround | LayerPlayer;

        AddToGroup("enemies");
        BuildVisuals();

        _navAgent = new NavigationAgent3D
        {
            PathDesiredDistance   = 0.4f,
            TargetDesiredDistance = 0.4f,
            AvoidanceEnabled      = false
        };
        AddChild(_navAgent);

        _attackTimer = new Timer { WaitTime = AttackInterval, OneShot = false };
        _attackTimer.Timeout += OnAttackTick;
        AddChild(_attackTimer);

        CallDeferred(MethodName.FindPlayer);
    }

    private void BuildVisuals()
    {
        var mesh = new MeshInstance3D();
        var capsule = new CapsuleMesh { Radius = 0.35f, Height = 1.8f };
        var mat = new StandardMaterial3D { AlbedoColor = BodyColor };
        capsule.SurfaceSetMaterial(0, mat);
        mesh.Mesh = capsule;
        mesh.Position = new Vector3(0f, 0.9f, 0f);
        AddChild(mesh);

        var col = new CollisionShape3D();
        var shape = new CapsuleShape3D { Radius = 0.35f, Height = 1.8f };
        col.Shape = shape;
        col.Position = new Vector3(0f, 0.9f, 0f);
        AddChild(col);
    }

    private void FindPlayer()
    {
        _player = GetTree().GetFirstNodeInGroup("player") as Player;
    }

    // ── State machine ──────────────────────────────────────────────────────────

    public override void _PhysicsProcess(double delta)
    {
        switch (_state)
        {
            case State.Idle:   TickIdle();   break;
            case State.Aggro:  TickAggro();  break;
            case State.Attack: TickAttack(); break;
        }
    }

    private void TickIdle()
    {
        if (_player == null) return;
        if (GlobalPosition.DistanceTo(_player.GlobalPosition) <= AggroRange)
            SetState(State.Aggro);
    }

    private void TickAggro()
    {
        if (_player == null) return;

        float dist = GlobalPosition.DistanceTo(_player.GlobalPosition);

        if (dist <= AttackRange)
        {
            SetState(State.Attack);
            return;
        }

        // Chase the player
        _navAgent.TargetPosition = _player.GlobalPosition;

        if (!_navAgent.IsNavigationFinished())
        {
            var next = _navAgent.GetNextPathPosition();
            var dir  = (next - GlobalPosition) with { Y = 0 };

            if (dir.LengthSquared() > 0.001f)
            {
                dir      = dir.Normalized();
                Velocity = dir * MoveSpeed;
                MoveAndSlide();
                LookAt(GlobalPosition + dir, Vector3.Up);
            }
        }
    }

    private void TickAttack()
    {
        if (_player == null) return;

        float dist = GlobalPosition.DistanceTo(_player.GlobalPosition);

        // Player moved out of range — give chase again
        if (dist > AttackRange + 0.5f)
        {
            SetState(State.Aggro);
            return;
        }

        // Stay facing the player
        var dir = (_player.GlobalPosition - GlobalPosition) with { Y = 0 };
        if (dir.LengthSquared() > 0.001f)
            LookAt(GlobalPosition + dir.Normalized(), Vector3.Up);
    }

    private void SetState(State next)
    {
        if (_state == next) return;
        _state = next;

        switch (next)
        {
            case State.Attack:
                _attackTimer.Start();
                OnAttackTick(); // swing immediately on engage
                break;
            case State.Aggro:
            case State.Idle:
                _attackTimer.Stop();
                break;
        }
    }

    // ── Combat ─────────────────────────────────────────────────────────────────

    private void OnAttackTick()
    {
        if (_state != State.Attack || _player == null) return;
        if (GlobalPosition.DistanceTo(_player.GlobalPosition) > AttackRange) return;

        float damage = Stats.Strength * 0.5f + GD.RandRange(1, 4);
        _player.Stats.TakeDamage(damage);

        // Show damage on the player
        _player.SpawnFloatingText(
            _player.GlobalPosition + Vector3.Up * 2f,
            $"-{(int)damage}", new Color(1f, 0.3f, 0.3f)
        );
    }

    // ── Death ──────────────────────────────────────────────────────────────────

    private void OnDied()
    {
        SetState(State.Dead);

        // Award XP
        _player?.Stats.AddExperience(Stats.ExperienceReward);

        // Float XP text
        _player?.SpawnFloatingText(
            GlobalPosition + Vector3.Up * 2.5f,
            $"+{Stats.ExperienceReward} XP", new Color(0.2f, 1f, 0.4f)
        );

        // Clear targeting
        if (GameState.Instance.CurrentTarget == this)
            GameState.Instance.CurrentTarget = null;

        // Disable collisions so we're out of the physics world
        CollisionLayer = 0;
        CollisionMask  = 0;

        // Shrink and disappear
        var tween = CreateTween();
        tween.TweenProperty(this, "scale", Vector3.Zero, 0.5f)
             .SetEase(Tween.EaseType.In);
        tween.TweenCallback(Callable.From(QueueFree));
    }
}
