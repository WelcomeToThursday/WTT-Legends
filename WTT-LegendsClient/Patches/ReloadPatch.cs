using SPT.Reflection.Patching;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Gun = EFT.Player.FirearmController;

namespace WTT.LegendsClient.Patches
{
        internal sealed class ReloadPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            typeof(Gun.ReloadExternalMagOperation).GetMethod(nameof(Gun.ReloadExternalMagOperation.OnMagAppeared));

        [PatchPrefix]
        private static void BeforeShow(Gun.ReloadExternalMagOperation __instance)
        {
            if (__instance._magAppeared) return;
            var result = __instance.ReloadExternalMagResult;
            if (result?.NextMagazine?.IsAnimated == true)
                __instance.FirearmsAnimator.SetAmmoOnMag(result.NextMagazine.Count + (result.PopNewAmmoResult != null ? 1 : 0));
        }
    }
 }
