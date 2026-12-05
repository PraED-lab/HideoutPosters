using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Modding.Custom;
using Path = System.IO.Path;

namespace HideoutPosters;

[Injectable(TypePriority = 100001)]
public class HideoutPostersMod(ISptLogger<HideoutPostersMod> logger, CustomItemService customItemService, TradersTable tradersTable, TemplateTable templateTable) : IOnLoad
{
	private const string FlyerParent = "6759673c76e93d8eb20b2080";

	private const string PosterHandbook = "5b47574386f77428ca22b2f4";

	private const string ArenaPoster = "675a0288c3102563bd01c9c3";

	private const string Ragman = "5ac3b934156ae10c4430e83c";

	private const string Roubles = "5449016a4bdc2d6f028b456f";

	private const string LegacyPosterId = "6a1b0c0de0000000000a0001";

	private static readonly string[] Exts = new string[4] { ".png", ".jpg", ".jpeg", ".gif" };

	public static string IdFor(string stem, char kind)
	{
		MD5 val = MD5.Create();
		try
		{
			string text = string.Concat(Enumerable.Select<byte, string>((global::System.Collections.Generic.IEnumerable<byte>)((HashAlgorithm)val).ComputeHash(Encoding.UTF8.GetBytes(stem.ToLowerInvariant())), (Func<byte, string>)((byte b) => b.ToString("x2"))));
			return "6a1b0c0de" + kind + text.Substring(0, 14);
		}
		finally
		{
			((global::System.IDisposable)val)?.Dispose();
		}
	}

	private static string Pretty(string stem)
	{
		string text = stem.Replace('_', ' ').Replace('-', ' ').Trim();
		if (text.Length != 0)
		{
			return char.ToUpper(text[0]) + text.Substring(1);
		}
		return "Poster";
	}

	private static string FindImageFolder(string modDir)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		DirectoryInfo val = new DirectoryInfo(modDir);
		int num = 0;
		while (num < 6 && val != null)
		{
			string text = Path.Combine(((FileSystemInfo)val).FullName, "BepInEx", "config", "HideoutPosters");
			if (Directory.Exists(text))
			{
				return text;
			}
			num++;
			val = val.Parent;
		}
		return null;
	}

	public global::System.Threading.Tasks.Task OnLoadAsync(CancellationToken cancellationToken)
	{
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Expected Obj, but got Unknown
		//IL_0610: Expected Obj, but got Unknown
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Expected Obj, but got Unknown
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
			string text = FindImageFolder(directoryName);
			List<string> val = new List<string>();
			if (text == null)
			{
				logger.Warning("[Hideout Posters] dossier BepInEx/config/HideoutPosters introuvable : seul le poster d'origine sera cree", (global::System.Exception)null);
			}
			else
			{
				val = Enumerable.ToList<string>((global::System.Collections.Generic.IEnumerable<string>)Enumerable.OrderBy<string, string>(Enumerable.Select<string, string>(Enumerable.Where<string>((global::System.Collections.Generic.IEnumerable<string>)Directory.GetFiles(text), (Func<string, bool>)((string f) => Enumerable.Any<string>((global::System.Collections.Generic.IEnumerable<string>)Exts, (Func<string, bool>)((string e) => f.EndsWith(e, (StringComparison)5))))), (Func<string, string>)((string f) => Path.GetFileNameWithoutExtension(f))), (Func<string, string>)((string s) => s), (IComparer<string>)(object)StringComparer.OrdinalIgnoreCase));
			}
			string text2 = Path.Combine(directoryName, "known_posters.txt");
			List<string> val2 = (File.Exists(text2) ? Enumerable.ToList<string>(Enumerable.Where<string>((global::System.Collections.Generic.IEnumerable<string>)File.ReadAllLines(text2), (Func<string, bool>)((string l) => l.Trim().Length > 0))) : new List<string>());
			List<string>.Enumerator enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string c = enumerator.Current;
					if (!Enumerable.Any<string>((global::System.Collections.Generic.IEnumerable<string>)val2, (Func<string, bool>)((string k) => string.Equals(k, c, (StringComparison)5))))
					{
						val2.Add(c);
					}
				}
			}
			finally
			{
				((global::System.IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			try
			{
				File.WriteAllLines(text2, (global::System.Collections.Generic.IEnumerable<string>)val2);
			}
			catch (global::System.Exception ex)
			{
				logger.Warning("[Hideout Posters] memoire des posters : " + ex.Message, (global::System.Exception)null);
			}
			List<MongoId> val3 = new List<MongoId>();
			val3.Add(new MongoId("6a1b0c0de0000000000a0001"));
			List<MongoId> val4 = val3;
			Create("6a1b0c0de0000000000a0001", "hp_poster_1", (val.Count > 0) ? Pretty(val[0]) : "Poster PraED");
			enumerator = val2.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					string text3 = IdFor(current, '1');
					if (Create(text3, "hp_" + current, Pretty(current)))
					{
						val4.Add(new MongoId(text3));
					}
				}
			}
			finally
			{
				((global::System.IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			int num = 0;
			Dictionary<MongoId, TemplateItem>.ValueCollection.Enumerator enumerator2 = templateTable.Items.Values.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					TemplateItem current2 = enumerator2.Current;
					object obj;
					if (current2 == null)
					{
						obj = null;
					}
					else
					{
						TemplateItemProperties properties = current2.Properties;
						obj = ((properties != null) ? properties.Slots : null);
					}
					if (obj == null)
					{
						continue;
					}
					global::System.Collections.Generic.IEnumerator<Slot> enumerator3 = current2.Properties.Slots.GetEnumerator();
					try
					{
						while (((global::System.Collections.IEnumerator)enumerator3).MoveNext())
						{
							Slot current3 = enumerator3.Current;
							object obj2;
							if (current3 == null)
							{
								obj2 = null;
							}
							else
							{
								SlotProperties properties2 = current3.Properties;
								obj2 = ((properties2 != null) ? properties2.Filters : null);
							}
							if (obj2 == null)
							{
								continue;
							}
							global::System.Collections.Generic.IEnumerator<SlotFilter> enumerator4 = current3.Properties.Filters.GetEnumerator();
							try
							{
								while (((global::System.Collections.IEnumerator)enumerator4).MoveNext())
								{
									SlotFilter current4 = enumerator4.Current;
									if (((current4 != null) ? current4.Filter : null) == null || !current4.Filter.Contains(new MongoId("675a0288c3102563bd01c9c3")))
									{
										continue;
									}
									var enumerator5 = val4.GetEnumerator();
									try
									{
										while (enumerator5.MoveNext())
										{
											MongoId current5 = enumerator5.Current;
											if (!current4.Filter.Contains(current5))
											{
												current4.Filter.Add(current5);
												num++;
											}
										}
									}
									finally
									{
										((global::System.IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
									}
								}
							}
							finally
							{
								((global::System.IDisposable)enumerator4)?.Dispose();
							}
						}
					}
					finally
					{
						((global::System.IDisposable)enumerator3)?.Dispose();
					}
				}
			}
			finally
			{
				((global::System.IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
			}
			Trader trader = tradersTable.GetTrader(new MongoId("5ac3b934156ae10c4430e83c"));
			if (((trader != null) ? trader.Assort : null) == (TraderAssort)null)
			{
				logger.Error("[Hideout Posters] Ragman introuvable", (global::System.Exception)null);
				return global::System.Threading.Tasks.Task.CompletedTask;
			}
			TraderAssort assort = trader.Assort;
			int num2 = 0;
			List<string> val5 = val;
			bool flag = false;
			bool hideShop = false;
			if (text != null)
			{
				try
				{
					string directoryName2 = Path.GetDirectoryName(text);
					string text4 = Path.Combine(directoryName2, "praedlab.hideoutposters.cfg");
					if (File.Exists(text4))
					{
						string text5 = "";
						string[] array = File.ReadAllLines(text4);
						for (int num3 = 0; num3 < array.Length; num3++)
						{
							string text6 = array[num3].Trim();
							if (text6.StartsWith("["))
							{
								text5 = text6;
							}
							else if (text5.Equals("[Collection]", (StringComparison)5) && text6.Replace(" ", "").StartsWith("Collectionmode=", (StringComparison)5))
							{
								flag = text6.EndsWith("true", (StringComparison)5);
							}
							else if (text5.Equals("[Poster]", (StringComparison)5) && text6.Replace(" ", "").StartsWith("ShowpostersatRagman=", (StringComparison)5))
							{
								hideShop = text6.EndsWith("false", (StringComparison)5);
							}
						}
					}
					if (flag)
					{
						string text7 = Path.Combine(directoryName2, "HideoutPosters_unlocked.txt");
						List<string> un = (File.Exists(text7) ? Enumerable.ToList<string>(Enumerable.Select<string, string>(Enumerable.Where<string>(Enumerable.Select<string, string>((global::System.Collections.Generic.IEnumerable<string>)File.ReadAllLines(text7), (Func<string, string>)((string x) => x.Trim())), (Func<string, bool>)((string x) => x.Length > 0 && x.IndexOfAny(new char[2] { '/', '\\' }) < 0)), (Func<string, string>)((string x) => Path.GetFileNameWithoutExtension(x)))) : new List<string>());
						val5 = Enumerable.ToList<string>(Enumerable.Where<string>((global::System.Collections.Generic.IEnumerable<string>)val, (Func<string, bool>)((string text8) => Enumerable.Any<string>((global::System.Collections.Generic.IEnumerable<string>)un, (Func<string, bool>)((string u) => string.Equals(u, text8, (StringComparison)5))))));
					}
				}
				catch (global::System.Exception ex2)
				{
					logger.Warning("[Hideout Posters] mode collection : " + ex2.Message, (global::System.Exception)null);
				}
			}
			enumerator = val5.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current6 = enumerator.Current;
					MongoId val6 = new MongoId(IdFor(current6, '2'));
					assort.Items.Add(new Item
					{
						Id = val6,
						Template = new MongoId(IdFor(current6, '1')),
						ParentId = "hideout",
						SlotId = "hideout",
						Upd = new Upd
						{
							UnlimitedCount = true,
							StackObjectsCount = 999999.0
						}
					});
					Dictionary<MongoId, List<List<BarterScheme>>> barterScheme = assort.BarterScheme;
					List<List<BarterScheme>> val7 = new List<List<BarterScheme>>();
					List<BarterScheme> val8 = new List<BarterScheme>();
					val8.Add(new BarterScheme
					{
						Count = 1000.0,
						Template = new MongoId("5449016a4bdc2d6f028b456f")
					});
					val7.Add(val8);
					barterScheme[val6] = val7;
					assort.LoyalLevelItems[val6] = 1;
					num2++;
				}
			}
			finally
			{
				((global::System.IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			logger.Success("[Hideout Posters] " + num2.ToString() + " poster(s) en vente chez Ragman" + (flag ? (" (mode collection : " + val5.Count.ToString() + "/" + val.Count.ToString() + " debloquee(s))") : "") + ", " + (val2.Count + 1).ToString() + " poster(s) connus, " + num.ToString() + " autorisation(s) d'emplacement", (global::System.Exception)null);
		}
		catch (global::System.Exception ex3)
		{
			logger.Error("[Hideout Posters] " + (object)ex3, (global::System.Exception)null);
		}
		return global::System.Threading.Tasks.Task.CompletedTask;
	}

	private bool Create(string id, string internalName, string name)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		Dictionary<string, LocaleDetails> locales = new Dictionary<string, LocaleDetails>
		{
			["en"] = new LocaleDetails
			{
				Name = name,
				ShortName = ((name.Length > 12) ? name.Substring(0, 12) : name),
				Description = "A poster for your hideout: " + name + "."
			},
			["fr"] = new LocaleDetails
			{
				Name = name,
				ShortName = ((name.Length > 12) ? name.Substring(0, 12) : name),
				Description = "Un poster pour ta planque : " + name + "."
			}
		};
		CreateItemResult val = customItemService.CreateItemFromClone(new NewItemFromCloneDetails
		{
			ItemTplToClone = new MongoId("675a0288c3102563bd01c9c3"),
			ParentId = new MongoId("6759673c76e93d8eb20b2080"),
			NewId = new MongoId(id),
			NewItemName = internalName,
			FleaPriceRoubles = 1000.0,
			HandbookPriceRoubles = 1000.0,
			HandbookParentId = "5b47574386f77428ca22b2f4",
			Locales = locales
		}, Assembly.GetExecutingAssembly());
		if (val == (CreateItemResult)null || !val.Success)
		{
			logger.Error("[Hideout Posters] creation de " + name + " : " + ((((val != null) ? val.Errors : null) != null) ? string.Join(", ", (global::System.Collections.Generic.IEnumerable<string>)val.Errors) : "echec"), (global::System.Exception)null);
			return false;
		}
		return true;
	}
}
