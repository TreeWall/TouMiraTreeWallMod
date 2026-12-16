using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.LocalSettings;
using MiraAPI.Utilities.Assets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TownOfUs;
using TownOfUs.Buttons;
using TreeWallMod.Modules;
using TreeWallMod.Options.Roles.Crewmate;
using TreeWallMod.Options.Roles.Neutral;
using TreeWallMod.Roles.Neutral;
using UnityEngine;

namespace TreeWallMod.Buttons.Neutral.Marksman
{
	public sealed class MarksmanChooseAbilityButton : TownOfUsRoleButton<MarksmanRole>
	{
		public override string Name => "Chhose Ability";
		public override Color TextOutlineColor => Colors.Marksman;
		public override float Cooldown => Mathf.Clamp(5f + MapCooldown, 5f, 120f);
		public override int MaxUses => 0;
		public override ButtonLocation Location => ButtonLocation.BottomRight;
		public override LoadableAsset<Sprite> Sprite => TWAssets.TWNeutAssets.MarksmanDiscoverSprite;

		public override bool Enabled(RoleBehaviour? role)
		{
			return base.Enabled(role) && UsesLeft > 0;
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

			var marksman = PlayerControl.LocalPlayer.GetRole<MarksmanRole>();

			if (marksman == null)
			{
				return;
			}

			var modMenu = MarksmanAbilitySelectorMenu.Create();

			bool IsLocked(MarksmanAbility ability)
			{
                var unlockedAbilities = marksman.UnlockedAbilities;
				return !unlockedAbilities.Contains(ability);
			}

			modMenu.Begin(
				ability => IsLocked(ability),
				ability =>
				{
					modMenu.ForceClose();

                    UsesLeft--;
                    Button?.SetUsesRemaining(UsesLeft);
                    TownOfUsColors.UseBasic = false;
                    if (TextOutlineColor != Color.clear)
                    {
                        SetTextOutline(TextOutlineColor);
                        Button?.usesRemainingSprite.color = TextOutlineColor;
                    }

                    TownOfUsColors.UseBasic = LocalSettingsTabSingleton<TouLocalTabPlayers>.Instance
                        .UseCrewmateTeamColorToggle.Value;

                    marksman.AddAbility(PlayerControl.LocalPlayer, ability);
                });
		}
	}
}
