// -----------------------------------------------------------------------
// <copyright file="Focus.cs" company="ExMod Team">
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
    using Mirror;

    using PlayerRoles.PlayableScps.Scp939;
    using PlayerRoles.Subroutines;

    /// <summary>
    /// Patches <see cref="KeySyncSubroutine{TRole}.ServerProcessCmd(NetworkReader)" /> of <see cref="Scp939FocusKeySync" />
    /// to add the <see cref="Scp939.ChangingFocus" /> event.
    /// </summary>
    [EventPatch(typeof(Scp939), nameof(Scp939.ChangingFocus))]
    [HarmonyPatch(typeof(KeySyncSubroutine<Scp939Role>), nameof(KeySyncSubroutine<Scp939Role>.ServerProcessCmd))]
    internal static class Focus
    {
#pragma warning disable SA1313
        private static bool Prefix(SubroutineBase __instance, NetworkReader reader)
#pragma warning restore SA1313
        {
            if (__instance is not Scp939FocusKeySync focusKeySync)
                return true;

            int position = reader.Position;

            ChangingFocusEventArgs ev = new(focusKeySync.Owner, reader.ReadBool());

            Scp939.OnChangingFocus(ev);

            if (!ev.IsAllowed)
                return false;

            reader.Position = position;
            return true;
        }
    }
}
