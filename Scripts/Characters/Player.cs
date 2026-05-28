using Godot;

/// <summary>
/// The player character.
///
/// Responsibilities:
///   - Click-to-move via NavigationAgent3D
///   - Hold left mouse to continuously follow the cursor
///   - WASD direct movement (bypasses nav mesh, camera-relative)
///   - Click-to-target enemies
///   - Auto-attack the current target
///   - Cast abilities from a 9-slot hotbar
///
/// Movement priority: WASD > mouse-hold > nav-agent path > combat-target chase
///
/// Collision layers:
///   Layer 2  (value 2)  — the player body
///   Mask  1  (value 1)  — walks on the ground
///   Mask  4  (value 4)  — bumps into enemies
/// </summary>
public partial class Player : CharacterBody3D
{
    // ── Tuning ─────────────────────────────────────────────────────────────────
    [Export] public float MoveSpeed          { get; set; } = 5.5f;
    [Export] public float AutoAttackRange    { get; set; } = 2.2f;
    [Export] public float AutoAttackInterval { get; set; } = 2.0f;

    // ── Public state ───────────────────────────────────────────────────────────
    public CharacterStats Stats { get; private set; }

    /// <summary>9 ability slots, indexed 0–8 (keys 1–9).</summary>
    public Ability[] Hotbar { get; private set; } = new Ability[9];

    // ── Private ────────────────────────────────────────────────────────────────
    private NavigationAgent3D _navAgent;
    private Timer             _autoAttackTimer;
    private Node3D            _combatTarget;   // mirrors GameState.CurrentTarget

    // Physics layers
    private const uint LayerGround  = 1;   // bit 0
    private const uint LayerPlayer  = 2;   // bit 1
    private const uint LayerEnemies = 4;   // bit 2

    // ── Lifecycle ──────────────────────────────────────────────────────────────

    public override void _Ready()
    {
        // Stats
        Stats = new CharacterStats
        {
            CharacterName = "Hero",
            MaxHealth     = 120f,
            MaxMana       = 80f,
            Strength      = 12,
            Dexterity     = 10,
            Intellect      = 8,
            Stamina       = 12
        };
        Stats.Initialize();

        // Physics
        CollisionLayer = LayerPlayer;
        CollisionMask  = LayerGround | LayerEnemies;

        // Group membership — enemies and HUD use this to find us
        AddToGroup("player");

        // Build visual representation (placeholder capsule)
        BuildVisuals();

        // Navigation
        _navAgent = new NavigationAgent3D
        {
            PathDesiredDistance   = 0.4f,
            TargetDesiredDistance = 0.4f,
            AvoidanceEnabled      = false
        };
        AddChild(_navAgent);

        // Auto-attack timer
        _autoAttackTimer = new Timer { WaitTime = AutoAttackInterval, OneShot = false };
        _autoAttackTimer.Timeout += OnAutoAttackTick;
        AddChild(_autoAttackTimer);

        // Default hotbar
        Hotbar[0] = MakeStrike();
        Hotbar[1] = MakeHeal();

        // Listen for target changes
        GameState.Instance.TargetChanged += OnTargetChanged;
    }

    private void BuildVisuals()
    {
        // Capsule mesh — replace with a real character model later.
        var mesh = new MeshInstance3D();
        var capsule = new CapsuleMesh { Radius = 0.35f, Height = 1.8f };
        var mat = new StandardMaterial3D { AlbedoColor = new Color(0.3f, 0.5f, 0.9f) };
        capsule.SurfaceSetMaterial(0, mat);
        mesh.Mesh = capsule;
        mesh.Position = new Vector3(0f, 0.9f, 0f); // centre the capsule on the pivot
        AddChild(mesh);

        // Collision shape
        var col = new CollisionShape3D();
        var shape = new CapsuleShape3D { Radius = 0.35f, Height = 1.8f };
        col.Shape = shape;
        col.Position = new Vector3(0f, 0.9f, 0f);
        AddChild(col);
    }

    // ── Input ──────────────────────────────────────────────────────────────────

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouse && mouse.Pressed)
        {
            switch (mouse.ButtonIndex)
            {
                case MouseButton.Left:  HandleLeftClick(mouse.Position);  break;
                case MouseButton.Right: HandleRightClick();               break;
            }
        }

        // Ability hotkeys 1–9
        for (int i = 0; i < 9; i++)
        {
            if (Input.IsActionJustPressed($"ability_{i + 1}"))
                TryCastAbility(i);
        }
    }

    private void HandleLeftClick(Vector2 screenPos)
    {
        var camera = GetViewport().GetCamera3D();
        if (camera == null) return;

        var origin = camera.ProjectRayOrigin(screenPos);
        var dir    = camera.ProjectRayNormal(screenPos);
        var end    = origin + dir * 200f;

        var space  = GetWorld3D().DirectSpaceState;
        var query  = PhysicsRayQueryParameters3D.Create(origin, end);

        // ① Try to hit an enemy first
        query.CollisionMask = LayerEnemies;
        var result = space.IntersectRay(query);
        if (result.Count > 0)
        {
            // The raycast may hit a CollisionShape whose parent is the Enemy node.
            var hitObj = result["collider"].AsGodotObject();
            var enemy  = hitObj as Enemy ?? (hitObj as Node)?.GetParent() as Enemy;
            if (enemy != null)
            {
                GameState.Instance.CurrentTarget = enemy;
                // Walk toward the enemy — combat loop takes over in range
                _navAgent.TargetPosition = enemy.GlobalPosition;
                return;
            }
        }

        // ② Hit the ground → move there, clear target
        query.CollisionMask = LayerGround;
        result = space.IntersectRay(query);
        if (result.Count > 0)
        {
            GameState.Instance.CurrentTarget = null;
            var hitPos = result["position"].AsVector3();
            _navAgent.TargetPosition = hitPos;
        }
    }

    private void HandleRightClick()
    {
        GameState.Instance.CurrentTarget = null;
    }

    // ── Movement ───────────────────────────────────────────────────────────────

    public override void _PhysicsProcess(double delta)
    {
        if (Stats.IsDead) return;

        // ① WASD — direct velocity, highest priority
        var wasdDir = GetWASDDirection();
        if (wasdDir != Vector3.Zero)
        {
            HandleWASDMovement(wasdDir);
            return;
        }

        // ② Mouse held — continuously move nav target to cursor on ground
        if (Input.IsMouseButtonPressed(MouseButton.Left))
            HandleMouseHeld();

        // ③ Combat target chase — walk into auto-attack range (only when not hold-moving)
        else if (_combatTarget != null && IsInstanceValid(_combatTarget))
        {
            float dist = GlobalPosition.DistanceTo(_combatTarget.GlobalPosition);
            if (dist > AutoAttackRange)
                _navAgent.TargetPosition = _combatTarget.GlobalPosition;
        }

        // ④ Follow the current nav-agent path
        MoveAlongPath();
    }

    /// <summary>Returns a normalised XZ direction from WASD input, or Zero if no key held.</summary>
    private Vector3 GetWASDDirection()
    {
        var dir = Vector3.Zero;
        if (Input.IsActionPressed("move_forward"))  dir.Z -= 1f;
        if (Input.IsActionPressed("move_backward")) dir.Z += 1f;
        if (Input.IsActionPressed("move_left"))     dir.X -= 1f;
        if (Input.IsActionPressed("move_right"))    dir.X += 1f;
        return dir.LengthSquared() > 0f ? dir.Normalized() : Vector3.Zero;
    }

    /// <summary>
    /// Move directly via velocity (bypasses nav mesh).
    /// Camera-relative: W = away from camera (-Z), S = toward camera (+Z), A/D = sides.
    /// If the camera is ever given a Y-rotation, rotate dir by that angle here.
    /// </summary>
    private void HandleWASDMovement(Vector3 direction)
    {
        Velocity = direction * MoveSpeed;
        MoveAndSlide();

        if (direction.LengthSquared() > 0.001f)
            LookAt(GlobalPosition + direction, Vector3.Up);

        // Park the nav agent so it doesn't fight WASD next frame
        _navAgent.TargetPosition = GlobalPosition;
    }

    /// <summary>
    /// While left mouse is held, raycast the cursor to the ground every physics
    /// frame and update the nav target — character follows the mouse as it drags.
    /// </summary>
    private void HandleMouseHeld()
    {
        var camera = GetViewport().GetCamera3D();
        if (camera == null) return;

        var mousePos = GetViewport().GetMousePosition();
        var origin   = camera.ProjectRayOrigin(mousePos);
        var end      = origin + camera.ProjectRayNormal(mousePos) * 200f;

        var space  = GetWorld3D().DirectSpaceState;
        var query  = PhysicsRayQueryParameters3D.Create(origin, end);
        query.CollisionMask = LayerGround;

        var result = space.IntersectRay(query);
        if (result.Count > 0)
            _navAgent.TargetPosition = result["position"].AsVector3();
    }

    private void MoveAlongPath()
    {
        if (_navAgent.IsNavigationFinished())
        {
            Velocity = Vector3.Zero;
            return;
        }

        var next      = _navAgent.GetNextPathPosition();
        var direction = (next - GlobalPosition) with { Y = 0 };

        if (direction.LengthSquared() < 0.001f)
        {
            Velocity = Vector3.Zero;
            return;
        }

        direction = direction.Normalized();
        Velocity  = direction * MoveSpeed;
        MoveAndSlide();

        // Face direction of travel
        LookAt(GlobalPosition + direction, Vector3.Up);
    }

    // ── Combat targeting ───────────────────────────────────────────────────────

    private void OnTargetChanged()
    {
        _combatTarget = GameState.Instance.CurrentTarget;

        if (_combatTarget == null)
        {
            _autoAttackTimer.Stop();
            return;
        }

        // Start auto-attack immediately if already in range
        float dist = GlobalPosition.DistanceTo(_combatTarget.GlobalPosition);
        if (dist <= AutoAttackRange)
            StartAutoAttack();
    }

    private void StartAutoAttack()
    {
        if (_autoAttackTimer.IsStopped())
        {
            _autoAttackTimer.Start();
            OnAutoAttackTick(); // fire immediately on first engage
        }
    }

    // ── Auto-attack ────────────────────────────────────────────────────────────

    private void OnAutoAttackTick()
    {
        if (Stats.IsDead) return;
        if (_combatTarget == null || !IsInstanceValid(_combatTarget)) return;

        float dist = GlobalPosition.DistanceTo(_combatTarget.GlobalPosition);

        if (dist > AutoAttackRange)
        {
            // Out of range — keep moving, don't swing
            return;
        }

        if (_autoAttackTimer.IsStopped())
            _autoAttackTimer.Start();

        // Hit-roll: base 75% + 1% per Dexterity point over 10
        float hitChance = 0.75f + (Stats.Dexterity - 10) * 0.01f;
        if (GD.Randf() > hitChance)
        {
            SpawnFloatingText(_combatTarget.GlobalPosition + Vector3.Up * 1.5f,
                              "Miss", new Color(0.7f, 0.7f, 0.7f));
            return;
        }

        // Damage: Strength * 0.6 + 1d6
        float damage = Stats.Strength * 0.6f + GD.RandRange(1, 6);

        if (_combatTarget is Enemy enemy)
        {
            enemy.Stats.TakeDamage(damage);
            SpawnFloatingText(_combatTarget.GlobalPosition + Vector3.Up * 1.5f,
                              $"{(int)damage}", new Color(1f, 0.9f, 0.2f));
        }
    }

    // ── Abilities ──────────────────────────────────────────────────────────────

    private void TryCastAbility(int slot)
    {
        var ability = Hotbar[slot];
        if (ability == null) return;
        if (ability.IsOnCooldown)
        {
            GD.Print($"{ability.AbilityName} is on cooldown.");
            return;
        }

        var target = GameState.Instance.CurrentTarget;
        if (ability.RequiresTarget && target == null)
        {
            GD.Print($"{ability.AbilityName} requires a target.");
            return;
        }

        if (!Stats.UseMana(ability.ManaCost))
        {
            GD.Print("Not enough mana!");
            SpawnFloatingText(GlobalPosition + Vector3.Up * 2f,
                              "No Mana", new Color(0.4f, 0.4f, 1f));
            return;
        }

        bool cast = ability.Cast(this, target);
        if (cast)
        {
            SpawnFloatingText(GlobalPosition + Vector3.Up * 2.2f,
                              ability.AbilityName, new Color(0.4f, 0.8f, 1f));
        }
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    public void SpawnFloatingText(Vector3 worldPos, string text, Color color)
    {
        var ft = new FloatingText();
        GetTree().CurrentScene.AddChild(ft);
        ft.GlobalPosition = worldPos;
        ft.Display(text, color);
    }

    // ── Default abilities ──────────────────────────────────────────────────────

    private static Ability MakeStrike()
    {
        var effect = new DamageEffect
        {
            BaseDamage      = 18f,
            StatScaling     = 0.8f,
            StatScalingType = DamageEffect.ScalingStat.Strength
        };
        return new Ability
        {
            AbilityName    = "Strike",
            ManaCost       = 5f,
            Cooldown       = 0f,
            Range          = 2.5f,
            RequiresTarget = true,
            Effect         = effect
        };
    }

    private static Ability MakeHeal()
    {
        return new Ability
        {
            AbilityName    = "Heal",
            ManaCost       = 20f,
            Cooldown       = 6f,
            Range          = 0f,
            RequiresTarget = false,
            Effect         = new HealEffect { HealAmount = 35f, StatScaling = 0.6f }
        };
    }
}
