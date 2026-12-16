using Il2CppInterop.Runtime.Attributes;
using MiraAPI.Hud;
using MiraAPI.LocalSettings;
using MiraAPI.Modifiers;
using MiraAPI.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TownOfUs;
using TownOfUs.Interfaces;
using TreeWallMod.Roles.Neutral;
using UnityEngine;

namespace TreeWallMod.Modules
{

    public sealed class MarksmanAbilitySelectorMenu : CustomPaginableMenu
    {
        protected override string Name => "Ability";
        protected override TextBoxTMP? PrefabTextbox => TouAssets.WikiPrefab.LoadAsset().GetComponentInChildren<TextBoxTMP>(true);

        public static MarksmanAbilitySelectorMenu Create()
        {
            return Create<MarksmanAbilitySelectorMenu>();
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

        [HideFromIl2Cpp]
        public void Begin(Func<MarksmanAbility, bool> abilityMatch, Action<MarksmanAbility> onAbilityClick)
        {
            Begin(() =>
            {
                IEnumerable<MarksmanAbility> values = Enum.GetValues<MarksmanAbility>();

                RegisterPanels(
                    values.Where(abilityMatch),
                    onAbilityClick!,
                    TWHelpers.SetAbility,
                    (shapeshifterPanel, ability) => new MenuEntry(shapeshifterPanel, lookup[ability])
                );

                foreach (var shapeshifterPanel in EntryPanels)
                {
                    var highlight = shapeshifterPanel.gameObject.transform.FindChild("Nameplate").FindChild("Highlight");
                    highlight.FindChild("ShapeshifterIcon").gameObject.SetActive(false);
                    highlight.GetComponent<SpriteRenderer>().transform.GetChild(0).gameObject.SetActive(false);
                }
            });
        }
    }
}
