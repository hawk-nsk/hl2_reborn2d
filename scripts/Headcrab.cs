using Godot;

namespace NewReborn2D;

/// <summary>
/// 2D headcrab: hops toward the player, bites on contact. Beat-'em-up
/// cannon fodder - juggleable with the player's launcher.
/// </summary>
public partial class Headcrab : CharacterBody2D
{
	[Export] public float HopSpeed = 190f;
	[Export] public float HopUp = -320f;
	[Export] public float HopInterval = 0.85f;
	[Export] public float NoticeRange = 420f;
	[Export] public float BiteRange = 34f;
	[Export] public float BiteDamage = 8f;
	[Export] public float BiteCooldown = 1.1f;

	private float _gravity;
	private float _hopCd;
	private float _biteCd;
	private float _flashTimer;
	private Health _health;
	private ColorRect _visual;

	public override void _Ready()
	{
		_gravity = ProjectSettings.GetSetting( "physics/2d/default_gravity" ).AsSingle();
		_health = GetNode<Health>( "Health" );
		_visual = GetNode<ColorRect>( "Visual" );
	}

	public override void _PhysicsProcess( double delta )
	{
		var dt = (float)delta;
		_hopCd -= dt;
		_biteCd -= dt;
		_flashTimer -= dt;

		if ( _flashTimer <= 0 )
			Modulate = Colors.White;

		var velocity = Velocity;

		if ( !IsOnFloor() )
			velocity.Y += _gravity * dt;

		var player = GetTree().GetFirstNodeInGroup( "player" ) as Player;

		if ( player is not null && !_health.Dead )
		{
			var to = player.GlobalPosition - GlobalPosition;
			var dist = to.Length();

			if ( dist < BiteRange )
			{
				if ( _biteCd <= 0 )
				{
					_biteCd = BiteCooldown;
					player.TakeDamage( BiteDamage, -to.Normalized() * 240f + Vector2.Up * 120f );

					// Hop back after biting.
					velocity = -to.Normalized() * HopSpeed * 0.7f + Vector2.Up * 200f;
				}
			}
			else if ( dist < NoticeRange && IsOnFloor() && _hopCd <= 0 )
			{
				_hopCd = HopInterval;
				velocity = new Vector2( Mathf.Sign( to.X ) * HopSpeed, HopUp );
			}
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	/// <summary>Called by the player's attack hitbox.</summary>
	public void OnHit( float damage, Vector2 launch )
	{
		if ( _health.Dead )
			return;

		_health.TakeDamage( damage );
		Velocity += launch;
		_flashTimer = 0.15f;
		Modulate = new Color( 1f, 0.3f, 0.3f );

		GD.Print( $"NewReborn2D: headcrab took {damage} ({_health.Current}/{_health.MaxHealth})" );

		if ( _health.Dead )
		{
			GD.Print( "NewReborn2D: headcrab died" );
			QueueFree();
		}
	}
}
