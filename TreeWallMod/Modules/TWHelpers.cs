using Reactor.Networking.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using TownOfUs.Patches;
using UnityEngine;
using static Rewired.Demos.CustomPlatform.MyPlatformControllerExtension;

namespace TreeWallMod.Modules
{
	public sealed class TWHelpers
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
	}
}
