using MiraAPI.GameOptions;
using MiraAPI.MeetingAbilities;
using MiraAPI.Modifiers;
using MiraAPI.Utilities.Assets;
using TownOfUs.Modifiers.Crewmate;
using TreeWallMod.Modifiers.Crewmate;
using TreeWallMod.Options.Roles.Crewmate;
using TreeWallMod.Roles.Crewmate;
using UnityEngine;
using System.Linq;

namespace TreeWallMod.Buttons.Crewmate
{
	public class CaptainRevealButton : MeetingActionButton
	{
		public override string Name => "Reveal";

		public override float Cooldown => 0.0001f;

		public override float InitialCooldown => 0.0001f;

		public override int MaxUses => 0;

		public override LoadableAsset<Sprite> Sprite => TWAssets.TWCrewAssets.CaptainRevealSprite;

		public override bool HideUponWrapUp => true;
		public override bool DisableUponUse => true;
		public override Color TextOutlineColor => Colors.Captain;

		public override bool Enabled(RoleBehaviour? role)
		{
			var opts = OptionGroupSingleton<CaptainOptions>.Instance;

			bool conditionMet = false;
			if (opts.CaptainReveal.Value == (int)CaptainRevealType.NoTasks && TownOfUs.Modules.Components.HudManagerHelper.Instance.CurrentRound > opts.MeetingsNeeded)
			{
				conditionMet = true;
			}
			else if (opts.CaptainReveal.Value == (int)CaptainRevealType.CompleteTasks &&
				PlayerControl.LocalPlayer.myTasks.ToArray().Count(x => x.IsComplete) ==
				PlayerControl.LocalPlayer.myTasks.ToArray().Count(x => !PlayerTask.TaskIsEmergency(x) && !x.TryCast<ImportantTextTask>()))
			{
				conditionMet = true;
			}

			return PlayerControl.LocalPlayer != null && (role is CaptainRole { Revealed: false }) &&
				   !PlayerControl.LocalPlayer.HasModifier<JailedModifier>() && conditionMet;
		}

		public override bool CanUse()
		{
			return base.CanUse() &&
				   MeetingHud.Instance.CurrentState is MeetingHud.MeetingStates.NotVoted or MeetingHud.MeetingStates.Voted;
		}

		protected override void OnClick()
		{
			if (PlayerControl.LocalPlayer.Data.Role is CaptainRole captain)
			{
				captain.Revealed = true;
				PlayerControl.LocalPlayer.RpcAddModifier<CaptainRevealModifier>();
				CaptainRole.RpcRevealCaptain(PlayerControl.LocalPlayer);
			}
		}
	}
}
