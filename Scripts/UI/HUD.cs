using Godot;

/// <summary>
/// Main heads-up display.  All UI nodes are created in code so there is no
/// fragile node-path dependency on a hand-edited .tscn.
///
/// Layout (anchored to screen edges):
///   Bottom-left  — Player frame (portrait + health + mana + level)
///   Bottom-centre — XP bar
///   Bottom-centre — Hotbar (9 ability slots above XP bar)
///   Top-centre   — Target frame (shown only when a target is selected)
/// </summary>
public partial class HUD : CanvasLayer
{
    // Player frame
    private ProgressBar _hpBar;
    private ProgressBar _mpBar;
    private Label       _hpLabel;
    private Label       _mpLabel;
    private Label       _levelLabel;

    // Target frame
    private PanelContainer _targetFrame;
    private Label          _targetName;
    private ProgressBar    _targetHpBar;
    private CharacterStats _trackedTargetStats;

    // XP bar
    private ProgressBar _xpBar;

    // Hotbar
    private readonly PanelContainer[] _hotbarSlots   = new PanelContainer[9];
    private readonly Label[]          _slotKeyLabels = new Label[9];
    private readonly Label[]          _slotNameLabels = new Label[9];

    private Player _player;

    // ── Lifecycle ──────────────────────────────────────────────────────────────

    public override void _Ready()
    {
        BuildPlayerFrame();
        BuildTargetFrame();
        BuildXpBar();
        BuildHotbar();

        GameState.Instance.TargetChanged += OnTargetChanged;

        // Wait one frame so the player node is in the tree
        CallDeferred(MethodName.ConnectToPlayer);
    }

    public override void _Process(double delta)
    {
        RefreshHotbarCooldowns();
    }

    // ── Connect to Player ──────────────────────────────────────────────────────

    private void ConnectToPlayer()
    {
        _player = GetTree().GetFirstNodeInGroup("player") as Player;
        if (_player == null) return;

        _player.Stats.HealthChanged     += OnPlayerHpChanged;
        _player.Stats.ManaChanged       += OnPlayerMpChanged;
        _player.Stats.LeveledUp         += OnPlayerLevelUp;
        _player.Stats.ExperienceChanged += OnPlayerXpChanged;

        // Sync initial values
        OnPlayerHpChanged(_player.Stats.CurrentHealth, _player.Stats.MaxHealth);
        OnPlayerMpChanged(_player.Stats.CurrentMana,   _player.Stats.MaxMana);
        OnPlayerLevelUp(_player.Stats.Level);
        OnPlayerXpChanged(_player.Stats.CurrentExperience, _player.Stats.ExperienceToNextLevel);

        RefreshHotbarNames();
    }

    // ── Player frame ───────────────────────────────────────────────────────────

    private void BuildPlayerFrame()
    {
        var panel = new PanelContainer();
        panel.SetAnchorsPreset(Control.LayoutPreset.BottomLeft);
        panel.OffsetBottom = -60;   // sit above the XP bar
        panel.OffsetLeft   = 10;
        panel.CustomMinimumSize = new Vector2(220, 90);
        AddChild(panel);

        var vbox = new VBoxContainer { CustomMinimumSize = new Vector2(210, 0) };
        panel.AddChild(vbox);

        _levelLabel = new Label { Text = "Level 1", HorizontalAlignment = HorizontalAlignment.Center };
        vbox.AddChild(_levelLabel);

        (_hpBar, _hpLabel) = MakeBar(new Color(0.7f, 0.1f, 0.1f), "100 / 100");
        vbox.AddChild(_hpBar);

        (_mpBar, _mpLabel) = MakeBar(new Color(0.1f, 0.2f, 0.8f), "50 / 50");
        vbox.AddChild(_mpBar);
    }

    private static (ProgressBar bar, Label label) MakeBar(Color color, string startText)
    {
        var bar = new ProgressBar
        {
            MinValue              = 0,
            MaxValue              = 100,
            Value                 = 100,
            CustomMinimumSize     = new Vector2(0, 22),
            ShowPercentage        = false
        };

        // Colour the fill
        var style = new StyleBoxFlat { BgColor = color };
        bar.AddThemeStyleboxOverride("fill", style);

        // Stretch the label over the whole bar using explicit anchor values
        // (SetAnchorsAndOffsetsPreset can't be called inside an initialiser).
        var label = new Label
        {
            Text                = startText,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment   = VerticalAlignment.Center,
            AnchorLeft          = 0f,
            AnchorTop           = 0f,
            AnchorRight         = 1f,
            AnchorBottom        = 1f,
            OffsetLeft          = 0f,
            OffsetTop           = 0f,
            OffsetRight         = 0f,
            OffsetBottom        = 0f
        };
        bar.AddChild(label);

        return (bar, label);
    }

    private void OnPlayerHpChanged(float current, float max)
    {
        if (max <= 0) return;
        _hpBar.Value  = (current / max) * 100.0;
        _hpLabel.Text = $"{(int)current} / {(int)max}";
    }

    private void OnPlayerMpChanged(float current, float max)
    {
        if (max <= 0) return;
        _mpBar.Value  = (current / max) * 100.0;
        _mpLabel.Text = $"{(int)current} / {(int)max}";
    }

    private void OnPlayerLevelUp(int level)
    {
        _levelLabel.Text = $"Level {level}";

        // Brief golden flash on the whole HUD
        var tween = CreateTween();
        tween.TweenProperty(this, "modulate", new Color(1.6f, 1.6f, 0.4f), 0.15f);
        tween.TweenProperty(this, "modulate", Colors.White, 0.5f);
    }

    // ── Target frame ───────────────────────────────────────────────────────────

    private void BuildTargetFrame()
    {
        // Centre the target frame at the top of the screen using anchor-based layout.
        // Anchors at 50% horizontal → offsets are relative to screen centre.
        _targetFrame = new PanelContainer
        {
            AnchorLeft   = 0.5f,
            AnchorRight  = 0.5f,
            AnchorTop    = 0f,
            AnchorBottom = 0f,
            OffsetLeft   = -110f,
            OffsetRight  =  110f,
            OffsetTop    =  10f,
            OffsetBottom =  70f,
            Visible      = false
        };
        AddChild(_targetFrame);

        var vbox = new VBoxContainer();
        _targetFrame.AddChild(vbox);

        _targetName = new Label
        {
            Text                = "",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        vbox.AddChild(_targetName);

        (_targetHpBar, _) = MakeBar(new Color(0.7f, 0.1f, 0.1f), "");
        vbox.AddChild(_targetHpBar);
    }

    private void OnTargetChanged()
    {
        // Disconnect from previous target
        if (_trackedTargetStats != null)
        {
            _trackedTargetStats.HealthChanged -= OnTargetHpChanged;
            _trackedTargetStats.Died          -= OnTargetDied;
            _trackedTargetStats               =  null;
        }

        var target = GameState.Instance.CurrentTarget;
        if (target == null)
        {
            _targetFrame.Visible = false;
            return;
        }

        CharacterStats stats = null;
        string name = "???";

        if (target is Enemy enemy)
        {
            stats = enemy.Stats;
            name  = enemy.EnemyName;
        }

        if (stats == null) return;

        _trackedTargetStats           = stats;
        _targetName.Text              = name;
        _targetFrame.Visible          = true;
        _trackedTargetStats.HealthChanged += OnTargetHpChanged;
        _trackedTargetStats.Died          += OnTargetDied;

        OnTargetHpChanged(stats.CurrentHealth, stats.MaxHealth);
    }

    private void OnTargetHpChanged(float current, float max)
    {
        if (max <= 0) return;
        _targetHpBar.Value = (current / max) * 100.0;
    }

    private void OnTargetDied()
    {
        _targetFrame.Visible = false;

        if (_trackedTargetStats != null)
        {
            _trackedTargetStats.HealthChanged -= OnTargetHpChanged;
            _trackedTargetStats.Died          -= OnTargetDied;
            _trackedTargetStats               =  null;
        }
    }

    // ── XP bar ─────────────────────────────────────────────────────────────────

    private void BuildXpBar()
    {
        _xpBar = new ProgressBar
        {
            MinValue          = 0,
            MaxValue          = 100,
            Value             = 0,
            ShowPercentage    = false,
            CustomMinimumSize = new Vector2(0, 12)
        };
        _xpBar.SetAnchorsPreset(Control.LayoutPreset.BottomWide);
        _xpBar.OffsetBottom = 0;
        _xpBar.OffsetTop    = -12;

        var style = new StyleBoxFlat { BgColor = new Color(0.6f, 0.5f, 0.1f) };
        _xpBar.AddThemeStyleboxOverride("fill", style);
        AddChild(_xpBar);
    }

    private void OnPlayerXpChanged(int current, int toNext)
    {
        if (toNext <= 0) return;
        _xpBar.Value = ((double)current / toNext) * 100.0;
    }

    // ── Hotbar ─────────────────────────────────────────────────────────────────

    private void BuildHotbar()
    {
        var hbox = new HBoxContainer();
        hbox.SetAnchorsPreset(Control.LayoutPreset.BottomWide);
        hbox.OffsetBottom = -14;  // just above XP bar
        hbox.OffsetTop    = -70;
        hbox.Alignment    = BoxContainer.AlignmentMode.Center;
        AddChild(hbox);

        for (int i = 0; i < 9; i++)
        {
            var slot = new PanelContainer { CustomMinimumSize = new Vector2(54, 54) };
            var inner = new VBoxContainer();
            slot.AddChild(inner);

            var keyLabel = new Label
            {
                Text                = $"{i + 1}",
                HorizontalAlignment = HorizontalAlignment.Left,
                CustomMinimumSize   = new Vector2(0, 14)
            };
            keyLabel.AddThemeFontSizeOverride("font_size", 11);
            inner.AddChild(keyLabel);

            var nameLabel = new Label
            {
                Text                = "",
                HorizontalAlignment = HorizontalAlignment.Center,
                AutowrapMode        = TextServer.AutowrapMode.Word,
                CustomMinimumSize   = new Vector2(50, 0)
            };
            nameLabel.AddThemeFontSizeOverride("font_size", 10);
            inner.AddChild(nameLabel);

            hbox.AddChild(slot);
            _hotbarSlots[i]    = slot;
            _slotKeyLabels[i]  = keyLabel;
            _slotNameLabels[i] = nameLabel;
        }
    }

    private void RefreshHotbarNames()
    {
        if (_player == null) return;
        for (int i = 0; i < 9; i++)
        {
            var ability = _player.Hotbar[i];
            _slotNameLabels[i].Text = ability?.AbilityName ?? "";
        }
    }

    private void RefreshHotbarCooldowns()
    {
        if (_player == null) return;
        for (int i = 0; i < 9; i++)
        {
            var ability = _player.Hotbar[i];
            if (ability == null) continue;

            // Dim the slot panel when on cooldown
            _hotbarSlots[i].Modulate = ability.IsOnCooldown
                ? new Color(0.4f, 0.4f, 0.4f)
                : Colors.White;
        }
    }
}
