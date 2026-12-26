using Cysharp.Threading.Tasks;
using ModTheDice.Logging;
using Relic.RelicEffects;

namespace SampleMod.Relics
{
    /// <summary>
    /// Custom RelicBase subclass resolved via ModTheDice's RelicManager reflection factory patch.
    /// Grants 3 Block at the start of every battle (applied on turn 1 MainPhase via WholeNewTurn
    /// so it is not cleared by UpkeepPhaseStart).
    /// </summary>
    public sealed class RelicSampleLuckyCharm : RelicBase
    {
        private bool _triggeredThisBattle;

        public override void BattleStart()
        {
            base.BattleStart();
            _triggeredThisBattle = false;
        }

        public override void WholeNewTurn()
        {
            base.WholeNewTurn();
            if (_triggeredThisBattle) return;
            _triggeredThisBattle = true;

            var player = GetOwnerCharacter();
            if (player != null)
            {
                player.ApplyBlock(3);
                ModLog.Info("RelicSampleLuckyCharm granted +3 Block on Turn 1!", "SampleMod");
            }
        }

        public override UniTask SpecialTriggeredEffect()
        {
            return UniTask.CompletedTask;
        }
    }
}
