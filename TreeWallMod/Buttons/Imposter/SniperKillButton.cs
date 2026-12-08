using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using System;
using System.Linq;
using TownOfUs;
using TownOfUs.Buttons;
using TownOfUs.Modifiers;
using TreeWallMod.Modules;
using TreeWallMod.Options.Roles.Imposter;
using TreeWallMod.Roles.Imposter;
using UnityEngine;
using static Rewired.Demos.CustomPlatform.MyPlatformControllerExtension;

namespace TreeWallMod.Buttons.Imposter
{
	public sealed class SniperKillButton : TownOfUsKillRoleButton<SniperRole>, IDiseaseableButton, IKillButton, ILegacyCapable
	{
		public override string Name => "Kill";
		public override BaseKeybind Keybind => Keybinds.PrimaryAction;
		public override Color TextOutlineColor => TownOfUsColors.Impostor;
		public override float Cooldown => Math.Clamp(PlayerControl.LocalPlayer.GetKillCooldown() + MapCooldown, 5f, 120f);
		public override LoadableAsset<Sprite> Sprite => LegacyAssets.IsLegacy ? LegacyVanillaAssets.KillSprite : TouAssets.KillSprite;
		public override float EffectDuration => 0.5f;

		PlayerControl? Victim = null;

		public void SetDiseasedTimer(float multiplier)
		{
			SetTimer(Cooldown * multiplier);
		}

		public override void ClickHandler()
		{
			if (!CanClick())
			{
				return;
			}

			OnClick();
		}

		protected override void OnClick()
		{
			if (Minigame.Instance)
			{
				return;
			}

			var player1Menu = CustomPlayerMenu.Create();
			player1Menu.transform.FindChild("PhoneUI").GetChild(0).GetComponent<SpriteRenderer>().material =
				PlayerControl.LocalPlayer.cosmetics.currentBodySprite.BodySprite.material;
			player1Menu.transform.FindChild("PhoneUI").GetChild(1).GetComponent<SpriteRenderer>().material =
				PlayerControl.LocalPlayer.cosmetics.currentBodySprite.BodySprite.material;

			player1Menu.Begin(
				plr => !plr.HasDied() && !plr.AmOwner &&
					   !plr.IsImpostorAligned() && !plr.IsLoverWithPlayer(PlayerControl.LocalPlayer) &&
					   (plr.HasModifier<DisabledModifier>(mod => mod.CanBeInteractedWith && mod.IsConsideredAlive) ||
						!plr.HasModifier<DisabledModifier>()),
				plr =>
				{
					player1Menu.Close();

					if (plr != null && !plr.Data.Disconnected && !MeetingHud.Instance)
					{
                        Victim = plr;
                        EffectActive = true;
                        Timer = EffectDuration;
                    }
					else
					{
						EffectActive = false;
						Timer = 0.01f;
					}
				}
			);

			foreach (var panel in player1Menu.potentialVictims)
			{
				panel.PlayerIcon.cosmetics.SetPhantomRoleAlpha(1f);
				if (panel.NameText.text != PlayerControl.LocalPlayer.Data.PlayerName)
				{
					panel.NameText.color = Color.white;
				}
			}
		}

		public override void OnEffectEnd()
		{
			if (Victim == null || MeetingHud.Instance || Victim.HasDied())
			{
				Error("Sniper target is null");
				SetTimer(5f);
				return;
			}

			SniperTongue.RpcSpawnTongue(PlayerControl.LocalPlayer, Victim, OptionGroupSingleton<SniperOptions>.Instance.TongueTravelTime, true);
		}
	}
}
