// -----------------------------------------------------------------------
// <copyright file="GeneratorActivating.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Map
{
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Map;
    using Exiled.Events.Handlers;

    using HarmonyLib;

    using MapGeneration.Distributors;

    /// <summary>
    /// Patches <see cref="GeneratorBase.Engaged" /> for <see cref="Scp079Generator"/>.
    /// Adds the <see cref="Map.GeneratorActivating" /> event.
    /// </summary>
    [EventPatch(typeof(Map), nameof(Map.GeneratorActivating))]
    [HarmonyPatch(typeof(GeneratorBase), nameof(GeneratorBase.Engaged), MethodType.Setter)]
    internal static class GeneratorActivating
    {
#pragma warning disable SA1313
        private static bool Prefix(GeneratorBase __instance)
#pragma warning restore SA1313
        {
            if (__instance is not Scp079Generator scp079Generator)
                return true;

            GeneratorActivatingEventArgs ev = new(scp079Generator);

            Map.OnGeneratorActivating(ev);

            if (ev.IsAllowed)
                return true;

            __instance._leverStopwatch.Restart();
            return false;
        }
    }
}
