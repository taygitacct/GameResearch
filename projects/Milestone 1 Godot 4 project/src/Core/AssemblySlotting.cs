using System;

namespace ApexCompound.Core
{
    public enum ChipSlotType
    {
        Faded = 10,   // 1.0x multiplier
        Bright = 15,  // 1.5x multiplier
        Shiny = 20    // 2.0x multiplier
    }

    public class TuningChip
    {
        public string Id { get; set; } = "";
        public int QualityLevel { get; set; }
        public float SkillMultiplier { get; set; } = 2.0f;
        public float StatBonusPerQL { get; set; } = 0.5f;
    }

    public class SubAssembly
    {
        public string Id { get; set; } = "";
        public int QualityLevel { get; set; }
        public TuningChip? ShinySlot { get; set; }
        public TuningChip? BrightSlot { get; set; }
        public TuningChip? FadedSlot { get; set; }
    }

    public static class AssemblySlotting
    {
        public static bool TryInstallChip(
            SubAssembly assembly,
            TuningChip chip,
            ChipSlotType slot,
            int playerMechanicSkill,
            out string error)
        {
            error = string.Empty;
            int minChipQL = (int)Math.Floor(assembly.QualityLevel * 0.85f);
            if (chip.QualityLevel < minChipQL)
            {
                error = $"Chip QL {chip.QualityLevel} too low (requires >= QL {minChipQL}).";
                return false;
            }

            float slotMult = (int)slot / 10.0f;
            int reqSkill = (int)Math.Floor(assembly.QualityLevel * chip.SkillMultiplier * slotMult);
            if (playerMechanicSkill < reqSkill)
            {
                error = $"Requires Mechanic Skill {reqSkill} (current: {playerMechanicSkill}).";
                return false;
            }

            // QL Bumping for assemblies >= QL 50
            if (assembly.QualityLevel >= 50)
            {
                int surplus = playerMechanicSkill - reqSkill;
                int bumpStep = slot == ChipSlotType.Shiny ? 300 : (slot == ChipSlotType.Bright ? 200 : 100);
                int maxBumps = Math.Min(3, assembly.QualityLevel / 50);
                int earnedBumps = Math.Clamp(surplus / bumpStep, 0, maxBumps);
                assembly.QualityLevel += earnedBumps;
            }

            switch (slot)
            {
                case ChipSlotType.Shiny: assembly.ShinySlot = chip; break;
                case ChipSlotType.Bright: assembly.BrightSlot = chip; break;
                case ChipSlotType.Faded: assembly.FadedSlot = chip; break;
            }

            return true;
        }
    }
}
