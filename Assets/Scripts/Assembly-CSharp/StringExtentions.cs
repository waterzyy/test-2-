using System;
using System.Text.RegularExpressions;

public static class StringExtentions
{
	public static string TrimEnd(this string input, string suffixToRemove)
	{
		while (input != null && suffixToRemove != null && input.EndsWith(suffixToRemove))
		{
			input = input.Substring(0, input.Length - suffixToRemove.Length);
		}
		return input;
	}

	public static string TrimStart(this string input, string suffixToRemove)
	{
		while (input != null && suffixToRemove != null && input.StartsWith(suffixToRemove))
		{
			input = input.Substring(suffixToRemove.Length, input.Length - suffixToRemove.Length);
		}
		return input;
	}

	public static string Truncate(this string value, int maxLength)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		if (value.Length > maxLength)
		{
			return value.Substring(0, maxLength);
		}
		return value;
	}

	public static int IndexOfNth(this string str, string value, int nth = 1)
	{
		if (nth <= 0)
		{
			throw new ArgumentException("Can not find the zeroth index of substring in string. Must start with 1");
		}
		int num = str.IndexOf(value);
		for (int i = 1; i < nth; i++)
		{
			if (num == -1)
			{
				return -1;
			}
			num = str.IndexOf(value, num + 1);
		}
		return num;
	}

	public static int PullOutInt(this string str)
	{
		return int.Parse(Regex.Match(str, "\\d+").Value);
	}
}
