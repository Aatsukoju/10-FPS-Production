using Godot;
public partial class StateProjectile : Area2D
{
    [Export] public float Speed { get; set; } = 50f;
    [Export] public float Lifetime { get; set; } = 5f;
    [Export] public Vector2 Direction { get; set; }= Vector2.Right;
    [Export] public int Damage { get; set; } = 1;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }
    public override void _PhysicsProcess(double delta){
       float dt=(float) delta;
       Lifetime -= dt;
        if(Lifetime <= 0){
            QueueFree();
            return;
        }
        Position += Direction * Speed * dt;
    }
    private void OnBodyEntered(Node body)
    {
        if (body is IHittable hittable)
        {
            hittable.TakeHit(Damage, Direction);
        }
        QueueFree();
    }
}