using Godot;

public partial class ShooterComponent : Node2D
{
    [Export] public PackedScene ProjectileScene { get; set; }
    [Export] public float FireRate { get; set; } = 0.5f; // пострілів за секунду
    [Export] public float TelegraphDuration { get; set; } = 0.5f;
    [Export] public Color[] TelegraphColors { get; set; } = { Colors.Red, Colors.Cyan }; // індекс = стан
    [Export] public int AllStatesShotEvery { get; set; } = 5; // кожен N-й постріл б'є в усіх станах, 0 = ніколи
    [Export] public Color AllStatesTelegraphColor { get; set; } = Colors.Yellow;

    private Sprite2D _sprite;
    private float _fireCooldownTimer;
    private bool _isTelegraphing = false;
    private int _nextState = 0;
    private int _shotNumber = 1; // номер наступного пострілу

    private bool IsAllStatesShot => AllStatesShotEvery > 0 && _shotNumber % AllStatesShotEvery == 0;

    public override void _Ready()
    {
        _sprite = GetParent().GetNode<Sprite2D>("Sprite2D");
        _fireCooldownTimer = 1f / FireRate;
    }

    public override void _PhysicsProcess(double delta)
    {
        _fireCooldownTimer -= (float)delta;

        if (!_isTelegraphing && _fireCooldownTimer <= TelegraphDuration)
            StartTelegraph();

        if (_fireCooldownTimer <= 0f)
        {
            Shoot();
            EndTelegraph();
            _fireCooldownTimer = 1f / FireRate;
        }
    }

    private void StartTelegraph()
    {
        _isTelegraphing = true;
        _sprite.SelfModulate = IsAllStatesShot ? AllStatesTelegraphColor : TelegraphColors[_nextState];
    }

    private void EndTelegraph()
    {
        _isTelegraphing = false;
        _sprite.SelfModulate = Colors.White;
    }

    private void Shoot()
    {
        var player = GetTree().GetFirstNodeInGroup("player") as Node2D;
        if (player == null) return;

        var projectile = ProjectileScene.Instantiate<StateProjectile>();
        projectile.Direction = (player.GlobalPosition - GlobalPosition).Normalized();

        if (IsAllStatesShot)
        {
            projectile.SetActiveInAllStates();
        }
        else
        {
            projectile.SetState(_nextState);
            _nextState = (_nextState + 1) % StateManager.Instance.StateCount;
        }

        GetTree().CurrentScene.AddChild(projectile);
        projectile.GlobalPosition = GlobalPosition;
        _shotNumber++;
    }
}
