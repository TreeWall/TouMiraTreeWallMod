using MiraAPI.Colors;
using MiraAPI.Utilities;
using UnityEngine;

namespace TreeWallMod
{
    [RegisterCustomColors]
    public static class PlayerColors
    {
        public static CustomColor Evergreen { get; } = 
            new("Evergreen",
                new Color32(39, 139, 26, byte.MaxValue),
                new Color32(18, 79, 11, byte.MaxValue),
                CustomColorBrightness.Lighter);

        public static VariableColor Monochrome { get; } =
            new("Monochrome",
                t => new Color(MathUtilities.PingPong(t, 1f, 0.2f), MathUtilities.PingPong(t, 1f, 0.2f), MathUtilities.PingPong(t, 1f, 0.2f)),
                CustomColorBrightness.Darker);

        public static VariableColor WeirdRainbow { get; } =
            new("Weird Rainbow",
                t => new Color(MathUtilities.PingPong(t, 1f, 0.05465f), MathUtilities.PingPong(t, 1f, 0.49865f), MathUtilities.PingPong(t, 1f, 0.17555f)),
                CustomColorBrightness.Lighter);

    }
}
