using System;

namespace ApexCompound.Core
{
    public class VehicleWearState
    {
        public float TireIntegrity { get; set; } = 1.0f;
        public float BrakePadLife { get; set; } = 1.0f;
        public float OilViscosity { get; set; } = 1.0f;
        public float EngineHealth { get; set; } = 1.0f;

        public void TickWear(float distanceKm, float rpmRatio, float brakingIntensity, float tireTempCelsius)
        {
            float thermalMult = tireTempCelsius > 105f ? 1.0f + ((tireTempCelsius - 105f) * 0.03f) : 1.0f;
            float redlineMult = rpmRatio > 0.92f ? 2.2f : 1.0f;

            TireIntegrity = Math.Clamp(TireIntegrity - (distanceKm * 0.0045f * thermalMult), 0f, 1f);
            OilViscosity = Math.Clamp(OilViscosity - (distanceKm * 0.0020f * redlineMult), 0f, 1f);
            BrakePadLife = Math.Clamp(BrakePadLife - (distanceKm * 0.0035f * (1f + brakingIntensity)), 0f, 1f);

            if (OilViscosity < 0.25f)
            {
                EngineHealth = Math.Clamp(EngineHealth - (distanceKm * 0.005f), 0f, 1f);
            }
        }

        public void ServiceAllOnLift()
        {
            TireIntegrity = 1.0f;
            BrakePadLife = 1.0f;
            OilViscosity = 1.0f;
            EngineHealth = 1.0f;
        }
    }
}
