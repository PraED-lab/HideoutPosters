using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using EFT.Hideout;
using EFT.InventoryLogic;
using HarmonyLib;
using UnityEngine;

namespace PraEDLab.HideoutPosters
{
	[BepInPlugin("praedlab.hideoutposters", "Hideout Posters", "0.7.6")]
	public class PostersPlugin : BaseUnityPlugin
	{
		internal class Anim
		{
			public Texture2D[] Frames;

			public float[] Delays;
		}

		internal const string Ver = "0.7.6";

		internal static PostersPlugin Inst;

		internal static ManualLogSource Log;

		internal const string PosterTpl = "6a1b0c0de0000000000a0001";

		private static readonly Dictionary<string, Texture2D> texs = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);

		private static readonly Dictionary<string, string> tplFile = new Dictionary<string, string>();

		internal static ConfigEntry<float> Size;

		private static Dictionary<string, float> sizes;

		private static bool sizesReady;

		internal static ConfigEntry<bool> Diag;

		internal static readonly List<PosterKeeper> Keepers = new List<PosterKeeper>();

		internal static ConfigEntry<bool> Collection;

		internal static ConfigEntry<KeyCode> TakeKey;

		internal static ConfigEntry<int> MaxPx;

		internal static ConfigEntry<bool> PicIcons;
		internal static ConfigEntry<bool> ShopShow;

		private static HashSet<string> unlocked;

		private static readonly HashSet<string> stickers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		private static readonly Dictionary<string, Anim> gifs = new Dictionary<string, Anim>(StringComparer.OrdinalIgnoreCase);

		private static readonly Dictionary<string, ItemIcon> icons = new Dictionary<string, ItemIcon>();

		private static Texture2D tex => texs.Values.FirstOrDefault();

		internal static List<string> Files => tplFile.Values.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(Path.GetFileNameWithoutExtension, StringComparer.OrdinalIgnoreCase).ToList();

		private static string SizeFile => Path.Combine(BepInEx.Paths.ConfigPath, "HideoutPosters_sizes.txt");

		internal static string FolderPath => Folder;

		private static string UnlockFile => Path.Combine(BepInEx.Paths.ConfigPath, "HideoutPosters_unlocked.txt");

		internal static int UnlockedCount
		{
			get
			{
				LoadUnlocked();
				List<string> files = Files;
				return Enumerable.Count(files, (string f) => unlocked.Contains(Rel(f)));
			}
		}

		private static string Folder => Path.Combine(BepInEx.Paths.ConfigPath, "HideoutPosters");

		internal static string IdFor(string stem, char kind)
		{
			using (MD5 mD = MD5.Create())
			{
				byte[] array = mD.ComputeHash(Encoding.UTF8.GetBytes(stem.ToLowerInvariant()));
				StringBuilder stringBuilder = new StringBuilder();
				byte[] array2 = array;
				foreach (byte b in array2)
				{
					stringBuilder.Append(b.ToString("x2"));
				}
				return "6a1b0c0de" + kind + stringBuilder.ToString().Substring(0, 14);
			}
		}

		internal static void BuildMap()
		{
			tplFile.Clear();
			List<string> list = (from f in Directory.GetFiles(Folder, "*", SearchOption.AllDirectories)
				where f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".gif", StringComparison.OrdinalIgnoreCase)
				select f).OrderBy(Path.GetFileNameWithoutExtension, StringComparer.OrdinalIgnoreCase).ToList();
			List<string> list2 = list.Where((string f) => string.Equals(Path.GetDirectoryName(f).TrimEnd('\\', '/'), Folder.TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase)).ToList();
			if (list2.Count > 0)
			{
				tplFile["6a1b0c0de0000000000a0001"] = list2[0];
			}
			else if (list.Count > 0)
			{
				tplFile["6a1b0c0de0000000000a0001"] = list[0];
			}
			foreach (string item in list)
			{
				tplFile[IdFor(Path.GetFileNameWithoutExtension(item), '1')] = item;
			}
			LoadSizes();
		}

		private static void RebuildFile(string file)
		{
			try
			{
				FreePlace.Resize(file);
			}
			catch
			{
			}
			Keepers.RemoveAll((PosterKeeper k) => k == null);
			foreach (PosterKeeper keeper in Keepers)
			{
				if (file == null || string.Equals(keeper.File, file, StringComparison.OrdinalIgnoreCase))
				{
					keeper.Rebuild();
				}
			}
		}

		internal static string FileFor(Item item)
		{
			if (item == null)
			{
				return null;
			}
			string value;
			return (!tplFile.TryGetValue(item.TemplateId.ToString(), out value)) ? null : value;
		}

		private static void LoadSizes()
		{
			if (sizes != null && sizesReady)
			{
				return;
			}
			if (sizes == null)
			{
				sizes = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
			}
			if (!File.Exists(SizeFile) && tplFile.Count == 0)
			{
				return;
			}
			sizesReady = true;
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			try
			{
				if (File.Exists(SizeFile))
				{
					string[] array = File.ReadAllLines(SizeFile);
					foreach (string text in array)
					{
						string[] array2 = text.Split('|');
						if (array2.Length == 2 && float.TryParse(array2[1], NumberStyles.Float, invariantCulture, out var result))
						{
							sizes[array2[0]] = Mathf.Clamp(result, 0.25f, 4f);
						}
					}
					return;
				}
				string configFilePath = ((BaseUnityPlugin)Inst).Config.ConfigFilePath;
				if (!File.Exists(configFilePath))
				{
					return;
				}
				bool flag = false;
				int num = 0;
				Dictionary<string, string> dictionary = Files.GroupBy((string f) => new string((from ch in Path.GetFileNameWithoutExtension(f)
					select ("=\n\t\\\"'[]".IndexOf(ch) < 0 && !char.IsControl(ch)) ? ch : ' ').ToArray()).Trim(), StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, string> g) => g.Key, Enumerable.First, StringComparer.OrdinalIgnoreCase);
				string[] array3 = File.ReadAllLines(configFilePath);
				foreach (string text2 in array3)
				{
					string text3 = text2.Trim();
					if (text3.StartsWith("["))
					{
						flag = text3.Equals("[Size per poster]", StringComparison.OrdinalIgnoreCase);
					}
					else if (flag && !text3.StartsWith("#") && text3.Contains("="))
					{
						string key = text3.Substring(0, text3.IndexOf('=')).Trim();
						string s = text3.Substring(text3.IndexOf('=') + 1).Trim();
						if (dictionary.TryGetValue(key, out var value) && float.TryParse(s, NumberStyles.Float, invariantCulture, out var result2) && !Mathf.Approximately(result2, 1f))
						{
							sizes[Rel(value)] = Mathf.Clamp(result2, 0.25f, 4f);
							num++;
						}
					}
				}
				SaveSizes();
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[poster] tailles : " + ex.Message));
			}
		}

		private static void SaveSizes()
		{
			try
			{
				CultureInfo ic = CultureInfo.InvariantCulture;
				File.WriteAllLines(SizeFile, (from kv in sizes
					where !Mathf.Approximately(kv.Value, 1f)
					orderby kv.Key
					select kv.Key + "|" + kv.Value.ToString("0.##", ic)).ToArray());
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[poster] tailles : " + ex.Message));
			}
		}

		internal static bool NudgeSize(string file, float delta)
		{
			if (file == null)
			{
				return false;
			}
			LoadSizes();
			float num = SizeOf(file);
			float num2 = Mathf.Clamp(Mathf.Round((num + delta) * 20f) / 20f, 0.25f, 4f);
			if (Mathf.Approximately(num2, num))
			{
				return false;
			}
			sizes[Rel(file)] = num2;
			SaveSizes();
			RebuildFile(file);
			return true;
		}

		internal static float SizeOf(string file)
		{
			if (file == null)
			{
				return 1f;
			}
			LoadSizes();
			float value;
			return (!sizes.TryGetValue(Rel(file), out value)) ? 1f : value;
		}

		internal static float ScaleFor(string file)
		{
			return ((Size == null) ? 1f : Size.Value) * SizeOf(file);
		}

		internal static string Rel(string file)
		{
			try
			{
				string text = Folder.TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
				return (!file.StartsWith(text, StringComparison.OrdinalIgnoreCase)) ? Path.GetFileName(file) : file.Substring(text.Length);
			}
			catch
			{
				return Path.GetFileName(file);
			}
		}

		internal static string Category(string file)
		{
			string path = Rel(file);
			string directoryName = Path.GetDirectoryName(path);
			return (!string.IsNullOrEmpty(directoryName)) ? directoryName.Replace('\\', '/') : string.Empty;
		}

		internal static void CopySize(string from, string to)
		{
			LoadSizes();
			float num = SizeOf(from);
			sizes.Remove(Rel(from));
			if (!Mathf.Approximately(num, 1f))
			{
				sizes[Rel(to)] = num;
			}
			SaveSizes();
		}

		private static void LoadUnlocked()
		{
			if (unlocked != null)
			{
				return;
			}
			unlocked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			try
			{
				if (!File.Exists(UnlockFile))
				{
					return;
				}
				string[] array = File.ReadAllLines(UnlockFile);
				foreach (string text in array)
				{
					if (text.Trim().Length > 0)
					{
						unlocked.Add(text.Trim());
					}
				}
			}
			catch
			{
			}
		}

		private static void SaveUnlocked()
		{
			try
			{
				File.WriteAllLines(UnlockFile, unlocked.OrderBy((string x) => x, StringComparer.OrdinalIgnoreCase).ToArray());
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[collection] sauvegarde : " + ex.Message));
			}
		}

		internal static bool IsLocked(string file)
		{
			if (Collection == null || !Collection.Value || file == null)
			{
				return false;
			}
			LoadUnlocked();
			return !unlocked.Contains(Rel(file));
		}

		internal static bool Unlock(string file)
		{
			LoadUnlocked();
			bool flag = unlocked.Add(Rel(file));
			if (flag)
			{
				SaveUnlocked();
			}
			return flag;
		}

		internal static void MoveUnlock(string src, string dst)
		{
			LoadUnlocked();
			if (unlocked.Remove(Rel(src)))
			{
				unlocked.Add(Rel(dst));
				SaveUnlocked();
			}
		}

		private void Awake()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Expected Obj, but got Unknown
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Expected Obj, but got Unknown
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Expected Obj, but got Unknown
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Expected Obj, but got Unknown
			Inst = this;
			Log = base.Logger;
			Collection = ((BaseUnityPlugin)this).Config.Bind<bool>("Collection", "Collection mode", false, "Challenge mode: your posters start LOCKED. Find them on walls during raids and tear them down to unlock them for your hideout");
			Look.Bind(((BaseUnityPlugin)this).Config);
			Glow.Bind(((BaseUnityPlugin)this).Config);
			PicIcons = ((BaseUnityPlugin)this).Config.Bind<bool>("Poster", "Show pictures as item icons", true, "On: posters at Ragman and in your stash show your picture as their icon. Off: they keep the normal game icon (lighter with big collections)");
			ShopShow = ((BaseUnityPlugin)this).Config.Bind<bool>("Poster", "Show posters at Ragman", true, "On: your posters are sold at Ragman. Off: hidden from Ragman's shop (applies right away)");
			MaxPx = ((BaseUnityPlugin)this).Config.Bind<int>("Poster", "Max image size (px)", 1536, new ConfigDescription("Bigger images are shrunk to this size (longest side) when loaded: faster hideout loading and less video memory, no visible loss on a wall poster. Your files are not changed. Reload the hideout to apply", (AcceptableValueBase)(object)new AcceptableValueRange<int>(512, 4096), Array.Empty<object>()));
			TakeKey = ((BaseUnityPlugin)this).Config.Bind<KeyCode>("Collection", "Take poster key", KeyCode.Delete, "In raid: tear down the poster you are looking at (collection mode)");
			try
			{
				((Component)this).gameObject.AddComponent<FreePlace>();
			}
			catch (Exception ex)
			{
				base.Logger.LogWarning((object)("[pose] " + ex.Message));
			}
			try
			{
				((Component)this).gameObject.AddComponent<RaidPosters>();
			}
			catch (Exception ex2)
			{
				base.Logger.LogWarning((object)("[raid] " + ex2.Message));
			}
			Size = ((BaseUnityPlugin)this).Config.Bind<float>("Poster", "Size", 1f, new ConfigDescription("Size of ALL posters (1 = original size). Each image also remembers its own size (mouse wheel while placing)", (AcceptableValueBase)(object)new AcceptableValueRange<float>(0.25f, 4f), Array.Empty<object>()));
			Diag = ((BaseUnityPlugin)this).Config.Bind<bool>("Poster", "Bug report", false, "Click when a poster looks wrong: writes its full state to BepInEx/LogOutput.log (send that file with your bug report)");
			Diag.SettingChanged += (object a, EventArgs b) =>
			{
				if (Diag.Value)
				{
					Snapshot("demande F12");
					Diag.Value = false;
				}
			};
			Size.SettingChanged += (object a, EventArgs b) =>
			{
				RebuildFile(null);
			};
			try
			{
				Directory.CreateDirectory(Folder);
				Directory.CreateDirectory(Path.Combine(Folder, "Stickers"));
			}
			catch
			{
			}
			try
			{
				BuildMap();
			}
			catch (Exception ex3)
			{
				base.Logger.LogWarning((object)("[poster] lecture du dossier : " + ex3.Message));
			}
			try
			{
				MethodInfo method = typeof(HideoutAreaStashController).GetMethod("SpawnNewItem", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				Harmony val = new Harmony("praedlab.hideoutposters");
				MethodInfo methodInfo = method;
				HarmonyMethod val2 = new HarmonyMethod(typeof(PostersPlugin).GetMethod("SpawnPostfix", BindingFlags.Static | BindingFlags.NonPublic));
				val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, val2, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				ShopFilter.Init(new Harmony("praedlab.hideoutposters.shop"));
				try
				{
					MethodInfo method2 = typeof(ItemIconCreator).GetMethod("GetItemIcon", BindingFlags.Instance | BindingFlags.Public);
					Harmony val3 = new Harmony("praedlab.hideoutposters.icon");
					methodInfo = method2;
					val2 = new HarmonyMethod(typeof(PostersPlugin).GetMethod("IconPostfix", BindingFlags.Static | BindingFlags.NonPublic));
					val3.Patch((MethodBase)methodInfo, (HarmonyMethod)null, val2, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				catch (Exception ex4)
				{
					Log.LogError((object)("[poster] patch icone : " + ex4));
				}
				Log.LogInfo((object)("Hideout Posters 0.7.6 charge (dossier d'images : " + Folder + ")"));
			}
			catch (Exception ex5)
			{
				Log.LogError((object)("[poster] patch : " + ex5));
			}
		}

		private static void SpawnPostfix(Item item, Task<StashItemModel> __result)
		{
			try
			{
				if (__result != null)
				{
					string text = FileFor(item);
					if (text != null)
					{
						((MonoBehaviour)(object)Inst).StartCoroutine(Inst.Apply(__result, text));
					}
				}
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[poster] " + ex.Message));
			}
		}

		internal static bool InStickerFolder(string file)
		{
			string text = Path.GetDirectoryName(Rel(file)) ?? string.Empty;
			return text.Replace('\\', '/').Split('/').Any((string x) => x.Equals("Stickers", StringComparison.OrdinalIgnoreCase) || x.Equals("Sticker", StringComparison.OrdinalIgnoreCase));
		}

		private static void KeyOut(Color32[] px, int w, int h)
		{
			List<Color32> list = new List<Color32>();
			for (int i = 0; i < w; i += Math.Max(1, w / 200))
			{
				list.Add(px[i]);
				list.Add(px[(h - 1) * w + i]);
			}
			for (int j = 0; j < h; j += Math.Max(1, h / 200))
			{
				list.Add(px[j * w]);
				list.Add(px[j * w + w - 1]);
			}
			List<Color32> list2 = list.Where((Color32 c) => c.a >= 128).ToList();
			if (list2.Count < list.Count / 2)
			{
				return;
			}
			List<IGrouping<Color32, Color32>> list3 = (from c in list2
				group c by new Color32((byte)(c.r / 24 * 24), (byte)(c.g / 24 * 24), (byte)(c.b / 24 * 24), byte.MaxValue)).OrderByDescending(Enumerable.Count).ToList();
			List<Color32> bgs = new List<Color32> { Avg(list3[0]) };
			if (list3.Count > 1 && (float)list3[1].Count() > (float)list2.Count * 0.2f && Gray(Avg(list3[0])) && Gray(Avg(list3[1])))
			{
				bgs.Add(Avg(list3[1]));
			}
			bool[] seen = new bool[px.Length];
			Queue<int> q = new Queue<int>();
			Action<int> action = (int num7) =>
			{
				if (!seen[num7] && px[num7].a >= 128 && bgs.Any((Color32 b) => Dist(px[num7], b) < 60))
				{
					seen[num7] = true;
					q.Enqueue(num7);
				}
			};
			for (int num = 0; num < w; num++)
			{
				action(num);
				action((h - 1) * w + num);
			}
			for (int num2 = 0; num2 < h; num2++)
			{
				action(num2 * w);
				action(num2 * w + w - 1);
			}
			int num3 = 0;
			while (q.Count > 0)
			{
				int num4 = q.Dequeue();
				px[num4].a = 0;
				num3++;
				int num5 = num4 % w;
				int num6 = num4 / w;
				if (num5 > 0)
				{
					action(num4 - 1);
				}
				if (num5 < w - 1)
				{
					action(num4 + 1);
				}
				if (num6 > 0)
				{
					action(num4 - w);
				}
				if (num6 < h - 1)
				{
					action(num4 + w);
				}
			}
		}

		private static Color32 Avg(IEnumerable<Color32> cs)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			foreach (Color32 c in cs)
			{
				num += c.r;
				num2 += c.g;
				num3 += c.b;
				num4++;
			}
			return (num4 != 0) ? new Color32((byte)(num / num4), (byte)(num2 / num4), (byte)(num3 / num4), byte.MaxValue) : new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}

		private static bool Gray(Color32 c)
		{
			return Math.Abs(c.r - c.g) < 18 && Math.Abs(c.g - c.b) < 18 && c.r > 140;
		}

		private static int Dist(Color32 a, Color32 b)
		{
			return Math.Abs(a.r - b.r) + Math.Abs(a.g - b.g) + Math.Abs(a.b - b.b);
		}

		internal static bool IsLoaded(string file)
		{
			return texs.TryGetValue(file, out var t) && t != null;
		}

		// grosses collections : l'image en grand n'est gardee que si elle sert (poster accroche ou objet du jeu) ; la miniature suffit
		internal static void Release(string file)
		{
			try
			{
				if (file == null || file.EndsWith(".gif", StringComparison.OrdinalIgnoreCase) || !texs.TryGetValue(file, out var t) || t == null)
				{
					return;
				}
				if (FreePlace.IsPlaced(file))
				{
					return;
				}
				foreach (PosterKeeper k in Keepers)
				{
					if (k != null && string.Equals(k.File, file, StringComparison.OrdinalIgnoreCase))
					{
						return;
					}
				}
				texs.Remove(file);
				UnityEngine.Object.Destroy(t);
			}
			catch
			{
			}
		}

		internal static Texture2D ReloadImage(string file)
		{
			texs.Remove(file);
			gifs.Remove(file);
			return LoadImage(file);
		}

		internal static bool IsSticker(string file)
		{
			if (file == null)
			{
				return false;
			}
			LoadImage(file);
			return stickers.Contains(file);
		}

		internal static Anim AnimOf(string file)
		{
			if (file == null)
			{
				return null;
			}
			if (!gifs.TryGetValue(file, out var value))
			{
				LoadImage(file);
				gifs.TryGetValue(file, out value);
			}
			return value;
		}

		internal static bool IsFrame(string file, Texture t)
		{
			Anim value;
			return t != null && file != null && gifs.TryGetValue(file, out value) && Array.IndexOf(value.Frames, t) >= 0;
		}

		private static Texture2D LoadGif(string file)
		{
			try
			{
				List<KeyValuePair<Color32[], float>> list = GifDecoder.Decode(File.ReadAllBytes(file), out var W, out var H);
				if (list.Count == 0)
				{
					Log.LogWarning((object)("[poster] GIF illisible : " + file));
					return null;
				}
				long num = (long)W * (long)H * 4 * 4 / 3;
				int i;
				for (i = 1; list.Count / i > 1 && num * (list.Count / i) > 167772160; i++)
				{
				}
				List<Texture2D> list2 = new List<Texture2D>();
				List<float> list3 = new List<float>();
				for (int j = 0; j < list.Count; j += i)
				{
					Color32[] key = list[j].Key;
					if (j == 0)
					{
						int num2 = 0;
						for (int k = 0; k < key.Length; k++)
						{
							if (key[k].a < 128)
							{
								num2++;
							}
						}
						if ((float)num2 > (float)key.Length * 0.03f)
						{
							stickers.Add(file);
						}
						else
						{
							stickers.Remove(file);
						}
					}
					bool flag = stickers.Contains(file);
					for (int l = 0; l < key.Length; l++)
					{
						key[l].a = (byte)((!flag) ? 8 : ((key[l].a >= 128) ? byte.MaxValue : 0));
					}
					Texture2D texture2D = new Texture2D(W, H, TextureFormat.RGBA32, true);
					texture2D.SetPixels32(key);
					texture2D.Apply(true, list2.Count > 0);
					texture2D.wrapMode = TextureWrapMode.Clamp;
					texture2D.anisoLevel = 16;
					texture2D.mipMapBias = -0.35f;
					texture2D.hideFlags = HideFlags.DontUnloadUnusedAsset;
					float num3 = 0f;
					for (int m = j; m < j + i && m < list.Count; m++)
					{
						num3 += list[m].Value;
					}
					list2.Add(texture2D);
					list3.Add(Mathf.Max(0.02f, num3));
				}
				gifs[file] = new Anim
				{
					Frames = list2.ToArray(),
					Delays = list3.ToArray()
				};
				texs[file] = list2[0];
				return list2[0];
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[poster] GIF " + Path.GetFileName(file) + " : " + ex.Message));
				return null;
			}
		}

		internal static Texture2D LoadImage(string file)
		{
			if (texs.TryGetValue(file, out var value) && value != null)
			{
				return value;
			}
			if (!File.Exists(file))
			{
				Log.LogWarning((object)("[poster] image introuvable : " + file));
				return null;
			}
			if (file.EndsWith(".gif", StringComparison.OrdinalIgnoreCase))
			{
				return LoadGif(file);
			}
			Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, true);
			if (!texture2D.LoadImage(File.ReadAllBytes(file)))
			{
				UnityEngine.Object.Destroy(texture2D);   // 0.7.6 : plus de texture perdue en memoire pour une image illisible
				Log.LogWarning((object)("[poster] image illisible : " + file));
				return null;
			}
			texture2D.wrapMode = TextureWrapMode.Clamp;
			texture2D.anisoLevel = 4;
			try
			{
				int num = ((MaxPx == null) ? 1536 : MaxPx.Value);
				int num2 = Mathf.Max(texture2D.width, texture2D.height);
				if (num2 > num)
				{
					float num3 = (float)num / (float)num2;
					int num4 = Mathf.Max(1, Mathf.RoundToInt((float)texture2D.width * num3));
					int num5 = Mathf.Max(1, Mathf.RoundToInt((float)texture2D.height * num3));
					RenderTexture temporary = RenderTexture.GetTemporary(num4, num5, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
					RenderTexture active = RenderTexture.active;
					texture2D.filterMode = FilterMode.Bilinear;
					Graphics.Blit(texture2D, temporary);
					RenderTexture.active = temporary;
					Texture2D texture2D2 = new Texture2D(num4, num5, TextureFormat.RGBA32, true);
					texture2D2.ReadPixels(new Rect(0f, 0f, num4, num5), 0, 0, false);
					texture2D2.Apply(false);
					RenderTexture.active = active;
					RenderTexture.ReleaseTemporary(temporary);
					UnityEngine.Object.Destroy(texture2D);
					texture2D = texture2D2;
					texture2D.wrapMode = TextureWrapMode.Clamp;
				}
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[poster] reduction : " + ex.Message));
			}
			try
			{
				Color32[] pixels = texture2D.GetPixels32();
				if (InStickerFolder(file))
				{
					KeyOut(pixels, texture2D.width, texture2D.height);
				}
				int num6 = 0;
				for (int i = 0; i < pixels.Length; i++)
				{
					if (pixels[i].a < 128)
					{
						num6++;
					}
				}
				if ((float)num6 > (float)pixels.Length * 0.03f)
				{
					stickers.Add(file);
					for (int j = 0; j < pixels.Length; j++)
					{
						pixels[j].a = (byte)((pixels[j].a >= 128) ? byte.MaxValue : 0);
					}
				}
				else
				{
					stickers.Remove(file);
					for (int k = 0; k < pixels.Length; k++)
					{
						pixels[k].a = 8;
					}
				}
				Texture2D texture2D3 = new Texture2D(texture2D.width, texture2D.height, TextureFormat.RGBA32, true);
				texture2D3.SetPixels32(pixels);
				texture2D3.Apply(true);
				texture2D3.wrapMode = TextureWrapMode.Clamp;
				texture2D3.anisoLevel = 16;
				texture2D3.mipMapBias = -0.35f;
				UnityEngine.Object.Destroy(texture2D);
				texture2D = texture2D3;
			}
			catch (Exception ex2)
			{
				Log.LogWarning((object)("[poster] brillance : " + ex2.Message));
			}
			texture2D.hideFlags = HideFlags.DontUnloadUnusedAsset;
			texs[file] = texture2D;
			return texture2D;
		}

		private IEnumerator Apply(Task<StashItemModel> task, string file)
		{
			while (!task.IsCompleted)
			{
				yield return null;
			}
			yield return null;
			if (task.IsFaulted || task.Result == null)
			{
				Log.LogWarning((object)("[poster] modele introuvable" + ((task.Exception == null) ? string.Empty : (" : " + task.Exception.GetBaseException().Message))));
				yield break;
			}
			Texture2D img = LoadImage(file);
			if (img == null)
			{
				yield break;
			}
			int n = 0;
			Renderer[] componentsInChildren = task.Result.GetComponentsInChildren<Renderer>(true);
			foreach (Renderer renderer in componentsInChildren)
			{
				PosterKeeper component = renderer.gameObject.GetComponent<PosterKeeper>();
				if (component != null && component.Ok && component.File == file)
				{
					n++;
					continue;
				}
				Material material = renderer.material;
				MeshFilter component2 = renderer.GetComponent<MeshFilter>();
				if (material == null || material.mainTexture == null || component2 == null || component2.sharedMesh == null)
				{
					continue;
				}
				Bounds bounds = ((!(component != null) || !component.Ok) ? component2.sharedMesh.bounds : component.Bounds0);
				Bounds b = bounds;
				component2.sharedMesh = BuildQuad(bounds, (float)img.width / (float)img.height, ScaleFor(file));
				material.mainTexture = img;
				material.mainTextureScale = Vector2.one;
				material.mainTextureOffset = Vector2.zero;
				if (renderer.sharedMaterials.Length > 1)
				{
					renderer.sharedMaterials = new Material[1] { material };
				}
				string[] array = new string[2] { "_ReflectColor", "_SpecColor" };
				foreach (string name in array)
				{
					if (material.HasProperty(name))
					{
						material.SetColor(name, Color.black);
					}
				}
				if (material.HasProperty("_Color"))
				{
					material.SetColor("_Color", Color.white);
				}
				PosterKeeper posterKeeper = renderer.gameObject.GetComponent<PosterKeeper>() ?? renderer.gameObject.AddComponent<PosterKeeper>();
				posterKeeper.Init(renderer, component2, component2.sharedMesh, img, b, file);
				GifPlayer.Attach(renderer, file);
				n++;
			}
		}

		private static void IconPostfix(Item item, ref IntVec2 size, ref ItemIcon __result)
		{
			try
			{
				if (PicIcons != null && !PicIcons.Value)
				{
					return;
				}
				string text = FileFor(item);
				if (text == null)
				{
					return;
				}
				int num = Mathf.Max(8, size.X);
				int num2 = Mathf.Max(8, size.Y);
				string text2 = text + "|" + num + "x" + num2;
				if (icons.TryGetValue(text2, out var value) && value.Sprite != null)
				{
					__result = value;
					return;
				}
				bool hadBig = IsLoaded(text);
				Texture2D texture2D = LoadImage(text);
				if (texture2D == null)
				{
					return;
				}
				float num3 = Mathf.Min((float)num / (float)texture2D.width, (float)num2 / (float)texture2D.height) * 0.92f;
				int num4 = Mathf.Max(1, Mathf.RoundToInt((float)texture2D.width * num3));
				int num5 = Mathf.Max(1, Mathf.RoundToInt((float)texture2D.height * num3));
				int num6 = (num - num4) / 2;
				int num7 = (num2 - num5) / 2;
				Color32[] array = new Color32[num * num2];
				for (int i = 0; i < num5; i++)
				{
					for (int j = 0; j < num4; j++)
					{
						Color pixelBilinear = texture2D.GetPixelBilinear(((float)j + 0.5f) / (float)num4, ((float)i + 0.5f) / (float)num5);
						pixelBilinear.a = 1f;
						ref Color32 reference = ref array[(i + num7) * num + j + num6];
						reference = pixelBilinear;
					}
				}
				Texture2D texture2D2 = new Texture2D(num, num2, TextureFormat.RGBA32, false);
				texture2D2.SetPixels32(array);
				texture2D2.Apply(false, true);
				texture2D2.hideFlags = HideFlags.DontUnloadUnusedAsset;
				texture2D2.filterMode = FilterMode.Bilinear;
				value = new ItemIcon(("praed-poster-" + text2).GetHashCode());
				value.Sprite = Sprite.Create(texture2D2, new Rect(0f, 0f, num, num2), new Vector2(0.5f, 0.5f), 100f);
				icons[text2] = value;
				__result = value;
				if (!hadBig)
				{
					Release(text);
				}
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[poster] icone : " + ex.Message));
			}
		}

		internal static void Snapshot(string why)
		{
			try
			{
				Log.LogInfo((object)("[poster] ===== ETAT (" + why + ") ====="));
				Log.LogInfo((object)("[poster] limite qualite textures = " + QualitySettings.globalTextureMipmapLimit + ", streaming = " + QualitySettings.streamingMipmapsActive));
				int num = 0;
				MeshFilter[] array = UnityEngine.Object.FindObjectsOfType<MeshFilter>();
				foreach (MeshFilter meshFilter in array)
				{
					if (meshFilter.sharedMesh == null || meshFilter.sharedMesh.name != "HideoutPosterQuad")
					{
						continue;
					}
					num++;
					Renderer component = meshFilter.GetComponent<Renderer>();
					string text = "[poster] surface #" + num + " sur " + meshFilter.gameObject.name + " (parent " + ((!(meshFilter.transform.parent != null)) ? "-" : meshFilter.transform.parent.name) + ")";
					if (component == null)
					{
						Log.LogInfo((object)(text + " : pas de rendu"));
						continue;
					}
					string text2 = text;
					text = text2 + " actif=" + component.gameObject.activeInHierarchy + " affiche=" + component.enabled + " vu=" + component.isVisible + " materiaux=" + component.sharedMaterials.Length + " bloc=" + component.HasPropertyBlock();
					Log.LogInfo((object)text);
					LODGroup componentInParent = component.GetComponentInParent<LODGroup>();
					if (componentInParent != null)
					{
						Log.LogInfo((object)("[poster]   groupe LOD : " + componentInParent.name + " (" + componentInParent.lodCount + " niveaux, actif=" + componentInParent.enabled + ")"));
					}
					for (int j = 0; j < component.sharedMaterials.Length; j++)
					{
						Material material = component.sharedMaterials[j];
						if (material == null)
						{
							Log.LogInfo((object)("[poster]   materiau " + j + " : aucun"));
							continue;
						}
						Texture2D texture2D = material.mainTexture as Texture2D;
						string text3 = ((!(texture2D == null)) ? string.Concat(texture2D.name, " ", texture2D.width, "x", texture2D.height, " id ", texture2D.GetInstanceID(), " format ", texture2D.format, " mips ", texture2D.mipmapCount) : "AUCUNE");
						if (texture2D != null && texture2D.isReadable)
						{
							Color pixel = texture2D.GetPixel(texture2D.width / 2, texture2D.height / 2);
							text3 = text3 + " pixel centre " + pixel;
						}
						Log.LogInfo((object)("[poster]   materiau " + j + " : " + material.name + " / shader " + material.shader.name + " (file " + material.renderQueue + ") texture " + text3));
						string[] array2 = new string[3] { "_Color", "_ReflectColor", "_SpecColor" };
						foreach (string text4 in array2)
						{
							if (material.HasProperty(text4))
							{
								Log.LogInfo((object)("[poster]     " + text4 + " = " + material.GetColor(text4)));
							}
						}
						Log.LogInfo((object)("[poster]     mots-cles : " + string.Join(", ", material.shaderKeywords)));
					}
				}
				Log.LogInfo((object)("[poster] " + num + " surface(s) de poster dans la scene, image en memoire : " + ((!(tex != null)) ? "aucune" : (tex.name + " id " + tex.GetInstanceID()))));
				int num2 = 0;
				Renderer[] array3 = UnityEngine.Object.FindObjectsOfType<Renderer>();
				foreach (Renderer renderer in array3)
				{
					if (renderer.name.StartsWith("Posters_12"))
					{
						MeshFilter component2 = renderer.GetComponent<MeshFilter>();
						if (component2 != null && component2.sharedMesh != null && component2.sharedMesh.name != "HideoutPosterQuad")
						{
							num2++;
							Log.LogInfo((object)("[poster] autre poster : " + renderer.name + " forme " + component2.sharedMesh.name + " texture " + ((!(renderer.sharedMaterial != null) || !(renderer.sharedMaterial.mainTexture != null)) ? "aucune" : renderer.sharedMaterial.mainTexture.name) + " affiche=" + renderer.enabled + " vu=" + renderer.isVisible));
						}
					}
				}
				Log.LogInfo((object)("[poster] ===== fin (" + num2 + " autre(s) poster(s) d'origine) ====="));
			}
			catch (Exception ex)
			{
				Log.LogWarning((object)("[poster] etat : " + ex));
			}
		}

		internal static Mesh BuildQuad(Bounds b, float aspect, float scale)
		{
			Vector3 size = b.size;
			Vector3[] array = new Vector3[3]
			{
				Vector3.right,
				Vector3.up,
				Vector3.forward
			};
			float[] array2 = new float[3] { size.x, size.y, size.z };
			int num = 0;
			for (int i = 1; i < 3; i++)
			{
				if (array2[i] < array2[num])
				{
					num = i;
				}
			}
			int num2 = (num + 1) % 3;
			int num3 = (num + 2) % 3;
			int num4 = ((!(array2[num2] >= array2[num3])) ? num3 : num2);
			float num5 = Mathf.Max(array2[num4], array2[3 - num - num4]) * scale;
			float num6;
			float num7;
			if (aspect >= 1f)
			{
				num6 = num5;
				num7 = num5 / aspect;
			}
			else
			{
				num7 = num5;
				num6 = num5 * aspect;
			}
			Vector3 vector = array[num];
			Vector3 vector2 = array[num4] * (num7 * 0.5f);
			List<Vector3> list = new List<Vector3>();
			List<Vector2> list2 = new List<Vector2>();
			List<Vector3> list3 = new List<Vector3>();
			List<int> list4 = new List<int>();
			float num8 = num6 * 0.5f;
			Vector3[] array3 = new Vector3[2]
			{
				vector,
				-vector
			};
			foreach (Vector3 vector3 in array3)
			{
				Vector3 vector4 = Vector3.Cross(array[num4], -vector3).normalized * num8;
				Vector3 vector5 = b.center + vector3 * (array2[num] * 0.5f + 0.001f);
				int count = list.Count;
				list.Add(vector5 - vector4 - vector2);
				list2.Add(new Vector2(0f, 0f));
				list.Add(vector5 + vector4 - vector2);
				list2.Add(new Vector2(1f, 0f));
				list.Add(vector5 + vector4 + vector2);
				list2.Add(new Vector2(1f, 1f));
				list.Add(vector5 - vector4 + vector2);
				list2.Add(new Vector2(0f, 1f));
				for (int k = 0; k < 4; k++)
				{
					list3.Add(vector3);
				}
				list4.AddRange(new int[6]
				{
					count,
					count + 3,
					count + 2,
					count,
					count + 2,
					count + 1
				});
			}
			Mesh mesh = new Mesh();
			mesh.name = "HideoutPosterQuad";
			Mesh mesh2 = mesh;
			List<Color32> list5 = new List<Color32>();
			for (int l = 0; l < list.Count; l++)
			{
				list5.Add(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			}
			mesh2.SetVertices(list);
			mesh2.SetUVs(0, list2);
			mesh2.SetUVs(1, list2);
			mesh2.SetUVs(2, list2);
			mesh2.SetColors(list5);
			mesh2.SetNormals(list3);
			mesh2.SetTriangles(list4, 0);
			mesh2.RecalculateTangents();
			mesh2.RecalculateBounds();
			return mesh2;
		}
	}
}
