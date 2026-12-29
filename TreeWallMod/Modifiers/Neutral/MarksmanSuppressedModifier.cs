using AmongUs.GameOptions;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Hud;
using MiraAPI.MeetingAbilities;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Roles;
using MiraAPI.Utilities;
using System.Linq;
using TownOfUs.Buttons;
using TownOfUs.Modifiers;
using TownOfUs.Modules;
using TownOfUs.Networking;
using TownOfUs.Roles.Neutral;
using TreeWallMod.Roles.Neutral;
using TreeWallMod.TWAssets;
using UnityEngine;

namespace TreeWallMod.Modifiers.Neutral
{
	public sealed class MarksmanSuppressedModifier(PlayerControl killer) : BaseModifier, ICachedRole
	{
		public override string ModifierName => "MarksmanSuppressed";
		public override bool HideOnUi => true;

		public SpriteRenderer BmOverlay;
		public PlayerVoteArea VoteArea;
		public bool Voted;
		public bool SetAlive { get; set; } = false;

		public PlayerControl Killer { get; } = killer;

		public MurderResultFlags murderResultFlags { get; set; } = MurderResultFlags.Succeeded;

        public bool ShowCurrentRoleFirst => true;
        public bool Visible => false;
        public CacheRoleGuess GuessMode => CacheRoleGuess.ActiveOrCachedRole;
        public RoleBehaviour CachedRole => Player.Data.Role;

        public override void OnActivate()
		{
			base.OnActivate();

			if (Player.AmOwner && Minigame.Instance)
			{
				Minigame.Instance.Close();
				Minigame.Instance.Close();
			}

			var meetingInstance = MeetingHud.Instance;
			if (!meetingInstance)
			{
				if (Player.AmOwner)
				{
					Killer.RpcMeetingMurder(Player, MeetingAnimation.None, causeOfDeath: "Marksman");
				}

				RemoveSelf();
				return;
			}

			VoteArea = meetingInstance.playerStates.FirstOrDefault(x => x.PlayerId == Player.PlayerId)!;
			if (!VoteArea)
			{
				if (Player.AmOwner)
				{
					Killer.RpcMeetingMurder(Player, MeetingAnimation.None, causeOfDeath: "Marksman");
				}

				RemoveSelf();
				return;
			}

			var beforeMurderEvent = new BeforeMurderEvent(Killer, Player, MeetingCheck.ForMeeting);
			MiraEventManager.InvokeEvent(beforeMurderEvent);

			if (!MeetingHud.Instance && !ExileController.Instance)
			{
				beforeMurderEvent.Cancel();
			}

			if (beforeMurderEvent.IsCancelled)
			{
				murderResultFlags = MurderResultFlags.FailedError;
			}

			if (Player.AmOwner)
			{
				VoteArea.SetVote(252);
				meetingInstance.Confirm(252);

				// set to dummy role
				if (Player.IsCrewmate())
				{
					Player.RpcChangeRole((ushort)RoleTypes.CrewmateGhost, false);
				}
				else if (Player.IsImpostor())
                {
                    Player.RpcChangeRole((ushort)RoleTypes.ImpostorGhost, false);
                }
				else if (Player.IsNeutral())
                {
                    Player.RpcChangeRole(RoleId.Get<NeutralGhostRole>(), false);
                }

				var notif1 = Helpers.CreateAndShowNotification(
					"You have been killed by the marksman", Color.red, spr: TWRoleIcons.Marksman);

				DisableButtons();
				Voted = true;
			}
		}

        public override void OnDeath(DeathReason reason)
        {
			RemoveSelf();
            base.OnDeath(reason);
        }

		void DisableButtons()
		{
			foreach (var menu in MeetingMenu.Instances)
			{
				menu.HideButtons();
			}

			if (!(MeetingButtonManager.UntargetedButtons.Count == 0 || MeetingButtonManager.UntargetedButtons == null))
			{
                foreach (var button in MeetingButtonManager.UntargetedButtons)
                {
                    button.Button?.gameObject.SetActive(false);
                }
            }

			var meetingInstance = MeetingHud.Instance;

			if (meetingInstance is not null)
			{
                foreach (var voteA in meetingInstance.playerStates)
                {
                    var buttons = voteA.Buttons.GetAllChildren();

                    foreach (var but in buttons)
                    {
                        but.SetActive(false);
                    }
                }
            }
		}

		//public override void FixedUpdate()
		//{
		//    base.FixedUpdate();
		//    var meetingInstance = MeetingHud.Instance;

		//    if (!meetingInstance)
		//    {
		//        return;
		//    }

		//    if (!VoteArea || VoteArea.DidVote || Voted)
		//    {
		//        return;
		//    }

		//    if (!Player.AmOwner)
		//    {
		//        return;
		//    }

		//    //Message("Skipping");
		//    VoteArea.SetVote(252);
		//    meetingInstance.Confirm(252);
		//    if (VoteArea.DidVote)
		//    {
		//        Voted = true;
		//    }
		//}
	}
}
