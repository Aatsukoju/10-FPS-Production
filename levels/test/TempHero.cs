namespace METANOIA.levels.test;

using Godot;

public partial class TempHero : CharacterBody2D
{
    [Export] public float Speed { get; set; } = 90f;

    public override void _Ready()
    {
        MotionMode = MotionModeEnum.Floating;
        AddToGroup("player");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 dir = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
        Velocity = dir * Speed;
        MoveAndSlide();
    }
}