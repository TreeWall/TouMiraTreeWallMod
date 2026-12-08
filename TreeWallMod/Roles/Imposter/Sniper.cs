using AmongUs.GameOptions;
using MiraAPI.Roles;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using System;
using TownOfUs;
using TownOfUs.Roles;
using TownOfUs.Roles.Crewmate;
using TreeWallMod.TWAssets;
using UnityEngine;

namespace TreeWallMod.Roles.Imposter
{
    public sealed class SniperRole(IntPtr cppPtr) : ImpostorRole(cppPtr), ITownOfUsRole, IWikiDiscoverable, IDoomable, ICrewVariant
    {
        public RoleBehaviour CrewVariant => RoleManager.Instance.GetRole((RoleTypes)RoleId.Get<HunterRole>());
        public DoomableType DoomHintType => DoomableType.Hunter;
        public string IdPart => "Sniper";
        string ICustomRole.IdPrefix => "TreeWallMod.Role";

        public string GetAdvancedDescription()
        {
            return
                MiraLocaleManager.Get($"TreeWallMod.Role.{IdPart}.WikiDescription") +
                MiscUtils.AppendOptionsText(GetType());
        }

        public Color RoleColor => TownOfUsColors.Impostor;
        public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;
        public RoleAlignment RoleAlignment => RoleAlignment.ImpostorKilling;

        public CustomRoleConfiguration Configuration => new(this)
        {
            IconTmp = TmpSpriteUtils.CreateSpriteAsset(TWRoleIcons.Marksman.LoadAsset(), "TreeWallMod.Role.Impostor.Sniper", 1.45f),
            OptionsScreenshot = TouBanners.ImpostorRoleBanner,
            UseVanillaKillButton = false,
            Icon = TWRoleIcons.Marksman
        };
    }
}
