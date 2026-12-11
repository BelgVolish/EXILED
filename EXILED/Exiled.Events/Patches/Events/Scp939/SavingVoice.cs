// -----------------------------------------------------------------------
// <copyright file="SavingVoice.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Events.Scp939
{
    using Exiled.Events.Attributes;
    using Exiled.Events.EventArgs.Scp939;
    using Exiled.Events.Handlers;

    using HarmonyLib;
    using PlayerRoles.PlayableScps.Scp939.Mimicry;

    /// <summary>
    /// Patches <see cref="MimicryRecorder.OnKillAssist" />
    /// to add the <see cref="Scp939.SavingVoice" /> event.
    /// </summary>
    [EventPatch(typeof(Scp939), nameof(Scp939.SavingVoice))]
    [HarmonyPatch(typeof(MimicryRecorder), nameof(MimicryRecorder.OnKillAssist))]
    internal static class SavingVoice
    {
#pragma warning disable SA1313
        private static bool Prefix(MimicryRecorder __instance, ReferenceHub victim)
#pragma warning restore SA1313
        {
            SavingVoiceEventArgs ev = new(__instance.Owner, victim);

            Scp939.OnSavingVoice(ev);

            return ev.IsAllowed;
        }
    }
}
