// -----------------------------------------------------------------------
// <copyright file="Scp953Role.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Roles
{
    using System.Collections.Generic;

    using PlayerRoles;
    using PlayerRoles.PlayableScps;
    using PlayerRoles.PlayableScps.HumeShield;
    using PlayerRoles.PlayableScps.Scp953;
    using PlayerRoles.Subroutines;

    using Scp953GameRole = PlayerRoles.PlayableScps.Scp953.Scp953Role;

    /// <summary>
    /// Defines a role that represents SCP-953.
    /// </summary>
    public class Scp953Role : FpcRole, ISubroutinedScpRole, IHumeShieldRole, ISpawnableScp
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Scp953Role"/> class.
        /// </summary>
        /// <param name="baseRole">the base <see cref="Scp953GameRole"/>.</param>
        internal Scp953Role(Scp953GameRole baseRole)
            : base(baseRole)
        {
            this.Base = baseRole;

            if (!this.SubroutineModule.TryGetSubroutine(out Scp953BewitchAbility scp953BewitchAbility))
                Log.Error("Scp953BewitchAbility not found in Scp953Role::ctor");

            this.BewitchAbility = scp953BewitchAbility;

            if (!this.SubroutineModule.TryGetSubroutine(out Scp953DisguiseExpirationModule scp953DisguiseExpirationModule))
                Log.Error("Scp953DisguiseExpirationModule not found in Scp953Role::ctor");

            this.DisguiseExpirationModule = scp953DisguiseExpirationModule;

            if (!this.SubroutineModule.TryGetSubroutine(out Scp953EssenceController scp953EssenceController))
                Log.Error("Scp953EssenceController not found in Scp953Role::ctor");

            this.EssenceController = scp953EssenceController;

            if (!this.SubroutineModule.TryGetSubroutine(out Scp953FoxHuntAbility scp953FoxHuntAbility))
                Log.Error("Scp953FoxHuntAbility not found in Scp953Role::ctor");

            this.FoxHuntAbility = scp953FoxHuntAbility;

            if (!this.SubroutineModule.TryGetSubroutine(out Scp953GrappleHandler scp953GrappleHandler))
                Log.Error("Scp953GrappleHandler not found in Scp953Role::ctor");

            this.GrappleHandler = scp953GrappleHandler;

            if (!this.SubroutineModule.TryGetSubroutine(out Scp953InventoryAbility scp953InventoryAbility))
                Log.Error("Scp953InventoryAbility not found in Scp953Role::ctor");

            this.InventoryAbility = scp953InventoryAbility;

            if (!this.SubroutineModule.TryGetSubroutine(out Scp953KillAssistTracker scp953KillAssistTracker))
                Log.Error("Scp953KillAssistTracker not found in Scp953Role::ctor");

            this.KillAssistTracker = scp953KillAssistTracker;

            if (!this.SubroutineModule.TryGetSubroutine(out Scp953PolymorphicAbility scp953PolymorphicAbility))
                Log.Error("Scp953PolymorphicAbility not found in Scp953Role::ctor");

            this.PolymorphicAbility = scp953PolymorphicAbility;

            if (!this.SubroutineModule.TryGetSubroutine(out Scp953PounceAbility scp953PounceAbility))
                Log.Error("Scp953PounceAbility not found in Scp953Role::ctor");

            this.PounceAbility = scp953PounceAbility;

            if (!this.SubroutineModule.TryGetSubroutine(out Scp953SlashAbility scp953SlashAbility))
                Log.Error("Scp953SlashAbility not found in Scp953Role::ctor");

            this.SlashAbility = scp953SlashAbility;
        }

        /// <inheritdoc/>
        public override RoleTypeId Type => RoleTypeId.Scp953;

        /// <inheritdoc/>
        public SubroutineManagerModule SubroutineModule => this.Base.SubroutineModule;

        /// <inheritdoc/>
        public HumeShieldModuleBase HumeShieldModule => this.Base.HumeShieldModule;

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953MovementModule"/>.
        /// </summary>
        public Scp953MovementModule MovementModule => this.PounceAbility._movementModule;

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953BewitchAbility"/>.
        /// </summary>
        public Scp953BewitchAbility BewitchAbility { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953DisguiseExpirationModule"/>.
        /// </summary>
        public Scp953DisguiseExpirationModule DisguiseExpirationModule { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953EssenceController"/>.
        /// </summary>
        public Scp953EssenceController EssenceController { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953FoxHuntAbility"/>.
        /// </summary>
        public Scp953FoxHuntAbility FoxHuntAbility { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953GrappleHandler"/>.
        /// </summary>
        public Scp953GrappleHandler GrappleHandler { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953InventoryAbility"/>.
        /// </summary>
        public Scp953InventoryAbility InventoryAbility { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953KillAssistTracker"/>.
        /// </summary>
        public Scp953KillAssistTracker KillAssistTracker { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953PolymorphicAbility"/>.
        /// </summary>
        public Scp953PolymorphicAbility PolymorphicAbility { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953PounceAbility"/>.
        /// </summary>
        public Scp953PounceAbility PounceAbility { get; }

        /// <summary>
        /// Gets SCP-953's <see cref="Scp953SlashAbility"/>.
        /// </summary>
        public Scp953SlashAbility SlashAbility { get; }

        /// <summary>
        /// Gets or sets the amount of time before SCP-953 can attack again.
        /// </summary>
        public float AttackCooldown
        {
            get => this.SlashAbility.Cooldown.Remaining;
            set
            {
                this.SlashAbility.Cooldown.Remaining = value;
                this.SlashAbility.ServerSendRpc(true);
            }
        }

        /// <summary>
        /// Gets the base <see cref="Scp953GameRole"/>.
        /// </summary>
        public new Scp953GameRole Base { get; }

        /// <summary>
        /// Gets the spawn chance of SCP-953.
        /// </summary>
        /// <param name="alreadySpawned">The list of roles already spawned.</param>
        /// <returns>The spawn chance.</returns>
        public float GetSpawnChance(List<RoleTypeId> alreadySpawned) => this.Base.GetSpawnChance(alreadySpawned);
    }
}
