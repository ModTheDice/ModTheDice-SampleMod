using ModTheDice.Config;

namespace SampleMod.Config
{
    /// <summary>
    /// Automatically discovered by ModManager and rendered inside the F8 -> [Config] panel.
    /// </summary>
    public sealed class SampleModConfig : ModConfig
    {
        [ConfigToggle("Enable Bonus Block", Description = "When enabled, SampleAutoAegisRelic grants +2 extra block on Turn 1.", Order = 1)]
        public bool EnableBonusBlock { get; set; } = true;

        [ConfigSlider("Damage Multiplier", 0.5f, 3.0f, Description = "Multiplier applied to SampleAutoDiceBolt damage.", Order = 2)]
        public float DamageMultiplier { get; set; } = 1.0f;

        [ConfigInt("Aegis Base Block", 1, 20, Description = "Base Turn 1 block granted by SampleAutoAegisRelic.", Order = 3)]
        public int AegisBaseBlock { get; set; } = 5;

        [ConfigDropdown("Greeting Mode", "Normal", "Verbose", "Silent", Order = 4)]
        public string GreetingMode { get; set; } = "Normal";
    }
}
