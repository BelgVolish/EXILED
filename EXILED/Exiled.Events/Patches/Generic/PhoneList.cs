// -----------------------------------------------------------------------
// <copyright file="PhoneList.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic
{
#pragma warning disable SA1402
    using Exiled.API.Features;
    using Exiled.API.Features.Hazards;
    using global::Hazards;
    using HarmonyLib;
    using PlayerRoles.Voice.LandlinePhones;

    using BaseEmergencyGenerator = MapGeneration.Distributors.EmergencyGenerator;

    /// <summary>
    /// Patches <see cref="LandlinePhone.Start"/> to register <see cref="Phone"/>.
    /// </summary>
    [HarmonyPatch(typeof(LandlinePhone), nameof(LandlinePhone.Start))]
    internal class PhoneList
    {
        private static void Postfix([HarmonyArgument("__instance")] LandlinePhone instance) => Phone.Get(instance);
    }

    /// <summary>
    /// Patches <see cref="BaseEmergencyGenerator.Start"/> to register <see cref="API.Features.EmergencyGenerator"/>.
    /// </summary>
    [HarmonyPatch(typeof(BaseEmergencyGenerator), nameof(BaseEmergencyGenerator.Start))]
    internal class EmergencyGeneratorList
    {
        private static void Postfix([HarmonyArgument("__instance")] BaseEmergencyGenerator instance) => API.Features.EmergencyGenerator.Get(instance);
    }

    /// <summary>
    /// Patches <see cref="MetalGateHazard.Start"/> to register <see cref="MetalGate"/>.
    /// </summary>
    [HarmonyPatch(typeof(MetalGateHazard), nameof(MetalGateHazard.Start))]
    internal class MetalGateList
    {
        private static void Postfix([HarmonyArgument("__instance")] MetalGateHazard instance) => MetalGate.Get(instance);
    }

    /// <summary>
    /// Patches <see cref="BarbedWireHazard.Start"/> to register <see cref="BarbedWire"/>.
    /// </summary>
    [HarmonyPatch(typeof(BarbedWireHazard), nameof(BarbedWireHazard.Start))]
    internal class BarbedWireList
    {
        private static void Postfix([HarmonyArgument("__instance")] BarbedWireHazard instance) => BarbedWire.Get(instance);
    }
}
