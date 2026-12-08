using Reactor.Utilities;
using System;
using System.Collections;
using TMPro;
using TownOfUs.Modules.RainbowMod;
using UnityEngine;
using TreeWallMod.TWAssets;
using Object = UnityEngine.Object;
using MiraAPI.Colors;
using Reactor.Utilities.Extensions;
using MiraAPI.Utilities;
using System.Text.RegularExpressions;

namespace TreeWallMod.Modules
{
	public sealed class CaptainMotivate: IDisposable
	{
		private readonly GameObject gameobject;
		private readonly PlayerControl _sender;
		private static readonly Regex RichTags = new(@"<[^>]*>", default, Regex.InfiniteMatchTimeout);

		private CaptainMotivate(GameObject obj, PlayerControl sender)
		{
			gameobject = obj;
			_sender = sender;
		}

		public static CaptainMotivate Spawn(PlayerControl sender, string msg)
		{
			var notif = Object.Instantiate(TWAssets.TWAssets.CaptainMotivate.LoadAsset(), HudManager.Instance.Chat.transform.parent);
			notif.transform.localPosition = new Vector3(-1f, 2.5f, -400f);
			notif.transform.localScale = new Vector3(0.6f, 0.6f, 1);

			var captain = notif.transform.GetChild(1).gameObject;
			var chatNotifText = notif.transform.GetChild(2).gameObject;
			var name = notif.transform.GetChild(0).gameObject;

			captain.transform.GetChild(1).transform.localPosition = new Vector3(0, 0, -0.01f);

			var animationRend = captain.GetComponent<SpriteRenderer>();
			animationRend.material = sender.cosmetics.currentBodySprite.BodySprite.material;
			var r = animationRend.gameObject.GetComponent<RainbowBehaviour>()
			 ?? animationRend.gameObject.AddComponent<RainbowBehaviour>();
			r.AddRend(animationRend, sender.cosmetics.ColorId);
			var handRend = captain.transform.GetChild(0).GetComponent<SpriteRenderer>();

			if (handRend)
			{
				handRend.material = sender.cosmetics.currentBodySprite.BodySprite.material;
				var r2 = handRend.gameObject.GetComponent<RainbowBehaviour>()
				  ?? handRend.gameObject.AddComponent<RainbowBehaviour>();
				r2.AddRend(handRend, sender.cosmetics.ColorId);
			}

			chatNotifText.transform.GetChild(0).gameObject.GetComponent<TextMeshPro>().SetText(msg);

			var nameText = name.transform.GetChild(0).gameObject;
			var colorblindText = name.transform.GetChild(1).gameObject;

			string str = ColorUtility.ToHtmlStringRGB(Palette.TextColors[sender.cosmetics.ColorId]);
			nameText.GetComponent<TextMeshPro>().text = "<color=#" + str + ">" + (string.IsNullOrEmpty(sender.name) ? "..." : sender.name);
			nameText.GetComponent<TextMeshPro>().outlineColor = Palette.TextOutlineColors[sender.cosmetics.ColorId];
			nameText.GetComponent<TextMeshPro>().outlineWidth = 0.3f;

			colorblindText.GetComponent<TextMeshPro>().text = sender.gameObject.transform.GetChild(4).GetChild(1).GetComponent<TextMeshPro>().text;

			notif.SetActive(true);
			SoundManager.Instance.PlaySound(TWAssets.TWAssets.NotificationSound.LoadAsset(), false, 1).pitch = 0.5f + sender.PlayerId / 15f;

			var capMotivate = new CaptainMotivate(notif, sender);
			Coroutines.Start(capMotivate.CoAppear());

			return capMotivate;
		}

		private IEnumerator CoAppear(float duration = 5f)
		{
			
			var elapsed = 0f;
			while (elapsed < duration)
			{
				elapsed += Time.deltaTime;
				if (!gameobject || MeetingHud.Instance)
				{
					yield break;
				}

				var colorId = _sender.cosmetics.ColorId;

				if (PaletteManager.IsVariable(colorId))
				{
					var color = PaletteManager.GetMainColor(colorId);
					var str = color.ToHtmlStringRGBA();
					gameobject.transform.GetChild(0).gameObject.transform.GetChild(0).gameObject.
						GetComponent<TextMeshPro>().text = "<color=#" + str + ">" + RichTags.Replace(_sender.name, string.Empty);
					gameobject.transform.GetChild(0).gameObject.transform.GetChild(0).gameObject.
						GetComponent<TextMeshPro>().outlineColor = color.DarkenAbsolute(0.5f);
				}

				yield return null;
			}

			Destroy();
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

		private void Dispose(bool disposing)
		{
			if (disposing && gameobject)
			{
				Object.Destroy(gameobject);
			}
		}
	}
}
