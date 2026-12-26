using Combat;
using Cysharp.Threading.Tasks;
using Effects;
using ModTheDice.Logging;

namespace SampleMod.Effects
{
    /// <summary>
    /// Custom EffectBase subclass living inside an external mod DLL.
    /// Automatically resolved by ModTheDice's ReflectionFactoryPatches when cards reference "SampleDiceStrike".
    /// Deals rNumbers[0] damage to the target and grants rNumbers[1] block to the caster.
    /// </summary>
    public sealed class EffectSampleDiceStrike : EffectBase
    {
        protected override async UniTask ApplyEffectForTarget(Character targetCharacter)
        {
            int dmgAmount = rNumbers != null && rNumbers.Length > 0 ? rNumbers[0].GetCollapsedNumber(true) : 9;
            int blockAmount = rNumbers != null && rNumbers.Length > 1 ? rNumbers[1].GetCollapsedNumber(true) : 4;

            var owner = EffectOwner?.GetOwnerCharacter();
            if (targetCharacter != null)
            {
                var damage = new Damage(
                    dmgAmount,
                    owner as ICanDealDamage,
                    targetCharacter,
                    DamageSourceType.DirectDamage,
                    DamageSpecialType.Standard);
                await Damage.DealDamage(damage);
            }

            if (owner != null && blockAmount > 0)
            {
                owner.ApplyBlock(blockAmount);
            }

            ModLog.Debug($"EffectSampleDiceStrike resolved: dmg={dmgAmount}, block={blockAmount}", "SampleMod");
        }

        public override int GetRNumberCount() => 2;

        public override string GetEffectDesKey() => "SampleDiceStrike";
    }
}
