using HarmonyLib;
using System.IO;

namespace Tweaks
{
	[HarmonyPatch(typeof(Terraria.Player), "GetRespawnTime")]
    public class Patch
    {
        public static void Execute()
        {
            var harmony = new Harmony("com.pezeee.no_respawn_time");
			
			harmony.PatchAll();
        }
		
		public static void Postfix(ref int __result)
		{
			__result = 60;
		}
    }
}