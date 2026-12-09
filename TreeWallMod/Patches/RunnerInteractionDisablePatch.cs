using HarmonyLib;
using MiraAPI.Hud;
using System.Text;
using TreeWallMod.Roles.Crewmate;
using static UnityEngine.GraphicsBuffer;

namespace TreeWallMod.Patches
{
	[HarmonyPatch]
	public static class RunnerInteractionDisablePatch
	{
		[HarmonyPrefix]
		[HarmonyPatch(typeof(KillButton), nameof(KillButton.SetTarget))]
		public static void KillButtonPrefix1(KillButton __instance, ref PlayerControl __0)
		{
			if (__0 != null && __0.IsRole<RunnerRole>() && !RunnerRole.canBeInteractedWith(__0))
			{
				__0 = null;
			}
		}

		[HarmonyPrefix]
		[HarmonyPatch(typeof(KillButton), nameof(KillButton.currentTarget), MethodType.Setter)]
		public static void KillButtonPrefix2(KillButton __instance, ref PlayerControl __0)
		{
			if (__0 != null && __0.IsRole<RunnerRole>() && !RunnerRole.canBeInteractedWith(__0))
			{
				__0 = null;
			}
		}

		[HarmonyPrefix]
		[HarmonyPatch(typeof(CustomActionButton<PlayerControl>), nameof(CustomActionButton<PlayerControl>.IsTargetValid))]
		public static bool CustomActionButtonPreFix(CustomActionButton<PlayerControl> __instance, ref bool __result, PlayerControl? __0)
		{
			if (__0 != null && __0.IsRole<RunnerRole>() && !RunnerRole.canBeInteractedWith(__0))
			{
				__result = false;
				return false;
			}
			return true;
		}
	}
}
