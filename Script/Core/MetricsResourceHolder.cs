using Godot;
using ShowMustGoOn.Core;
using System;

public partial class MetricsResourceHolder : Node
{
	public static MetricsResourceHolder Instance { get; private set; }
	public static MetricsResource metrics;

	public override void _EnterTree()
	{
		if (Instance == null)
		{
			Instance = this;
			metrics = GD.Load<MetricsResource>("res://Metrics.tres");
			return;
		}
		QueueFree();
	}
}
