using Godot;
using System;

public partial class StateManager : Node
{
	// Called when the node enters the scene tree for the first time.
	[Signal] public delegate void StateChangedEventHandler(int newState);
	public static StateManager Instance { get; private set; }
	[Export] public int StateCount = 2; // Number of states
	public int CurrentState { get; private set; } = 0; 
	[Export] public float Cooldown = 1f; 
	private float _cooldownTimer = 0f; // Timer to track cooldown
	public override void _Ready()
	{
		Instance = this;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_cooldownTimer > 0)
		{
			_cooldownTimer -= (float)delta;
		}
	}
	public bool TrySwitch()
	{
		if(_cooldownTimer > 0)
			return false;
	CurrentState=(CurrentState + 1) % StateCount;
		_cooldownTimer = Cooldown;
		EmitSignal(SignalName.StateChanged, CurrentState);
		return true;
	}
}
