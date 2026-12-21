using Godot;

public partial class StateTint: CanvasModulate
{
    [Export] public Color[] StateColors = {Colors.White, new Color(0.6f,0.7f,1f)};
    public override void _Ready()
    {
        StateManager.Instance.StateChanged += OnStateChanged;
        ApplyState(StateManager.Instance.CurrentState);
    }
    private void OnStateChanged(int newState)
    {
        ApplyState(newState);
    }
    private void ApplyState(int currentState)
    {
        if (currentState >= 0 && currentState < StateColors.Length)
        {
            Color = StateColors[currentState];
        }else
        {
            GD.PrintErr($"StateTint: Invalid state index {currentState}. StateColors array length is {StateColors.Length}.");
        }
    }
    public override void _ExitTree()
    {
        StateManager.Instance.StateChanged -= OnStateChanged;
    }
}