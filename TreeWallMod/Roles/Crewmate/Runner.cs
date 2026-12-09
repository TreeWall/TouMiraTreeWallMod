using AmongUs.GameOptions;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Roles;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using Reactor.Networking.Attributes;
using System;
using System.Collections.Generic;
using TownOfUs.Roles;
using TownOfUs.Roles.Crewmate;
using TreeWallMod.Modifiers.Crewmate;
using TreeWallMod.Modules;
using TreeWallMod.Options.Roles.Crewmate;
using TreeWallMod.TWAssets;
using UnityEngine;


namespace TreeWallMod.Roles.Crewmate
{
    public sealed class RunnerRole(IntPtr cppPtr) : CrewmateRole(cppPtr), ITouCrewRole, IWikiDiscoverable, IUnguessable, IDoomable
    {
        public string IdPart => "Runner";
        string ICustomRole.IdPrefix => "TreeWallMod.Role";

        public bool IsGuessable => false;
        public bool IsPowerCrew => true;
        public Color RoleColor => Colors.Runner;
        public RoleBehaviour AppearAs => RoleManager.Instance.GetRole((RoleTypes)RoleId.Get<MayorRole>());
        public RoleAlignment RoleAlignment => RoleAlignment.CrewmateProtective;
        public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;
        public DoomableType DoomHintType => DoomableType.Trickster;
        public List<RunnerMoveData> LocalRunnerMoveData = new();

        public string GetAdvancedDescription()
        {
            return
                MiraLocaleManager.Get($"TreeWallMod.Role.{IdPart}.WikiDescription") +
                MiscUtils.AppendOptionsText(GetType());
        }

        [HideFromIl2Cpp]
        public List<CustomButtonWikiDescription> Abilities
        {
            get
            {
                var abilities = new List<CustomButtonWikiDescription>
                {
                    new(MiraLocaleManager.Get($"TreeWallMod.Role.{IdPart}Caffeine", "Caffeine"),
                        MiraLocaleManager.Get($"TreeWallMod.Role.{IdPart}Caffeine.WikiDescription"),
                        TWCrewAssets.RunnerCaffeineSprite),
                };

                return abilities;
            }
        }

        public float SpeedMultiplier { get; set; } = 1f;
        public bool SpeedActive { get; set; } = false;

        public CustomRoleConfiguration Configuration => new(this)
        {
            IconTmp = TmpSpriteUtils.CreateSpriteAsset(TWRoleIcons.Runner.LoadAsset(), "TreeWallMod.Roles.Crewmate.Runner", 1.45f),
            Icon = TWRoleIcons.Runner,
            OptionsScreenshot = TouBanners.CrewmateRoleBanner,
        };

        float elapsed = 0f;
        public void FixedUpdate()
        {
            if (Player == null)
            {
                return;
            }

            if (!Player.HasModifier<RunnerInteractionModifier>())
            {
                Player.AddModifier<RunnerInteractionModifier>();
            }

            //Player.TryRemoveModifier<RunnerInteractionModifier>();
            //Player.AddModifier<RunnerInteractionModifier>(canBeInteractedWith(Player));

            elapsed += Time.deltaTime;

            LocalRunnerMoveData.Add(new RunnerMoveData(Player.PlayerId, Player.MyPhysics.Velocity.sqrMagnitude != 0, elapsed));

            for (int i = 0; i < LocalRunnerMoveData.Count; i++)
            {
                if (elapsed - 1f > LocalRunnerMoveData[i].Time)
                {
                    LocalRunnerMoveData.RemoveAt(i);
                }
            }
        }

        public override void OnMeetingStart()
        {
            SpeedMultiplier = 1f;
            SpeedActive = false;
        }

        [MethodRpc((uint)TreeWallModRpcsEnum.SetRunnerSpeed)]
        public static void RpcSetRunnerSpeed(PlayerControl runner, float multiplier, bool active)
        {
            var runnerRole = runner.GetRole<RunnerRole>();

            if (runnerRole == null)
            {
                return;
            }

            runnerRole.SpeedMultiplier = multiplier;
            runnerRole.SpeedActive = active;
        }

        public static bool canBeInteractedWith(PlayerControl Player)
        {
            var runner = Player.GetRole<RunnerRole>();

            if (runner == null)
            {
                return true;
            }

            if (Player.MyPhysics.Velocity.sqrMagnitude < 0.001)
            {
                return true;
            }

            if (OptionGroupSingleton<RunnerOptions>.Instance.CommsEnabled && TWHelpers.CommsActive())
            {
                return true;
            }

            if (OptionGroupSingleton<RunnerOptions>.Instance.CaffeineSave && !runner.SpeedActive)
            {
                return true;
            }

            return false;
        }
    }

    public readonly struct RunnerMoveData(byte playerId, bool moving, float time)
    {
        public byte PlayerId { get; } = playerId;
        public bool Moving { get; } = moving;
        public float Time { get; } = time;
    }
}