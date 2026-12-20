using BepInEx;
using SPT.Reflection.Patching;
using System.Reflection;
using WTT.LegendsClient.Patches;

namespace WTT.LegendsClient
{
    [BepInPlugin("com.wtt.legends", "WTT Legends Client Portion", "1.0.0")]
    public sealed class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            new ReloadPatch().Enable();
            new InsertPatch().Enable();
        }
    }
}
