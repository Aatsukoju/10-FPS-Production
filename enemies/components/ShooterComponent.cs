using Godot;
public partial class ShooterComponent : Node2D
{
    [Export] public PackedScene ProjectileScene { get; set; }
   [Export] public float FireRate {get;set;}=0.5f;
   private float _fireCooldownTimer=0f;
   private bool _isTelegraphing = false;
   private Sprite2D _sprite;

   public override void _Ready()
   {
        _sprite = GetParent().GetNode<Sprite2D>("Sprite2D");
        _fireCooldownTimer = 1f / FireRate; 
   }
   [Export] public float TelegraphDuration {get;set;}=0.5f;
   [Export] public Color TelegraphColor {get;set;}=Colors.Red;
   
   public override void _PhysicsProcess(double delta)
   {
        float dt=(float) delta;
        _fireCooldownTimer -= dt;
        if(!_isTelegraphing && _fireCooldownTimer <= TelegraphDuration){
            _isTelegraphing=true;
            _sprite.SelfModulate=TelegraphColor;
        }
        if(_fireCooldownTimer <= 0f){
            Shoot();
            _fireCooldownTimer = 1f/FireRate;
            _isTelegraphing=false;
            _sprite.SelfModulate=Colors.White;
        }
   }
   private void Shoot()
    {
    
        var player=GetTree().GetFirstNodeInGroup("player") as Node2D;
        if(player==null)
            return;
        var projectile = ProjectileScene.Instantiate<StateProjectile>();
        Vector2 direction = (player.GlobalPosition - GlobalPosition).Normalized();
        projectile.Direction=direction;
        GetTree().CurrentScene.AddChild(projectile);
        projectile.GlobalPosition=GlobalPosition;
    }
}