// -----------------------------------------------------------------------
// <copyright file="Scp953Role.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Roles
{
    using PlayerRoles;
    using PlayerRoles.PlayableScps.HumeShield;
    using PlayerRoles.Subroutines;

    using Scp953GameRole = PlayerRoles.PlayableScps.Scp953.Scp953Role;

    /// <summary>
    /// Defines a role that represents SCP-953.
    /// </summary>
    public class Scp953Role : FpcRole, ISubroutinedScpRole, IHumeShieldRole
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Scp953Role"/> class.
        /// </summary>
        /// <param name="baseRole">the base <see cref="Scp953GameRole"/>.</param>
        internal Scp953Role(Scp953GameRole baseRole)
            : base(baseRole)
        {
            this.Base = baseRole;
        }

        /// <inheritdoc/>
        public override RoleTypeId Type => RoleTypeId.Scp953;

        /// <inheritdoc/>
        public SubroutineManagerModule SubroutineModule => this.Base.SubroutineModule;

        /// <inheritdoc/>
        public HumeShieldModuleBase HumeShieldModule => this.Base.HumeShieldModule;

        /// <summary>
        /// Gets the base <see cref="Scp953GameRole"/>.
        /// </summary>
        public new Scp953GameRole Base { get; }
    }
}
