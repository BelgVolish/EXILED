// -----------------------------------------------------------------------
// <copyright file="PhoneType.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Enums
{
    using Features;

    /// <summary>
    /// Unique identifier for the different types of <see cref="Phone"/>.
    /// </summary>
    public enum PhoneType
    {
        /// <summary>
        /// Represents an unknown phone.
        /// </summary>
        Unknown,

        /// <summary>
        /// Phone in the LCZ offices.
        /// </summary>
        LczOffices,

        /// <summary>
        /// Phone in the SCP-914 containment.
        /// </summary>
        LczScp914Cont,

        /// <summary>
        /// Phone in the LCZ armory.
        /// </summary>
        LczArmory,

        /// <summary>
        /// Phone in the PT room.
        /// </summary>
        LczPtRoom,

        /// <summary>
        /// Phone in the LCZ glassroom.
        /// </summary>
        LczGlassroom,

        /// <summary>
        /// Phone in the TC control room.
        /// </summary>
        TcControl,

        /// <summary>
        /// Phone in the SCP-049 containment.
        /// </summary>
        HczScp049Cc,

        /// <summary>
        /// Phone in the SCP-939 laboratory.
        /// </summary>
        HczScp939Lab,

        /// <summary>
        /// Phone in the SCP-079 containment.
        /// </summary>
        HczScp079Cc,

        /// <summary>
        /// Phone in the SCP-096 containment.
        /// </summary>
        HczScp096Cc,

        /// <summary>
        /// Phone in the HCZ-EZ checkpoint A.
        /// </summary>
        HczEzCheckpointA,

        /// <summary>
        /// Phone in the HCZ-EZ checkpoint B.
        /// </summary>
        HczEzCheckpointB,

        /// <summary>
        /// Phone in the Segmentum laboratory.
        /// </summary>
        HczSegmentumLab,

        /// <summary>
        /// Phone in the HCZ armory.
        /// </summary>
        HczArmory,

        /// <summary>
        /// Phone in the HCZ test room.
        /// </summary>
        HczTestroom,

        /// <summary>
        /// Phone in the HCZ junk room.
        /// </summary>
        HczJunkRoom,

        /// <summary>
        /// Phone in the SCP-106 containment.
        /// </summary>
        HczScp106Cc,

        /// <summary>
        /// Phone in the EZ three-way room.
        /// </summary>
        EzThreeWay,

        /// <summary>
        /// Phone in the EZ large office.
        /// </summary>
        EzLargeOffice,

        /// <summary>
        /// Phone in the intercom room.
        /// </summary>
        EzIntercom,

        /// <summary>
        /// Phone in the EZ small office.
        /// </summary>
        EzSmallOffice,

        /// <summary>
        /// Phone in the EZ two-story office.
        /// </summary>
        EzTwoStoryOffice,
    }
}
