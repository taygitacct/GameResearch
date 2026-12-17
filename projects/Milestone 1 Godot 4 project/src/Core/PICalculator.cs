using System;

namespace ApexCompound.Core
{
    public struct VehicleStats
    {
        public float Horsepower;
        public float WeightKg;
        public float LateralGripG;
        public float BrakingG;
        public float AeroDownforceIndex;
    }

    public static class PICalculator
    {
        public static int CalculatePI(VehicleStats stats)
        {
            float powerToWeight = (stats.Horsepower / Math.Max(400f, stats.WeightKg)) * 1000f;
            float rawScore = (powerToWeight * 1.15f)
                           + (stats.LateralGripG * 185f)
                           + (stats.BrakingG * 120f)
                           + (stats.AeroDownforceIndex * 45f);

            return Math.Clamp((int)Math.Round(rawScore), 100, 999);
        }

        public static string GetClassBracket(int pi)
        {
            if (pi <= 400) return "D";
            if (pi <= 500) return "C";
            if (pi <= 600) return "B";
            if (pi <= 700) return "A";
            return "S";
        }
    }
}
