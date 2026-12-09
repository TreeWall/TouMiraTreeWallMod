using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Utilities;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using Reactor.Utilities;
using Reactor.Utilities.Extensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TownOfUs.Modifiers;
using TownOfUs.Modules;
using TownOfUs.Networking;
using TreeWallMod.Buttons.Imposter;
using TreeWallMod.Options.Roles.Imposter;
using TreeWallMod.Roles.Imposter;
using TreeWallMod.TWAssets;
using UnityEngine;
using static Rewired.Demos.CustomPlatform.MyPlatformControllerExtension;
using Object = UnityEngine.Object;

namespace TreeWallMod.Modules
{
	public sealed class SniperTongue : IDisposable
	{
		private GameObject _gameObject;
		private SpriteRenderer _renderer;
		private float _position = 0f;

		public readonly PlayerControl Source;
		public readonly PlayerControl Target;
		public readonly float Duration;
		public PlayerControl? Killed { get; set; }

		public static List<SniperTongue> Tongues { get; private set; } = new List<SniperTongue>();

        public float GetPos()
		{
			return _position;
		}

		public PlayerControl GetKilledPlayer()
		{
			return Killed ?? Target;
		}

		private SniperTongue(GameObject gameObject, SpriteRenderer renderer, PlayerControl source, PlayerControl target, float duration)
		{
			_gameObject = gameObject;
			_renderer = renderer;
			Source = source;
			Target = target;
			Duration = duration;

			Tongues.Add(this);
		}

		[MethodRpc((uint)TreeWallModRpcsEnum.SniperTongue)]
		public static void RpcSpawnTongue(PlayerControl source, PlayerControl target, float duration, bool fixedPos = false)
		{
			Spawn(source, target, duration, target.GetTruePosition() - source.GetTruePosition(), fixedPos);
		}

		public static SniperTongue Spawn(PlayerControl source, PlayerControl target, float duration, Vector2 relPosition, bool fixedPos)
		{
			var obj = new GameObject($"{source.name}Tongue") { layer = LayerMask.NameToLayer("Ship") };
			Message($"{target.GetTruePosition()}, {source.GetTruePosition() + relPosition}");

			var renderer = obj.AddComponent<SpriteRenderer>();
			renderer.sprite = TWAssets.TWAssets.Tongue.LoadAsset();

			SniperTongue tongue = new(obj, renderer, source, target, duration);

			Coroutines.Start(tongue.CoTravel(duration, relPosition, fixedPos));

			return tongue;
		}

		//private IEnumerator CoTravel(float duration)
		//{
		//	if (Source.HasDied() || Target.HasDied() || MeetingHud.Instance || !_renderer)
		//	{
		//		yield break;
		//	}

		//	var elapsed = 0f;
		//	var elapsedSinceTargetDeath = 0f;
		//	Vector2? posSinceDeath = null;
		//	var sourcePos = Source.GetTruePosition();
		//	var targetPos = Target.GetTruePosition();
		//	while (elapsed < duration)
		//	{
		//		if (!_renderer)
		//		{
		//			yield break;
		//		}
		//		if (Source.HasDied() || MeetingHud.Instance)
		//		{
		//			Destroy();
		//			yield break;
		//		}
		//		elapsed += Time.deltaTime;

		//		if (elapsed*2 > duration)
		//		{
		//			if (!Target.HasDied())
		//			{
		//				Source.RpcSpecialMurder(Target, teleportMurderer: false, causeOfDeath: "SniperSniped");
		//			}
		//		}

		//		// Mark time of Target Death, only runs once after Target dies
		//		if (Target.HasDied() && elapsedSinceTargetDeath == 0f)
		//		{
		//			elapsedSinceTargetDeath = elapsed;
		//			posSinceDeath = targetPos;
		//		}

		//		var p = elapsed / duration;

		//		var t = p <= 0.5f ? p*2f : 2f - p*2f;

		//		sourcePos = Source.GetTruePosition();
		//		targetPos = posSinceDeath == null ? Target.GetTruePosition() : posSinceDeath.Value;

		//		if (elapsedSinceTargetDeath != 0 && 2*elapsedSinceTargetDeath < duration)
		//		{
		//			p = Mathf.Clamp01(2*(((2*elapsedSinceTargetDeath) - elapsed)/duration));
		//			t = p;
		//		}

		//		float dist = Vector2.Distance(sourcePos, targetPos) / _renderer.sprite.bounds.size.y;

		//		sourcePos.y += 0.3636f;
		//		var midPos = new Vector2((sourcePos.x + targetPos.x)*0.5f, (sourcePos.y + targetPos.y + 0.3636f)*0.5f);

		//		_position = t;
		//		_renderer.transform.position = Vector3.Lerp(sourcePos, midPos, t);
		//		_renderer.transform.localScale = new Vector3(1, Mathf.Lerp(0, dist, t), 1);

		//		if ((midPos - sourcePos).sqrMagnitude > 0)
		//		{
		//			_renderer.transform.up = (midPos - sourcePos).normalized;
		//		}

		//		var pos = _renderer.transform.position;
		//		pos.z = Source.transform.position.z + 0.01f;
		//		_renderer.transform.position = pos;

		//		yield return null;
		//	}

		//	Destroy();
		//}

		private IEnumerator CoTravel(float duration, Vector2 relPos, bool fixedPos)
		{
			if (Source.HasDied() || Target.HasDied() || MeetingHud.Instance || !_renderer)
			{
				yield break;
			}

			var elapsed = 0f;
			var sourcePos = Source.GetTruePosition();
			var targetPos = sourcePos + relPos;
			
			bool reachedEnd = false;
			while (elapsed < duration)
			{
				if (!_renderer)
				{
					yield break;
				}
				if (Source.HasDied() || MeetingHud.Instance)
				{
					Destroy();
					yield break;
				}
				elapsed += Time.deltaTime;

				// Tongue Extension
				var p = elapsed / duration;

				var t = p <= 0.5f ? p*2f : 2f - p*2f;

				sourcePos = Source.GetTruePosition();
				if (!fixedPos)
				{
					targetPos = sourcePos + relPos;
				}

				float dist = Vector2.Distance(sourcePos, targetPos) / _renderer.sprite.bounds.size.y;

				sourcePos.y += 0.3636f;
				var midPos = new Vector2((sourcePos.x + targetPos.x)*0.5f, (sourcePos.y + targetPos.y + 0.3636f)*0.5f);

				_position = t;
				_renderer.transform.position = Vector3.Lerp(sourcePos, midPos, t);
				_renderer.transform.localScale = new Vector3(1, Mathf.Lerp(0, dist, t), 1);

				if ((midPos - sourcePos).sqrMagnitude > 0)
				{
					_renderer.transform.up = (midPos - sourcePos).normalized;
				}

				var pos = _renderer.transform.position;
				pos.z = Source.transform.position.z + 0.01f;
				_renderer.transform.position = pos;

				if (elapsed*2 >= duration && !reachedEnd)
				{
					reachedEnd = true;
					if (Source.AmOwner)
					{
						var players = Helpers.GetClosestPlayers(targetPos, 0.3f).Where(
							plr => !plr.HasDied() && !plr.AmOwner &&
								!plr.IsImpostorAligned() && !plr.IsLoverWithPlayer(PlayerControl.LocalPlayer) &&
								(plr.HasModifier<DisabledModifier>(mod => mod.CanBeInteractedWith && mod.IsConsideredAlive) ||
								!plr.HasModifier<DisabledModifier>()));
						var players2 = TWHelpers.GetClosestPlayersInLine(Source.GetTruePosition(), targetPos, 0.1f).Where(
							plr => !plr.HasDied() && !plr.AmOwner &&
								!plr.IsImpostorAligned() && !plr.IsLoverWithPlayer(PlayerControl.LocalPlayer) &&
								(plr.HasModifier<DisabledModifier>(mod => mod.CanBeInteractedWith && mod.IsConsideredAlive) ||
								!plr.HasModifier<DisabledModifier>()));

						if (players.Contains(Target) && !Target.HasDied())
						{
                            RpcSniperTongueSetKilled(Source, Target, Target);
                            Source.RpcSpecialMurder(Target, teleportMurderer: false, causeOfDeath: "SniperSniped");
                        }
						else if (players2.Contains(Target) && !Target.HasDied())
						{
                            RpcSniperTongueSetKilled(Source, Target, Target);
                            Source.RpcSpecialMurder(Target, teleportMurderer: false, causeOfDeath: "SniperSniped");
                        }
						else if (players.Count() > 0)
						{
							var toKill = players.Random()!;
                            RpcSniperTongueSetKilled(Source, Target, toKill);
                            Source.RpcSpecialMurder(toKill, teleportMurderer: false, causeOfDeath: "SniperSniped");
                        }
						else if (players.Count() == 0)
						{
							Warning("No players to kill");
							players = Helpers.GetClosestPlayers(targetPos, 0.3f);
							foreach (var plr in players)
							{
								Warning($"{plr.name} HasDied: {plr.HasDied()} IsOwner: {plr.AmOwner} Imposter?: {plr.IsImpostorAligned()} Lover?: {plr.IsLover()}");
							}

							var notif1 = Helpers.CreateAndShowNotification("Your tongue Missed!", 
								Color.yellow, new Vector3(0f, 1f, -20f), spr: TWRoleIcons.SmallSniper.LoadAsset());
							notif1.AdjustNotification();

							if (OptionGroupSingleton<SniperOptions>.Instance.ReducedCdToggle)
							{
								var button = CustomButtonSingleton<SniperKillButton>.Instance;
								button.SetTimer(OptionGroupSingleton<SniperOptions>.Instance.ReducedCd.Value);
							}

						}
					}
				}

				yield return null;
			}

			Destroy();
		}

		[MethodRpc((uint)TreeWallModRpcsEnum.SniperTongueSetKilled)]
		public static void RpcSniperTongueSetKilled(PlayerControl source, PlayerControl target, PlayerControl killed)
		{
			var tongue = Tongues.FirstOrDefault(t => t.Source == source && t.Target == target);

			if (tongue == null)
			{
				Error("Could not find tongue");
				return;
			}

            tongue.Killed = killed;
			Warning($"Set Killed to {killed.name}!");
        }

		public void Destroy()
		{
			Dispose();
		}

		public void Dispose()
		{
			Dispose(true);
			GC.SuppressFinalize(this);
		}

		public bool TongueAvailable()
		{
			return _renderer != null;
		}

		private void Dispose(bool disposing)
		{
			if (disposing && _gameObject)
			{
				Tongues.Remove(this);
				Object.Destroy(_gameObject);
			}
		}
	}
}
