using HarmonyLib;
using MiraAPI.Hud;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TreeWallMod.Buttons.Neutral.Marksman;
using TreeWallMod.Roles.Neutral;

namespace TreeWallMod.Patches
{
    [HarmonyPatch(typeof(MeetingHud))]
    public static class MeetingHudTimerPatch
    {
        [HarmonyPostfix]
        [HarmonyPatch(nameof(MeetingHud.UpdateTimerText))]
        public static void TimerUpdatePostfix(MeetingHud __instance)
        {
            var newText = string.Empty;

            if (!PlayerControl.LocalPlayer || !PlayerControl.LocalPlayer.Data ||
            PlayerControl.LocalPlayer.HasDied())
            {
                return;
            }

            if (PlayerControl.LocalPlayer.Data.Role is MarksmanRole)
            {
                var marksman = PlayerControl.LocalPlayer.GetRole<MarksmanRole>()!;

                var discoverButton = CustomButtonSingleton<MarksmanDiscoverButton>.Instance;

                string firstDiscovered = discoverButton.FirstTarget != null ? discoverButton.FirstTarget.name : "";
                string secondDiscovered = discoverButton.SecondTarget != null ? discoverButton.SecondTarget.name : "";

                string text = "";

                if (firstDiscovered != "")
                {
                    text += $"\n{firstDiscovered} - {1- marksman.FTIncorrectGuesses}";
                }

                if (secondDiscovered != "")
                {
                    text += $"\n{secondDiscovered} - {1- marksman.STIncorrectGuesses}";
                }

                if (text != "")
                {
                    newText = $"\nMisguesses avilable for: {text}";
                }
            }

            if (newText != string.Empty)
            {
                __instance.TimerText.alignment = TMPro.TextAlignmentOptions.BottomRight;
                __instance.TimerText.enableAutoSizing = false;
                __instance.TimerText.text += $"<color=#FFFFFF>{newText}</color>";
            }
        }
    }
}
