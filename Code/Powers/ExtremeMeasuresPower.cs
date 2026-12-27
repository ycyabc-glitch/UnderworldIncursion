using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Monsters.Bosses;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// High-Ascension (or config-enabled) "Extreme Measures" buff for the Furies boss fight.
/// On Rounds 3 and 6, the other two Fury sisters manifest as phantoms and launch one assist strike each.
/// </summary>
public sealed class ExtremeMeasuresPower : UnderworldPower
{
    private sealed class Data
    {
        public bool Round3Triggered;
        public bool Round6Triggered;
    }

    protected override object InitInternalData()
    {
        return new Data();
    }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != CombatSide.Enemy || !participants.Contains(base.Owner) || !base.Owner.IsAlive)
        {
            return;
        }

        Data data = GetInternalData<Data>();
        int round = combatState.RoundNumber;

        if (round == 3 && !data.Round3Triggered)
        {
            data.Round3Triggered = true;
            await TriggerPhantomAssist(combatState, firstAssist: true);
        }
        else if (round == 6 && !data.Round6Triggered)
        {
            data.Round6Triggered = true;
            await TriggerPhantomAssist(combatState, firstAssist: false);
        }
    }

    private async Task TriggerPhantomAssist(ICombatState combatState, bool firstAssist)
    {
        List<Creature> alivePlayers = combatState.Players
            .Select(p => p.Creature)
            .Where(c => c.IsAlive)
            .ToList();

        if (alivePlayers.Count == 0)
        {
            return;
        }

        Flash();
        PlayerChoiceContext choiceContext = new ThrowingPlayerChoiceContext();

        // Pick which absent sister strikes based on which Fury is the active boss.
        if (base.Owner.Monster is Megaera)
        {
            if (firstAssist)
            {
                await ExecuteAlectoPhantom(choiceContext, alivePlayers);
            }
            else
            {
                await ExecuteTisiphonePhantom(choiceContext, alivePlayers);
            }
        }
        else if (base.Owner.Monster is Alecto)
        {
            if (firstAssist)
            {
                await ExecuteMegaeraPhantom(choiceContext, alivePlayers);
            }
            else
            {
                await ExecuteTisiphonePhantom(choiceContext, alivePlayers);
            }
        }
        else
        {
            if (firstAssist)
            {
                await ExecuteMegaeraPhantom(choiceContext, alivePlayers);
            }
            else
            {
                await ExecuteAlectoPhantom(choiceContext, alivePlayers);
            }
        }
    }

    private async Task ExecuteMegaeraPhantom(PlayerChoiceContext choiceContext, List<Creature> targets)
    {
        LocString line = new("powers", $"{Id.Entry}.phantom.megaera");
        TalkCmd.Play(line, base.Owner, VfxColor.Purple);
        await CreatureCmd.Damage(choiceContext, targets, 8m, ValueProp.Unpowered, base.Owner, null, null);
        await CardPileCmd.AddToCombatAndPreview<Burn>(targets, PileType.Discard, 1, null);
    }

    private async Task ExecuteAlectoPhantom(PlayerChoiceContext choiceContext, List<Creature> targets)
    {
        LocString line = new("powers", $"{Id.Entry}.phantom.alecto");
        TalkCmd.Play(line, base.Owner, VfxColor.Red);
        await CreatureCmd.Damage(choiceContext, targets, 4m, ValueProp.Unpowered, base.Owner, null, null);
        await CreatureCmd.Damage(choiceContext, targets, 4m, ValueProp.Unpowered, base.Owner, null, null);
        await PowerCmd.Apply<VulnerablePower>(choiceContext, targets, 1m, base.Owner, null);
    }

    private async Task ExecuteTisiphonePhantom(PlayerChoiceContext choiceContext, List<Creature> targets)
    {
        LocString line = new("powers", $"{Id.Entry}.phantom.tisiphone");
        TalkCmd.Play(line, base.Owner, VfxColor.Cyan);
        await CreatureCmd.Damage(choiceContext, targets, 10m, ValueProp.Unpowered, base.Owner, null, null);
        await PowerCmd.Apply<WeakPower>(choiceContext, targets, 1m, base.Owner, null);
    }
}
