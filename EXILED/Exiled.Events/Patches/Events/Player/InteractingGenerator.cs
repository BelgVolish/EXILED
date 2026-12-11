// -----------------------------------------------------------------------
// <copyright file="InteractingGenerator.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Player
{
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Reflection;
    using System.Reflection.Emit;

    using API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Player;

    using Handlers;

    using HarmonyLib;

    using MapGeneration.Distributors;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="GeneratorBase.ServerInteract(ReferenceHub, byte)"/> for <see cref="Scp079Generator"/>.
    /// Adds the <see cref="Player.ActivatingGenerator"/>, <see cref="Player.ClosingGenerator"/>, <see cref="Player.OpeningGenerator"/>, <see cref="Player.UnlockingGenerator"/> and <see cref="Player.StoppingGenerator"/> events.
    /// </summary>
    [EventPatch(typeof(Player), nameof(Player.ActivatingGenerator))]
    [EventPatch(typeof(Player), nameof(Player.ClosingGenerator))]
    [EventPatch(typeof(Player), nameof(Player.OpeningGenerator))]
    [EventPatch(typeof(Player), nameof(Player.UnlockingGenerator))]
    [EventPatch(typeof(Player), nameof(Player.StoppingGenerator))]
    [HarmonyPatch(typeof(GeneratorBase), nameof(GeneratorBase.ServerInteract))]
    internal static class InteractingGenerator
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            LocalBuilder player = generator.DeclareLocal(typeof(API.Features.Player));
            LocalBuilder scp079Generator = generator.DeclareLocal(typeof(Scp079Generator));

            int offset = -1;
            int index = newInstructions.FindLastIndex(i => i.LoadsField(Field(typeof(GeneratorBase), nameof(GeneratorBase._cooldownStopwatch)))) + offset;

            Label breakLabel = newInstructions[index].labels.First();

            offset = 1;
            index = newInstructions.FindIndex(instruction => instruction.Calls(Method(typeof(Stopwatch), nameof(Stopwatch.Stop)))) + offset;

            newInstructions.InsertRange(
                index,
                new[]
                {
                    // Scp079Generator scp079Generator = this as Scp079Generator
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new(OpCodes.Isinst, typeof(Scp079Generator)),
                    new(OpCodes.Stloc_S, scp079Generator.LocalIndex),

                    // Player player = Player.Get(ply)
                    new(OpCodes.Ldarg_1),
                    new(OpCodes.Call, Method(typeof(API.Features.Player), nameof(API.Features.Player.Get), new[] { typeof(ReferenceHub) })),
                    new(OpCodes.Stloc_S, player.LocalIndex),
                });

            // closing generator index
            offset = -2;
            index = FindLabApiEvent(newInstructions, typeof(LabApi.Events.Arguments.PlayerEvents.PlayerClosingGeneratorEventArgs)) + offset;

            InsertForScp079Generator(newInstructions, index, generator, scp079Generator, new CodeInstruction[]
            {
                // player
                new(OpCodes.Ldloc_S, player.LocalIndex),

                // scp079Generator
                new(OpCodes.Ldloc_S, scp079Generator.LocalIndex),

                // ClosingGeneratorEventArgs ev = new(Player, Scp079Generator)
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(ClosingGeneratorEventArgs))[0]),
                new(OpCodes.Dup),

                // Player.OnClosingGenerator(ev)
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.OnClosingGenerator))),

                // if (!ev.IsAllowed) goto break;
                new(OpCodes.Callvirt, PropertyGetter(typeof(ClosingGeneratorEventArgs), nameof(ClosingGeneratorEventArgs.IsAllowed))),
                new(OpCodes.Brfalse_S, breakLabel),
            });

            // opening generator index
            offset = -2;
            index = FindLabApiEvent(newInstructions, typeof(LabApi.Events.Arguments.PlayerEvents.PlayerOpeningGeneratorEventArgs)) + offset;

            InsertForScp079Generator(newInstructions, index, generator, scp079Generator, new CodeInstruction[]
            {
                // player
                new(OpCodes.Ldloc_S, player.LocalIndex),

                // scp079Generator
                new(OpCodes.Ldloc_S, scp079Generator.LocalIndex),

                // OpeningGeneratorEventArgs ev = new(Player, Scp079Generator)
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(OpeningGeneratorEventArgs))[0]),
                new(OpCodes.Dup),

                // Player.OnOpeningGenerator(ev)
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.OnOpeningGenerator))),

                // if (!ev.IsAllowed) goto break;
                new(OpCodes.Callvirt, PropertyGetter(typeof(OpeningGeneratorEventArgs), nameof(OpeningGeneratorEventArgs.IsAllowed))),
                new(OpCodes.Brfalse_S, breakLabel),
            });

            // unlocking generator index
            offset = -3;
            index = FindLabApiEvent(newInstructions, typeof(LabApi.Events.Arguments.PlayerEvents.PlayerUnlockingGeneratorEventArgs)) + offset;

            InsertForScp079Generator(newInstructions, index, generator, scp079Generator, new CodeInstruction[]
            {
                // player
                new(OpCodes.Ldloc_S, player.LocalIndex),

                // scp079Generator
                new(OpCodes.Ldloc_S, scp079Generator.LocalIndex),

                // flag
                new(OpCodes.Ldloc_2),

                // UnlockingGeneratorEventArgs ev = new(Player, Scp079Generator, bool)
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(UnlockingGeneratorEventArgs))[0]),
                new(OpCodes.Dup),

                // Player.OnUnlockingGenerator(ev)
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.OnUnlockingGenerator))),

                // flag = ev.IsAllowed
                new(OpCodes.Callvirt, PropertyGetter(typeof(UnlockingGeneratorEventArgs), nameof(UnlockingGeneratorEventArgs.IsAllowed))),
                new(OpCodes.Stloc_2),
            });

            // activating generator index
            offset = -2;
            index = FindLabApiEvent(newInstructions, typeof(LabApi.Events.Arguments.PlayerEvents.PlayerActivatingGeneratorEventArgs)) + offset;

            InsertForScp079Generator(newInstructions, index, generator, scp079Generator, new CodeInstruction[]
            {
                // player
                new(OpCodes.Ldloc_S, player.LocalIndex),

                // scp079Generator
                new(OpCodes.Ldloc_S, scp079Generator.LocalIndex),

                // ActivatingGeneratorEventArgs ev = new(Player, Scp079Generator)
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(ActivatingGeneratorEventArgs))[0]),
                new(OpCodes.Dup),

                // Player.OnActivatingGenerator(ev)
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.OnActivatingGenerator))),

                // if (!ev.IsAllowed) goto break;
                new(OpCodes.Callvirt, PropertyGetter(typeof(ActivatingGeneratorEventArgs), nameof(ActivatingGeneratorEventArgs.IsAllowed))),
                new(OpCodes.Brfalse_S, breakLabel),
            });

            // deactivating generator index
            offset = -2;
            index = FindLabApiEvent(newInstructions, typeof(LabApi.Events.Arguments.PlayerEvents.PlayerDeactivatingGeneratorEventArgs)) + offset;

            InsertForScp079Generator(newInstructions, index, generator, scp079Generator, new CodeInstruction[]
            {
                // player
                new(OpCodes.Ldloc_S, player.LocalIndex),

                // scp079Generator
                new(OpCodes.Ldloc_S, scp079Generator.LocalIndex),

                // StoppingGeneratorEventArgs ev = new(Player, Scp079Generator)
                new(OpCodes.Newobj, GetDeclaredConstructors(typeof(StoppingGeneratorEventArgs))[0]),
                new(OpCodes.Dup),

                // Player.OnStoppingGenerator(ev)
                new(OpCodes.Call, Method(typeof(Player), nameof(Player.OnStoppingGenerator))),

                // if (!ev.IsAllowed) goto break;
                new(OpCodes.Callvirt, PropertyGetter(typeof(StoppingGeneratorEventArgs), nameof(StoppingGeneratorEventArgs.IsAllowed))),
                new(OpCodes.Brfalse_S, breakLabel),
            });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }

        private static int FindLabApiEvent(List<CodeInstruction> instructions, System.Type eventArgsType) =>
            instructions.FindIndex(i => i.opcode == OpCodes.Newobj && (ConstructorInfo)i.operand == GetDeclaredConstructors(eventArgsType)[0]);

        private static void InsertForScp079Generator(List<CodeInstruction> instructions, int index, ILGenerator generator, LocalBuilder scp079Generator, CodeInstruction[] eventInstructions)
        {
            Label skipLabel = generator.DefineLabel();

            // if (scp079Generator != null) { event }
            CodeInstruction[] guard =
            {
                new CodeInstruction(OpCodes.Ldloc_S, scp079Generator.LocalIndex).MoveLabelsFrom(instructions[index]),
                new(OpCodes.Brfalse_S, skipLabel),
            };

            instructions[index].WithLabels(skipLabel);
            instructions.InsertRange(index, guard.AddRangeToArray(eventInstructions));
        }
    }
}
