using Godot;
using System;

[GlobalClass]
public partial class MetricsResource : Resource
{
	[Export] public Godot.Collections.Dictionary<Judgement, float> judgementsTimings = new Godot.Collections.Dictionary<Judgement, float> {
		{Judgement.Perfect, 0.1f},
		{Judgement.Good, 0.2f},
		{Judgement.Miss, 0.5f}
	};
}
