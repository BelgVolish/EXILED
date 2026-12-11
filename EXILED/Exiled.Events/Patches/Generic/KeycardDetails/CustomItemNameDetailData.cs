// -----------------------------------------------------------------------
// <copyright file="CustomItemNameDetailData.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Generic.KeycardDetails
{
    using Exiled.API.Features.Items.Keycards;
    using HarmonyLib;
    using InventorySystem.Items.Keycards;

    /// <summary>
    /// Patch for storing item name from custom keycards.
    /// </summary>
    [HarmonyPatch(typeof(CustomItemNameDetail))]
    public class CustomItemNameDetailData
    {
        [HarmonyPatch(nameof(CustomItemNameDetail.WriteNewItem))]
        [HarmonyPostfix]
        private static void PostfixItem(KeycardItem item)
        {
            if (!CustomKeycardItem.DataDict.TryGetValue(item.ItemSerial, out KeycardData data))
                CustomKeycardItem.DataDict[item.ItemSerial] = data = new KeycardData();
            data.ItemName = CustomItemNameDetail._customText;
        }

        [HarmonyPatch(nameof(CustomItemNameDetail.WriteNewPickup))]
        [HarmonyPostfix]
        private static void PostfixPickup(KeycardPickup pickup)
        {
            if (!CustomKeycardItem.DataDict.TryGetValue(pickup.ItemId.SerialNumber, out KeycardData data))
                CustomKeycardItem.DataDict[pickup.ItemId.SerialNumber] = data = new KeycardData();
            data.ItemName = CustomItemNameDetail._customText;
        }
    }
}