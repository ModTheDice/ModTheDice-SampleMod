using Card;
using ModTheDice.Config;
using ModTheDice.Logging;
using ModTheDice.Models;
using Relic;
using Relic.RelicEffects;
using SampleMod.Config;

namespace SampleMod.Relics
{
    /// <summary>
    /// Single-file StS2 BaseLib style custom relic:
    /// Auto-registered, reads live values from SampleModConfig, and applies block safely on Turn 1.
    /// </summary>
    [DiceRelic(
        Id = "SampleAutoAegis",
        Rarity = Rarity.Uncommon,
        MainType = RelicMainType.NoChargeTrigger,
        InStandardPool = true)]
    public sealed class SampleAutoAegis : CustomRelic
    {
        public override void OnFirstTurnStart(RelicBase relic)
        {
            var cfg = ModConfigRegistry.Get<SampleModConfig>("SampleMod");
            int block = cfg != null ? cfg.AegisBaseBlock + (cfg.EnableBonusBlock ? 2 : 0) : 5;
            GrantBlock(block);
            ModLog.Info($"SampleAutoAegis granted +{block} Block on Turn 1!", "SampleMod");
        }
    }
}
