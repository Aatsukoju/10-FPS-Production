
using Godot;
public partial class HealthBar : Node2D
{
    private ProgressBar _bar;
    public override void _Ready()
    {
        _bar= GetNode<ProgressBar>("ProgressBar");
        Visible=false;
        Enemy enemy=GetParent<Enemy>();
        enemy.HealthChanged+=OnHealthChanged;
    }
    private void OnHealthChanged(int current,int max)
    {
      Visible=true;
     _bar.MaxValue=max;
     _bar.Value=current;

    }
}