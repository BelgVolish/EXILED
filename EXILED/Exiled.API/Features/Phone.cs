// -----------------------------------------------------------------------
// <copyright file="Phone.cs" company="ExMod Team">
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
    using PlayerRoles.Voice.LandlinePhones;

    using UnityEngine;

    /// <summary>
    /// A wrapper class for <see cref="LandlinePhone"/>.
    /// </summary>
    public class Phone : IWrapper<LandlinePhone>, IWorldSpace
    {
        /// <summary>
        /// A <see cref="Dictionary{TKey,TValue}"/> containing all known <see cref="LandlinePhone"/>s and their corresponding <see cref="Phone"/>.
        /// </summary>
        internal static readonly Dictionary<LandlinePhone, Phone> LandlinePhoneToPhone = new(32, new ComponentsEqualityComparer());

        private static readonly Dictionary<string, PhoneType> NameToPhoneType = new()
        {
            ["LCZ OFFICES"] = PhoneType.LczOffices,
            ["SCP-914 CONT"] = PhoneType.LczScp914Cont,
            ["LCZ ARMORY"] = PhoneType.LczArmory,
            ["PT ROOM"] = PhoneType.LczPtRoom,
            ["GLASSROOM"] = PhoneType.LczGlassroom,
            ["TC CONTROL"] = PhoneType.TcControl,
            ["SCP-049 CC"] = PhoneType.HczScp049Cc,
            ["SCP-939 LAB"] = PhoneType.HczScp939Lab,
            ["SCP-079 CC"] = PhoneType.HczScp079Cc,
            ["SCP-096 CC"] = PhoneType.HczScp096Cc,
            ["SEGMENTUM LAB"] = PhoneType.HczSegmentumLab,
            ["HCZ ARMORY"] = PhoneType.HczArmory,
            ["TESTROOM"] = PhoneType.HczTestroom,
            ["JUNK ROOM"] = PhoneType.HczJunkRoom,
            ["SCP-106 CC"] = PhoneType.HczScp106Cc,
            ["EZ LARGE OFFICE"] = PhoneType.EzLargeOffice,
            ["INTERCOM"] = PhoneType.EzIntercom,
            ["EZ SMALL OFFICE"] = PhoneType.EzSmallOffice,
            ["EZ TWO-STORY OFFICE"] = PhoneType.EzTwoStoryOffice,
        };

        /// <summary>
        /// Initializes a new instance of the <see cref="Phone"/> class.
        /// </summary>
        /// <param name="phone">The base <see cref="LandlinePhone"/>.</param>
        internal Phone(LandlinePhone phone)
        {
            this.Base = phone;
            RemoveDestroyed();
            LandlinePhoneToPhone.Add(phone, this);
            this.Type = this.GetPhoneType();
        }

        /// <summary>
        /// Gets a <see cref="IReadOnlyCollection{T}"/> of all <see cref="Phone"/>s on the map.
        /// </summary>
        public static IReadOnlyCollection<Phone> List => LandlinePhoneToPhone.Values;

        /// <summary>
        /// Gets the base <see cref="LandlinePhone"/>.
        /// </summary>
        public LandlinePhone Base { get; }

        /// <summary>
        /// Gets the <see cref="UnityEngine.GameObject"/> of the phone.
        /// </summary>
        public GameObject GameObject => this.Base.gameObject;

        /// <summary>
        /// Gets the <see cref="UnityEngine.Transform"/> of the phone.
        /// </summary>
        public Transform Transform => this.Base.transform;

        /// <summary>
        /// Gets the position of the phone.
        /// </summary>
        public Vector3 Position => this.Base.Position;

        /// <summary>
        /// Gets the rotation of the phone.
        /// </summary>
        public Quaternion Rotation => this.Transform.rotation;

        /// <summary>
        /// Gets the <see cref="Features.Room"/> the phone is in.
        /// </summary>
        public Room Room => field ??= Room.Get(this.Base.Position);

        /// <summary>
        /// Gets the <see cref="PhoneType"/> of the phone.
        /// </summary>
        public PhoneType Type { get; }

        /// <summary>
        /// Gets the in-game name of the phone.
        /// </summary>
        public string Name => this.Base.PhoneName;

        /// <summary>
        /// Gets the current <see cref="LandlinePhone.PhoneState"/> of the phone.
        /// </summary>
        public LandlinePhone.PhoneState State => this.Base.CurState;

        /// <summary>
        /// Gets the player currently using this phone, or <see langword="null"/>.
        /// </summary>
        public Player CurrentUser => LandlineCallManager.ServerPhoneUsers
            .Where(user => user.Phone == this.Base)
            .Select(user => Player.Get(user.Player))
            .FirstOrDefault();

        /// <summary>
        /// Gets the <see cref="Phone"/>s belonging to the given <see cref="LandlinePhone"/>s.
        /// </summary>
        /// <param name="phones">The base <see cref="LandlinePhone"/>s.</param>
        /// <returns>The <see cref="Phone"/>s.</returns>
        public static IEnumerable<Phone> Get(IEnumerable<LandlinePhone> phones) => phones.Select(Get);

        /// <summary>
        /// Gets the <see cref="Phone"/> belonging to the <see cref="LandlinePhone"/>.
        /// </summary>
        /// <param name="landlinePhone">The base <see cref="LandlinePhone"/>.</param>
        /// <returns>A <see cref="Phone"/> or <see langword="null"/> if <paramref name="landlinePhone"/> is <see langword="null"/>.</returns>
        public static Phone Get(LandlinePhone landlinePhone)
        {
            if (landlinePhone == null)
                return null;

            return LandlinePhoneToPhone.TryGetValue(landlinePhone, out Phone phone) ? phone : new Phone(landlinePhone);
        }

        /// <summary>
        /// Gets the <see cref="Phone"/> belonging to the <see cref="UnityEngine.GameObject"/>, if any.
        /// </summary>
        /// <param name="gameObject">The <see cref="UnityEngine.GameObject"/>.</param>
        /// <returns>A <see cref="Phone"/> or <see langword="null"/> if not found.</returns>
        public static Phone Get(GameObject gameObject) => !gameObject ? null : Get(gameObject.GetComponentInParent<LandlinePhone>(false));

        /// <summary>
        /// Gets the <see cref="Phone"/> with the given in-game name, if any.
        /// </summary>
        /// <param name="phoneName">The in-game name.</param>
        /// <returns>A <see cref="Phone"/> or <see langword="null"/> if not found.</returns>
        public static Phone Get(string phoneName) => List.FirstOrDefault(phone => phone.Name == phoneName);

        /// <summary>
        /// Gets the first <see cref="Phone"/> of the given <see cref="PhoneType"/>, if any.
        /// </summary>
        /// <param name="phoneType">The <see cref="PhoneType"/>.</param>
        /// <returns>A <see cref="Phone"/> or <see langword="null"/> if not found.</returns>
        public static Phone Get(PhoneType phoneType) => List.FirstOrDefault(phone => phone.Type == phoneType);

        /// <summary>
        /// Gets the <see cref="Phone"/>s matching the predicate.
        /// </summary>
        /// <param name="predicate">The predicate.</param>
        /// <returns>The matching <see cref="Phone"/>s.</returns>
        public static IEnumerable<Phone> Get(Func<Phone, bool> predicate) => List.Where(predicate);

        /// <summary>
        /// Tries to get the <see cref="Phone"/> belonging to the <see cref="LandlinePhone"/>.
        /// </summary>
        /// <param name="phone">The base <see cref="LandlinePhone"/>.</param>
        /// <param name="result">The <see cref="Phone"/>.</param>
        /// <returns>Whether the <see cref="Phone"/> was found.</returns>
        public static bool TryGet(LandlinePhone phone, out Phone result) => (result = Get(phone)) != null;

        /// <summary>
        /// Tries to get the <see cref="Phone"/> with the given in-game name.
        /// </summary>
        /// <param name="phoneName">The in-game name.</param>
        /// <param name="result">The <see cref="Phone"/>.</param>
        /// <returns>Whether the <see cref="Phone"/> was found.</returns>
        public static bool TryGet(string phoneName, out Phone result) => (result = Get(phoneName)) != null;

        /// <summary>
        /// Tries to get the first <see cref="Phone"/> of the given <see cref="PhoneType"/>.
        /// </summary>
        /// <param name="phoneType">The <see cref="PhoneType"/>.</param>
        /// <param name="result">The <see cref="Phone"/>.</param>
        /// <returns>Whether the <see cref="Phone"/> was found.</returns>
        public static bool TryGet(PhoneType phoneType, out Phone result) => (result = Get(phoneType)) != null;

        /// <inheritdoc/>
        public override string ToString() => $"({this.Type}) [{this.Room}] *{this.Name}* |{this.State}| ={this.CurrentUser?.ToString() ?? "null"}=";

        private static void RemoveDestroyed()
        {
            foreach (LandlinePhone destroyed in LandlinePhoneToPhone.Keys.Where(phone => phone == null).ToList())
                LandlinePhoneToPhone.Remove(destroyed);
        }

        private PhoneType GetPhoneType()
        {
            string name = this.Name;

            if (name.StartsWith("THREE WAY"))
                return PhoneType.EzThreeWay;

            if (name.StartsWith("UNNAMED PHONE"))
                return this.Room?.Type is RoomType.HczEzCheckpointB ? PhoneType.HczEzCheckpointB : PhoneType.HczEzCheckpointA;

            return NameToPhoneType.TryGetValue(name, out PhoneType type) ? type : PhoneType.Unknown;
        }
    }
}
