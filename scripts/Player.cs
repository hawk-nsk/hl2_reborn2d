using System.Threading.Tasks;
using Godot;

namespace NewReborn2D;

/// <summary>
/// Gordon, 2D. Beat-'em-up combat: 3-hit combo (light, light, launcher),
/// i-frames, knockback, respawn. Shard/interact stubs preserved for M2/M3.
/// </summary>
public partial class Player : CharacterBody2D
{
	[Export] public float Speed = 320.0f;
	[Export] public float JumpVelocity = -480.0f;
	[Export] public float Acceleration = 2200.0f;
	[Export] public float Friction = 2600.0f;
	[Export] public float CoyoteTime = 0.1f;

	// Combat
	[Export] public float ComboDamage1 = 8f;
	[Export] public float ComboDamage2 = 8f;
	[Export] public float LauncherDamage = 18f;
	[Export] public float IFrameSeconds = 0.8f;

	private const int ComboLength = 3;
	private const float StrikeAtFraction = 0.4f;

	private float _gravity;
	private float _coyoteTimer;

	private int _facing = 1;

	// Combo state
	private int _comboStep;
	private bool _attacking;
	private float _attackTimer;
	private bool _strikeDone;
	private bool _comboQueued;

	// Health state
	private Health _health;
	private float _iframes;
	private float _flashTimer;
	private Vector2 _spawnPoint;
	private bool _dead;

	// Nodes
	private ColorRect _body;
	private Area2D _hitbox;
	private Label _hudLabel;

	public override void _Ready()
	{
		_gravity = ProjectSettings.GetSetting( "physics/2d/default_gravity" ).AsSingle();
		_spawnPoint = GlobalPosition;

		_health = GetNode<Health>( "Health" );
		_body = GetNode<ColorRect>( "Body" );
		_hitbox = GetNode<Area2D>( "Hitbox" );

		_hudLabel = GetTree().GetFirstNodeInGroup( "hud_label" ) as Label;
		_health.Changed += OnHealthChanged;
		RefreshHud();
	}

	public override void _PhysicsProcess( double delta )
	{
		var dt = (float)delta;

		_timers -= dt;
		_iframes -= dt;
		_flashTimer -= dt;

		if ( _flashTimer <= 0 && !_dead )
			Modulate = Colors.White;

		if ( _dead )
			return;

		var velocity = Velocity;

		// Gravity + coyote time
		if ( !IsOnFloor() )
		{
			velocity.Y += _gravity * dt;
			_coyoteTimer -= dt;
		}
		else
		{
			_coyoteTimer = CoyoteTime;
		}

		if ( Input.IsActionJustPressed( "jump" ) && _coyoteTimer > 0f )
		{
			velocity.Y = JumpVelocity;
			_coyoteTimer = 0f;
		}

		// Horizontal movement (attack slows you down a bit)
		var dir = Input.GetAxis( "move_left", "move_right" );
		var speedMul = _attacking ? 0.35f : 1f;

		if ( Mathf.Abs( dir ) > 0.15f )
		{
			_facing = dir > 0 ? 1 : -1;
			velocity.X = Mathf.MoveToward( velocity.X, dir * Speed * speedMul, Acceleration * dt );
		}
		else
		{
			velocity.X = Mathf.MoveToward( velocity.X, 0f, Friction * dt );
		}

		FaceDirection();

		Velocity = velocity;
		MoveAndSlide();

		HandleAttack( dt );
		HandleStubs();
	}

	private float _timers;

	private void FaceDirection()
	{
		_body.Scale = new Vector2( _facing, 1 );
		_body.Position = new Vector2( _body.Position.X, _body.Position.Y );
		_hitbox.Position = new Vector2( Mathf.Abs( _hitbox.Position.X ) * _facing, _hitbox.Position.Y );
		_hitbox.Rotation = 0;
	}

	// ---------------- Combat ----------------

	private void HandleAttack( float dt )
	{
		if ( Input.IsActionJustPressed( "attack" ) )
		{
			if ( !_attacking )
			{
				StartAttack( 1 );
			}
			else if ( _comboStep < ComboLength && _attackTimer < AttackDuration( _comboStep ) * 0.5f )
			{
				_comboQueued = true;
			}
		}

		if ( !_attacking )
			return;

		_attackTimer -= dt;

		if ( !_strikeDone && _attackTimer <= AttackDuration( _comboStep ) * (1f - StrikeAtFraction) )
		{
			_strikeDone = true;
			Strike();
		}

		if ( _attackTimer <= 0f )
		{
			_attacking = false;

			if ( _comboQueued )
			{
				_comboQueued = false;
				StartAttack( _comboStep + 1 );
			}
			else
			{
				_comboStep = 0;
			}
		}
	}

	private float AttackDuration( int step ) => step == ComboLength ? 0.38f : 0.24f;

	private float AttackDamage( int step ) => step switch
	{
		1 => ComboDamage1,
		2 => ComboDamage2,
		_ => LauncherDamage,
	};

	private void StartAttack( int step )
	{
		_comboStep = step;
		_attacking = true;
		_strikeDone = false;
		_attackTimer = AttackDuration( step );

		// Small lunge forward on each swing.
		Velocity = new Vector2( Velocity.X + _facing * 60f, Velocity.Y );
	}

	private void Strike()
	{
		var hits = 0;

		foreach ( var body in _hitbox.GetOverlappingBodies() )
		{
			if ( body is not Headcrab crab )
				continue;

			var launch = _comboStep == ComboLength
				? new Vector2( _facing * 380f, -420f )
				: new Vector2( _facing * 220f, -60f );

			crab.OnHit( AttackDamage( _comboStep ), launch );
			hits++;
		}

		GD.Print( $"NewReborn2D: swing {_comboStep} hit {hits} target(s)" );
	}

	// ---------------- Damage ----------------

	public void TakeDamage( float amount, Vector2 knockback )
	{
		if ( _dead || _iframes > 0f )
			return;

		_iframes = IFrameSeconds;
		_health.TakeDamage( amount );

		Velocity += knockback;
		_flashTimer = 0.18f;
		Modulate = new Color( 1f, 0.35f, 0.35f );

		GD.Print( $"NewReborn2D: player took {amount} damage ({_health.Current}/{_health.MaxHealth})" );

		if ( _health.Dead )
			Die();
	}

	private async void Die()
	{
		_dead = true;
		Modulate = Colors.White;
		_body.Color = new Color( 0.35f, 0.2f, 0.2f );
		GD.Print( "NewReborn2D: player died - respawning" );

		await ToSignal( GetTree().CreateTimer( 1.2 ), SceneTreeTimer.SignalName.Timeout );

		GlobalPosition = _spawnPoint;
		Velocity = Vector2.Zero;
		_health.Reset();
		_body.Color = new Color( 0.28f, 0.55f, 0.85f );
		_iframes = 1.5f;
		_dead = false;
		RefreshHud();
	}

	private void OnHealthChanged( float before, float after )
	{
		RefreshHud();
	}

	private void RefreshHud()
	{
		if ( _hudLabel is not null )
			_hudLabel.Text = $"HP: {_health.Current:0}/{_health.MaxHealth:0}";
	}

	// ---------------- Stubs for M2/M3 ----------------

	private void HandleStubs()
	{
		if ( Input.IsActionJustPressed( "interact" ) )
			GD.Print( "NewReborn2D: interact (M2 stub)" );

		if ( Input.IsActionJustPressed( "shard_switch" ) )
			GD.Print( "NewReborn2D: shard switch (M2 stub)" );
	}
}
