// -----------------------------------------------------------------------
// <copyright file="Decontaminating.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Map
{
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Map;

    using Handlers;

    using HarmonyLib;

    using LightContainmentZoneDecontamination;

    /// <summary>
    /// Patches <see cref="DecontaminationController.DecontaminationOverride" /> setter.
    /// Adds the <see cref="Map.Decontaminating" /> event.
    /// </summary>
    [EventPatch(typeof(Map), nameof(Map.Decontaminating))]
    [HarmonyPatch(typeof(DecontaminationController), nameof(DecontaminationController.DecontaminationOverride), MethodType.Setter)]
    internal static class Decontaminating
    {
        private static bool Prefix(DecontaminationStatus value)
        {
            if (value != DecontaminationStatus.Decontaminating)
                return true;

            DecontaminatingEventArgs ev = new();

            Map.OnDecontaminating(ev);

            return ev.IsAllowed;
        }
    }
}
