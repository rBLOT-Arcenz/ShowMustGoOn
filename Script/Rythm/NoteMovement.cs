using Godot;
using System;
using System.Collections;
using static Godot.OpenXRInterface;

public partial class NoteMovement : Node2D
{
	public float speed = 0f;
	public float perfectTiming;
	public bool isRightNote;
	public Instruments instrument;

	public void Init(float noteSpeed, float PerfectTiming, bool useTwoInputs, Instruments Instrument)
	{
		speed = noteSpeed;
		perfectTiming = PerfectTiming;
		instrument = Instrument;
		if (useTwoInputs)
			SetIsRightNote();
	}

	void SetIsRightNote()
	{
		Random rand = new Random();
		isRightNote = rand.NextDouble() > 0.5;
		if (isRightNote)
			Modulate = new Color(1, 0, 0);
	}

	public override void _PhysicsProcess(double delta)
	{
		Position += (float)(delta * speed) * Transform.X;
	}
}
