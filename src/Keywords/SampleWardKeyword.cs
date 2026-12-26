using Card;
using Combat;
using ModTheDice.Logging;
using ModTheDice.Models;

namespace SampleMod.Keywords
{
    /// <summary>
    /// Single-file StS2 BaseLib style custom Keyword:
    /// Grants Block equal to the keyword number whenever the owning card is cast.
    /// </summary>
    [DiceKeyword(Id = "SampleWard", HasNumber = true, IsUnique = true)]
    public sealed class SampleWardKeyword : CustomKeyword
    {
        public override void OnCasted(CardBase card)
        {
            int amt = NumberValue;
            if (amt > 0 && CharacterPlayer.Instance != null)
            {
                CharacterPlayer.Instance.ApplyBlock(amt);
                ModLog.Info($"SampleWard keyword triggered: +{amt} Block!", "SampleMod");
            }
        }
    }
}
