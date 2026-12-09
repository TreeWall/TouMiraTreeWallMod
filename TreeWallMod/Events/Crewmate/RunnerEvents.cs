using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Player;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Utilities;
using System.Collections.Generic;
using System.Linq;
using TreeWallMod.Buttons.Crewmate;
using TreeWallMod.Modules;
using TreeWallMod.Options.Roles.Crewmate;
using TreeWallMod.Roles.Crewmate;
using TreeWallMod.TWAssets;
using UnityEngine;

namespace TreeWallMod.Events.Crewmate
{
    public static class RunnerEvents
    {
        [RegisterEvent]
        public static void BeforeMurderEventHandler(BeforeMurderEvent @event)
        {
            var runner = @event.Target.GetRole<RunnerRole>();
            if (runner == null)
            {
                return;
            }

            if (!MeetingHud.Instance &&
                runner.LocalRunnerMoveData.Count > 0 && getAvgConclusion(runner.LocalRunnerMoveData) &&
                (!OptionGroupSingleton<RunnerOptions>.Instance.CaffeineSave || runner.SpeedActive) &&
                (!OptionGroupSingleton<RunnerOptions>.Instance.CommsEnabled || !TWHelpers.CommsActive()) &&
                OptionGroupSingleton<RunnerOptions>.Instance.EventProtection)
            {
                @event.Cancel();

                if (@event.Source.AmOwner)
                {
                    var notif1 = Helpers.CreateAndShowNotification(
                        "Target was a Runner, cannot kill them while they are running",
                        Color.white, new Vector3(0f, 1f, -20f), spr: TWCrewAssets.RunnerCaffeineSprite.LoadAsset());

                    notif1.AdjustNotification();
                }

            }
        }

        [RegisterEvent]
        public static void CompleteTaskEvent(CompleteTaskEvent @event)
        {
            if (@event.Player.AmOwner && @event.Player.Data.Role is RunnerRole &&
                OptionGroupSingleton<RunnerOptions>.Instance.CaffeineUses != 0 && OptionGroupSingleton<RunnerOptions>.Instance.TaskUses)
            {
                var button = CustomButtonSingleton<RunnerCaffeineButton>.Instance;
                ++button.UsesLeft;
                button.SetUses(button.UsesLeft);
            }
        }

        private static bool getAvgConclusion(List<RunnerMoveData> runnerMoveDatas)
        {
            List<RunnerMoveData> ascendingList = runnerMoveDatas.OrderBy(data => data.Time).ToList();
            float movingCount = 0f;
            float totalTime = ascendingList.Last().Time - ascendingList.Last().Time;

            float prevTime = ascendingList.First().Time;
            foreach (var data in ascendingList)
            {
                float deltaTime = data.Time - prevTime;
                prevTime = data.Time;
                int factor = data.Moving ? 1 : -1;

                movingCount += deltaTime*factor;
            }

            return movingCount > 0;
        }
    }
}