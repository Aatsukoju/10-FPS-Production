using Godot;
using System;

public partial class Player : CharacterBody2D, IHittable
{
	[Export] public float Speed = 300.0f;
	[Export] public float Acceleration = 1500.0f;
	[Export] public float Friction = 1500.0f;
	[Export] public float DashSpeed = 700.0f;
	[Export] public float DashDuration = 0.2f;
	[Export] public float DashCooldown = 0.5f;
	private bool _isDashing = false;
	private float _dashTimer = 0.0f;
	private float _dashCooldownTimer = 0.0f;
	private Vector2 _lastDirection = Vector2.Up;
	private Vector2 _inputDirection = Vector2.Zero;
	private Node2D _attackPivot;
	private Area2D _hitbox;
	private CollisionShape2D _attackShape;
	[Export] public float AttackDuration = 0.15f;
	[Export] public float AttackCooldown = 0.3f;
	private bool _isAttacking = false;
	private float _attackTimer = 0.0f;
	private float _attackCooldownTimer = 0.0f;
	[Export] public float AttackLungeSpeed = 150.0f;
	[Export] public float HitstopDuration = 0.05f;
	[Export] public float ShakeStrength = 2.0f;
	[Export] public float ShakeDuration = 0.2f;
	private CameraShake _cameraShake;
	private Vector2 _attackDirection = Vector2.Zero;
	[Export] public float InputBufferTime = 0.15f;
	private float _attackBufferTimer = 0;
	private float _dashBufferTimer = 0;
	[Signal] public delegate void HealthChangedEventHandler(int current, int max);
	[Export] public int MaxHealth = 5;
	[Export] public float HurtInvulnerabilityDuration = 0.8f;
	[Export] public float HurtKnockbackForce = 200.0f;
	private int _currentHealth;
	private float _invulnerabilityTimer = 0.0f;
	private Sprite2D _sprite;
	public override void _Ready()
	{
		_currentHealth = MaxHealth;
		_sprite = GetNode<Sprite2D>("Sprite2D");
		_cameraShake = GetNode<CameraShake>("Camera2D");
		_attackPivot = GetNode<Node2D>("AttackPivot");
		_hitbox = _attackPivot.GetNode<Area2D>("Hitbox");
		_attackShape = _hitbox.GetNode<CollisionShape2D>("CollisionShape2D");
		_hitbox.BodyEntered += OnHitboxBodyEntered;
		StateManager.Instance.StateChanged += OnStateChanged;
	}


	public override void _PhysicsProcess(double delta)
	{
		float deltaTime = (float)delta;
		UpdateDirection();
		HandleDash(deltaTime);
		HandleMovement(deltaTime);
		HandleAttack(deltaTime);
		HandleStateChange();
		HandleInvulnerability(deltaTime);
		MoveAndSlide();
	}

	private void UpdateDirection()
	{
		_inputDirection = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		if (_inputDirection != Vector2.Zero)
		{
			_lastDirection = _inputDirection;
		}
	}

	private void HandleDash(float deltaTime)
	{
		_dashCooldownTimer -= deltaTime;
		if (Input.IsActionJustPressed("dash"))
			_dashBufferTimer = InputBufferTime;
		else
			_dashBufferTimer -= deltaTime;
		if (_dashBufferTimer > 0 && _dashCooldownTimer <= 0.0f && !_isDashing)
		{
			_dashBufferTimer = 0;
			if (_isAttacking)
				EndAttack();
			_isDashing = true;
			_dashTimer = DashDuration;
			_dashCooldownTimer = DashCooldown;
			Velocity = _lastDirection * DashSpeed;
		}
		if (_isDashing)
		{
			_dashTimer -= deltaTime;
			if (_dashTimer <= 0.0f)
			{
				_isDashing = false;
			}
		}
	}

	private void HandleMovement(float deltaTime)
	{
		if (_isDashing || _isAttacking) return;

		if (_inputDirection != Vector2.Zero)
		{
			Velocity = Velocity.MoveToward(_inputDirection * Speed, Acceleration * deltaTime);
		}
		else
		{
			Velocity = Velocity.MoveToward(Vector2.Zero, Friction * deltaTime);
		}
	}

	private void HandleAttack(float deltaTime)
	{
		_attackCooldownTimer -= deltaTime;
		if (Input.IsActionJustPressed("attack"))
			_attackBufferTimer = InputBufferTime;
		else
			_attackBufferTimer -= deltaTime;
		if (_attackBufferTimer > 0 && !_isAttacking && _attackCooldownTimer <= 0.0f && !_isDashing)
		{
			_attackBufferTimer = 0;
			_attackDirection = _lastDirection;
			Velocity = _attackDirection * AttackLungeSpeed;
			_attackPivot.Rotation = _attackDirection.Angle();
			_isAttacking = true;
			_attackTimer = AttackDuration;
			_attackCooldownTimer = AttackCooldown;
			_attackShape.Disabled = false;
			GD.Print("Attack started!");
		}
		if (_isAttacking)
		{
			_attackTimer -= deltaTime;
			Velocity = Velocity.MoveToward(Vector2.Zero, Friction * deltaTime);
			if (_attackTimer <= 0.0f)
				EndAttack();
		}
	}
	private void EndAttack()
	{
		_isAttacking = false;
		_attackShape.Disabled = true;
		GD.Print("Attack ended!");
	}
	private void OnHitboxBodyEntered(Node2D body)
	{
		if (_isAttacking)
		{
			if (body is IHittable hittable)
			{
				hittable.TakeHit(1, _attackDirection);
				Hitstop();
				GD.Print("Hit " + body.Name);
			}
		}
	}
	private async void Hitstop()
	{
		Engine.TimeScale = 0.0;
		SceneTreeTimer timer = GetTree().CreateTimer(HitstopDuration, true, false, true);
		_cameraShake.Shake(duration: ShakeDuration, strength: ShakeStrength);
		await ToSignal(timer, SceneTreeTimer.SignalName.Timeout);

		Engine.TimeScale = 1.0;
	}
	private void HandleStateChange()
	{
		if (Input.IsActionJustPressed("change_state"))
		{
			StateManager.Instance.TrySwitch();
		}
	}
	private void OnStateChanged(int newState)
	{
		GD.Print($"State changed to: {newState}");
	}
	public override void _ExitTree()
	{
		StateManager.Instance.StateChanged -= OnStateChanged;
	}
	public void TakeHit(int damage, Vector2 direction)
	{
		if (_invulnerabilityTimer > 0)
			return;
		_invulnerabilityTimer = HurtInvulnerabilityDuration;
		_currentHealth -= damage;
		Velocity = direction.Normalized() * HurtKnockbackForce;
		EmitSignal(SignalName.HealthChanged, _currentHealth, MaxHealth);
		if (_currentHealth <= 0)
			Die();
	}
	private void Die()
	{
		GD.Print("Player has died.");
		GetTree().CallDeferred(SceneTree.MethodName.ReloadCurrentScene); 
		// Implement death logic here (e.g., respawn, game over screen)
	}
	private void HandleInvulnerability(float deltaTime)
	{
		if (_invulnerabilityTimer > 0)
		{
			_invulnerabilityTimer -= deltaTime;
			_sprite.Visible = Mathf.PosMod(_invulnerabilityTimer, 0.1f) > 0.05f; // Flicker effect
		}
		else
		{
			_sprite.Visible = true;
		}
	}
}