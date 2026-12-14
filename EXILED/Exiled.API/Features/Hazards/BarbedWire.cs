// -----------------------------------------------------------------------
// <copyright file="BarbedWire.cs" company="ExMod Team">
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

    using UnityEngine;

    /// <summary>
    /// A wrapper for <see cref="BarbedWireHazard"/>.
    /// </summary>
    public class BarbedWire : IWrapper<BarbedWireHazard>, IPosition
    {
        /// <summary>
        /// A <see cref="Dictionary{TKey,TValue}"/> containing all known <see cref="BarbedWireHazard"/>s and their corresponding <see cref="BarbedWire"/>.
        /// </summary>
        internal static readonly Dictionary<BarbedWireHazard, BarbedWire> BarbedWireHazardToBarbedWire = new(new ComponentsEqualityComparer());

        /// <summary>
        /// Initializes a new instance of the <see cref="BarbedWire"/> class.
        /// </summary>
        /// <param name="hazard">The <see cref="BarbedWireHazard"/> instance.</param>
        internal BarbedWire(BarbedWireHazard hazard)
        {
            this.Base = hazard;

            foreach (BarbedWireHazard destroyed in BarbedWireHazardToBarbedWire.Keys.Where(wire => wire == null).ToList())
                BarbedWireHazardToBarbedWire.Remove(destroyed);

            BarbedWireHazardToBarbedWire.Add(hazard, this);
        }

        /// <summary>
        /// Gets a <see cref="IReadOnlyCollection{T}"/> of all <see cref="BarbedWire"/>s on the map.
        /// </summary>
        public static IReadOnlyCollection<BarbedWire> List => BarbedWireHazardToBarbedWire.Values;

        /// <summary>
        /// Gets the <see cref="BarbedWireHazard"/>.
        /// </summary>
        public BarbedWireHazard Base { get; }

        /// <summary>
        /// Gets the <see cref="UnityEngine.GameObject"/> of the barbed wire.
        /// </summary>
        public GameObject GameObject => this.Base.gameObject;

        /// <summary>
        /// Gets the position of the barbed wire.
        /// </summary>
        public Vector3 Position => this.Base.transform.position;

        /// <summary>
        /// Gets the <see cref="Features.Room"/> the barbed wire is in.
        /// </summary>
        public Room Room => field ??= Room.FindParentRoom(this.GameObject);

        /// <summary>
        /// Gets the <see cref="BarbedWire"/> belonging to the <see cref="BarbedWireHazard"/>.
        /// </summary>
        /// <param name="hazard">The <see cref="BarbedWireHazard"/>.</param>
        /// <returns>A <see cref="BarbedWire"/> or <see langword="null"/> if <paramref name="hazard"/> is <see langword="null"/>.</returns>
        public static BarbedWire Get(BarbedWireHazard hazard)
        {
            if (hazard == null)
                return null;

            return BarbedWireHazardToBarbedWire.TryGetValue(hazard, out BarbedWire wire) ? wire : new BarbedWire(hazard);
        }
    }
}
