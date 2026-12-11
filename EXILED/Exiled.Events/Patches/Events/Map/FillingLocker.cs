// -----------------------------------------------------------------------
// <copyright file="FillingLocker.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Map
{
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using Exiled.API.Features.Pools;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Map;

    using HarmonyLib;

    using InventorySystem.Items.Pickups;

    using MapGeneration.Distributors;

    using static HarmonyLib.AccessTools;

    /// <summary>
    /// Patches <see cref="LockerChamber.SpawnItem" />.
    /// Adds the <see cref="Handlers.Map.FillingLocker" /> event.
    /// </summary>
    [EventPatch(typeof(Handlers.Map), nameof(Handlers.Map.FillingLocker))]
    [HarmonyPatch(typeof(LockerChamber), nameof(LockerChamber.SpawnItem))]
    internal static class FillingLocker
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            Label returnLabel = generator.DefineLabel();

            int offset = -3;
            int index = newInstructions.FindIndex(instruction => instruction.Calls(Method(typeof(List<ItemPickupBase>), nameof(List<ItemPickupBase>.Add), new[] { typeof(ItemPickupBase) }))) + offset;

            newInstructions.InsertRange(
                index,
                new[]
                {
                    // if (!Raise(ItemPickupBase, lockerChamber))
                    //     return;
                    new CodeInstruction(OpCodes.Ldloc_S, 5).MoveLabelsFrom(newInstructions[index]),
                    new(OpCodes.Ldarg_0),
                    new(OpCodes.Call, Method(typeof(FillingLocker), nameof(Raise))),
                    new(OpCodes.Brfalse_S, returnLabel),
                });

            newInstructions[newInstructions.Count - 1].WithLabels(returnLabel);

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }

        /// <summary>
        /// Вызывает <see cref="Handlers.Map.FillingLocker"/> для камеры обёрнутого <see cref="Exiled.API.Features.Lockers.Locker"/>;
        /// камеры прочих шкафчиков 15.0 (PersonnelLocker) заполняются без события, как в игре.
        /// </summary>
        /// <param name="pickup">Создаваемый предмет.</param>
        /// <param name="chamber">Заполняемая камера.</param>
        /// <returns><see langword="false"/>, если событие запретило появление предмета.</returns>
        private static bool Raise(ItemPickupBase pickup, LockerChamber chamber)
        {
            if (Exiled.API.Features.Lockers.Chamber.Get(chamber) == null)
                return true;

            FillingLockerEventArgs ev = new(pickup, chamber);
            Handlers.Map.OnFillingLocker(ev);
            return ev.IsAllowed;
        }
    }
}
