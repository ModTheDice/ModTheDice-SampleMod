using Card;
using Effects;
using ModTheDice.Hooks;
using ModTheDice.Modding;
using ModTheDice.Registries;
using Relic;
using SampleMod.Effects;
using SampleMod.Relics;

namespace SampleMod
{
    /// <summary>
    /// Slay the Spire 2 style mod entry point using [ModInitializer].
    /// </summary>
    [ModInitializer("Initialize")]
    public static class SampleModEntry
    {
        public static void Initialize(ModContext ctx)
        {
            ctx.Log.Info("SampleMod initializing via [ModInitializer]!");

            // 1. Register custom logic classes into DICEOMANCER's 6 reflection factories
            ctx.Content.RegisterEffect<EffectSampleDiceStrike>("SampleDiceStrike");
            ctx.Content.RegisterRelicLogic<RelicSampleLuckyCharm>("SampleLuckyCharm");

            // 2. Register a custom Card via C# Fluent Builder
            var customCard = CardBuilder.Create("SampleDiceStrikeCard")
                .WithRarity(Rarity.Uncommon)
                .WithColors(ColorE.Red)
                .WithManaCost(ColorE.Red)
                .AddSpecialEffect(
                    "SampleDiceStrike",
                    EffectTargetEnum.TargetOpponent,
                    CardEffectResolveType.Cast,
                    numbers: new[] { 9, 4 })
                .InRandomPool(true);

            ctx.Content.RegisterCard(customCard, ctx.ModId);

            // 3. Register a custom Relic via C# Fluent Builder
            var customRelic = RelicBuilder.Create("SampleLuckyCharm")
                .WithRarity(Rarity.Normal)
                .WithMainType(RelicMainType.NoChargeTrigger)
                .WithSpecialRelicLogic(useSpecialDesKey: true)
                .InStandardPool(true);

            ctx.Content.RegisterRelic(customRelic, ctx.ModId);

            // 4. Subscribe to high-level ModTheDice gameplay events
            DiceEvents.OnBattleStart += (battleManager, encounter) =>
            {
                ctx.Log.Info($"Battle started! Encounter={encounter?.name ?? "Unknown"}");
            };

            DiceEvents.OnCardCasted += card =>
            {
                if (card.CardName == "SampleDiceStrikeCard")
                {
                    ctx.Log.Info("Player casted SampleDiceStrikeCard!");
                }
            };

            DiceEvents.OnRNumberChanged += e =>
            {
                ctx.Log.Debug($"RNumber changed: {e.OldValue} -> {e.NewValue}");
            };

            // 5. Apply any [HarmonyPatch] classes declared in SampleMod.dll
            ctx.Harmony.PatchAll(typeof(SampleModEntry).Assembly);
        }
    }
}
