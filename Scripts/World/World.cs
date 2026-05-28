using Godot;

/// <summary>
/// Root scene script.  Builds the entire starting world in code:
///   - Lighting + environment
///   - Ground plane (visual + collision)
///   - Flat navigation mesh
///   - Isometric camera rig
///   - Player character
///   - A handful of enemy spawns
///   - HUD overlay
///
/// To extend: add dungeon geometry, more spawn points, etc.
/// </summary>
public partial class World : Node3D
{
    private const float GroundHalfSize = 22f;   // 44×44 unit play area
    private const int   EnemyCount     = 5;

    public override void _Ready()
    {
        SetupEnvironment();
        SetupGround();
        SetupNavigation();
        SetupCamera();
        SpawnHUD();
        SpawnPlayer();

        // Defer enemies by one frame — NavigationServer needs a physics tick
        // to register the region before agents can request paths.
        CallDeferred(MethodName.SpawnEnemies);
    }

    // ── Environment ────────────────────────────────────────────────────────────

    private void SetupEnvironment()
    {
        // Sky / background colour
        var env = new Godot.Environment();
        env.BackgroundMode  = Godot.Environment.BGMode.Color;
        env.BackgroundColor = new Color(0.08f, 0.08f, 0.12f);
        env.AmbientLightSource = Godot.Environment.AmbientSource.Color;
        env.AmbientLightColor  = new Color(0.35f, 0.35f, 0.45f);
        env.AmbientLightEnergy = 0.6f;

        var worldEnv = new WorldEnvironment { Environment = env };
        AddChild(worldEnv);

        // Sun — angled for a classic top-down look
        var sun = new DirectionalLight3D
        {
            RotationDegrees = new Vector3(-50f, 30f, 0f),
            LightEnergy     = 1.3f,
            ShadowEnabled   = true
        };
        AddChild(sun);
    }

    // ── Ground ─────────────────────────────────────────────────────────────────

    private void SetupGround()
    {
        float size = GroundHalfSize * 2f;

        var ground = new StaticBody3D { Name = "Ground" };
        ground.CollisionLayer = 1;  // layer 1 = ground
        ground.CollisionMask  = 0;

        // Visual plane
        var mesh = new MeshInstance3D();
        var plane = new PlaneMesh { Size = new Vector2(size, size) };
        var mat = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.22f, 0.32f, 0.18f),
            Roughness   = 0.95f
        };
        plane.SurfaceSetMaterial(0, mat);
        mesh.Mesh = plane;
        ground.AddChild(mesh);

        // Flat collision box for the ground surface
        var col = new CollisionShape3D();
        var box = new BoxShape3D { Size = new Vector3(size, 0.1f, size) };
        col.Shape    = box;
        col.Position = new Vector3(0f, -0.05f, 0f);
        ground.AddChild(col);

        AddChild(ground);

        // Invisible boundary walls — keeps the player inside the arena
        AddBoundaryWall(new Vector3(0f,             1.5f, -GroundHalfSize),  new Vector3(size + 1f, 3f, 0.5f));
        AddBoundaryWall(new Vector3(0f,             1.5f,  GroundHalfSize),  new Vector3(size + 1f, 3f, 0.5f));
        AddBoundaryWall(new Vector3(-GroundHalfSize, 1.5f, 0f),              new Vector3(0.5f, 3f, size + 1f));
        AddBoundaryWall(new Vector3( GroundHalfSize, 1.5f, 0f),              new Vector3(0.5f, 3f, size + 1f));
    }

    private void AddBoundaryWall(Vector3 position, Vector3 size)
    {
        var wall  = new StaticBody3D { CollisionLayer = 1, CollisionMask = 0 };
        var col   = new CollisionShape3D { Position = position };
        var shape = new BoxShape3D { Size = size };
        col.Shape = shape;
        wall.AddChild(col);
        AddChild(wall);
    }

    // ── Navigation ─────────────────────────────────────────────────────────────

    private void SetupNavigation()
    {
        var region  = new NavigationRegion3D { Name = "NavigationRegion3D" };
        var navMesh = new NavigationMesh
        {
            AgentHeight   = 2.0f,
            AgentRadius   = 0.35f,
            AgentMaxClimb = 0.25f,
            AgentMaxSlope = 45f,
            CellSize      = 0.25f
        };

        // Manually define a flat quad for the walkable area (inset 1 unit from walls)
        float h = GroundHalfSize - 1f;
        navMesh.Vertices = new[]
        {
            new Vector3(-h, 0.01f, -h),
            new Vector3( h, 0.01f, -h),
            new Vector3( h, 0.01f,  h),
            new Vector3(-h, 0.01f,  h)
        };
        navMesh.AddPolygon(new[] { 0, 1, 2, 3 });

        region.NavigationMesh = navMesh;
        AddChild(region);
    }

    // ── Camera ─────────────────────────────────────────────────────────────────

    private void SetupCamera()
    {
        var cam = new CameraController
        {
            Name        = "CameraController",
            Offset      = new Vector3(0f, 16f, 11f),
            FollowSpeed = 8f
        };
        AddChild(cam);
    }

    // ── HUD ────────────────────────────────────────────────────────────────────

    private void SpawnHUD()
    {
        var hud = new HUD { Name = "HUD", Layer = 10 };
        AddChild(hud);
    }

    // ── Player ─────────────────────────────────────────────────────────────────

    private void SpawnPlayer()
    {
        var player = new Player { Name = "Player" };
        player.Position = new Vector3(0f, 0f, 0f);
        AddChild(player);
    }

    // ── Enemies ────────────────────────────────────────────────────────────────

    private void SpawnEnemies()
    {
        // Scatter enemies around the arena
        var spawnData = new (Vector3 pos, string name, Color color, float hp)[]
        {
            (new Vector3( 6f, 0f,  6f),  "Slime",    new Color(0.2f, 0.7f, 0.2f), 60f),
            (new Vector3(-7f, 0f,  5f),  "Slime",    new Color(0.2f, 0.7f, 0.2f), 60f),
            (new Vector3( 8f, 0f, -5f),  "Goblin",   new Color(0.6f, 0.5f, 0.1f), 80f),
            (new Vector3(-6f, 0f, -7f),  "Goblin",   new Color(0.6f, 0.5f, 0.1f), 80f),
            (new Vector3(12f, 0f,  2f),  "Skeleton", new Color(0.9f, 0.9f, 0.8f), 70f)
        };

        var enemyContainer = new Node3D { Name = "Enemies" };
        AddChild(enemyContainer);

        foreach (var (pos, eName, color, hp) in spawnData)
        {
            var enemy = new Enemy
            {
                EnemyName        = eName,
                BodyColor        = color,
                MaxHealthOverride = hp,
                Position         = pos
            };
            enemyContainer.AddChild(enemy);
        }
    }
}
