// -----------------------------------------------------------------------
// <copyright file="NtfHelicopterArrival.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Fixes
{
    using HarmonyLib;

    using Mirror;

    using PlayerRoles;
    using PlayerRoles.FirstPersonControl.Spawnpoints.SpawnSequences.NtfHelicopter;

    using Respawning.Waves;

    using UnityEngine;

    /// <summary>
    /// Состояние прилёта вертолёта МОГ (SCP:SL 15.0). Игра запускает вертолёт событием <see cref="Respawning.WaveManager.OnWaveAnimationStart"/>
    /// независимо от сообщения <see cref="Respawning.WaveUpdateMessage"/> с флагом Trigger, поэтому отмена этого сообщения
    /// (префикс плагина или <see cref="Handlers.Map.SpawningTeamVehicle"/>) больше не убирает ванильный транспорт.
    /// Здесь вертолёт прилетает только вместе с реально отправленным сообщением, как транспорт в 14.x;
    /// при отмене волна ждёт ту же длительность анимации, а МОГ появляются на обычных точках вместо спуска по тросам.
    /// </summary>
    internal static class NtfHelicopterArrival
    {
        private static readonly AccessTools.FieldRef<NtfWaveAnimation, HelicopterSequenceAnimator> HelicopterRef =
            AccessTools.FieldRefAccess<NtfWaveAnimation, HelicopterSequenceAnimator>("_helicopter");

        private static NtfWaveAnimation pending;
        private static SpawnableWaveBase sentWave;
        private static int sentFrame = -1;

        /// <summary>
        /// Gets a value indicating whether the last NTF wave was triggered without the helicopter.
        /// </summary>
        internal static bool Suppressed { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether <see cref="Handlers.Map.SpawningTeamVehicle"/> cancelled the current Trigger message.
        /// </summary>
        internal static bool Cancelled { get; set; }

        /// <summary>
        /// Called instead of <see cref="NtfWaveAnimation"/>'s OnWaveTriggered on the server.
        /// </summary>
        /// <param name="animation">The wave animation.</param>
        internal static void OnAnimation(NtfWaveAnimation animation)
        {
            animation.Wave.IsAnimationPlaying = true;

            if (sentWave == animation.Wave && sentFrame == Time.frameCount)
            {
                sentWave = null;
                Arrive(animation);
                return;
            }

            pending = animation;
            Suppressed = true;
        }

        /// <summary>
        /// Called after a Trigger message for a NTF wave was processed.
        /// </summary>
        /// <param name="wave">The wave.</param>
        /// <param name="sent">Whether the message reached the clients.</param>
        internal static void OnTriggerMessage(SpawnableWaveBase wave, bool sent)
        {
            if (!sent)
                return;

            sentWave = wave;
            sentFrame = Time.frameCount;

            if (pending != null && pending.Wave == wave)
                Arrive(pending);
        }

        private static void Arrive(NtfWaveAnimation animation)
        {
            pending = null;
            Suppressed = false;
            HelicopterRef(animation).ServerSetArriving(true, true);
        }

        /// <summary>
        /// Patches <see cref="NtfWaveAnimation"/>'s OnWaveTriggered.
        /// </summary>
        [HarmonyPatch(typeof(NtfWaveAnimation), "OnWaveTriggered")]
        internal static class AnimationPatch
        {
#pragma warning disable SA1313
            private static bool Prefix(NtfWaveAnimation __instance)
#pragma warning restore SA1313
            {
                if (!NetworkServer.active)
                    return true;

                OnAnimation(__instance);
                return false;
            }
        }

        /// <summary>
        /// Patches <see cref="Respawning.WaveUpdateMessage.ServerSendUpdate"/>.
        /// </summary>
        [HarmonyPatch(typeof(Respawning.WaveUpdateMessage), nameof(Respawning.WaveUpdateMessage.ServerSendUpdate))]
        internal static class MessagePatch
        {
            private static bool originalRuns;

            /// <summary>
            /// Последний префикс: Harmony не вызывает его, если другой префикс уже отменил оригинал, а постфиксу __runOriginal не передаёт.
            /// </summary>
            /// <returns>Always <see langword="true"/>.</returns>
            [HarmonyPriority(Priority.Last)]
            private static bool Prefix()
            {
                originalRuns = true;
                return true;
            }

#pragma warning disable SA1313
            private static void Postfix(SpawnableWaveBase wave, Respawning.UpdateMessageFlags flags)
#pragma warning restore SA1313
            {
                bool cancelled = Cancelled;
                bool runs = originalRuns;
                originalRuns = false;
                Cancelled = false;

                if ((flags & Respawning.UpdateMessageFlags.Trigger) == 0 || wave is not NtfSpawnWave || !NetworkServer.active)
                    return;

                OnTriggerMessage(wave, runs && !cancelled);
            }
        }

        /// <summary>
        /// Patches <see cref="PlayerRoles.FirstPersonControl.Spawnpoints.ConditionalSpawnpointHandler.TryGetConditionalSpawnpoint"/>:
        /// without the helicopter NTF respawn uses the regular spawnpoints.
        /// </summary>
        [HarmonyPatch(typeof(PlayerRoles.FirstPersonControl.Spawnpoints.ConditionalSpawnpointHandler), nameof(PlayerRoles.FirstPersonControl.Spawnpoints.ConditionalSpawnpointHandler.TryGetConditionalSpawnpoint))]
        internal static class SpawnpointPatch
        {
#pragma warning disable SA1313
            private static bool Prefix(PlayerRoles.FirstPersonControl.Spawnpoints.ConditionalSpawnpointHandler __instance, ref bool __result)
#pragma warning restore SA1313
            {
                if (!Suppressed || __instance.Role == null || __instance.Role.ServerSpawnReason != RoleChangeReason.Respawn ||
                    __instance.Role.Team.GetFaction() != Faction.FoundationStaff)
                    return true;

                __result = false;
                return false;
            }
        }
    }
}
