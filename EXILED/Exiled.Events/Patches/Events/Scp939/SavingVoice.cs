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
    using PlayerRoles.PlayableScps.Scp939;
    using PlayerRoles.PlayableScps.Scp939.Mimicry;
    using PlayerRoles.Subroutines;
    using VoiceChat;

    /// <summary>
    /// Patches <see cref="KillAssistTracker{TRole}.OnAnyPlayerKilled" /> of <see cref="MimicryRecorder" />
    /// to add the <see cref="Scp939.SavingVoice" /> event.
    /// </summary>
    [EventPatch(typeof(Scp939), nameof(Scp939.SavingVoice))]
    [HarmonyPatch(typeof(KillAssistTracker<Scp939Role>), nameof(KillAssistTracker<Scp939Role>.OnAnyPlayerKilled))]
    internal static class SavingVoice
    {
#pragma warning disable SA1313
        private static bool Prefix(SubroutineBase __instance, ReferenceHub victim)
#pragma warning restore SA1313
        {
            if (__instance is not MimicryRecorder recorder || VoiceChatMutes.IsMuted(victim) ||
                !VoiceChatPrivacySettings.CheckUserFlags(victim, VcPrivacyFlags.SettingsSelected | VcPrivacyFlags.AllowMicCapture | VcPrivacyFlags.AllowRecording))
                return true;

            SavingVoiceEventArgs ev = new(recorder.Owner, victim);

            Scp939.OnSavingVoice(ev);

            return ev.IsAllowed;
        }
    }
}
