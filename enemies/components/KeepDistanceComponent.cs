using Godot;

// Тримає ворога на відстані від героя: підходить, якщо далеко, і відступає, якщо близько.
public partial class KeepDistanceComponent : Node2D
{
    [Export] public float MinDistance { get; set; } = 110f; // ближче — відступати
    [Export] public float MaxDistance { get; set; } = 180f; // далі — підходити
    [Export] public float DetectRange { get; set; } = 300f; // ще далі — героя не видно

    private Enemy _enemy;

    public override void _Ready()
    {
        // TODO 1: знайди _enemy (див. MeleeComponent)
        _enemy=GetParent<Enemy>();
    }

    public override void _PhysicsProcess(double delta)
    {
        // TODO 2: знайди героя, якщо його немає — return (див. MeleeComponent)
        var player =GetTree().GetFirstNodeInGroup("player") as Node2D;
        if (player==null)return;
        // TODO 3: порахуй toPlayer, distance (довжина) і direction (напрямок довжиною 1)
        Vector2 toPlayer=player.GlobalPosition-GlobalPosition;
        float distance= toPlayer.Length();
        Vector2 direction=toPlayer.Normalized();
        if(distance>DetectRange)
        _enemy.DesiredVelocity=Vector2.Zero;
        else if(distance>MaxDistance)
        _enemy.DesiredVelocity=direction*_enemy.Data.MoveSpeed;
        else if(distance<MinDistance)
        _enemy.DesiredVelocity=-direction*_enemy.Data.MoveSpeed;
        else
        _enemy.DesiredVelocity=Vector2.Zero;

        // TODO 4: вибери _enemy.DesiredVelocity через if / else if / else:
        //   далі за DetectRange   → стояти
        //   далі за MaxDistance   → до героя
        //   ближче за MinDistance → від героя
        //   інакше                → стояти
        // Швидкість: _enemy.Data.MoveSpeed
    }
}
