using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using Reactor.Utilities;
using System.Collections;
using System.Linq;
using TownOfUs.Modifiers.Game.Universal;
using TreeWallMod.Modules;
using TreeWallMod.Options.Roles.Imposter;
using TreeWallMod.Roles.Imposter;
using UnityEngine;

namespace TreeWallMod.Events.Imposter
{
	public static class SniperEvents
	{
		[RegisterEvent]
		public static void AfterMurderEventHandler(AfterMurderEvent @event)
		{
			if (!@event.Source.IsRole<SniperRole>() || MeetingHud.Instance || 
				@event.DeadBody == null || !OptionGroupSingleton<SniperOptions>.Instance.DragBody ||
				MiscUtils.PlayerById(@event.DeadBody.ParentId).HasModifier<ImmovableModifier>())
			{
				return;
			}

			var tongue = SniperTongue.Tongues.FirstOrDefault(t => t.Source == @event.Source && t.GetKilledPlayer() == @event.Target);
			foreach (SniperTongue ton in SniperTongue.Tongues)
			{
				Warning(ton.GetKilledPlayer().name);
			}

			if (tongue == null)
			{
				return;
			}
			Coroutines.Start(CoDragBody(tongue.Source, @event.DeadBody, tongue.Duration, tongue.GetPos()));
		}

		private static IEnumerator CoDragBody(PlayerControl sniper, DeadBody? body, float duration, float pos)
		{
			if (body == null)
			{
				Warning("Sniper body was null");
				yield break;
			}
			float actualDuration = (duration/2);
			float elapsed = (1-pos)*(duration/2);
			var bodyPos = new Vector2(body.transform.position.x, body.transform.position.y);
			
			while (elapsed < actualDuration)
			{
				elapsed += Time.deltaTime;
				if (sniper.HasDied() || MeetingHud.Instance || body == null)
				{
					yield break;
				}

				var sniperPos = sniper.GetTruePosition();
				sniperPos.y += 0.3636f;

				var t = elapsed/actualDuration;

				var finalPos = Vector3.Lerp(bodyPos, sniperPos, t);
                finalPos.z = finalPos.y / 1000f;

				body.transform.position = finalPos;

				yield return null;
			}
        }
	}
}
