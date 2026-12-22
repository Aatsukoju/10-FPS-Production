using Godot;

// Базовий клас для всіх ворогів. Тут лише СПІЛЬНЕ ядро:
// HP, отримання шкоди, смерть, реакція на зміну стану.
// Особливості (щит, стрільба...) будуть окремими вузлами-компонентами з IHitModifier.
public partial class Enemy : CharacterBody2D, IHittable
{
	[Signal] public delegate void DiedEventHandler();
	[Signal] public delegate void HealthChangedEventHandler(int current, int max);

	[Export] public EnemyData Data { get; set; }

	// protected — як у Java: видно в підкласах.
	protected int _health;
	protected Sprite2D _sprite;
	protected Vector2 _baseScale;

	public override void _Ready()
	{
		// TODO: _health = максимум з Data
        _health = Data.MaxHealth;
		// TODO: знайти _sprite (див. Dummy.cs)
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _baseScale = _sprite.Scale;
		// TODO: підписатися на сигнал: StateManager.Instance.StateChanged += OnStateChanged;
        StateManager.Instance.StateChanged += OnStateChanged;
	}

	public override void _ExitTree()
	{
		// TODO: відписатися від сигналу (-=), інакше autoload триматиме посилання на мертвого ворога
        StateManager.Instance.StateChanged -= OnStateChanged;
	}

	public override void _PhysicsProcess(double delta)
	{
		// TODO: тертя + MoveAndSlide (як у Dummy)
        Velocity = Velocity.MoveToward(Vector2.Zero, Data.Friction * (float)delta);
        MoveAndSlide();
	}

	public virtual void TakeHit(int damage, Vector2 knockback)
	{
		// TODO 1: множник із Data.DamageTakenByState[поточний стан]
		// TODO 2: (пізніше) пропустити damage через усі дочірні IHitModifier
		// TODO 3: відняти HP, EmitSignal(SignalName.HealthChanged, ...)
		// TODO 4: відкидання + спалах (див. Dummy)
		// TODO 5: якщо HP <= 0 → Die()
        if(_health<=0) return; // якщо ворог уже мертвий, не обробляємо удари
        int state = StateManager.Instance.CurrentState;
        float[] multipliers = Data.DamageTakenByState;
        float multiplier = state < multipliers.Length ? multipliers[state] : 1f; // немає запису для стану = звичайна шкода
           foreach(Node child in GetChildren())
        {
            if(child is IHitModifier modifier)
            {
                damage = modifier.ModifyHit(damage, state);
            }
        }
        int adjustedDamage = Mathf.RoundToInt(damage * multiplier);
        bool blocked = adjustedDamage  <= 0;
        Color flashColor = blocked ? Data.BlockedFlashColor : Data.HitFlashColor;
        _health -= adjustedDamage;
		if(!blocked)
        EmitSignal(SignalName.HealthChanged, _health, Data.MaxHealth);
		Velocity += blocked ? Vector2.Zero : knockback * Data.KnockbackForce;
		_sprite.Modulate = flashColor;
		Tween tween = CreateTween();
		tween.TweenProperty(_sprite, "modulate", Colors.White, Data.FlashDuration);
        if(_health <= 0)
        {
            Die();
        }
	}

	protected virtual void Die()
	{
        EmitSignal(SignalName.Died);
        QueueFree();
	}

	// virtual → підкласи (Перевертень) зроблять override і змінять поведінку.
	protected virtual void OnStateChanged(int newState)
	{
		// TODO: короткий «здриг», щоб гравець бачив, що ворог відреагував
        Tween tween = CreateTween();
        // Кроки одного tween ідуть по черзі: сплющити, потім повернути.
        tween.TweenProperty(_sprite, "scale", _baseScale * new Vector2(1.2f, 0.8f), Data.FlinchDuration / 2);
        tween.TweenProperty(_sprite, "scale", _baseScale, Data.FlinchDuration / 2);
	}
}
