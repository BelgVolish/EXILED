// -----------------------------------------------------------------------
// <copyright file="RagdollSkinningFix.cs" company="ExMod Team">
// Copyright (c) ExMod Team. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace Exiled.Events.Patches.Fixes
{
#pragma warning disable SA1313 // Parameter names should begin with lower-case letter
    using HarmonyLib;

    using PlayerRoles.Ragdolls;

    using UnityEngine;

    /// <summary>
    /// Patches <see cref="AutoHumanRagdoll.ServerInstantiateSelf"/>.
    /// В SCP:SL 15.0 у моделей трупов включён <see cref="SkinnedMeshRenderer.updateWhenOffscreen"/>, и сервер без графики каждый кадр
    /// считает их скиннинг (~0,6 мс на труп). На сервере он выключается, как в 14.x; клиент строит модель трупа сам.
    /// </summary>
    [HarmonyPatch(typeof(AutoHumanRagdoll), nameof(AutoHumanRagdoll.ServerInstantiateSelf))]
    internal static class RagdollSkinningFix
    {
        private static void Postfix(BasicRagdoll __result)
        {
            foreach (SkinnedMeshRenderer renderer in __result.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                renderer.updateWhenOffscreen = false;
        }
    }
}
