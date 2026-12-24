using Godot;

public partial class MeleeComponent : Node2D
{
   private enum State { Idle, Chase, Telegraph, Attack, Recover }

[Export] public float AttackRange { get; set; } = 130f;
[Export] public float TelegraphDuration { get; set; } = 0.4f;
[Export] public float RecoverDuration { get; set; } = 0.8f;
[Export] public Color TelegraphColor { get; set; } = Colors.Red;
private float _timer;
    [Export] public float DetectRange{get; set;}=400f;
    State _state=State.Idle;
    private Enemy _enemy;
    private Sprite2D _sprite;
    public override void _Ready()
    {
        _enemy=GetParent<Enemy>();
        _sprite=_enemy.GetNode<Sprite2D>("Sprite2D");
    }
    private void ChangeState(State next, float duration = 0f)
{
    _state = next;
    _timer = duration;
    _sprite.SelfModulate = next == State.Telegraph ? TelegraphColor : Colors.White;
}
    public override void _PhysicsProcess(double delta)
    {
        _timer-=(float) delta;
        var player =GetTree().GetFirstNodeInGroup("player") as Node2D;
        if (player==null)return;
        Vector2 toPlayer=player.GlobalPosition-GlobalPosition;
        switch (_state)
        {
            case State.Idle:
            _enemy.DesiredVelocity=Vector2.Zero;
            if(toPlayer.Length()<DetectRange)
            ChangeState(State.Chase);
            break;
            case State.Chase:
            _enemy.DesiredVelocity=toPlayer.Normalized()*_enemy.Data.MoveSpeed;
            if(toPlayer.Length()<AttackRange)
            ChangeState(State.Telegraph,TelegraphDuration);            
            break;
            case State.Telegraph:
            _enemy.DesiredVelocity=Vector2.Zero;
            if(_timer<=0)
            ChangeState(State.Attack);
            break;
            case State.Attack:
            if(toPlayer.Length()<AttackRange && player is IHittable hittable)
            hittable.TakeHit(_enemy.Data.ContactDamage,toPlayer.Normalized());
            ChangeState(State.Recover,RecoverDuration);
            break;
            case State.Recover:
            if(_timer<=0)
            ChangeState(State.Chase);
            break;
        }
    }

}