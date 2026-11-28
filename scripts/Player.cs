using Godot;

namespace NewReborn2D;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed = 320.0f;
	[Export] public float JumpVelocity = -480.0f;
	[Export] public float Acceleration = 2200.0f;
	[Export] public float Friction = 2600.0f;
	[Export] public float CoyoteTime = 0.1f;

	private float _gravity;
	private float _coyoteTimer;

	public override void _Ready()
	{
		_gravity = ProjectSettings.GetSetting( "physics/2d/default_gravity" ).AsSingle();
	}

	public override void _PhysicsProcess( double delta )
	{
		var dt = (float)delta;
		var velocity = Velocity;

		// Gravity + coyote time (forgiving jumps, Battletoads style)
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

		// Horizontal movement
		var dir = Input.GetAxis( "move_left", "move_right" );
		if ( Mathf.Abs( dir ) > 0.15f )
		{
			velocity.X = Mathf.MoveToward( velocity.X, dir * Speed, Acceleration * dt );
		}
		else
		{
			velocity.X = Mathf.MoveToward( velocity.X, 0f, Friction * dt );
		}

		Velocity = velocity;
		MoveAndSlide();

		// Stubs for the next milestones
		if ( Input.IsActionJustPressed( "attack" ) )
			GD.Print( "NewReborn2D: attack (M1 stub)" );

		if ( Input.IsActionJustPressed( "interact" ) )
			GD.Print( "NewReborn2D: interact (M1 stub)" );

		if ( Input.IsActionJustPressed( "shard_switch" ) )
			GD.Print( "NewReborn2D: shard switch (M2 stub)" );
	}
}
