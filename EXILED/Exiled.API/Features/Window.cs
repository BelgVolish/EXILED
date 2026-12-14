// -----------------------------------------------------------------------
// <copyright file="Window.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.API.Features
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using DamageHandlers;
    using Enums;
    using Exiled.API.Extensions;
    using Exiled.API.Features.Doors;
    using Exiled.API.Interfaces;
    using MapGeneration;
    using MapGeneration.Spawnables;
    using UnityEngine;

    /// <summary>
    /// A wrapper class for <see cref="BreakableGlass"/>.
    /// </summary>
    public class Window : IWrapper<BreakableGlass>, IWorldSpace
    {
        /// <summary>
        /// A <see cref="Dictionary{TKey,TValue}"/> containing all known <see cref="BreakableGlass"/>s and their corresponding <see cref="Window"/>.
        /// </summary>
        internal static readonly Dictionary<BreakableGlass, Window> BreakableWindowToWindow = new(new ComponentsEqualityComparer());

        /// <summary>
        /// Initializes a new instance of the <see cref="Window"/> class.
        /// </summary>
        /// <param name="window">The base <see cref="BreakableGlass"/> for this door.</param>
        /// <param name="room">The <see cref="Room"/> for this window.</param>
        internal Window(BreakableGlass window, Room room)
        {
            BreakableWindowToWindow.Add(window, this);
            this.Base = window;
            this.Room = room;
            this.Type = this.GetGlassType();

            if (this.Type is GlassType.Unknown)
                Log.Warn($"[GLASSTYPE UNKNOWN] Room = ({this.Room}) BASE = [{this.Base}] HP = {{{this.Base?.Health}}}");
        }

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Window"/> which contains all the <see cref="Window"/> instances.
        /// </summary>
        public static IReadOnlyCollection<Window> List => BreakableWindowToWindow.Values;

        /// <summary>
        /// Gets the base-game <see cref="BreakableGlass"/> for this window.
        /// </summary>
        public BreakableGlass Base { get; }

        /// <summary>
        /// Gets the <see cref="UnityEngine.GameObject"/> of the window.
        /// </summary>
        public GameObject GameObject => this.Base.gameObject;

        /// <summary>
        /// Gets the window's <see cref="UnityEngine.Transform"/>.
        /// </summary>
        public Transform Transform => this.Base.transform;

        /// <summary>
        /// Gets the <see cref="Features.Room"/> the window is in.
        /// </summary>
        public Room Room { get; }

        /// <summary>
        /// Gets the window's <see cref="GlassType"/>.
        /// </summary>
        public GlassType Type { get; }

        /// <summary>
        /// Gets the window's <see cref="ZoneType"/>.
        /// </summary>
        public ZoneType Zone => this.Room.Zone;

        /// <summary>
        /// Gets or sets the window's position.
        /// </summary>
        public Vector3 Position
        {
            get => this.GameObject.transform.position;
            set => this.GameObject.transform.position = value;
        }

        /// <summary>
        /// Gets a value indicating whether this window is breakable.
        /// </summary>
        public bool IsBreakable => !this.Base.IsBroken;

        /// <summary>
        /// Gets or sets a value indicating whether this window is broken.
        /// </summary>
        public bool IsBroken
        {
            get => this.Base.IsBroken;
            set => this.Base.IsBroken = value;
        }

        /// <summary>
        /// Gets or sets if the window's remaining health. No effect if the window cannot be broken.
        /// </summary>
        public float Health
        {
            get => this.Base.Health;
            set => this.Base.Health = value;
        }

        /// <summary>
        /// Gets or sets the window's rotation.
        /// </summary>
        public Quaternion Rotation
        {
            get => this.GameObject.transform.rotation;
            set => this.GameObject.transform.rotation = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether this window can be broken by SCP.
        /// </summary>
        public bool DisableScpDamage
        {
            get => this.Base._preventScpDamage;
            set => this.Base._preventScpDamage = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether this window is broken.
        /// </summary>
        [Obsolete("You should use IsBroken Propperty now", true)]
        public bool SyncStatus
        {
            get => this.Base.IsBroken;
            set => this.Base.IsBroken = value;
        }

        /// <summary>
        /// Gets or sets a value indicating who is the LastAttacker.
        /// </summary>
        public Player LastAttacker
        {
            get => Player.Get(this.Base.LastAttacker.Hub);
            set => this.Base.LastAttacker = value.Footprint;
        }

        /// <summary>
        /// Gets the window object associated with a specific <see cref="Window"/>, or creates a new one if there isn't one.
        /// </summary>
        /// <param name="breakableWindow">The base-game <see cref="Window"/>.</param>
        /// <returns>A <see cref="Door"/> wrapper object.</returns>
        public static Window Get(BreakableGlass breakableWindow) => BreakableWindowToWindow.TryGetValue(breakableWindow, out Window window)
            ? window
            : new(breakableWindow, breakableWindow.GetComponentInParent<Room>());

        /// <summary>
        /// Gets a <see cref="IEnumerable{T}"/> of <see cref="Window"/> filtered based on a predicate.
        /// </summary>
        /// <param name="predicate">The condition to satisfy.</param>
        /// <returns>A <see cref="IEnumerable{T}"/> of <see cref="Window"/> which contains elements that satify the condition.</returns>
        public static IEnumerable<Window> Get(Func<Window, bool> predicate) => List.Where(predicate);

        /// <summary>
        /// Try-get a <see cref="Window"/> belonging to the <see cref="BreakableGlass"/>, if any.
        /// </summary>
        /// <param name="breakableWindow">The <see cref="BreakableGlass"/> instance.</param>
        /// <param name="window">A <see cref="Window"/> or <see langword="null"/> if not found.</param>
        /// <returns>Whether a window was found.</returns>
        public static bool TryGet(BreakableGlass breakableWindow, out Window window)
        {
            window = Get(breakableWindow);
            return window is not null;
        }

        /// <summary>
        /// Try-get a <see cref="IEnumerable{T}"/> of <see cref="Window"/> filtered based on a predicate.
        /// </summary>
        /// <param name="predicate">The condition to satisfy.</param>
        /// <param name="windows">A <see cref="IEnumerable{T}"/> of <see cref="Window"/> which contains elements that satify the condition.</param>
        /// <returns>Whether at least one window was found.</returns>
        public static bool TryGet(Func<Window, bool> predicate, out IEnumerable<Window> windows)
        {
            windows = Get(predicate);
            return windows.Any();
        }

        /// <summary>
        /// Break the window.
        /// </summary>
        public void BreakWindow() => this.Base.ServerDamageWindow(this.Health);

        /// <summary>
        /// Damages the window.
        /// </summary>
        /// <param name="amount">The amount of damage to deal.</param>
        public void DamageWindow(float amount) => this.Base.ServerDamageWindow(amount);

        /// <summary>
        /// Damages the window.
        /// </summary>
        /// <param name="amount">The amount of damage to deal.</param>
        /// <param name="handler">The handler of damage.</param>
        public void DamageWindow(float amount, DamageHandlerBase handler) => this.Base.Damage(amount, handler, Vector3.zero);

        /// <summary>
        /// Returns the Window in a human-readable format.
        /// </summary>
        /// <returns>A string containing Window-related data.</returns>
        public override string ToString() => $"{this.Type} ({this.Health}) [{this.IsBroken}] *{this.DisableScpDamage}*";

        private GlassType GetGlassType() => this.Room?.Type switch
        {
            RoomType.LczGlassBox => GlassType.GR18,
            RoomType.Lcz330 => GlassType.Scp330,
            RoomType.LczPlants => GlassType.Plants,
            RoomType.Hcz049 => GlassType.Scp049,
            RoomType.HczHid => GlassType.MicroHid,
            RoomType.Hcz079 => this.Base.name.StartsWith("HCZ Recontainment Button") ? GlassType.Scp079Trigger : GlassType.Scp079,
            RoomType.HczEzCheckpointA => GlassType.HczEzCheckpointA,
            RoomType.HczEzCheckpointB => GlassType.HczEzCheckpointB,
            RoomType.HczTestRoom => GlassType.TestRoom,
            RoomType.Hcz127 => this.Base.name.ElementAtOrDefault(8) == '3' ? GlassType.Scp127Large : GlassType.Scp127Small,
            RoomType.HczLoadingBay => GlassType.HczLoadingBay,
            RoomType.LczPlants2 => GlassType.Plants2,
            RoomType.EzGateB => this.Base.name.Length is 18 ? GlassType.GateBSecurity : GlassType.GateBHallway,
            RoomType.Surface => this.GetSurfaceGlassType(),
            _ => GlassType.Unknown,
        };

        private GlassType GetSurfaceGlassType()
        {
            string room = this.Base.GetComponentInParent<RoomIdentifier>()?.name ?? string.Empty;
            char index = this.Base.name.ElementAtOrDefault(16);

            if (room.StartsWith("SZ_CASSIE_ROOM"))
            {
                return index switch
                {
                    '1' => GlassType.SurfaceCassieUpperHall,
                    '2' or '3' => GlassType.SurfaceCassieLowerHall,
                    '4' or '5' or '6' => GlassType.SurfaceCassieChamber,
                    _ => GlassType.Surface,
                };
            }

            if (room.StartsWith("SZ_GATE_A"))
            {
                return index switch
                {
                    '1' => GlassType.SurfaceUpstairCornerRoadGateA,
                    '2' or '3' => GlassType.SurfaceBigWindowGateA,
                    '4' => GlassType.SurfaceStairUpperGateA,
                    '5' or '6' => GlassType.SurfaceSmallWindowGateA,
                    '7' => GlassType.SurfaceRoofGateA,
                    '8' => GlassType.SurfaceStairLowerGateA,
                    '9' or '0' => GlassType.SurfaceAdminOfficeGateA,
                    _ => GlassType.Surface,
                };
            }

            return GlassType.Surface;
        }
    }
}