using Card;
using Cysharp.Threading.Tasks;
using DiceUtilities;
using Effects;
using ModTheDice.Config;
using ModTheDice.Models;
using ModTheDice.Registries;
using SampleMod.Config;
using UnityEngine;

namespace SampleMod.Cards
{
    /// <summary>
    /// Single-file StS2 BaseLib style custom card:
    /// Auto-discovered & auto-registered with zero boilerplate in SampleModEntry!
    /// Uses a rollable 1D6 damage dice + fixed 3 block, supports upgrade & live damage preview.
    /// </summary>
    [DiceCard(
        Id = "SampleAutoDiceBolt",
        Rarity = Rarity.Uncommon,
        Colors = new[] { ColorE.Blue },
        Cost = new[] { ColorE.Blue },
        Target = EffectTargetEnum.TargetOpponent,
        InRandomPool = true)]
    public sealed class SampleAutoDiceBolt : CustomCard
    {
        public override NumberDef[] Numbers => new NumberDef[]
        {
            NumberDef.Dice(DiceType.D6, count: 1),
            NumberDef.Fixed(3)
        };

        public override NumberDef[] UpgradedNumbers => new NumberDef[]
        {
            NumberDef.Dice(DiceType.D8, count: 1),
            NumberDef.Fixed(5)
        };

        public override (string Keyword, int Number)[] Keywords => new[] { ("SampleWard", 2) };

        public override int DamagePreviewNumberIndex => 0;

        public override async UniTask OnCast(CardCastContext ctx)
        {
            var cfg = ModConfigRegistry.Get<SampleModConfig>("SampleMod");
            float mult = cfg != null ? cfg.DamageMultiplier : 1.0f;

            int dmg = Mathf.RoundToInt(ctx.Number(0, 6) * mult);
            int block = ctx.Number(1, 3);

            await ctx.DealDamage(ctx.Target, dmg);
            ctx.GainBlock(block);
        }
    }
}
