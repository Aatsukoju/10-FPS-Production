
using Godot;
public partial class ShieldBar : Node2D
{
    // Індекс = стан, у якому щит збивається. Ті самі кольори, що в замаху Стрільця.
    [Export] public Color[] StateColors { get; set; } = { Colors.Red, Colors.Cyan };
    private ProgressBar _bar;
    public override void _Ready()
    {
        _bar= GetNode<ProgressBar>("ProgressBar");
        var shield=GetParent().GetNode<ShieldComponent>("ShieldComponent");
        _bar.MaxValue=shield.MaxShield;
        _bar.Value=shield.MaxShield;
        _bar.SelfModulate=StateColors[shield.BreakState];
        shield.ShieldChanged+=OnShieldChanged;
    }
    private void OnShieldChanged(int current,int max)
    {
      
     _bar.MaxValue=max;
     _bar.Value=current;
     if(current<=0)
     Visible=false;
    }
}