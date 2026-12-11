// -----------------------------------------------------------------------
// <copyright file="RestartingRound.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Server
{
    using System.Collections.Generic;
    using System.Reflection.Emit;

    using API.Features.Pools;
    using CustomPlayerEffects.Danger;
    using Exiled.API.Enums;
    using Exiled.API.Features;
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Player;
    using GameCore;

    using GameObjectPools;
    using HarmonyLib;

    using RoundRestarting;

    using static HarmonyLib.AccessTools;
    using static PlayerList;

    /// <summary>
    /// Patches <see cref="RoundRestart.ServerRestartRound"/>.
    /// Adds the <see cref="Handlers.Server.RestartingRound" /> event.
    /// </summary>
    [EventPatch(typeof(Handlers.Server), nameof(Handlers.Server.RestartingRound))]
    [HarmonyPatch(typeof(RoundRestart), nameof(RoundRestart.ServerRestartRound))]
    internal static class RestartingRound
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> newInstructions = ListPool<CodeInstruction>.Pool.Get(instructions);

            // PoolManager.Singleton.ReturnAllPoolObjects();
            int index = newInstructions.FindIndex(instruction => instruction.Calls(Method(typeof(PoolManager), nameof(PoolManager.ReturnAllPoolObjects)))) + 1;

            // OnRestarting(noShutdownMessage);
            newInstructions.InsertRange(
                index,
                new CodeInstruction[]
                {
                    new(OpCodes.Ldarg_0),
                    new(OpCodes.Call, Method(typeof(RestartingRound), nameof(OnRestarting))),
                });

            for (int z = 0; z < newInstructions.Count; z++)
                yield return newInstructions[z];

            ListPool<CodeInstruction>.Pool.Return(newInstructions);
        }

        private static void OnRestarting(bool noShutdownMessage)
        {
            if (noShutdownMessage || Round.IsRestarting)
                return;

            Round.IsRestarting = true;
            Handlers.Server.OnRestartingRound();
        }
    }
}
