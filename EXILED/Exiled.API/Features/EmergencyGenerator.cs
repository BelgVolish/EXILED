// -----------------------------------------------------------------------
// <copyright file="EmergencyGenerator.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Enums;
    using Exiled.API.Interfaces;
    using Interactables.Interobjects.DoorUtils;
    using MapGeneration.Distributors;

    using UnityEngine;

    using BaseEmergencyGenerator = MapGeneration.Distributors.EmergencyGenerator;

    /// <summary>
    /// A wrapper class for <see cref="BaseEmergencyGenerator"/>.
    /// </summary>
    public class EmergencyGenerator : IWrapper<BaseEmergencyGenerator>, IWorldSpace
    {
        /// <summary>
        /// A <see cref="Dictionary{TKey,TValue}"/> containing all known <see cref="BaseEmergencyGenerator"/>s and their corresponding <see cref="EmergencyGenerator"/>.
        /// </summary>
        internal static readonly Dictionary<BaseEmergencyGenerator, EmergencyGenerator> BaseToEmergencyGenerator = new(new ComponentsEqualityComparer());

        /// <summary>
        /// Initializes a new instance of the <see cref="EmergencyGenerator"/> class.
        /// </summary>
        /// <param name="baseEmergencyGenerator">The <see cref="BaseEmergencyGenerator"/>.</param>
        internal EmergencyGenerator(BaseEmergencyGenerator baseEmergencyGenerator)
        {
            this.Base = baseEmergencyGenerator;

            foreach (BaseEmergencyGenerator destroyed in BaseToEmergencyGenerator.Keys.Where(generator => generator == null).ToList())
                BaseToEmergencyGenerator.Remove(destroyed);

            BaseToEmergencyGenerator.Add(baseEmergencyGenerator, this);
        }

        /// <summary>
        /// Gets a <see cref="IReadOnlyCollection{T}"/> of all <see cref="EmergencyGenerator"/>s on the map.
        /// </summary>
        public static IReadOnlyCollection<EmergencyGenerator> List => BaseToEmergencyGenerator.Values;

        /// <summary>
        /// Gets the base <see cref="BaseEmergencyGenerator"/>.
        /// </summary>
        public BaseEmergencyGenerator Base { get; }

        /// <summary>
        /// Gets the <see cref="UnityEngine.GameObject"/> of the generator.
        /// </summary>
        public GameObject GameObject => this.Base.gameObject;

        /// <summary>
        /// Gets the <see cref="UnityEngine.Transform"/> of the generator.
        /// </summary>
        public Transform Transform => this.Base.transform;

        /// <summary>
        /// Gets the position of the generator.
        /// </summary>
        public Vector3 Position => this.Transform.position;

        /// <summary>
        /// Gets the rotation of the generator.
        /// </summary>
        public Quaternion Rotation => this.Transform.rotation;

        /// <summary>
        /// Gets the <see cref="Features.Room"/> the generator is in.
        /// </summary>
        public Room Room => field ??= Room.FindParentRoom(this.GameObject);

        /// <summary>
        /// Gets or sets the generator's state flags.
        /// </summary>
        public GeneratorState State
        {
            get => (GeneratorState)this.Base.Network_flags;
            set => this.Base.Network_flags = (byte)value;
        }

        /// <summary>
        /// Gets or sets the generator's synchronized time.
        /// </summary>
        public short CurrentTime
        {
            get => this.Base.Network_syncTime;
            set => this.Base.Network_syncTime = value;
        }

        /// <summary>
        /// Gets a value indicating whether the generator is ready to be activated.
        /// </summary>
        public bool IsReady => this.Base.ActivationReady;

        /// <summary>
        /// Gets or sets a value indicating whether the generator is engaged.
        /// </summary>
        public bool IsEngaged
        {
            get => this.Base.Engaged;
            set => this.Base.Engaged = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the generator is activating.
        /// </summary>
        public bool IsActivating
        {
            get => this.Base.Activating;
            set => this.Base.Activating = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the generator's door is open.
        /// </summary>
        public bool IsOpen
        {
            get => GeneratorBase.HasFlag(this.Base.Network_flags, GeneratorBase.GeneratorFlags.Open);
            set => this.Base.ServerSetFlag(GeneratorBase.GeneratorFlags.Open, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether the generator is unlocked.
        /// </summary>
        public bool IsUnlocked
        {
            get => GeneratorBase.HasFlag(this.Base.Network_flags, GeneratorBase.GeneratorFlags.Unlocked);
            set => this.Base.ServerSetFlag(GeneratorBase.GeneratorFlags.Unlocked, value);
        }

        /// <summary>
        /// Gets or sets the delay before the lever can be used.
        /// </summary>
        public float LeverDelay
        {
            get => this.Base._leverDelay;
            set => this.Base._leverDelay = value;
        }

        /// <summary>
        /// Gets or sets the interaction cooldown.
        /// </summary>
        public float InteractionCooldown
        {
            get => this.Base._targetCooldown;
            set => this.Base._targetCooldown = value;
        }

        /// <summary>
        /// Gets or sets the total activation time.
        /// </summary>
        public float ActivationTime
        {
            get => this.Base._totalActivationTime;
            set => this.Base._totalActivationTime = value;
        }

        /// <summary>
        /// Gets or sets the total deactivation time.
        /// </summary>
        public float DeactivationTime
        {
            get => this.Base._totalDeactivationTime;
            set => this.Base._totalDeactivationTime = value;
        }

        /// <summary>
        /// Gets or sets the cooldown of the panel toggle.
        /// </summary>
        public float TogglePanelCooldown
        {
            get => this.Base._doorToggleCooldownTime;
            set => this.Base._doorToggleCooldownTime = value;
        }

        /// <summary>
        /// Gets or sets the cooldown after unlocking.
        /// </summary>
        public float UnlockCooldown
        {
            get => this.Base._unlockCooldownTime;
            set => this.Base._unlockCooldownTime = value;
        }

        /// <summary>
        /// Gets or sets the cooldown after a denied unlock.
        /// </summary>
        public float DeniedUnlockCooldown
        {
            get => this.Base._deniedCooldownTime;
            set => this.Base._deniedCooldownTime = value;
        }

        /// <summary>
        /// Gets or sets the last player who activated the generator.
        /// </summary>
        public Player LastActivator
        {
            get => Player.Get(this.Base.LastActivator.Hub);
            set => this.Base.LastActivator = value.Footprint;
        }

        /// <summary>
        /// Gets or sets the keycard permissions required to unlock the generator.
        /// </summary>
        public KeycardPermissions KeycardPermissions
        {
            get => (KeycardPermissions)this.Base._requiredPermission;
            set => this.Base._requiredPermission = (DoorPermissionFlags)value;
        }

        /// <summary>
        /// Gets the <see cref="EmergencyGenerator"/> belonging to the <see cref="BaseEmergencyGenerator"/>.
        /// </summary>
        /// <param name="baseEmergencyGenerator">The <see cref="BaseEmergencyGenerator"/>.</param>
        /// <returns>An <see cref="EmergencyGenerator"/> or <see langword="null"/> if <paramref name="baseEmergencyGenerator"/> is <see langword="null"/>.</returns>
        public static EmergencyGenerator Get(BaseEmergencyGenerator baseEmergencyGenerator)
        {
            if (baseEmergencyGenerator == null)
                return null;

            return BaseToEmergencyGenerator.TryGetValue(baseEmergencyGenerator, out EmergencyGenerator generator) ? generator : new EmergencyGenerator(baseEmergencyGenerator);
        }

        /// <summary>
        /// Gets the <see cref="EmergencyGenerator"/>s with the given state flag.
        /// </summary>
        /// <param name="state">The <see cref="GeneratorState"/>.</param>
        /// <returns>The matching <see cref="EmergencyGenerator"/>s.</returns>
        public static IEnumerable<EmergencyGenerator> Get(GeneratorState state) =>
            List.Where(generator => GeneratorBase.HasFlag(generator.Base.Network_flags, (GeneratorBase.GeneratorFlags)state));

        /// <summary>
        /// Gets the <see cref="EmergencyGenerator"/>s matching the predicate.
        /// </summary>
        /// <param name="predicate">The predicate.</param>
        /// <returns>The matching <see cref="EmergencyGenerator"/>s.</returns>
        public static IEnumerable<EmergencyGenerator> Get(Func<EmergencyGenerator, bool> predicate) => List.Where(predicate);

        /// <summary>
        /// Plays the denied animation without any permissions.
        /// </summary>
        public void DenyUnlock() => this.Base.RpcDenied(DoorPermissionFlags.None);

        /// <summary>
        /// Plays the denied animation for the given permissions.
        /// </summary>
        /// <param name="doorPermission">The permissions.</param>
        public void DenyUnlock(KeycardPermissions doorPermission) => this.Base.RpcDenied((DoorPermissionFlags)doorPermission);

        /// <inheritdoc/>
        public override string ToString() => $"{this.State} ({this.KeycardPermissions})";
    }
}
