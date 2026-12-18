using HarmonyLib;
using System;
using TMPro;

namespace FORTUNE_10.Patches
{
	[HarmonyPatch(typeof(Terminal))]
	internal class Aurguments
	{
		private static bool bangDetected = false;

		[HarmonyPatch("TextChanged")]
		[HarmonyPrefix]
		private static void TextChanged_Pre(ref Terminal __instance)
		{
			if (!((UnityEngine.Object)(object)__instance.currentNode == null))
			{
				__instance.currentNode.maxCharactersToType = 50;
			}
		}

		[HarmonyPatch("OnSubmit")]
		[HarmonyPrefix]
		private static void OnSubmit_Pre(ref Terminal __instance)
		{
			if (__instance.textAdded == 0)
			{
				bangDetected = false;
				return;
			}
			string text = __instance.screenText.text;
			int textAdded = __instance.textAdded;
			int length = text.Length;
			int num = length - textAdded;
			string text2 = text.Substring(num, length - num);
			bangDetected = text2[text2.Length - 1] == '!';
		}

		[HarmonyPatch("OnSubmit")]
		[HarmonyPostfix]
		private static void OnSubmit_Post(ref Terminal __instance)
		{
			if (bangDetected && __instance.screenText.text.Split('\n', StringSplitOptions.RemoveEmptyEntries)[^1].StartsWith("Please CONFIRM or DENY."))
			{
				Plugin.mls.LogInfo((object)"Bang detected on confirmable action! let's go!");
				TMP_InputField screenText = __instance.screenText;
				screenText.text += "c";
				__instance.OnSubmit();
			}
		}
	}
}