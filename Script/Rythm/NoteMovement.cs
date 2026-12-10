using Godot;
using System;
using System.Collections;

public partial class NoteMovement : Node2D
{
	public float speed = 0f;
	public float perfectTiming;

	public void Init(float noteSpeed)
	{
		speed = noteSpeed;
	}

	public override void _PhysicsProcess(double delta)
	{
		Position += (float)(delta * speed) * Transform.X;
	}
}
