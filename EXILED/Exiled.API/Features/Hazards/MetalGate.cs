// -----------------------------------------------------------------------
// <copyright file="MetalGate.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features.Hazards
{
    using System.Collections.Generic;
    using System.Linq;

    using Exiled.API.Interfaces;
    using global::Hazards;
    using PlayerRoles;

    using UnityEngine;

    /// <summary>
    /// A wrapper for <see cref="MetalGateHazard"/> (the metal detector gate).
    /// </summary>
    public class MetalGate : IWrapper<MetalGateHazard>, IPosition
    {
        /// <summary>
        /// A <see cref="Dictionary{TKey,TValue}"/> containing all known <see cref="MetalGateHazard"/>s and their corresponding <see cref="MetalGate"/>.
        /// </summary>
        internal static readonly Dictionary<MetalGateHazard, MetalGate> MetalGateHazardToMetalGate = new(new ComponentsEqualityComparer());

        /// <summary>
        /// Initializes a new instance of the <see cref="MetalGate"/> class.
        /// </summary>
        /// <param name="hazard">The <see cref="MetalGateHazard"/> instance.</param>
        internal MetalGate(MetalGateHazard hazard)
        {
            this.Base = hazard;

            foreach (MetalGateHazard destroyed in MetalGateHazardToMetalGate.Keys.Where(gate => gate == null).ToList())
                MetalGateHazardToMetalGate.Remove(destroyed);

            MetalGateHazardToMetalGate.Add(hazard, this);
        }

        /// <summary>
        /// Gets a <see cref="IReadOnlyCollection{T}"/> of all <see cref="MetalGate"/>s on the map.
        /// </summary>
        public static IReadOnlyCollection<MetalGate> List => MetalGateHazardToMetalGate.Values;

        /// <summary>
        /// Gets the <see cref="MetalGateHazard"/>.
        /// </summary>
        public MetalGateHazard Base { get; }

        /// <summary>
        /// Gets the <see cref="UnityEngine.GameObject"/> of the gate.
        /// </summary>
        public GameObject GameObject => this.Base.gameObject;

        /// <summary>
        /// Gets the position of the gate.
        /// </summary>
        public Vector3 Position => this.Base.transform.position;

        /// <summary>
        /// Gets the <see cref="Features.Room"/> the gate is in.
        /// </summary>
        public Room Room => field ??= Room.FindParentRoom(this.GameObject);

        /// <summary>
        /// Gets or sets the teams that trigger the gate.
        /// </summary>
        public Team[] Teams
        {
            get => this.Base.Teams;
            set => this.Base.Teams = value;
        }

        /// <summary>
        /// Gets or sets the roles that trigger the gate.
        /// </summary>
        public RoleTypeId[] Roles
        {
            get => this.Base.Roles;
            set => this.Base.Roles = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether disguised roles (SCP-953) trigger the gate.
        /// </summary>
        public bool TriggerOnDisguisedRoles
        {
            get => this.Base.TriggerOnDisguisedRoles;
            set => this.Base.TriggerOnDisguisedRoles = value;
        }

        /// <summary>
        /// Gets the <see cref="MetalGate"/> belonging to the <see cref="MetalGateHazard"/>.
        /// </summary>
        /// <param name="hazard">The <see cref="MetalGateHazard"/>.</param>
        /// <returns>A <see cref="MetalGate"/> or <see langword="null"/> if <paramref name="hazard"/> is <see langword="null"/>.</returns>
        public static MetalGate Get(MetalGateHazard hazard)
        {
            if (hazard == null)
                return null;

            return MetalGateHazardToMetalGate.TryGetValue(hazard, out MetalGate gate) ? gate : new MetalGate(hazard);
        }
    }
}
