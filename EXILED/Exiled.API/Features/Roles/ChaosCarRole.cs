// -----------------------------------------------------------------------
// <copyright file="ChaosCarRole.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Roles
{
    using PlayerRoles;
    using PlayerRoles.Voice;

    using ChaosCarGameRole = PlayerRoles.ChaosCar.ChaosCarRole;

    /// <summary>
    /// Defines a role that represents the drivable Chaos Insurgency car.
    /// </summary>
    public class ChaosCarRole : Role, IVoiceRole
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChaosCarRole"/> class.
        /// </summary>
        /// <param name="baseRole">the base <see cref="ChaosCarGameRole"/>.</param>
        internal ChaosCarRole(ChaosCarGameRole baseRole)
            : base(baseRole)
        {
            this.Base = baseRole;
        }

        /// <inheritdoc/>
        public override RoleTypeId Type => RoleTypeId.DrivableChaosCar;

        /// <inheritdoc/>
        public VoiceModuleBase VoiceModule => this.Base.VoiceModule;

        /// <summary>
        /// Gets the base <see cref="ChaosCarGameRole"/>.
        /// </summary>
        public new ChaosCarGameRole Base { get; }
    }
}
