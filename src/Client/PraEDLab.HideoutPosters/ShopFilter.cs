using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using EFT;
using Comfort.Common;
using HarmonyLib;

namespace PraEDLab.HideoutPosters
{
	// 0.7.14 : masquer / montrer les posters chez Ragman en direct (F12), sans redemarrer
	internal static class ShopFilter
	{
		static bool dirty;

		internal static void Init(Harmony h)
		{
			try
			{
				h.Patch(AccessTools.Method(typeof(ClientBackendSession), "GetTraderAssortment"), postfix: new HarmonyMethod(typeof(ShopFilter), "GetPost"));
				h.Patch(AccessTools.PropertyGetter(typeof(EFT.Trading.Trader), "AssortmentUpdateTimeout"), prefix: new HarmonyMethod(typeof(ShopFilter), "TimeoutPre"));
				PostersPlugin.ShopShow.SettingChanged += (s, e) => { dirty = true; Live(); };
			}
			catch (Exception ex) { PostersPlugin.Log.LogWarning("[ragman] " + ex.Message); }
		}

		static void GetPost(ref Task<Result<TraderAssortment>> __result)
		{
			__result = __result.ContinueWith(t =>
			{
				var r = t.Result;
				try
				{
					dirty = false;
					if (!PostersPlugin.ShopShow.Value && r.Value != null && r.Value.Items != null)
						r.Value.Items = r.Value.Items.Where(x => !x._id.ToString().StartsWith("6a1b0c0de2")).ToArray();
				}
				catch (Exception ex) { PostersPlugin.Log.LogWarning("[ragman] " + ex.Message); }
				return r;
			}, TaskContinuationOptions.ExecuteSynchronously);
		}

		// 0.7.15 : rafraichit la boutique de Ragman tout de suite, meme si elle est ouverte
		static void Live()
		{
			try
			{
				var app = Singleton<ClientApplication<IEftSession>>.Instance;
				var ses = app == null ? null : app.GetClientBackEndSession();
				if (ses == null) return;
				foreach (var t in ses.Traders)
					if (t != null && t.Id == "5ac3b934156ae10c4430e83c" && t.CurrentAssortment != null)
						t.RefreshAssortment(false, true);
			}
			catch (Exception ex) { PostersPlugin.Log.LogWarning("[ragman] " + ex.Message); }
		}

		static bool TimeoutPre(ref bool __result)
		{
			if (!dirty) return true;
			__result = false;
			return false;
		}
	}
}
