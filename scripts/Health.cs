using System;
using Godot;

namespace NewReborn2D;

/// <summary>
/// Generic health component. Attach as a child node to any body
/// (player, enemy). Emits Changed/Died events.
/// </summary>
public partial class Health : Node
{
	[Export] public float MaxHealth = 100f;

	public float Current { get; private set; }
	public bool Dead => Current <= 0;

	public event Action<float, float> Changed; // (before, after)
	public event Action Died;

	public override void _Ready()
	{
		Current = MaxHealth;
	}

	public void TakeDamage( float amount )
	{
		if ( Dead || amount <= 0 )
			return;

		var before = Current;
		Current = Math.Max( 0f, Current - amount );
		Changed?.Invoke( before, Current );

		if ( Current <= 0 )
			Died?.Invoke();
	}

	/// <summary>Restore to full (respawn / checkpoint).</summary>
	public void Reset()
	{
		var before = Current;
		Current = MaxHealth;
		Changed?.Invoke( before, Current );
	}
}
