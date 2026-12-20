using Godot;
public partial class StateObject : Node
{
    [Export] public int[] ActiveInStates = { 0 };
    private Node _parentNode;
    private CollisionObject2D _body;
    private uint _savedLayer;
    private uint _savedMask;
    public override void _Ready()
    {
        _parentNode = GetParent();
        _body = _parentNode as CollisionObject2D;
        if (_body != null)
        {
            _savedLayer = _body.CollisionLayer;
            _savedMask = _body.CollisionMask;
        }
        StateManager.Instance.StateChanged += OnStateChanged;
        ApplyState(StateManager.Instance.CurrentState);
    }
    private void OnStateChanged(int newState)
    {
        ApplyState(newState);
    }
    private void ApplyState(int currentState)
    {
        bool isActive = false;
        foreach (int state in ActiveInStates)
        {
            if (state == currentState)
            {
                isActive = true;
                break;
            }
        }
        if (_parentNode is CanvasItem canvasItem)
        {
            canvasItem.Modulate = new Color(1, 1, 1, isActive ? 1 : 0.3f);
        }
        if (_body != null)
        {
            _body.SetDeferred(CollisionObject2D.PropertyName.CollisionLayer, isActive ? _savedLayer : 0u);
            _body.SetDeferred(CollisionObject2D.PropertyName.CollisionMask, isActive ? _savedMask : 0u);
        }
    }
    public override void _ExitTree()
    {
        StateManager.Instance.StateChanged -= OnStateChanged;
    }
}