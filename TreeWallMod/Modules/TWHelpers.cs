using MiraAPI.Translation;
using MiraAPI.Utilities;
using Reactor.Networking.Attributes;
using Reactor.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using TownOfUs.Patches;
using TreeWallMod.Roles.Neutral;
using TreeWallMod.TWAssets;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TreeWallMod.Modules
{
	public static class TWHelpers
	{
        public static bool CommsActive()
		{
			var isActive = false;
			if (VanillaSystemCheckPatches.HudCommsSystem != null)
			{
				isActive = VanillaSystemCheckPatches.HudCommsSystem.IsActive;
			}
			else if (VanillaSystemCheckPatches.HqCommsSystem != null)
			{
				isActive = VanillaSystemCheckPatches.HqCommsSystem.IsActive;
			}

			return isActive;
		}

		public static List<PlayerControl> GetClosestPlayersInLine(Vector2 pointA, Vector2 pointB, float dist)
		{
            if (!ShipStatus.Instance)
            {
                return [];
            }

            List<PlayerControl> outputList = [];
            outputList.Clear();
            var allPlayers = GameData.Instance.AllPlayers.ToArray().Select(x => x.Object);

            outputList.AddRange(
                from playerControl in allPlayers
                where playerControl && playerControl.Collider.enabled
                let vector = playerControl.GetTruePosition()
                let sqrMagnitudeAB = (pointA-pointB).sqrMagnitude
                let perpendicularSqrDist = (Vector3.Cross(vector - pointA, vector - pointB).sqrMagnitude)/sqrMagnitudeAB
                let sqrMagnitudeA = (pointA-vector).sqrMagnitude
                let sqrMagnitudeB = (pointB-vector).sqrMagnitude
                where perpendicularSqrDist <= dist*dist && sqrMagnitudeA <= sqrMagnitudeAB && sqrMagnitudeB <= sqrMagnitudeAB
                select playerControl);

            outputList.Sort((a, b) =>
            {
                var sqrMagnitudeAB = (pointA-pointB).sqrMagnitude;
                var magnitude2 = (Vector3.Cross(a.GetTruePosition() - pointA, a.GetTruePosition() - pointB).sqrMagnitude)/sqrMagnitudeAB;
                var magnitude3 = (Vector3.Cross(b.GetTruePosition() - pointA, b.GetTruePosition() - pointB).sqrMagnitude)/sqrMagnitudeAB;
                return magnitude2 > magnitude3
                    ? 1
                    : magnitude2 < magnitude3
                        ? -1
                        : 0;
            });
            return outputList;
        }

        private static Dictionary<MarksmanAbility, string> lookup = new()
        {
            { MarksmanAbility.SharpenedBlade, "Sharpened Blade" },
            { MarksmanAbility.SmokeBomb, "Smoke bomb" },
            { MarksmanAbility.Warp, "Warp" },
            { MarksmanAbility.Vanish, "Vanish" },
            { MarksmanAbility.Dismantle, "Dismantle" },
            { MarksmanAbility.Supressor, "Supressor" },
            { MarksmanAbility.Dualscover, "Dualscover" },
        };

        public static void SetAbility(this ShapeshifterPanel panel, int index, MarksmanAbility ability, Action onClick)
        {
            panel.shapeshift = onClick;
            panel.PlayerIcon.SetFlipX(false);
            panel.PlayerIcon.ToggleName(false);
            panel.PlayerIcon.gameObject.SetActive(false);

            SpriteRenderer[] componentsInChildren = panel.GetComponentsInChildren<SpriteRenderer>();

            foreach (var spriteRend in componentsInChildren)
            {
                spriteRend.material.SetInt(PlayerMaterial.MaskLayer, index + 2);
            }

            panel.PlayerIcon.SetMaskLayer(index + 2);
            panel.PlayerIcon.cosmetics.SetMaskType(PlayerMaterial.MaskType.ComplexUI);

            foreach (var hand in panel.PlayerIcon.Hands)
            {
                hand.sharedMaterial = CosmeticsLayer.GetBodyMaterial(PlayerMaterial.MaskType.ComplexUI);
                hand.gameObject.active = false;
            }

            foreach (var sprite in panel.PlayerIcon.OtherBodySprites)
            {
                sprite.sharedMaterial = CosmeticsLayer.GetBodyMaterial(PlayerMaterial.MaskType.ComplexUI);
                sprite.gameObject.active = false;
            }

            var roleIcon = Object.Instantiate(panel.Background, panel.transform).gameObject;
            roleIcon.name = "RoleIcon";
            roleIcon.GetComponent<PassiveButton>().Destroy();
            roleIcon.gameObject.transform.localScale = new Vector3(0.21f, 0.9f, 1);
            roleIcon.gameObject.transform.localPosition += new Vector3(-0.964f, 0, -2);

            var modImg = TouRoleIcons.RandomAny;

            if (ability == MarksmanAbility.SharpenedBlade)
            {
                modImg = TWNeutAssets.MarksmanSharpenedBladeSprite;
            }
            if (ability == MarksmanAbility.SmokeBomb)
            {
                modImg = TWNeutAssets.MarksmanSmokeBombSprite;
            }
            if (ability == MarksmanAbility.Warp)
            {
                modImg = TWNeutAssets.MarksmanWarpSprite;
            }
            if (ability == MarksmanAbility.Vanish)
            {
                modImg =  TouImpAssets.SwoopSprite;
            }
            if (ability == MarksmanAbility.Dismantle)
            {
                modImg = TWNeutAssets.MarksmanDismantleSprite;
            }
            if (ability == MarksmanAbility.Supressor)
            {
                modImg = TWNeutAssets.MarksmanSuppressedSprite;
            }
            if (ability == MarksmanAbility.Dualscover)
            {
                modImg = TWNeutAssets.MarksmanDiscoverSprite;
            }

            roleIcon.gameObject.GetComponent<SpriteRenderer>().sprite = modImg;
            roleIcon.gameObject.SetActive(true);

            //var teamName = MiscUtils.GetParsedModifierFaction(faction, true);
            //var finalString =
            //$"<size=88%>{modifier.ModifierName}<color=white> ({MiraLocaleManager.Get("Modifier")})</size>\n<size=70%>{teamName}</color></size>";
            //var color = MiscUtils.GetModifierColour(modifier);

            panel.LevelNumberText.transform.parent.gameObject.SetActive(false);
            //panel.NameText.color = color;
            panel.NameText.text = lookup[ability];
            panel.NameText.alignment = TextAlignmentOptions.Right;
            panel.NameText.transform.localPosition += Vector3.left * 0.05f;
        }
    }
}
