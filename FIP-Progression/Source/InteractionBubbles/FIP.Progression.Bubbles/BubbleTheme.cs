using System;
using System.Reflection;
using Bubbles;
using Verse;

namespace FIP.Progression.Bubbles;

internal static class BubbleTheme
{
	private const int HorizontalPadding = 3;

	private const int VerticalPadding = 2;

	internal static void Apply(BubbleColorScheme scheme)
	{
		Settings.PaddingX.Value = 3;
		Settings.PaddingY.Value = 2;
		SetColor("Background", 0f, 0f, 0f, 1f);
		SetColor("SelectedBackground", 0f, 0f, 0f, 1f);
		if (scheme == BubbleColorScheme.Mojave)
		{
			SetColor("Foreground", 0.906f, 0.722f, 0.4f, 1f);
			SetColor("SelectedForeground", 1f, 0.8f, 0.439f, 1f);
		}
		else
		{
			SetColor("Foreground", 0.4f, 1f, 0.6f, 1f);
			SetColor("SelectedForeground", 0.541f, 1f, 0.69f, 1f);
		}
		Settings.OpacityStart.Value = 0.9f;
		Settings.DoTextColors.Value = false;
	}

	private static void SetColor(string settingName, float red, float green, float blue, float alpha)
	{
		object obj = typeof(Settings).GetField(settingName, BindingFlags.Static | BindingFlags.Public)?.GetValue(null);
		FieldInfo fieldInfo = obj?.GetType().GetField("Value", BindingFlags.Instance | BindingFlags.Public);
		if (obj == null || fieldInfo == null)
		{
			throw new MissingFieldException("Interaction Bubbles color setting: " + settingName);
		}
		object value = Activator.CreateInstance(fieldInfo.FieldType, red, green, blue, alpha);
		fieldInfo.SetValue(obj, value);
	}
}
