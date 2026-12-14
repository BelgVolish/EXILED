// -----------------------------------------------------------------------
// <copyright file="GlassType.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Enums
{
    using Features;

    /// <summary>
    /// Unique identifier for the different types of Window.
    /// </summary>
    /// <seealso cref="Window.Type"/>
    public enum GlassType
    {
        /// <summary>
        /// Represents an unknown window.
        /// </summary>
        Unknown,

        /// <summary>
        /// Represents all the windows in <see cref="RoomType.LczGlassBox"/>.
        /// </summary>
        GR18,

        /// <summary>
        /// Represents the window in <see cref="RoomType.Hcz049"/>.
        /// </summary>
        Scp049,

        /// <summary>
        /// Represents the windows in <see cref="RoomType.HczHid"/>.
        /// </summary>
        MicroHid,

        /// <summary>
        /// Represents the window in <see cref="RoomType.Hcz079"/>.
        /// </summary>
        Scp079,

        /// <summary>
        /// Represents the <see cref="Recontainer.ActivatorWindow"/>.
        /// </summary>
        Scp079Trigger,

        /// <summary>
        /// Represents the window in <see cref="RoomType.Lcz330"/>.
        /// </summary>
        Scp330,

        /// <summary>
        /// Represents all the windows in <see cref="RoomType.LczPlants"/>.
        /// </summary>
        Plants,

        /// <summary>
        /// Represents all the windows in <see cref="RoomType.HczEzCheckpointA"/>.
        /// </summary>
        HczEzCheckpointA,

        /// <summary>
        /// Represents all the windows in <see cref="RoomType.HczEzCheckpointB"/>.
        /// </summary>
        HczEzCheckpointB,

        /// <summary>
        /// Represents the window in <see cref="RoomType.HczTestRoom"/>.
        /// </summary>
        TestRoom,

        /// <summary>
        /// Represents the window in <see cref="RoomType.Hcz127"/>.
        /// </summary>
        Scp127,

        /// <summary>
        /// Represents the window in <see cref="RoomType.EzGateA"/>.
        /// </summary>
        GateAPit,

        /// <summary>
        /// Represents the window in <see cref="RoomType.EzGateA"/>.
        /// </summary>
        GateAArmory,

        /// <summary>
        /// Represents the window in <see cref="RoomType.HczLoadingBay"/>
        /// </summary>
        HczLoadingBay,

        /// <summary>
        /// Represents all the windows in <see cref="RoomType.LczPlants2"/> (SCP:SL 15.0).
        /// </summary>
        Plants2,

        /// <summary>
        /// Represents all the windows in <see cref="RoomType.EzGateB"/> (SCP:SL 15.0).
        /// </summary>
        GateB,

        /// <summary>
        /// Represents all the windows in <see cref="RoomType.Surface"/> (SCP:SL 15.0).
        /// </summary>
        Surface,

        /// <summary>
        /// Represents the small window in <see cref="RoomType.Hcz127"/> (SCP:SL 15.0).
        /// </summary>
        Scp127Small,

        /// <summary>
        /// Represents the large window in <see cref="RoomType.Hcz127"/> (SCP:SL 15.0).
        /// </summary>
        Scp127Large,

        /// <summary>
        /// Represents the security room window in <see cref="RoomType.EzGateB"/> (SCP:SL 15.0).
        /// </summary>
        GateBSecurity,

        /// <summary>
        /// Represents the hallway window in <see cref="RoomType.EzGateB"/> (SCP:SL 15.0).
        /// </summary>
        GateBHallway,

        /// <summary>
        /// Represents the upper hall window of the CASSIE building on the surface (SCP:SL 15.0).
        /// </summary>
        SurfaceCassieUpperHall,

        /// <summary>
        /// Represents the lower hall window of the CASSIE building on the surface (SCP:SL 15.0).
        /// </summary>
        SurfaceCassieLowerHall,

        /// <summary>
        /// Represents the chamber window of the CASSIE building on the surface (SCP:SL 15.0).
        /// </summary>
        SurfaceCassieChamber,

        /// <summary>
        /// Represents the lower stair window at Gate A on the surface (SCP:SL 15.0).
        /// </summary>
        SurfaceStairLowerGateA,

        /// <summary>
        /// Represents the big window at Gate A on the surface (SCP:SL 15.0).
        /// </summary>
        SurfaceBigWindowGateA,

        /// <summary>
        /// Represents the upper stair window at Gate A on the surface (SCP:SL 15.0).
        /// </summary>
        SurfaceStairUpperGateA,

        /// <summary>
        /// Represents the small window at Gate A on the surface (SCP:SL 15.0).
        /// </summary>
        SurfaceSmallWindowGateA,

        /// <summary>
        /// Represents the roof window at Gate A on the surface (SCP:SL 15.0).
        /// </summary>
        SurfaceRoofGateA,

        /// <summary>
        /// Represents the upstairs corner window towards the road at Gate A on the surface (SCP:SL 15.0).
        /// </summary>
        SurfaceUpstairCornerRoadGateA,

        /// <summary>
        /// Represents the admin office window at Gate A on the surface (SCP:SL 15.0).
        /// </summary>
        SurfaceAdminOfficeGateA,
    }
}