using System;

namespace ShowMustGoOn.Economy;

public interface IReadOnlyStat
{
	float Value { get; }
	float Min { get; }
	float Max { get; }

	event Action<float, float> ValueChanged;
}
