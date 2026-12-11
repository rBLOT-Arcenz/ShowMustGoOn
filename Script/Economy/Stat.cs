using System;

namespace ShowMustGoOn.Economy;

public class Stat : IReadOnlyStat
{
    public float Value { get; private set; }
    public float Min { get; }
    public float Max { get; }

    public event Action<float, float> ValueChanged;

    public Stat(float initial = 0f, float min = 0f, float max = float.MaxValue)
    {
        if (min > max)
        {
            throw new ArgumentException("min must be <= max");
        }

        Value = Math.Clamp(initial, min, max);
        Min = min;
        Max = max;
    }

    public void Add(float amount)
    {
        Set(Value + amount);
    }

    public void Remove(float amount)
    {
        Set(Value - amount);
    }

    public void Set(float value)
    {
        float lastValue = Value;
        Value = Math.Clamp(value, Min, Max);
        if (Value != lastValue)
        {
            ValueChanged?.Invoke(lastValue, Value );
        }
    }
}
