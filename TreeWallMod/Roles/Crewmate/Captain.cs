using AmongUs.GameOptions;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using PowerTools;
using Reactor.Networking.Attributes;
using Reactor.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TownOfUs;
using TownOfUs.Interfaces;
using TownOfUs.Modifiers.Game.Alliance;
using TownOfUs.Modules;
using TownOfUs.Modules.RainbowMod;
using TownOfUs.Roles;
using TownOfUs.Roles.Crewmate;
using TreeWallMod.Options.Roles.Crewmate;
using TreeWallMod.TWAssets;
using UnityEngine;
namespace TreeWallMod.Roles.Crewmate
{
	public sealed class CaptainRole(IntPtr cppPtr) : CrewmateRole(cppPtr), ITouCrewRole, IWikiDiscoverable, IDoomable, IUnguessable, ILoyalCrewmate
	{
		public string IdPart => "Captain";
		string ICustomRole.IdPrefix => "TreeWallMod.Role";

        public bool IsGuessable => false;
		public bool IsPowerCrew => false;
		public Color RoleColor => Colors.Captain;
		public RoleBehaviour AppearAs => RoleManager.Instance.GetRole((RoleTypes)RoleId.Get<CaptainRole>());
		public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;
		public RoleAlignment RoleAlignment => RoleAlignment.CrewmateSupport;
		public DoomableType DoomHintType => DoomableType.Perception;
        public override bool IsAffectedByComms => true;

		public bool Revealed { get; set; } = false;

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
					new(MiraLocaleManager.Get($"TreeWallMod.Role.{IdPart}Reveal", "Reveal"),
						MiraLocaleManager.Get($"TreeWallMod.Role.{IdPart}Reveal.WikiDescription"),
						TWCrewAssets.CaptainRevealSprite),
                    new(MiraLocaleManager.Get($"TreeWallMod.Role.{IdPart}Reveal", "Reveal"),
                        MiraLocaleManager.Get($"TreeWallMod.Role.{IdPart}Reveal.WikiDescription"),
                        TWCrewAssets.CaptainRevealSprite),
                };

				return abilities;
			}
		}

		public CustomRoleConfiguration Configuration => new(this)
		{
			IconTmp = TmpSpriteUtils.CreateSpriteAsset(TWRoleIcons.Captain.LoadAsset(), "TreeWallMod.Roles.Crewmate.Captain", 1.45f),
			Icon = TWRoleIcons.Captain,
            OptionsScreenshot = TouBanners.CrewmateRoleBanner,
            MaxRoleCount = 1,
		};

		public bool CanBeTraitor => false;
		public bool CanBeCrewpostor => false;
		public bool CanBeEgotist => false;
		public bool CanBeOtherEvil => false;

        public static GameObject CaptainPlayer;

        [HideFromIl2Cpp]
        public StringBuilder SetTabText()
        {
            var stringB = new StringBuilder();
            stringB.AppendLine(TownOfUsPlugin.Culture,
                $"{RoleColor.ToTextColor()}{MiraLocaleManager.Get("YouAreA")}<b> {this.GetRoleName()}.</b></color>");
            stringB.AppendLine(TownOfUsPlugin.Culture,
                $"<size=60%>{MiraLocaleManager.Get("Alignment")}: <b>{MiscUtils.GetParsedRoleAlignment(RoleAlignment, true)}</b></size>");
            stringB.Append("<size=70%>");
            if (PlayerControl.LocalPlayer.HasModifier<EgotistModifier>())
            {
                stringB.AppendLine(TownOfUsPlugin.Culture, $"{MiraLocaleManager.Get($"TownOfUsMira.Role.{IdPart}.TabDescriptionEgo")}");
            }
            else
            {
                stringB.AppendLine(TownOfUsPlugin.Culture, $"{this.GetRoleLongDescription()}");
            }
            if (!Revealed)
            {
                var opts = OptionGroupSingleton<CaptainOptions>.Instance;

                if (opts.CaptainReveal.Value == (int)CaptainRevealType.NoTasks)
                {
                    if (TownOfUs.Modules.Components.HudManagerHelper.Instance.CurrentRound > opts.MeetingsNeeded)
                    {
                        stringB.AppendLine(TownOfUsPlugin.Culture, $"<b>You can Reveal whenever you want</b>");
                    }
                    else
                    {
                        stringB.AppendLine(TownOfUsPlugin.Culture, $"<b>You can Reveal after " +
                            $"{opts.MeetingsNeeded - TownOfUs.Modules.Components.HudManagerHelper.Instance.CurrentRound + 1} Meetings</b>");
                    }
                }
                else if (opts.CaptainReveal.Value == (int)CaptainRevealType.CompleteTasks)
                {
                    if (PlayerControl.LocalPlayer.myTasks.ToArray().Count(x => x.IsComplete) >=
                        PlayerControl.LocalPlayer.myTasks.ToArray().Count(x => !PlayerTask.TaskIsEmergency(x) && !x.TryCast<ImportantTextTask>()))
                    {
                        stringB.AppendLine(TownOfUsPlugin.Culture, $"<b>You can Reveal whenever you want</b>");
                    }
                    else
                    {
                        stringB.AppendLine(TownOfUsPlugin.Culture, $"<b>You can Reveal after Completing " +
                            $"{PlayerControl.LocalPlayer.myTasks.ToArray().Count(x => !PlayerTask.TaskIsEmergency(x) && !x.TryCast<ImportantTextTask>())
                             - PlayerControl.LocalPlayer.myTasks.ToArray().Count(x => x.IsComplete)} tasks</b>");
                    }
                }
                else
                {
                    stringB.AppendLine(TownOfUsPlugin.Culture, $"<b>You can Reveal whenever you want</b>");
                }
            }

            return stringB;
        }

        [MethodRpc((uint)TreeWallModRpcsEnum.CaptainReveal)]
        public static void RpcRevealCaptain(PlayerControl player)
        {
            var targetVoteArea = MeetingHud.Instance.playerStates.First(x => x.PlayerId == player.PlayerId);
            Coroutines.Start(CoAnimateReveal(targetVoteArea));
        }

        public override void OnMeetingStart()
        {
            RoleBehaviourStubs.OnMeetingStart(this);

            var meeting = MeetingHud.Instance;
            if (meeting == null)
            {
                return;
            }

            var targetVoteArea = meeting.playerStates.First(x => x.PlayerId == Player.PlayerId);
            if (Revealed)
            {
                Coroutines.Start(CoAnimatePostReveal(targetVoteArea));
            }
        }

        private static IEnumerator CoAnimateReveal(PlayerVoteArea voteArea)
        {
            if (Minigame.Instance)
            {
                Minigame.Instance.Close();
                Minigame.Instance.Close();
            }

            CaptainPlayer = Instantiate(TWAssets.TWAssets.CaptainRevealPrefab.LoadAsset(), voteArea.transform);
            CaptainPlayer.transform.localPosition = new Vector3(-0.6f, 0, 0);
            CaptainPlayer.transform.localScale = new Vector3(0.375f, 0.375f, 1f);
            CaptainPlayer.gameObject.layer = CaptainPlayer.transform.GetChild(1).gameObject.layer = CaptainPlayer.transform.GetChild(0).gameObject.layer = voteArea.gameObject.layer;

            CaptainPlayer.transform.GetChild(1).transform.localPosition = new Vector3(0, 0, -0.01f);

            var animationRend = CaptainPlayer.GetComponent<SpriteRenderer>();
            animationRend.material = voteArea.PlayerIcon.cosmetics.currentBodySprite.BodySprite.material;
            var r = animationRend.gameObject.GetComponent<RainbowBehaviour>()
             ?? animationRend.gameObject.AddComponent<RainbowBehaviour>();
            r.AddRend(animationRend, voteArea.PlayerIcon.ColorId);
            var handRend = CaptainPlayer.transform.GetChild(0).GetComponent<SpriteRenderer>();

            if (handRend)
            {
                handRend.material = voteArea.GetPlayer()!.cosmetics.currentBodySprite.BodySprite.material;
                var r2 = handRend.gameObject.GetComponent<RainbowBehaviour>()
                  ?? handRend.gameObject.AddComponent<RainbowBehaviour>();
                r2.AddRend(handRend, voteArea.PlayerIcon.ColorId);
            }

            voteArea.PlayerIcon.gameObject.SetActive(false);
            CaptainPlayer.gameObject.SetActive(true);
            CaptainPlayer.transform.GetChild(1).gameObject.SetActive(true);
            CaptainPlayer.transform.GetChild(0).gameObject.SetActive(true);

            Coroutines.Start(MiscUtils.CoFlash(Colors.Captain, 0.15f, 0.15f));

            var bodysAnim = CaptainPlayer.GetComponent<SpriteAnim>();
            var outfitAnim = CaptainPlayer.transform.GetChild(1).GetComponent<SpriteAnim>();
            var handAnim = CaptainPlayer.transform.GetChild(0).GetComponent<SpriteAnim>();
            bodysAnim.SetSpeed(1f);
            outfitAnim.SetSpeed(1f);
            handAnim.SetSpeed(1f);
            TouAudio.PlaySound(TWAssets.TWAssets.CaptainIntroSound);
            yield return new WaitForSeconds(0.1f);
            var player = MiscUtils.PlayerById(voteArea.PlayerId);
            if (player!.Data.Role is CaptainRole captain)
            {
                captain.Revealed = true;
            }

            yield return new WaitForSeconds(bodysAnim.m_currAnim.length + 1f);
            DestroyReveal(voteArea);
            CaptainPlayer = Instantiate(TWAssets.TWAssets.CaptainPostRevealPrefab.LoadAsset(), voteArea.transform);
            CaptainPlayer.transform.localPosition = new Vector3(-0.6f, 0, 0);
            CaptainPlayer.transform.localScale = new Vector3(0.375f, 0.375f, 1f);
            CaptainPlayer.gameObject.layer = CaptainPlayer.transform.GetChild(1).gameObject.layer = CaptainPlayer.transform.GetChild(0).gameObject.layer = voteArea.gameObject.layer;

            CaptainPlayer.transform.GetChild(1).transform.localPosition = new Vector3(0, 0, -0.01f);

            animationRend = CaptainPlayer.GetComponent<SpriteRenderer>();
            animationRend.material = voteArea.PlayerIcon.cosmetics.currentBodySprite.BodySprite.material;
            r = animationRend.gameObject.GetComponent<RainbowBehaviour>()
             ?? animationRend.gameObject.AddComponent<RainbowBehaviour>();
            r.AddRend(animationRend, voteArea.PlayerIcon.ColorId);
            handRend = CaptainPlayer.transform.GetChild(0).GetComponent<SpriteRenderer>();

            if (handRend)
            {
                handRend.material = voteArea.GetPlayer()!.cosmetics.currentBodySprite.BodySprite.material;
                var r2 = handRend.gameObject.GetComponent<RainbowBehaviour>()
                  ?? handRend.gameObject.AddComponent<RainbowBehaviour>();
                r2.AddRend(handRend, voteArea.PlayerIcon.ColorId);
            }

            voteArea.PlayerIcon.gameObject.SetActive(false);
            CaptainPlayer.gameObject.SetActive(true);
            CaptainPlayer.transform.GetChild(1).gameObject.SetActive(true);
            CaptainPlayer.transform.GetChild(0).gameObject.SetActive(true);
        }

        private static IEnumerator CoAnimatePostReveal(PlayerVoteArea voteArea)
        {
            CaptainPlayer = Instantiate(TWAssets.TWAssets.CaptainPostRevealPrefab.LoadAsset(), voteArea.transform);
            CaptainPlayer.transform.localPosition = new Vector3(-0.6f, 0, 0);
            CaptainPlayer.transform.localScale = new Vector3(0.375f, 0.375f, 1f);
            CaptainPlayer.gameObject.layer = CaptainPlayer.transform.GetChild(1).gameObject.layer = CaptainPlayer.transform.GetChild(0).gameObject.layer = voteArea.gameObject.layer;

            CaptainPlayer.transform.GetChild(1).transform.localPosition = new Vector3(0, 0, -0.01f);

            var animationRend = CaptainPlayer.GetComponent<SpriteRenderer>();
            animationRend.material = voteArea.PlayerIcon.cosmetics.currentBodySprite.BodySprite.material;
            var r = animationRend.gameObject.GetComponent<RainbowBehaviour>()
             ?? animationRend.gameObject.AddComponent<RainbowBehaviour>();
            r.AddRend(animationRend, voteArea.PlayerIcon.ColorId);
            var handRend = CaptainPlayer.transform.FindRecursive("Hand").GetComponent<SpriteRenderer>();

            if (handRend)
            {
                handRend.material = voteArea.GetPlayer()!.cosmetics.currentBodySprite.BodySprite.material;
                var r2 = handRend.gameObject.GetComponent<RainbowBehaviour>()
                  ?? handRend.gameObject.AddComponent<RainbowBehaviour>();
                r2.AddRend(handRend, voteArea.PlayerIcon.ColorId);
            }

            voteArea.PlayerIcon.gameObject.SetActive(false);
            CaptainPlayer.gameObject.SetActive(true);
            CaptainPlayer.transform.GetChild(0).gameObject.SetActive(true);
            CaptainPlayer.transform.GetChild(1).gameObject.SetActive(true);
            yield return new WaitForSeconds(0.01f);
            voteArea.PlayerIcon.gameObject.SetActive(false);
        }

        public static void DestroyReveal(PlayerVoteArea voteArea)
        {
            if (CaptainPlayer != null)
            {
                CaptainPlayer.gameObject.SetActive(false);
                voteArea.PlayerIcon.gameObject.SetActive(true);
                Destroy(CaptainPlayer);
                CaptainPlayer = null!;
            }
        }
    }
}
