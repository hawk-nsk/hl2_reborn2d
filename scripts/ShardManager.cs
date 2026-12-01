using Godot;

/// <summary>
/// Switches between reality shards A (ruined) and B (intact): toggles
/// visibility and colliders of each shard subtree, flashes the screen
/// and shakes the camera (Titanfall-2-style layer swap).
/// </summary>
public partial class ShardManager : Node
{
	[Export] public NodePath ShardAPath;
	[Export] public NodePath ShardBPath;
	[Export] public NodePath BackgroundPath;
	[Export] public NodePath FlashRectPath;
	[Export] public float FlashDuration = 0.25f;

	private Node2D _shardA;
	private Node2D _shardB;
	private ColorRect _background;
	private ColorRect _flash;
	private Camera2D _camera;

	private string _active = "A";
	private float _flashTimer;
	private float _shakeTimer;

	private static readonly Color BgA = new( 0.09f, 0.10f, 0.13f );
	private static readonly Color BgB = new( 0.08f, 0.14f, 0.12f );
	private static readonly Color FlashColor = new( 0.35f, 0.9f, 1.0f );

	public string ActiveShard => _active;

	public override void _Ready()
	{
		_shardA = GetNodeOrNull<Node2D>( ShardAPath );
		_shardB = GetNodeOrNull<Node2D>( ShardBPath );
		_background = GetNodeOrNull<ColorRect>( BackgroundPath );
		_flash = GetNodeOrNull<ColorRect>( FlashRectPath );

		if ( _shardA is null || _shardB is null || _background is null || _flash is null )
		{
			GD.PushError( "NewReborn2D: ShardManager is missing node references - check exported NodePaths!" );
			return;
		}

		if ( GetTree().GetFirstNodeInGroup( "player" ) is Node2D player )
			_camera = player.GetNodeOrNull<Camera2D>( "Camera2D" );

		ApplyShard();
	}

	public override void _Process( double delta )
	{
		var dt = (float)delta;

		if ( Input.IsActionJustPressed( "shard_switch" ) )
			Switch();

		// Flash fade
		if ( _flashTimer > 0f )
		{
			_flashTimer -= dt;
			var alpha = Mathf.Clamp( _flashTimer / FlashDuration, 0f, 1f );
			_flash.Color = new Color( FlashColor, 0.55f * alpha );
		}

		// Camera shake
		if ( _camera is not null && _shakeTimer > 0f )
		{
			_shakeTimer -= dt;
			_camera.Offset = new Vector2( GD.Randf() - 0.5f, GD.Randf() - 0.5f ) * 14f;

			if ( _shakeTimer <= 0f )
				_camera.Offset = Vector2.Zero;
		}
	}

	public void Switch()
	{
		_active = _active == "A" ? "B" : "A";
		ApplyShard();

		_flashTimer = FlashDuration;
		_shakeTimer = 0.22f;

		GD.Print( $"NewReborn2D: reality shard switched to '{_active}'" );
	}

	private void ApplyShard()
	{
		var active = _active == "A" ? _shardA : _shardB;
		var inactive = _active == "A" ? _shardB : _shardA;

		active.Visible = true;
		inactive.Visible = false;

		SetColliders( active, false );
		SetColliders( inactive, true );

		_background.Color = _active == "A" ? BgA : BgB;
	}

	/// <summary>Recursively (de)activate all collision shapes under a shard.</summary>
	private static void SetColliders( Node root, bool disabled )
	{
		foreach ( var child in root.GetChildren() )
		{
			if ( child is CollisionShape2D shape )
				shape.SetDeferred( CollisionShape2D.PropertyName.Disabled, disabled );

			SetColliders( child, disabled );
		}
	}
}
