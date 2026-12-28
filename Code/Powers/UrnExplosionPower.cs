using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Stygian Urn death-splash passive.
/// Shattering the Urn deals 8 unpowered damage to players, forcing a tradeoff against letting it heal Lord Hades.
/// </summary>
public sealed class UrnExplosionPower : UnderworldPower
{
    public const int SplashDamage = 8;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(SplashDamage, ValueProp.Unpowered)
    ];

    public override async Task AfterDeath(
        PlayerChoiceContext choiceContext,
        Creature creature,
        CardModel? source,
        bool wasRemovalPrevented,
        float deathAnimLength)
    {
        if (creature != base.Owner || wasRemovalPrevented)
        {
            return;
        }

        List<Creature> alivePlayers = base.CombatState.Players
            .Select(p => p.Creature)
            .Where(c => c.IsAlive)
            .ToList();

        if (alivePlayers.Count == 0)
        {
            return;
        }

        Flash();
        await CreatureCmd.Damage(
            choiceContext,
            alivePlayers,
            base.DynamicVars.Damage.BaseValue,
            ValueProp.Unpowered,
            base.Owner,
            null,
            null);
    }
}
