using System;
using ImGuiNET;
using UnityEngine;

namespace StationeersLaunchPad.UI;

public static class Christmas
{
  public static bool Active =>
    Configs.DisableSeasonalEvents?.Value != true && DateTime.Today is { Month: 12 } or { Month: 1, Day: <= 6 };

  private static readonly Color Red = LaunchPadTheme.Hex(0xD7263D);
  private static readonly Color White = LaunchPadTheme.Hex(0xF4F4F4);

  public static void CandyFill(ImDrawListPtr drawList, Vector2 min, Vector2 max)
  {
    var height = max.y - min.y;
    var width = height * 1.5f;
    drawList.AddRectFilled(min, max, U32(White), height / 2f);
    drawList.PushClipRect(min, max, true);
    for (var x = min.x - height; x < max.x; x += width * 2f)
      drawList.AddQuadFilled(new(x, max.y), new(x + height, min.y), new(x + height + width, min.y), new(x + width, max.y), U32(Red));
    drawList.PopClipRect();
  }

  private static uint U32(Color color) => ImGui.ColorConvertFloat4ToU32((Vector4)color);
}
