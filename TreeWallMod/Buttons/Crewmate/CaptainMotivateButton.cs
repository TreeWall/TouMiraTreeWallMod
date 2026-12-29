using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Utilities.Assets;
using Reactor.Utilities.Extensions;
using System;
using System.Collections.Generic;
using TownOfUs.Buttons;
using TownOfUs.Interfaces;
using TreeWallMod.Modules;
using TreeWallMod.Options.Roles.Crewmate;
using TreeWallMod.Roles.Crewmate;
using UnityEngine;
using System.Linq;
using MiraAPI.Roles;
using MiraAPI.Utilities;

namespace TreeWallMod.Buttons.Crewmate
{
	public sealed class CaptainMotivateButton : TownOfUsRoleButton<CaptainRole>
	{
		public override string Name => "Motivate";
		public override Color TextOutlineColor => Colors.Captain;
		public override float Cooldown => Math.Clamp(OptionGroupSingleton<CaptainOptions>.Instance.CaptainMotivateCooldown + MapCooldown, 5f, 120f);
        public override ButtonLocation Location => ButtonLocation.BottomLeft;
		public override LoadableAsset<Sprite> Sprite => TWAssets.TWCrewAssets.CaptainMotivateSprite;

        public static List<string> PhrasesDefault = new List<string>{
			"I'm the Captain and I captain promise you, Aliens aren't real!",
			"Voting the authorised ones is not Mira Approved!",
			"Fun.  Engagement.  Fungagement.  Here at the Mira corporation, the company culture is so fungaging that it’ll have you making up words!",
			"Vanilla is the BEST way to play Among Us!",
			"We're all equally mediocre, formless, non-sexual beings — who are very, very ugly.",
			"Lying is not Mira Approved!",
			"Aliens are real! And they like to KILL!",
			"Remember to do your two part tasks first!",
			"As a scientist, open your vitals monitor to check for dead bodies!",
			"DONT GO LYING 2 ME",
			"Salt on Pizza is Mira Approved!",
			"All Ejections shall be conducted via mandatory Crewmate Voting Rit... I MEAN Meetings!",
			"If you hear someone accuse a dead body of being a sneaky imposter, report them to Mira HQ Immediately",
			"The Crewmate of the Month is... ME Again! (Disclaimer: The Crewmate of the Ship is not a Mira endorsed Activity)",
			"Make sure to not go Crazy!",
			"I'm the Captain and my name is Green!",
			"Good Vibes Only!",
			"Everyone is still Alive. No One is Dead.",
			"I am GOOD at being Captain, okay? AND I'm good at being Alive, AND I'm ESPECIALLY Good at being both at once!",
			"The First one to complete all their tasks gets a Candy!",
			"Killing is not Mira Approved and will result in suspension of pay and/or termination of employment!",
			"Voting on 7 is not Mira Approved!",
			"Voting on 4 is not Mira Approved!",
			"Everyone Loves Purple!",
            "<size=200%>SUS</size>",
			"Framing Crewmates is not Mira Approved!",
			"Friendship is not meant to be crushed!",
            "The crew is the most valuable resource we have!\nBesides the ore+, the raw materials of the ship and this clipboard",
            "Only use Mira approved ammunitions!",
			"Never tie on the final 6!"
        };

		public static List<string> PhrasesSkeld = new List<string>{
			"No Petmates On Board!",
			"Remember to break the fabric of Reality to complete the fuel task in One go!",
			"A good Crewmate knows how to steer the ship!",
			"Calibrating the Distributor is easy and is never difficult!",
			"Remember to use your X-Ray vision to look at vents open!",
			"Oooooh look at those stars!",
            "Fun reminder: per Mira, you have to take a group vote before ejecting any crewmates into the endless abyss of space",
        };

		public static List<string> PhrasesMiraHQ = new List<string>{
			"Oooh look at those Clouds",
			"Worship the huge glowing ball of Energy",
			"I better not get ejected with Green",
			"Remember to use your telepathic abilities to kick people out of the vents!",
			"OMG Its Mira HQ :D",
		};

		public static List<string> PhrasesPolus = new List<string>{
			"Going to weapons Round 1 is not advisable.",
			"Remember that \'Death Valley\' is not Mira Approved Terminology!",
			"Remember to break the fabric of Reality to complete the fuel task in One go!",
			"I Love Snow",
			"Dont look into the Snowman's eyes, trust me.",
			"Remember to warm up in the electrical cage!",
			"Don't break any vials in the Specimen Room! Please",
		};

		public static List<string> PhrasesAirship = new List<string>{
			"Remember to flush the Toilets!",
			"The Vault task is easy and is never difficult!",
			"Diamond Ruby Emeral- wait, or was it a Coin? God Damn it",
			"Remember to put all those firearms back",
			"No stealing from the gold pile thats sitting out in the open!",
			"*Starts dancing*",
			"Wait, does that wires panel not have any wires!?",
			"Why does my burger have 3 lettuce and no patties?",
			"No playing pool on Company Time!",
			"Why do we have a tank in a bo- eh whatever",
			"Yummy coal...",
		};

		public static List<string> PhrasesFungle = new List<string>{
			"Always remember to cook your fish before eating them!",
			"S'mores are better than Marshmellows!",
			"Remember to Complete your tasks before using the Binoculars!",
			"Blow the horn to call a meeting!",
			"Remember to polish your jewels!",
			"Look at those spiky rocks!",
			"NO GHOSTS ALLOWED NEAR THE WRECKAGE",
			"Look at that Me shaped moss!",
		};

		public static List<string> PhrasesSabotage = new List<string>{
			"Why does Green look so nervous?",
			"Why do I hear singing from the Cafeteria? Fix the Lights Everyone!",
			"CHARLES YOU BETTER NOT CRASH INTO THE AIRSHIP",
			"This is Captain speaking! We're splitting into groups and fixing our ship!",
			"You break my heart when you sabotage!"
		};

        public static List<string> Phrases = new List<string>{
        "I'm the Captain and I captain promise you, Aliens aren't real!",
        "Voting the authorised ones is not Mira Approved!",
        "Fun.  Engagement.  Fungagement.  Here at the Mira corporation, the company culture is so fungaging that it’ll have you making up words!",
        "Vanilla is the BEST way to play Among Us!",
        "We're all equally mediocre, formless, non-sexual beings — who are very, very ugly.",
		"Lying is not Mira Approved!",
        "Aliens are real! And they like to KILL!",
        "Remember to do your two part tasks first!",
        "As a scientist, open your vitals monitor to check for dead bodies!",
		"DONT GO LYING 2 ME",
        "Salt on Pizza is Mira Approved!",
        "All Ejections shall be conducted via mandatory Crewmate Voting Rit... I MEAN Meetings!",
        "If you hear someone accuse a dead body of being a sneaky imposter, report them to Mira HQ Immediately",
        "The Crewmate of the Month is... ME Again! (Disclaimer: The Crewmate of the Ship is not a Mira endorsed Activity)",
		"Make sure to not go Crazy!",
        "I'm the Captain and my name is Green!",
		"Good Vibes Only!",
		"Everyone is still Alive. No One is Dead.",
        "I am GOOD at being Captain, okay? AND I'm good at being Alive, AND I'm ESPECIALLY Good at being both at once!",
		"The First one to complete tasks gets a Candy!",
		"Killing is not Mira Approved and will result in suspension of pay and/or termination of employment!",
		"Voting on 7 is not Mira Approved!",
		"Voting on 4 is not Mira Approved!",
		"Everyone Loves Purple!",
        "SUS",
		"Framing Crewmates is not Mira Approved!",
		"Friendship is not meant to be crushed!",

		// Skeld
        "No Petmates On Board!",
		"Remember to break the fabric of Reality to complete the fuel task in One go!",
		"A good Crewmate knows how to steer the ship!",
		"Calibrating the Distributor is easy and is never difficult!",
		"Remember to use your X-Ray vision to look at vents open!",
		"Oooooh look at those stars!",

		// Polus
        "Going to weapons Round 1 is not advisable.",
		"Remember that \'Death Valley\' is not Mira Approved Terminology!",
        "Remember to break the fabric of Reality to complete the fuel task in One go!",
		"I Love Snow",
		"Dont look into the Snowman's eyes, trust me.",
		"Remember to warm up in the electrical cage!",
		"Don't break any vials in the Specimen Room! Please",

		// Fungle
        "Always remember to cook your fish before eating them!",
		"S'mores are better than Marshmellows!",
        "Remember to Complete your tasks before using the Binoculars!",
		"Blow the horn to call a meeting!",
		"Remember to polish your jewels!",
		"Look at those spiky rocks!",
		"NO GHOSTS ALLOWED NEAR THE WRECKAGE",
		"Look at that Me shaped moss!",

		// Airship
        "Remember to flush the Toilets!",
		"The Vault task is easy and is never difficult!",
		"Diamond Ruby Emeral- wait, or was it a Coin? God Damn it",
		"Remember to put all those firearms back",
		"No stealing from the gold pile thats sitting out in the open!",
		"*Starts doing the distraction dance*",
		"Wait, does that wires panel not have any wires!?",
		"Why does my burger have 3 lettuce and no patties?",
		"No playing pool on Company Time!",
		"Why do we have a tank in a bo- eh whatever",
		"Yummy coal...",

		// Mira
		"Oooh look at those Clouds",
		"Worship the huge glowy ball of Energy",
		"I better not get ejected with Green",
		"Remember to use your telepathic abilities to kick people out of the vents!",
		"OMG Its Mira HQ :D",

		// sabotages
		"Why does Green look so nervous?",
        "CHARLES YOU BETTER NOT CRASH INTO THE AIRSHIP",
        "This is Captain speaking! We're splitting into groups and fixing our ship!",
		"Stay calm and Fix the Reactor or this ship MELTS DOWN!",
		"You break my heart when you sabotage!"};

		string GetPhrase()
		{
			string ret = "null";

			var ship = ShipStatus.Instance;
            if (ship == null)
			{
				return ret;
			}

			if (ship.Systems.TryGetValue(SystemTypes.LifeSupp, out var systemType1) && (systemType1?.TryCast<LifeSuppSystemType>()?.IsActive ?? false))
			{
				return PhrasesSabotage[3];
			}
			else if (ship.Systems.TryGetValue(SystemTypes.HeliSabotage, out var systemType2) && (systemType2?.TryCast<HeliSabotageSystem>()?.IsActive ?? false))
			{
                return PhrasesSabotage[2];
            }
            else if (ship.name == "MiraShip(Clone)" && ship.Systems[SystemTypes.Electrical].Cast<SwitchSystem>().IsActive)
            {
                return PhrasesSabotage[1];
            }
            else if (ship.name == "MiraShip(Clone)" && ship.Systems[SystemTypes.Reactor].Cast<ReactorSystemType>().IsActive)
            {
                return PhrasesSabotage[0];
            }

            List<string> p = new(PhrasesDefault);

			if (IsAnySabotageActive())
			{
				p.Add(PhrasesSabotage[4]);
			}

            var roles = MiscUtils.GetPotentialRoles().Where(x => x.IsCrewmate() && CustomRoleUtils.CanSpawnOnCurrentMode(x)).ToList();

            var allRoles = MiscUtils.AllRoles.Where(x => x.IsCrewmate() && CustomRoleUtils.CanSpawnOnCurrentMode(x)).Where(x => !roles.Contains(x)).ToList();
			if (allRoles.Count > 0)
			{
				foreach (var addedRole in allRoles)
				{
					roles.Add(addedRole);
				}
			}

			int random = 0;

			if (roles.Count != 0)
			{
                random = UnityEngine.Random.RandomRangeInt(0, roles.Count);
                var role = roles[random];
                p.Add($"As a {role.name}, {role.GetRoleIntroBlurb()}");
            }

			if (ship.name == "SkeldShip(Clone)")
			{
				p.AddRange(PhrasesSkeld);
			}
            else if (ship.name == "MiraShip(Clone)")
            {
                p.AddRange(PhrasesMiraHQ);
            }
            else if (ship.name == "PolusShip(Clone)")
            {
                p.AddRange(PhrasesPolus);
            }
            else if (ship.name == "Airship(Clone)")
            {
                p.AddRange(PhrasesAirship);
            }
            else if (ship.name == "FungleShip(Clone)")
            {
                p.AddRange(PhrasesFungle);
            }

			random = UnityEngine.Random.RandomRangeInt(0, p.Count);
			ret = p[random];

            return ret;
		}

        public static bool IsAnySabotageActive()
        {
            var systems = ShipStatus.Instance.Systems;

            foreach (var systemType in new[]
            {
				SystemTypes.Comms,
				SystemTypes.Reactor,
				SystemTypes.LifeSupp,
				SystemTypes.Electrical,
				SystemTypes.Laboratory,
				SystemTypes.HeliSabotage,
				SystemTypes.MushroomMixupSabotage
			})
            {
                if (!systems.TryGetValue(systemType, out var system))
                    continue;

                if (system.Cast<IActivatable>().IsActive)
                    return true;
            }

            return false;
        }

        public override bool Enabled(RoleBehaviour? role)
		{
			if (role == null)
			{
				return false;
			}
			var captain = role as CaptainRole;

			return base.Enabled(role) && captain != null && captain.Revealed;
		}

        public override bool CanUse()
        {
            return base.CanUse() && !TWHelpers.CommsActive();
        }

		protected override void OnClick()
		{
			PlayerControl.LocalPlayer.RpcCaptainMotivate(GetPhrase());
		}
	}
}
