using Godot;
public partial class ShooterComponent : Node2D
{
    [Export] public PackedScene ProjectileScene { get; set; }
   [Export] public float FireRate {get;set;}=0.5f;
   private float _fireCooldownTimer=0f;
   public override void _PhysicsProcess(double delta)
   {
        float dt=(float) delta;
        _fireCooldownTimer -= dt;
        if(_fireCooldownTimer <= 0f){
            Shoot();
            _fireCooldownTimer = 1f/FireRate;
        }
   }
   private void Shoot()
    {
        var projectile = ProjectileScene.Instantiate<StateProjectile>();
        GetTree().CurrentScene.AddChild(projectile);
        projectile.GlobalPosition=GlobalPosition;
    }
}