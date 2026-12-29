using Godot;
public partial class StateProjectile : Area2D
{
    [Export] public float Speed { get; set; } = 100f;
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
    // Викликати до AddChild: StateObject застосовує стан у своєму _Ready.
    public void SetState(int state)
    {
        SetActiveStates(new[] { state });
    }
    // Небезпечний в усіх станах: перемикання не рятує, лише деш або укриття.
    public void SetActiveInAllStates()
    {
        var all = new int[StateManager.Instance.StateCount];
        for (int i = 0; i < all.Length; i++)
            all[i] = i;
        SetActiveStates(all);
    }
    private void SetActiveStates(int[] states)
    {
        GetNode<StateObject>("StateObject").ActiveInStates = states;
    }
}
