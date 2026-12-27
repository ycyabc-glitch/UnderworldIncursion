using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using UnderworldIncursion.Code.Extensions;

namespace UnderworldIncursion.Code.Relics;

/// <summary>
/// Shared base for Chaos Gate boons: imposes a curse for 3 combats, then grants a permanent reward.
/// All five Chaos Pacts share the chaos_pact relic artwork.
/// </summary>
public abstract class ChaosPactBaseRelic : UnderworldRelic
{
    public const int DefaultCurseCombats = 3;

    private int _remainingCombats = DefaultCurseCombats;
    private bool _rewardClaimed;

    public override string PackedIconPath => "chaos_pact.png".RelicImagePath();

    protected override string PackedIconOutlinePath => "chaos_pact_outline.png".RelicImagePath();

    protected override string BigIconPath => "chaos_pact.png".BigRelicImagePath();

    protected virtual bool KeepActiveAfterReward => false;

    protected virtual int PostRewardDisplayAmount => 0;

    protected bool IsCurseActive => !_rewardClaimed && _remainingCombats > 0;

    public override bool ShowCounter => IsCurseActive || PostRewardDisplayAmount > 0;

    public override int DisplayAmount => IsCurseActive ? _remainingCombats : PostRewardDisplayAmount;

    [SavedProperty]
    public int RemainingCombats
    {
        get => _remainingCombats;
        set
        {
            AssertMutable();
            _remainingCombats = Math.Max(0, value);
            if (base.DynamicVars.ContainsKey("Combats"))
            {
                base.DynamicVars["Combats"].BaseValue = _remainingCombats;
            }
            InvokeDisplayAmountChanged();
        }
    }

    [SavedProperty]
    public bool RewardClaimed
    {
        get => _rewardClaimed;
        set
        {
            AssertMutable();
            _rewardClaimed = value;
            UpdateStatus();
            InvokeDisplayAmountChanged();
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Combats", DefaultCurseCombats)
    ];

    protected void UpdateStatus()
    {
        if (_rewardClaimed && !KeepActiveAfterReward)
        {
            base.Status = RelicStatus.Disabled;
        }
        else if (_rewardClaimed && KeepActiveAfterReward && PostRewardDisplayAmount <= 0)
        {
            base.Status = RelicStatus.Disabled;
        }
        else
        {
            base.Status = RelicStatus.Normal;
        }
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (!IsCurseActive)
        {
            return;
        }

        RemainingCombats--;
        if (RemainingCombats <= 0)
        {
            RewardClaimed = true;
            Flash();
            await GrantChaosReward();
            UpdateStatus();
        }
    }

    protected abstract Task GrantChaosReward();
}
