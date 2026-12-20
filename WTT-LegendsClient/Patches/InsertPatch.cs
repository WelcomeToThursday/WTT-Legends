using SPT.Reflection.Patching;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Gun = EFT.Player.FirearmController;

namespace WTT.LegendsClient.Patches
{
    internal sealed class InsertPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(Gun.InsertMagOperation).GetMethod(nameof(Gun.InsertMagOperation.OnMagAppeared));

    [PatchPrefix]
    private static void BeforeShow(Gun.InsertMagOperation __instance)
    {
        if (__instance._magAppeared) return;
        var result = __instance._insertMagResult;
        if (result?.Magazine?.IsAnimated == true)
            __instance.FirearmsAnimator.SetAmmoOnMag(result.MagazineAmmoCount + (result.HasNewAmmo ? 1 : 0));
    }
}
}
