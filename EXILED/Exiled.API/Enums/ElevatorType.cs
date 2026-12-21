// -----------------------------------------------------------------------
// <copyright file="ElevatorType.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Enums
{
    /// <summary>
    /// The unique type of elevator.
    /// </summary>
    /// <seealso cref="Features.Lift.Type"/>
    /// <seealso cref="Features.Lift.Get(ElevatorType)"/>
    public enum ElevatorType : byte
    {
        /// <summary>
        /// Unknown elevator Type.
        /// </summary>
        Unknown,

        /// <summary>
        /// Entrance Gate A elevator.
        /// </summary>
        GateA,

        /// <summary>
        /// Entrance Gate B elevator.
        /// </summary>
        GateB,

        /// <summary>
        /// Heavy Containment Zone Nuke elevator.
        /// </summary>
        Nuke,

        /// <summary>
        /// Heavy Containment Zone SCP-049 elevator.
        /// </summary>
        Scp049,

        /// <summary>
        /// Light Containment Zone checkpoint A elevator.
        /// </summary>
        LczA,

        /// <summary>
        /// Light Containment Zone checkpoint B elevator.
        /// </summary>
        LczB,

        /// <summary>
        /// Heavy Containment Zone ServerRoom elevator.
        /// </summary>
        ServerRoom,

        /// <summary>
        /// Light Containment Zone checkpoint C elevator (SCP:SL 15.0).
        /// </summary>
        LczC,

        /// <summary>
        /// SCP-914 elevator (SCP:SL 15.0).
        /// </summary>
        Scp914,

        /// <summary>
        /// Surface miniwave spawn elevators (SCP:SL 15.0).
        /// </summary>
        Miniwave,

        /// <summary>
        /// SCP-953 containment chamber elevator (SCP:SL 15.0 public-beta-2).
        /// </summary>
        Scp953,
    }
}