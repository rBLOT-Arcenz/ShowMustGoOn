using System;
using System.Globalization;

namespace ShowMustGoOn.UI;

public static class NumberFormat
{
	private const double Million = 1_000_000;
	private const double SmallGain = 10;

	private static readonly NumberFormatInfo FormatInfo = new()
	{
		NumberDecimalSeparator = ",",
		NumberGroupSeparator = " ",
		NumberGroupSizes = new[] { 3 }
	};

	public static string Format(double value)
	{
		double valueFloored = Math.Floor(value);

		return valueFloored.ToString("#,0", FormatInfo);
	}

	public static string FormatCompact(double value)
	{
		if (value < Million)
		{
			return Format(value);
		}

		double millionsFloored = Math.Floor(value / Million * 100) / 100;

		return millionsFloored.ToString("0.00", FormatInfo) + " M";
	}

	public static string FormatGain(float value)
	{
		if (value < SmallGain)
		{
			return value.ToString("0.#", FormatInfo);
		}

		return FormatCompact(value);
	}

	public static string FormatLevel(int level, bool isMax)
	{
		if (isMax)
		{
			return "LVL MAX";
		}

		return "LVL " + level;
	}

	public static string FormatMultiplier(float multiplier)
	{
		return "x" + multiplier.ToString("0.##", FormatInfo);
	}
}
