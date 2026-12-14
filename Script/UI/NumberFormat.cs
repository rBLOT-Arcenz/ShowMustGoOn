using System;
using System.Globalization;

namespace ShowMustGoOn.UI;

public static class NumberFormat
{
	private static readonly NumberFormatInfo FormatInfo = new()
	{
		NumberGroupSeparator = " ",
		NumberGroupSizes = new[] { 3 }
	};

	public static string Format(double value)
	{
		double valueFloored = Math.Floor(value);

		return valueFloored.ToString("#,0", FormatInfo);
	}
}
