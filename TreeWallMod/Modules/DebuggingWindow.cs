using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Meeting.Voting;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Utilities;
using Reactor.Networking.Attributes;
using Reactor.Utilities.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using TreeWallMod.Modifiers.Neutral;
using TreeWallMod.Options.Modifiers;
using TreeWallMod.Roles.Crewmate;
using TreeWallMod.Roles.Neutral;
using UnityEngine;
using static TreeWallMod.Modules.Debugging;

namespace TreeWallMod.Modules
{
	[RegisterInIl2Cpp]
	public class DebuggingWindow(IntPtr cppPtr) : MonoBehaviour(cppPtr)
	{
		private bool _showWindow = false;
		private Rect _windowRect = new Rect(20, 20, 350, 380);

		public void Update()
		{
			if (Input.GetKeyDown(KeyCode.F1))
			{
				_showWindow = !_showWindow;
			}
		}

		public void OnGUI()
		{
			if (!_showWindow) return;

			_windowRect = GUI.Window(
				0,
				_windowRect,
				(GUI.WindowFunction)DrawWindowContents,
				"Mod Testing Debugger"
			);
		}

		public void DrawWindowContents(int windowID)
		{
			GUILayout.Label("Mod Status: Active");

			if (GUILayout.Button("Camera"))
			{
				Message(DebugCamera());
			}
			if (GUILayout.Button("KillButton"))
			{
				Message(DebugKillButton());
			}
			if (GUILayout.Button("SpawnHeadless"))
			{
				if (TutorialManager.InstanceExists)
				{
					HeadlessPlayer.Spawn(PlayerControl.LocalPlayer, idleAnim: TWAssets.TWAssets.HeadlessIdleAnim.LoadAsset(), walkAnim: TWAssets.TWAssets.HeadlessWalkAnim.LoadAsset());
				}
			}
			if (GUILayout.Button("Add Debugging Component"))
			{
				PlayerControl.LocalPlayer.gameObject.AddComponent<DebugWrapper>();
			}
			if (GUILayout.Button("KillOthers") && TutorialManager.InstanceExists)
			{
				var closestPlayer = PlayerControl.LocalPlayer.GetClosestLivingPlayer(false, 2f, true, x => x != PlayerControl.LocalPlayer);

				foreach (var plr in PlayerControl.AllPlayerControls.ToArray().ToList().Where(x => x != PlayerControl.LocalPlayer && x!= closestPlayer))
				{
					PlayerControl.LocalPlayer.RpcCustomMurder(plr, true, false, false, false, false, false);
				}
			}
			if (GUILayout.Button("AddAbilities"))
			{
				var marksman = PlayerControl.LocalPlayer.GetRole<MarksmanRole>();

				if (marksman != null)
				{
					marksman.AddAbility(PlayerControl.LocalPlayer, MarksmanAbility.SharpenedBlade);
					marksman.AddAbility(PlayerControl.LocalPlayer, MarksmanAbility.SmokeBomb);
					marksman.AddAbility(PlayerControl.LocalPlayer, MarksmanAbility.Vanish);
					marksman.AddAbility(PlayerControl.LocalPlayer, MarksmanAbility.Warp);
					marksman.AddAbility(PlayerControl.LocalPlayer, MarksmanAbility.Dismantle);
					marksman.AddAbility(PlayerControl.LocalPlayer, MarksmanAbility.Supressor);
					marksman.AddAbility(PlayerControl.LocalPlayer, MarksmanAbility.Dualscover);
				}
			}
			if (GUILayout.Button("SendMotivation") && TutorialManager.InstanceExists)
			{
				CaptainMotivate.Spawn(PlayerControl.LocalPlayer, "I'm the Captain and I captain promise you, Aliens aren't real!");
			}
			if (GUILayout.Button("Captain Reveal") && TutorialManager.InstanceExists)
			{
				var cap = PlayerControl.LocalPlayer.GetRole<CaptainRole>();
				if (cap != null)
				{
					cap.Revealed = true;
				}
			}
			if (GUILayout.Button("0.5f Range Test"))
			{
				var players = Helpers.GetClosestPlayers(PlayerControl.LocalPlayer, 0.5f, true);

				foreach (var plr in players)
				{
					Warning(plr.name);
				}
            }
			if (GUILayout.Button("Add suppressed Modifier"))
			{
				PlayerControl.LocalPlayer.AddModifier<MarksmanSuppressedModifier>(PlayerControl.LocalPlayer);
			}

			GUI.DragWindow();
		}
	}

	[RegisterInIl2Cpp]
	public class DebugWrapper : MonoBehaviour
	{
		public void Strech(PlayerControl Player, WEEEStrechEnum strechMode, float duration = 10f, float scale = 2.5f, int cycles = 5, bool rotate = false, int rotCycles = 7)
		{
			DebugStrech(Player, strechMode, duration, scale, cycles, rotate, rotCycles);
		}
	}
}