using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using Comfort.Common;
using EFT;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PraEDLab.HideoutPosters
{
	public class FreePlace : MonoBehaviour
	{
		private class Placed
		{
			public string File;

			public Vector3 Pos;

			public Quaternion Rot;

			public GameObject Go;

			public float Scale = -1f;

			public int Seed;

			public int Lit;

			public int Fix;

			public int Curl;

			public int Col;

			public bool Off;

			public bool Fallen;

			public List<Vector3> Holes = new List<Vector3>();

			public string Anchor;

			public Vector3 LPos;

			public Quaternion LRot = Quaternion.identity;

			public Vector3 WPos => (!(Go != null)) ? Pos : Go.transform.position;

			public Quaternion WRot => (!(Go != null)) ? Rot : Go.transform.rotation;
		}

		private class LiveKey
		{
			public Image Img;

			public Image Hi;

			public TextMeshProUGUI Tx;

			public Vector2 Pos;

			public Func<bool> Down;

			public bool Was;
		}

		private class KeyValuePair2
		{
			public Transform pic;

			public string file;
		}

		private static readonly List<Placed> placed = new List<Placed>();

		private static ConfigEntry<KeyCode> kMode;

		private static ConfigEntry<KeyCode> kPlace;

		private static ConfigEntry<KeyCode> kNext;

		private static ConfigEntry<KeyCode> kPrev;

		private static ConfigEntry<KeyCode> kRemove;

		private static ConfigEntry<KeyCode> kBack;

		private static ConfigEntry<KeyCode> kRotL;

		private static ConfigEntry<KeyCode> kRotR;

		private static ConfigEntry<KeyCode> kStraight;

		private static ConfigEntry<KeyCode> kLight;

		private static ConfigEntry<KeyCode> kHelp;

		private static ConfigEntry<KeyCode> kFix;

		private static ConfigEntry<KeyCode> kEdit;

		private static ConfigEntry<KeyCode> kSwitch;


		private int ghostSeed;

		private float roll;

		private int ghostLit;

		private int ghostFix;

		private int ghostCurl;

		private int ghostCol;

		private float ghostScale = -1f;

		private Placed editBackup;

		private List<Vector3> editHoles;

		private bool mode;

		private bool pick;

		private Vector2 pickScroll;

		private int hover = -1;

		private CursorLockMode oldLock;

		private bool oldVis;

		private int idx;

		private GameObject ghost;

		private string ghostFile;

		private float nextCheck;

		private bool spawned;

		private string msg;

		private float msgUntil;

		private static FreePlace me;

		private TextMeshProUGUI infoTx;

		private string infoSet;

		private float rowKeysW;

		private readonly List<LiveKey> live = new List<LiveKey>();

		private float wheelUntil;

		private bool showHelp;

		private GameObject helpBox;

		private GameObject keyRow;

		private string helpSig;

		private string rowSig;

		private TextMeshProUGUI measure;

		private static readonly Color CapFill = new Color(0.14f, 0.145f, 0.15f, 0.97f);

		private static readonly Color CapEdge = new Color(0.44f, 0.44f, 0.42f);

		private static readonly Color CapText = new Color(0.92f, 0.91f, 0.86f);

		private static readonly Color DescC = new Color(0.72f, 0.71f, 0.67f);


		private int spawnGen;

		private TextMeshProUGUI plTxt;

		private Image plImg;

		private bool uiOk;

		private GameObject canvasGo;

		private GameObject pickerGo;

		private TextMeshProUGUI hudText;

		private TextMeshProUGUI hudShadow;

		private static TMP_FontAsset bender;

		private static bool benderSearched;

		private static Sprite tkBtn;

		private static float tkTry;

		private static Sprite white;

		private static readonly Dictionary<string, Texture2D> thumbs = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);

		private static readonly Color Gold = new Color(0.78f, 0.77f, 0.71f);

		private static readonly Color Panel = new Color(0.035f, 0.037f, 0.04f, 0.98f);

		private static readonly Color Card = new Color(0.085f, 0.088f, 0.092f);

		private static readonly Color Line = new Color(0.22f, 0.225f, 0.23f);

		private static readonly Color TextC = new Color(0.82f, 0.81f, 0.76f);

		private static readonly Color Dim = new Color(0.5f, 0.5f, 0.48f);

		private int tab;

		private int sortMode;

		private static bool hideLocked;

		private int keepCards;

		private TextMeshProUGUI lockTx;

		private Image lockBg;

		private ScrollRect gridScroll;

		private List<string> pendingCards;

		private int pendingIdx;

		private static readonly Dictionary<string, string> fmtCache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		private string query = string.Empty;

		private string selected;

		private TMP_InputField search;

		private Transform gridContent;

		private readonly Dictionary<Image, string> cards = new Dictionary<Image, string>();

		private RawImage pvImg;

		private AspectRatioFitter pvFit;

		private TextMeshProUGUI pvName;

		private TextMeshProUGUI pvInfo;

		private TextMeshProUGUI pvSize;

		private TextMeshProUGUI sortTx;

		private TextMeshProUGUI countTx;

		private Slider pvSlider;

		private bool sliderLock;

		private Image tabAllBg;

		private Image tabWallBg;

		private Image tabFavBg;

		private TextMeshProUGUI tabAllTx;

		private TextMeshProUGUI tabWallTx;

		private TextMeshProUGUI tabFavTx;

		private TextMeshProUGUI folderTx;

		private TextMeshProUGUI favTx;

		private string category;

		private TMP_InputField renameField;

		private GameObject renameRow;

		private static readonly HashSet<string> favs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		private static bool favLoaded;

		private float lastClick;

		private string lastClickFile;

		private static readonly Dictionary<string, long> recent = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

		private static bool recentLoaded;

		private readonly Dictionary<Image, Func<bool>> btnOn = new Dictionary<Image, Func<bool>>();

		private readonly List<KeyValuePair<Image, KeyValuePair2>> thumbQ = new List<KeyValuePair<Image, KeyValuePair2>>();

		private bool thumbRun;

		private static Font gameFont;

		private static bool fontSearched;

		private static Texture2D solid;

		private static Material template;

		internal static ConfigEntry<float> cFall;

		private static string SaveFile => Path.Combine(BepInEx.Paths.ConfigPath, "HideoutPosters_placed.txt");

		internal static bool Placing => me != null && me.mode && !me.pick;

		private static string FavFile => Path.Combine(BepInEx.Paths.ConfigPath, "HideoutPosters_favorites.txt");

		private static string RecentFile => Path.Combine(BepInEx.Paths.ConfigPath, "HideoutPosters_recent.txt");

		private void Awake()
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Expected Obj, but got Unknown
			me = this;
			PostersPlugin.Collection.SettingChanged += (object x, EventArgs y) =>
			{
				try
				{
					if (pick && uiOk)
					{
						RefreshGrid();
					}
				}
				catch
				{
				}
			};
			ConfigFile config = ((BaseUnityPlugin)PostersPlugin.Inst).Config;
			kMode = config.Bind<KeyCode>("Free placement", "Placement mode key", KeyCode.P, "Start / cancel placing a poster anywhere in the hideout");
			kPlace = config.Bind<KeyCode>("Free placement", "Place key", KeyCode.Return, "Hang the poster where you look");
			kNext = config.Bind<KeyCode>("Free placement", "Next image key", KeyCode.RightArrow, "Next image while placing");
			kPrev = config.Bind<KeyCode>("Free placement", "Previous image key", KeyCode.LeftArrow, "Previous image while placing");
			kRemove = config.Bind<KeyCode>("Free placement", "Remove key", KeyCode.Delete, "Take down the free poster you are looking at");
			kBack = config.Bind<KeyCode>("Free placement", "Back to the list key", KeyCode.Backspace, "While placing: reopen the poster window on the same poster");
			kRotL = config.Bind<KeyCode>("Free placement", "Rotate left key", KeyCode.R, "While placing: hold to turn the poster to the left (CTRL + mouse wheel also turns it). Avoid Q / E: the game uses them to lean");
			kRotR = config.Bind<KeyCode>("Free placement", "Rotate right key", KeyCode.T, "While placing: hold to turn the poster to the right");
			if (kRotL.Value == KeyCode.Q && kRotR.Value == KeyCode.E)
			{
				kRotL.Value = KeyCode.R;
				kRotR.Value = KeyCode.T;
			}
			kLight = config.Bind<KeyCode>("Free placement", "Light key", KeyCode.L, "While placing: off -> backlit (glows like a light box) -> lamp (a small lamp above lights it like in a gallery)");
			kFix = config.Bind<KeyCode>("Free placement", "Fixings key", KeyCode.G, "While placing: choose how the poster holds (pins, tape, nails, staples, clips, magnets, duct tape...). SHIFT + this key: which corner is curled");
			kEdit = config.Bind<KeyCode>("Free placement", "Edit poster key", KeyCode.Y, "Look at a hung poster and press this key to edit it (size, angle, light, color, fixings, image, position). [P] puts it back as it was");
			kSwitch = config.Bind<KeyCode>("Free placement", "Light switch key", KeyCode.O, "Look at a lit poster and press this key to switch its light on / off. SHIFT + this key: switch ALL poster lights of the hideout");
			kHelp = config.Bind<KeyCode>("Free placement", "Keys help key", KeyCode.H, "While placing: show / hide the list of all keys");
			kStraight = config.Bind<KeyCode>("Free placement", "Straighten key", KeyCode.Mouse2, "While placing: put the poster back straight (middle mouse button by default)");
			Load();
		}

		private static bool InHideout()
		{
			try
			{
				return Singleton<GameWorld>.Instantiated && Singleton<GameWorld>.Instance is HideoutGameWorld;
			}
			catch
			{
				return false;
			}
		}

		private void Note(string m)
		{
			msg = m;
			msgUntil = Time.time + 3f;
		}

		internal static void Toast(string m)
		{
			if (me != null)
			{
				me.Note(m);
			}
		}

		internal static void Toast(string m, float secs)
		{
			if (!(me == null))
			{
				me.msg = m;
				me.msgUntil = Time.time + secs;
			}
		}

		private static string K(KeyCode k)
		{
			switch (k)
			{
			case KeyCode.Mouse2:
				return "MIDDLE CLICK";
			case KeyCode.Mouse1:
				return "RIGHT CLICK";
			case KeyCode.Mouse0:
				return "LEFT CLICK";
			case KeyCode.Return:
				return "ENTER";
			case KeyCode.Backspace:
				return "BACKSPACE";
			case KeyCode.Delete:
				return "DEL";
			case KeyCode.LeftArrow:
				return "←";
			case KeyCode.RightArrow:
				return "→";
			default:
			{
				string text = k.ToString();
				return (!text.StartsWith("Keypad")) ? text.ToUpperInvariant() : ("NUM " + text.Substring(6));
			}
			}
		}

		private static string Row(string key, string what)
		{
			return "<mark=#ffffff1c><color=#e2dfd3> " + key + " </color></mark><pos=150><color=#a9a69c>" + what + "</color>\n";
		}

		private Func<bool> PressTest(string label)
		{
			switch (label)
			{
			case "WHEEL":
				return () => Time.unscaledTime < wheelUntil;
			case "SHIFT":
				return () => Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
			case "CTRL":
				return () => Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
			default:
			{
				ConfigEntry<KeyCode>[] array = new ConfigEntry<KeyCode>[14]
				{
					kPrev, kNext, kBack, kRotL, kRotR, kStraight, kLight, kPlace, kMode, kHelp,
					kRemove, kFix, kEdit, kSwitch
				};
				foreach (ConfigEntry<KeyCode> val in array)
				{
					if (val != null && K(val.Value) == label)
					{
						KeyCode kc = val.Value;
						return () => Input.GetKey(kc);
					}
				}
				return () => false;
			}
			}
		}

		private void AnimateKeys()
		{
			if (Mathf.Abs(Input.GetAxis("Mouse ScrollWheel")) > 0.001f)
			{
				wheelUntil = Time.unscaledTime + 0.15f;
			}
			live.RemoveAll((LiveKey k) => k.Img == null);
			foreach (LiveKey item in live)
			{
				bool flag = item.Down();
				if (flag != item.Was)
				{
					item.Was = flag;
					if (item.Hi != null)
					{
						item.Hi.gameObject.SetActive(flag);
					}
					else
					{
						item.Img.color = ((!flag) ? Line : Gold);
					}
					if (item.Tx != null)
					{
						item.Tx.color = ((!flag) ? CapText : new Color(0.07f, 0.07f, 0.07f));
					}
					((RectTransform)item.Img.transform).anchoredPosition = ((!flag) ? item.Pos : (item.Pos + new Vector2(0f, -1f)));
				}
			}
		}

		private float Wd(string s, float size)
		{
			if (measure == null)
			{
				measure = Txt("Measure", canvasGo.transform, string.Empty, size, Color.clear, TextAlignmentOptions.Left, true);
				measure.gameObject.SetActive(false);
			}
			measure.fontSize = size;
			return measure.GetPreferredValues(s).x;
		}

		private static RectTransform At(Component c, float x, float y, float w, float h)
		{
			RectTransform rectTransform = (RectTransform)c.transform;
			Vector2 anchorMin = (rectTransform.anchorMax = new Vector2(0f, 1f));
			rectTransform.anchorMin = anchorMin;
			rectTransform.pivot = new Vector2(0f, 1f);
			rectTransform.anchoredPosition = new Vector2(x, y);
			rectTransform.sizeDelta = new Vector2(w, h);
			return rectTransform;
		}

		private float Cap(Transform parent, string label, float x, float y, bool draw)
		{
			float num = Mathf.Max(30f, Wd(label, 14f) + 18f);
			if (!draw)
			{
				return num;
			}
			Sprite sprite = TkBtn();
			Image image = Frame("Key", parent, CapFill, CapEdge, 1f);
			image.raycastTarget = false;
			At(image, x, y, num, 26f);
			Image image2 = null;
			if (sprite != null)
			{
				image2 = Img("Hi", image.transform, Color.white);
				image2.sprite = sprite;
				image2.type = Image.Type.Simple;
				image2.raycastTarget = false;
				image2.gameObject.SetActive(false);
			}
			TextMeshProUGUI textMeshProUGUI = Txt("L", image.transform, label, 14f, CapText, TextAlignmentOptions.Center, true);
			Place(textMeshProUGUI, Vector2.zero, Vector2.one, new Vector2(2f, 2f), new Vector2(-2f, 0f));
			live.Add(new LiveKey
			{
				Img = image,
				Hi = image2,
				Tx = textMeshProUGUI,
				Pos = new Vector2(x, y),
				Down = PressTest(label)
			});
			return num;
		}

		private float Word(Transform parent, string s, float x, float y, float size, Color c, bool bold, bool draw)
		{
			float num = Wd(s, size) + 4f;
			if (!draw)
			{
				return num;
			}
			TextMeshProUGUI c2 = Txt("T", parent, s, size, c, TextAlignmentOptions.MidlineLeft, bold);
			At(c2, x, y, num + 6f, 26f);
			return num;
		}

		private float Keys(Transform parent, string[] tok, float x, float y, bool draw)
		{
			float num = x;
			foreach (string text in tok)
			{
				num = ((!(text == "+") && !(text == "/")) ? (num + (Cap(parent, text, num, y, draw) + 4f)) : (num + (Word(parent, text, num + 3f, y, 15f, Dim, true, draw) + 6f)));
			}
			return num - x - 4f;
		}

		private void BuildKeyRow()
		{
			KeyValuePair<string[], string>[] array = new KeyValuePair<string[], string>[3]
			{
				new KeyValuePair<string[], string>(new string[1] { K(kPlace.Value) }, "hang"),
				new KeyValuePair<string[], string>(new string[1] { K(kMode.Value) }, "cancel"),
				new KeyValuePair<string[], string>(new string[1] { K(kHelp.Value) }, (!showHelp) ? "all keys" : "hide keys")
			};
			string text = string.Join("|", array.Select((KeyValuePair<string[], string> it) => string.Join(",", it.Key) + it.Value).ToArray());
			text += ((!(TkBtn() != null)) ? string.Empty : "#tk");
			if (!(text == rowSig) || !(keyRow != null))
			{
				rowSig = text;
				if (keyRow != null)
				{
					UnityEngine.Object.Destroy(keyRow);
				}
				float num = 0f;
				KeyValuePair<string[], string>[] array2 = array;
				for (int num2 = 0; num2 < array2.Length; num2++)
				{
					KeyValuePair<string[], string> keyValuePair = array2[num2];
					num += Keys(null, keyValuePair.Key, 0f, 0f, false) + 8f + Wd(keyValuePair.Value, 17f) + 4f + 30f;
				}
				num = (rowKeysW = num - 30f);
				Image image = Frame("KeyRow", canvasGo.transform, new Color(0.03f, 0.032f, 0.035f, 0.9f), Line, 1f);
				image.raycastTarget = false;
				RectTransform rectTransform = (RectTransform)image.transform;
				Vector2 anchorMin = (rectTransform.anchorMax = new Vector2(0.5f, 0.1f));
				rectTransform.anchorMin = anchorMin;
				rectTransform.pivot = new Vector2(0.5f, 0f);
				rectTransform.anchoredPosition = Vector2.zero;
				rectTransform.sizeDelta = new Vector2(num + 40f, 84f);
				Image image2 = Img("Stripe", image.transform, Gold);
				Place(image2, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -2f), Vector2.zero);
				image2.raycastTarget = false;
				infoTx = Txt("Info", image.transform, string.Empty, 20f, new Color(0.88f, 0.87f, 0.82f), TextAlignmentOptions.Center, false);
				Place(infoTx, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(14f, -40f), new Vector2(-14f, -8f));
				Image image3 = Img("Sep", image.transform, Line);
				Place(image3, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(14f, -45f), new Vector2(-14f, -44f));
				image3.raycastTarget = false;
				GameObject gameObject = new GameObject("Keys");
				RectTransform rectTransform2 = Rt(gameObject, image.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, Vector2.zero);
				rectTransform2.pivot = new Vector2(0.5f, 0f);
				rectTransform2.sizeDelta = new Vector2(num, 34f);
				rectTransform2.anchoredPosition = new Vector2(0f, 6f);
				float num3 = 0f;
				KeyValuePair<string[], string>[] array3 = array;
				for (int num4 = 0; num4 < array3.Length; num4++)
				{
					KeyValuePair<string[], string> keyValuePair2 = array3[num4];
					num3 += Keys(gameObject.transform, keyValuePair2.Key, num3, -4f, true) + 8f;
					num3 += Word(gameObject.transform, keyValuePair2.Value, num3, -4f, 17f, DescC, false, true) + 30f;
				}
				keyRow = image.gameObject;
				infoSet = null;
			}
		}

		private void BuildHelp()
		{
			Func<string, string[]> func = (string k) => new string[1] { k };
			List<KeyValuePair<string[], string>> list = new List<KeyValuePair<string[], string>>();
			list.Add(new KeyValuePair<string[], string>(new string[3]
			{
				K(kPrev.Value),
				"/",
				K(kNext.Value)
			}, "change poster"));
			list.Add(new KeyValuePair<string[], string>(func(K(kBack.Value)), "back to the list"));
			list.Add(new KeyValuePair<string[], string>(func("WHEEL"), "size"));
			list.Add(new KeyValuePair<string[], string>(new string[3] { "SHIFT", "+", "WHEEL" }, "fine size"));
			list.Add(new KeyValuePair<string[], string>(new string[3]
			{
				K(kRotL.Value),
				"/",
				K(kRotR.Value)
			}, "rotate"));
			list.Add(new KeyValuePair<string[], string>(new string[3] { "CTRL", "+", "WHEEL" }, "rotate by 15°"));
			list.Add(new KeyValuePair<string[], string>(new string[5] { "CTRL", "+", "SHIFT", "+", "WHEEL" }, "rotate by 1°"));
			list.Add(new KeyValuePair<string[], string>(func(K(kStraight.Value)), "straighten"));
			list.Add(new KeyValuePair<string[], string>(func(K(kFix.Value)), "fixings: pins, tape, nails, clips..."));
			list.Add(new KeyValuePair<string[], string>(new string[3]
			{
				"SHIFT",
				"+",
				K(kFix.Value)
			}, "curled corner: which one"));
			list.Add(new KeyValuePair<string[], string>(new string[3]
			{
				"SHIFT",
				"+",
				K(kLight.Value)
			}, "light color"));
			list.Add(new KeyValuePair<string[], string>(func(K(kLight.Value)), "light: backlit, lamp, neons, string lights, frame"));
			list.Add(new KeyValuePair<string[], string>(func(K(kPlace.Value)), "hang"));
			list.Add(new KeyValuePair<string[], string>(func(K(kMode.Value)), "cancel"));
			List<KeyValuePair<string[], string>> list2 = list;
			KeyValuePair<string[], string>[] array = new KeyValuePair<string[], string>[4]
			{
				new KeyValuePair<string[], string>(func(K(kEdit.Value)), "edit the poster you look at"),
				new KeyValuePair<string[], string>(func(K(kSwitch.Value)), "light switch (look at a lit poster)"),
				new KeyValuePair<string[], string>(new string[3]
				{
					"SHIFT",
					"+",
					K(kSwitch.Value)
				}, "switch ALL the lights"),
				new KeyValuePair<string[], string>(func(K(kRemove.Value)), "take down the poster you look at")
			};
			string text = string.Join("|", (from it in list2.Concat(array)
				select string.Join(",", it.Key) + it.Value).ToArray());
			text += ((!(TkBtn() != null)) ? string.Empty : "#tk");
			if (text == helpSig && helpBox != null)
			{
				return;
			}
			helpSig = text;
			if (helpBox != null)
			{
				UnityEngine.Object.Destroy(helpBox);
			}
			float num = 0f;
			float num2 = 0f;
			foreach (KeyValuePair<string[], string> item in list2.Concat(array))
			{
				num = Mathf.Max(num, Keys(null, item.Key, 0f, 0f, false));
				num2 = Mathf.Max(num2, Wd(item.Value, 16f));
			}
			num += 24f;
			float num3 = 18f + num + num2 + 18f + 40f;
			float num4 = 58f + (float)list2.Count * 29f + 14f + 24f + (float)array.Length * 29f + 18f - 6f;
			Image image = Frame("Help", canvasGo.transform, new Color(0.03f, 0.032f, 0.035f, 0.93f), Line, 1f);
			image.raycastTarget = false;
			RectTransform rectTransform = (RectTransform)image.transform;
			Vector2 anchorMin = (rectTransform.anchorMax = new Vector2(1f, 0.5f));
			rectTransform.anchorMin = anchorMin;
			rectTransform.pivot = new Vector2(1f, 0.5f);
			rectTransform.anchoredPosition = new Vector2(-28f, 40f);
			rectTransform.sizeDelta = new Vector2(num3, num4);
			if (num4 > 860f)
			{
				image.transform.localScale = Vector3.one * (860f / num4);
			}
			Image image2 = Img("Stripe", image.transform, Gold);
			Place(image2, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -2f), Vector2.zero);
			image2.raycastTarget = false;
			float num5 = -16f;
			Word(image.transform, "PLACEMENT KEYS", 18f, num5, 19f, CapText, true, true);
			num5 -= 32f;
			Image image3 = Img("Sep", image.transform, Line);
			At(image3, 18f, num5, num3 - 36f, 1f);
			image3.raycastTarget = false;
			num5 -= 10f;
			foreach (KeyValuePair<string[], string> item2 in list2)
			{
				Keys(image.transform, item2.Key, 18f, num5, true);
				Word(image.transform, item2.Value, 18f + num, num5, 16f, DescC, false, true);
				num5 -= 29f;
			}
			num5 -= 4f;
			Image image4 = Img("Sep", image.transform, Line);
			At(image4, 18f, num5, num3 - 36f, 1f);
			image4.raycastTarget = false;
			num5 -= 8f;
			Word(image.transform, "WHEN NOT PLACING", 18f, num5 + 2f, 14f, Dim, true, true);
			num5 -= 26f;
			KeyValuePair<string[], string>[] array2 = array;
			for (int num6 = 0; num6 < array2.Length; num6++)
			{
				KeyValuePair<string[], string> keyValuePair = array2[num6];
				Keys(image.transform, keyValuePair.Key, 18f, num5, true);
				Word(image.transform, keyValuePair.Value, 18f + num, num5, 16f, DescC, false, true);
				num5 -= 29f;
			}
			helpBox = image.gameObject;
		}

		private void UpdateHud()
		{
			try
			{
				if (Bender() == null)
				{
					return;
				}
				EnsureCanvas();
				string text = string.Empty;
				string text2 = string.Empty;
				if (!pick && mode)
				{
					List<string> files = PostersPlugin.Files;
					string text3 = ((files.Count <= 0) ? "-" : Path.GetFileNameWithoutExtension(files[Mathf.Clamp(idx, 0, files.Count - 1)]));
					string file = files[Mathf.Clamp(idx, 0, files.Count - 1)];
					string text4 = Glow.Names[Mathf.Clamp(ghostLit, 0, Glow.Names.Length - 1)];
					text = ((editBackup == null) ? string.Empty : "<color=#c7c4b5>EDITING</color>   ") + "<b>" + text3 + "</b>  <color=#8a8a84>(" + (idx + 1) + "/" + files.Count + ")</color>     size <b>x" + GhostSize(file).ToString("0.00") + "</b>     angle <b>" + Mathf.RoundToInt(roll) + "°</b>     light <b>" + text4 + ((ghostLit == 0 || ghostCol == 0) ? string.Empty : (" · " + Glow.ColNames[ghostCol])) + "</b>     fix <b>" + Look.FixNames[ghostFix] + "</b>     corner <b>" + Look.CurlNames[ghostCurl] + "</b>";
					text2 = "x";
				}
				else if (!pick && Time.time <= msgUntil)
				{
					text = msg;
				}
				if ((pick || !mode || text2.Length <= 0) && hudText.text != text)
				{
					hudText.text = text;
					hudShadow.text = text;
				}
				bool flag = !pick && mode && text2.Length > 0;
				if (flag)
				{
					BuildKeyRow();
					if (infoTx != null && infoSet != text)
					{
						infoSet = text;
						infoTx.text = text;
						float x = Mathf.Max(rowKeysW, infoTx.GetPreferredValues(text).x) + 40f;
						((RectTransform)keyRow.transform).sizeDelta = new Vector2(x, 84f);
					}
					if (hudText.text.Length > 0)
					{
						hudText.text = string.Empty;
						hudShadow.text = string.Empty;
					}
				}
				if (keyRow != null && keyRow.activeSelf != flag)
				{
					keyRow.SetActive(flag);
				}
				if (flag)
				{
					AnimateKeys();
				}
				bool flag2 = flag && showHelp;
				if (flag2)
				{
					BuildHelp();
				}
				if (helpBox != null && helpBox.activeSelf != flag2)
				{
					helpBox.SetActive(flag2);
				}
			}
			catch
			{
			}
		}

		private IEnumerator SpawnAll(int gen)
		{
			int n = 0;
			foreach (Placed p in placed.ToList())
			{
				if (!spawned || gen != spawnGen)
				{
					yield break;
				}
				if (p != null && p.Go == null && placed.Contains(p))
				{
					p.Fallen = false;
					try
					{
						Spawn(p);
						n++;
					}
					catch (Exception ex)
					{
						PostersPlugin.Log.LogWarning((object)("[pose] " + ex.Message));
					}
				}
				yield return null;
			}
		}

		private void Update()
		{
			UpdateHud();
			FeedCards();
			if (!InHideout())
			{
				if (spawned)
				{
					foreach (Placed item in FreePlace.placed)
					{
						if (item.Go != null)
						{
							UnityEngine.Object.Destroy(item.Go);
						}
					}
					spawned = false;
				}
				if (mode)
				{
					Stop();
				}
				if (pick)
				{
					ClosePicker();
				}
				return;
			}
			if (!spawned && Time.time > nextCheck)
			{
				nextCheck = Time.time + 1f;
				if (Camera.main != null)
				{
					spawned = true;
					StartCoroutine(SpawnAll(++spawnGen));
				}
			}
			if (pick)
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
				bool flag = (search != null && search.isFocused) || (renameField != null && renameField.isFocused);
				if (Input.GetKeyDown(KeyCode.Escape))
				{
					if (flag)
					{
						if (search != null)
						{
							search.DeactivateInputField();
						}
						if (renameField != null)
						{
							renameField.DeactivateInputField();
							if (renameRow != null)
							{
								renameRow.SetActive(false);
							}
						}
					}
					else
					{
						ClosePicker();
					}
				}
				else if (!flag && Input.GetKeyDown(kMode.Value))
				{
					ClosePicker();
				}
				return;
			}
			if (Input.GetKeyDown(kMode.Value))
			{
				if (mode)
				{
					Stop();
					Note("placement cancelled");
				}
				else
				{
					OpenPicker();
				}
			}
			if (Input.GetKeyDown(kRemove.Value) && !mode)
			{
				RemoveLooked();
			}
			if (Input.GetKeyDown(kEdit.Value) && !mode)
			{
				EditLooked();
			}
			if (Input.GetKeyDown(kSwitch.Value) && !mode)
			{
				if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
				{
					SwitchAll();
				}
				else
				{
					SwitchLooked();
				}
			}
			if (!mode)
			{
				return;
			}
			List<string> files = PostersPlugin.Files;
			if (files.Count == 0)
			{
				Stop();
				Note("no image in BepInEx/config/HideoutPosters");
				return;
			}
			if (Input.GetKeyDown(kBack.Value))
			{
				string text = files[Mathf.Clamp(idx, 0, files.Count - 1)];
				Stop();
				selected = text;
				OpenPicker();
				return;
			}
			if (Input.GetKeyDown(kNext.Value))
			{
				idx = (idx + 1) % files.Count;
			}
			float num = Input.GetAxis("Mouse ScrollWheel");
			if ((Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) && Mathf.Abs(num) > 0.001f)
			{
				bool flag2 = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
				roll = Mathf.Round((roll + ((!(num > 0f)) ? (-1f) : 1f) * ((!flag2) ? 15f : 1f)) * 100f) / 100f;
				num = 0f;
			}
			if (Input.GetKey(kRotL.Value))
			{
				roll += 90f * Time.deltaTime;
			}
			if (Input.GetKey(kRotR.Value))
			{
				roll -= 90f * Time.deltaTime;
			}
			if (Input.GetKeyDown(kStraight.Value))
			{
				roll = 0f;
			}
			roll = Mathf.Repeat(roll + 180f, 360f) - 180f;
			if (Mathf.Abs(num) > 0.001f && idx >= 0 && idx < files.Count)
			{
				bool flag3 = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
				float num2 = ((!(num > 0f)) ? (-1f) : 1f) * ((!flag3) ? 0.15f : 0.05f);
				if (ghostScale > 0f)
				{
					float a = Mathf.Clamp(Mathf.Round((ghostScale + num2) * 20f) / 20f, 0.25f, 4f);
					if (!Mathf.Approximately(a, ghostScale))
					{
						ghostScale = a;
						if (ghost != null)
						{
							UnityEngine.Object.Destroy(ghost);
						}
						ghost = null;
					}
				}
				else if (PostersPlugin.NudgeSize(files[idx], num2))
				{
					if (ghost != null)
					{
						UnityEngine.Object.Destroy(ghost);
					}
					ghost = null;
				}
			}
			if (Input.GetKeyDown(kPrev.Value))
			{
				idx = (idx - 1 + files.Count) % files.Count;
				for (int i = 0; i < files.Count; i++)
				{
					if (!PostersPlugin.IsLocked(files[idx]))
					{
						break;
					}
					idx = (idx - 1 + files.Count) % files.Count;
				}
			}
			if (Input.GetKeyDown(kNext.Value))
			{
				for (int j = 0; j < files.Count; j++)
				{
					if (!PostersPlugin.IsLocked(files[idx]))
					{
						break;
					}
					idx = (idx + 1) % files.Count;
				}
			}
			idx = Mathf.Clamp(idx, 0, files.Count - 1);
			if (PostersPlugin.IsLocked(files[idx]))
			{
				Stop();
				Note("no unlocked poster yet: find them in raids");
				return;
			}
			string text2 = files[idx];
			if (!Aim(out var hit))
			{
				if (ghost != null)
				{
					ghost.SetActive(false);
				}
				return;
			}
			if (Input.GetKeyDown(kHelp.Value))
			{
				showHelp = !showHelp;
			}
			if (Input.GetKeyDown(kFix.Value))
			{
				if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
				{
					ghostCurl = (ghostCurl + 1) % Look.CurlNames.Length;
					Note("corner: " + Look.CurlNames[ghostCurl]);
				}
				else
				{
					ghostFix = (ghostFix + 1) % Look.FixNames.Length;
					Note("fixings: " + Look.FixNames[ghostFix]);
				}
				if (ghost != null)
				{
					UnityEngine.Object.Destroy(ghost);
				}
				ghost = null;
			}
			if (Input.GetKeyDown(kLight.Value) && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)))
			{
				ghostCol = (ghostCol + 1) % Glow.ColNames.Length;
				if (ghost != null)
				{
					UnityEngine.Object.Destroy(ghost);
				}
				ghost = null;
				Note("light color: " + Glow.ColNames[ghostCol]);
			}
			else if (Input.GetKeyDown(kLight.Value))
			{
				ghostLit = (ghostLit + 1) % Glow.Names.Length;
				if (ghost != null)
				{
					UnityEngine.Object.Destroy(ghost);
				}
				ghost = null;
				Note("light: " + Glow.Names[ghostLit]);
			}
			if (ghost == null || ghostFile != text2)
			{
				if (ghost != null)
				{
					UnityEngine.Object.Destroy(ghost);
				}
				if (ghostFile != text2 || ghostSeed == 0)
				{
					ghostSeed = UnityEngine.Random.Range(1, int.MaxValue);
					if (ghostFile != null && ghostFile != text2)
					{
						ghostScale = -1f;
					}
				}
				ghost = Build(text2, GhostSize(text2), ghostSeed, ghostLit, ghostFix, ghostCurl, ghostCol);
				ghostFile = text2;
			}
			if (ghost == null)
			{
				return;
			}
			if (OnRangeTarget(hit.collider))
			{
				ghost.SetActive(false);
				if (Input.GetKeyDown(kPlace.Value))
				{
					Note("no posters on the range targets");
				}
				return;
			}
			ghost.SetActive(true);
			Quaternion quaternion = Orient(hit.normal) * Quaternion.Euler(0f, 0f, roll);
			ghost.transform.SetPositionAndRotation(hit.point, quaternion);
			if (!Input.GetKeyDown(kPlace.Value))
			{
				return;
			}
			foreach (Placed item2 in FreePlace.placed)
			{
				if (item2 != null && !(item2.Go == null))
				{
					Transform transform = item2.Go.transform;
					if ((transform.position - hit.point).sqrMagnitude < 0.0144f && Vector3.Dot(transform.forward, quaternion * Vector3.forward) > 0.9f)
					{
						Note("a poster is already here: take it down first");
						return;
					}
				}
			}
			if (editBackup != null && editHoles != null && editHoles.Count > 0)
			{
				BulletHoles.Rebuild(ghost, editHoles);
			}
			Placed placed = new Placed();
			placed.Holes = ((editBackup == null || editHoles == null) ? new List<Vector3>() : editHoles);
			placed.File = text2;
			placed.Pos = hit.point;
			placed.Rot = quaternion;
			placed.Go = ghost;
			placed.Scale = GhostSize(text2);
			placed.Seed = ghostSeed;
			placed.Lit = ghostLit;
			placed.Fix = ghostFix;
			placed.Curl = ghostCurl;
			placed.Col = ghostCol;
			Placed placed2 = placed;
			Transform transform2 = MovingAnchor(hit.collider);
			if (transform2 != null)
			{
				placed2.Anchor = PathOf(transform2);
				placed2.LPos = transform2.InverseTransformPoint(hit.point);
				placed2.LRot = Quaternion.Inverse(transform2.rotation) * quaternion;
				ghost.transform.SetParent(transform2, true);
			}
			FreePlace.placed.Add(placed2);
			ghost = null;
			ghostFile = null;
			Save();
			if (editBackup != null)
			{
				editBackup = null;
				ghostScale = -1f;
				Stop();
				Note("poster updated: " + Path.GetFileNameWithoutExtension(text2));
			}
			else
			{
				Note("poster hung: " + Path.GetFileNameWithoutExtension(text2) + " (" + FreePlace.placed.Count + " free poster(s))");
			}
		}

		private void Start2()
		{
			if (!(Camera.main == null))
			{
				mode = true;
				Note("placement mode: aim at a wall");
			}
		}

		private static bool inputPatched;

		// 0.7.6 : fenetre ouverte -> la souris et les touches ne font plus bouger le perso ni la vue
		private static bool PickerBlock(EFT.InputSystem.InputNodeAbstract __instance, List<EFT.InputSystem.ECommand> commands, ref float[] axes, ref EFT.InputSystem.ECursorResult shouldLockCursor)
		{
			if (me == null || !me.pick || !(__instance is EFT.InputSystem.InputTree))
			{
				return true;
			}
			try
			{
				commands.RemoveAll((EFT.InputSystem.ECommand c) => !c.ToString().Contains("End"));
				if (axes != null)
				{
					for (int i = 0; i < axes.Length; i++)
					{
						axes[i] = 0f;
					}
				}
				shouldLockCursor = EFT.InputSystem.ECursorResult.ShowCursor;
			}
			catch
			{
			}
			return false;
		}

		private static void PatchInput()
		{
			if (inputPatched)
			{
				return;
			}
			inputPatched = true;
			try
			{
				System.Reflection.MethodInfo m = typeof(EFT.InputSystem.InputNodeAbstract).GetMethod("TranslateInput", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
				new HarmonyLib.Harmony("praedlab.hideoutposters.pickerinput").Patch(m, new HarmonyLib.HarmonyMethod(typeof(FreePlace).GetMethod("PickerBlock", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)));
			}
			catch (Exception ex)
			{
				PostersPlugin.Log.LogWarning((object)("[menu] blocage de la vue : " + ex.Message));
			}
		}

		private void OpenPicker()
		{
			PatchInput();
			if (Camera.main == null)
			{
				return;
			}
			if (PostersPlugin.Files.Count == 0)
			{
				Note("no image in BepInEx/config/HideoutPosters");
				return;
			}
			pick = true;
			hover = -1;
			oldLock = Cursor.lockState;
			oldVis = Cursor.visible;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			try
			{
				uiOk = BuildPickerUI();
			}
			catch (Exception ex)
			{
				uiOk = false;
				PostersPlugin.Log.LogWarning((object)("[pose] fenetre du jeu impossible, fenetre simple : " + ex.Message));
			}
		}

		private void ClosePicker()
		{
			pick = false;
			Cursor.lockState = oldLock;
			Cursor.visible = oldVis;
			if (pickerGo != null)
			{
				UnityEngine.Object.Destroy(pickerGo);
			}
			pickerGo = null;
		}

		internal static TMP_FontAsset Bender()
		{
			if (benderSearched)
			{
				return bender;
			}
			benderSearched = true;
			try
			{
				TMP_FontAsset[] array = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
				TMP_FontAsset[] array2 = array;
				foreach (TMP_FontAsset tMP_FontAsset in array2)
				{
					if (tMP_FontAsset != null && tMP_FontAsset.name.IndexOf("bender", StringComparison.OrdinalIgnoreCase) >= 0 && tMP_FontAsset.name.IndexOf("bold", StringComparison.OrdinalIgnoreCase) < 0 && tMP_FontAsset.name.IndexOf("italic", StringComparison.OrdinalIgnoreCase) < 0)
					{
						bender = tMP_FontAsset;
						break;
					}
				}
				if (bender == null)
				{
					TMP_FontAsset[] array3 = array;
					foreach (TMP_FontAsset tMP_FontAsset2 in array3)
					{
						if (tMP_FontAsset2 != null && tMP_FontAsset2.name.IndexOf("bender", StringComparison.OrdinalIgnoreCase) >= 0 && tMP_FontAsset2.name.IndexOf("italic", StringComparison.OrdinalIgnoreCase) < 0)
						{
							bender = tMP_FontAsset2;
							break;
						}
					}
				}
				if (bender == null)
				{
					TMP_FontAsset[] array4 = array;
					foreach (TMP_FontAsset tMP_FontAsset3 in array4)
					{
						if (tMP_FontAsset3 != null && tMP_FontAsset3.name.IndexOf("bender", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							bender = tMP_FontAsset3;
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				PostersPlugin.Log.LogWarning((object)("[pose] police TMP : " + ex.Message));
			}
			return bender;
		}

		public static Sprite TkBtn()
		{
			if (tkBtn != null || Time.unscaledTime < tkTry)
			{
				return tkBtn;
			}
			tkTry = Time.unscaledTime + 5f;
			try
			{
				tkBtn = Resources.FindObjectsOfTypeAll<Sprite>().FirstOrDefault((Sprite x) => x != null && x.name == "button_back_big");
			}
			catch
			{
			}
			return tkBtn;
		}

		private static void Active(Image bg, TextMeshProUGUI tx, bool on)
		{
			if (!(bg == null))
			{
				BtnFade btnFade = bg.GetComponent<BtnFade>();
				if (btnFade == null)
				{
					btnFade = bg.gameObject.AddComponent<BtnFade>();
					btnFade.bg = bg;
					btnFade.tx = tx;
					btnFade.v = ((!on) ? 0f : 1f);
					btnFade.target = btnFade.v;
					btnFade.Apply();
				}
				btnFade.target = ((!on) ? 0f : 1f);
				btnFade.dim = false;
			}
		}

		private static Sprite White()
		{
			if (white == null)
			{
				white = Sprite.Create(Solid(), new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f));
			}
			return white;
		}

		internal static RectTransform Rt(GameObject go, Transform parent, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
		{
			RectTransform rectTransform = go.GetComponent<RectTransform>() ?? go.AddComponent<RectTransform>();
			rectTransform.SetParent(parent, false);
			rectTransform.anchorMin = aMin;
			rectTransform.anchorMax = aMax;
			rectTransform.offsetMin = oMin;
			rectTransform.offsetMax = oMax;
			return rectTransform;
		}

		internal static Image Img(string n, Transform parent, Color c)
		{
			GameObject gameObject = new GameObject(n);
			Rt(gameObject, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
			Image image = gameObject.AddComponent<Image>();
			image.sprite = White();
			image.color = c;
			return image;
		}

		internal static TextMeshProUGUI Txt(string n, Transform parent, string text, float size, Color c, TextAlignmentOptions al, bool bold)
		{
			GameObject gameObject = new GameObject(n);
			Rt(gameObject, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
			TextMeshProUGUI textMeshProUGUI = gameObject.AddComponent<TextMeshProUGUI>();
			TMP_FontAsset tMP_FontAsset = Bender();
			if (tMP_FontAsset != null)
			{
				textMeshProUGUI.font = tMP_FontAsset;
			}
			textMeshProUGUI.text = text;
			textMeshProUGUI.fontSize = size;
			textMeshProUGUI.color = c;
			textMeshProUGUI.alignment = al;
			textMeshProUGUI.raycastTarget = false;
			textMeshProUGUI.enableWordWrapping = false;
			textMeshProUGUI.overflowMode = TextOverflowModes.Ellipsis;
			if (bold)
			{
				textMeshProUGUI.fontStyle = FontStyles.Bold;
			}
			textMeshProUGUI.richText = true;
			return textMeshProUGUI;
		}

		private void EnsureCanvas()
		{
			if (!(canvasGo != null))
			{
				canvasGo = new GameObject("HideoutPosters_UI");
				UnityEngine.Object.DontDestroyOnLoad(canvasGo);
				Canvas canvas = canvasGo.AddComponent<Canvas>();
				canvas.renderMode = RenderMode.ScreenSpaceOverlay;
				canvas.sortingOrder = 32000;
				CanvasScaler canvasScaler = canvasGo.AddComponent<CanvasScaler>();
				canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
				canvasScaler.referenceResolution = new Vector2(1920f, 1080f);
				canvasScaler.matchWidthOrHeight = 0.5f;
				canvasGo.AddComponent<GraphicRaycaster>();
				GameObject gameObject = new GameObject("Hud");
				Rt(gameObject, canvasGo.transform, new Vector2(0f, 0.13f), new Vector2(1f, 0.2f), Vector2.zero, Vector2.zero);
				hudShadow = Txt("Shadow", gameObject.transform, string.Empty, 22f, Color.black, TextAlignmentOptions.Center, false);
				((RectTransform)hudShadow.transform).offsetMin = new Vector2(2f, -2f);
				((RectTransform)hudShadow.transform).offsetMax = new Vector2(2f, -2f);
				hudText = Txt("Text", gameObject.transform, string.Empty, 22f, new Color(0.85f, 0.84f, 0.79f), TextAlignmentOptions.Center, false);
				hudText.enableWordWrapping = true;
				hudShadow.enableWordWrapping = true;
			}
		}

		internal static bool IsPlaced(string file)
		{
			foreach (Placed p in placed)
			{
				if (p != null && string.Equals(p.File, file, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		private static Texture2D Thumb(string file)
		{
			if (thumbs.TryGetValue(file, out var value) && value != null)
			{
				return value;
			}
			bool hadBig = PostersPlugin.IsLoaded(file);
			Texture2D texture2D = PostersPlugin.LoadImage(file);
			if (texture2D == null)
			{
				return null;
			}
			float num = Mathf.Min(1f, 320f / (float)Mathf.Max(texture2D.width, texture2D.height));
			int num2 = Mathf.Max(1, (int)((float)texture2D.width * num));
			int num3 = Mathf.Max(1, (int)((float)texture2D.height * num));
			Color32[] array = new Color32[num2 * num3];
			bool flag = PostersPlugin.IsSticker(file);
			for (int i = 0; i < num3; i++)
			{
				for (int j = 0; j < num2; j++)
				{
					Color color = texture2D.GetPixelBilinear(((float)j + 0.5f) / (float)num2, ((float)i + 0.5f) / (float)num3);
					if (flag)
					{
						color = Color.Lerp(Card, color, color.a);
					}
					color.a = 1f;
					ref Color32 reference = ref array[i * num2 + j];
					reference = color;
				}
			}
			value = new Texture2D(num2, num3, TextureFormat.RGBA32, false);
			value.SetPixels32(array);
			value.Apply(false, true);
			value.hideFlags = HideFlags.DontUnloadUnusedAsset;
			thumbs[file] = value;
			if (!hadBig)
			{
				PostersPlugin.Release(file);
			}
			return value;
		}

		private static void LoadFavs()
		{
			if (favLoaded)
			{
				return;
			}
			favLoaded = true;
			try
			{
				if (!File.Exists(FavFile))
				{
					return;
				}
				string[] array = File.ReadAllLines(FavFile);
				foreach (string text in array)
				{
					if (text.Trim().Length > 0)
					{
						favs.Add(text.Trim());
					}
				}
			}
			catch
			{
			}
		}

		private static void SaveFavs()
		{
			try
			{
				File.WriteAllLines(FavFile, favs.ToArray());
			}
			catch
			{
			}
		}

		private static bool IsFav(string f)
		{
			LoadFavs();
			return favs.Contains(PostersPlugin.Rel(f));
		}

		private static void ToggleFav(string f)
		{
			LoadFavs();
			string item = PostersPlugin.Rel(f);
			if (!favs.Remove(item))
			{
				favs.Add(item);
			}
			SaveFavs();
		}

		private List<string> Categories()
		{
			List<string> list = new List<string>();
			list.Add(null);
			List<string> list2 = list;
			foreach (string item in PostersPlugin.Files.Select(PostersPlugin.Category).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy((string c) => c, StringComparer.OrdinalIgnoreCase))
			{
				list2.Add(item);
			}
			return list2;
		}

		private static void LoadRecent()
		{
			if (recentLoaded)
			{
				return;
			}
			recentLoaded = true;
			try
			{
				if (!File.Exists(RecentFile))
				{
					return;
				}
				string[] array = File.ReadAllLines(RecentFile);
				foreach (string text in array)
				{
					string[] array2 = text.Split('|');
					if (array2.Length == 2 && long.TryParse(array2[1], out var result))
					{
						recent[array2[0]] = result;
					}
				}
			}
			catch
			{
			}
		}

		private static void Touch(string file)
		{
			LoadRecent();
			recent[Path.GetFileName(file)] = DateTime.Now.Ticks;
			try
			{
				File.WriteAllLines(RecentFile, recent.Select((KeyValuePair<string, long> kv) => kv.Key + "|" + kv.Value).ToArray());
			}
			catch
			{
			}
		}

		private static string Fmt(Texture2D t)
		{
			if (t == null)
			{
				return "?";
			}
			float num = (float)t.width / (float)t.height;
			string result;
			if (num > 1.08f)
			{
				result = "LANDSCAPE";
			}
			else
			{
				result = ((!(num < 0.92f)) ? "SQUARE" : "PORTRAIT");
			}
			return result;
		}

		private static Image Frame(string n, Transform parent, Color fill, Color border, float bw)
		{
			Image image = Img(n, parent, border);
			Image image2 = Img("Fill", image.transform, fill);
			image2.raycastTarget = false;
			((RectTransform)image2.transform).offsetMin = new Vector2(bw, bw);
			((RectTransform)image2.transform).offsetMax = new Vector2(0f - bw, 0f - bw);
			return image;
		}

		private static RectTransform Place(Component c, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
		{
			RectTransform rectTransform = (RectTransform)c.transform;
			rectTransform.anchorMin = aMin;
			rectTransform.anchorMax = aMax;
			rectTransform.offsetMin = oMin;
			rectTransform.offsetMax = oMax;
			return rectTransform;
		}

		private Button TextButton(string n, Transform parent, string label, float size, Action onClick, out Image bg, out TextMeshProUGUI tx)
		{
			bg = Img(n, parent, new Color(0.16f, 0.165f, 0.17f));
			Button button = bg.gameObject.AddComponent<Button>();
			ColorBlock colors = button.colors;
			colors.highlightedColor = Color.white;
			colors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
			button.colors = colors;
			button.onClick.AddListener(() =>
			{
				onClick();
			});
			tx = Txt("Label", bg.transform, label, size, TextC, TextAlignmentOptions.Center, true);
			if (n != "Star" && n != "Close")
			{
				Active(bg, tx, false);
				Image b0 = bg;
				TextMeshProUGUI t0 = tx;
				CardHover cardHover = bg.gameObject.AddComponent<CardHover>();
				cardHover.enter = () =>
				{
					Active(b0, t0, true);
				};
				cardHover.exit = () =>
				{
					RestoreBtn(b0, t0);
				};
			}
			return button;
		}

		private void RestoreBtn(Image b, TextMeshProUGUI t)
		{
			bool flag = b != null && btnOn.TryGetValue(b, out var value) && value();
			Active(b, t, flag);
			if (b == plImg && selected != null && PostersPlugin.IsLocked(selected))
			{
				BtnFade component = b.GetComponent<BtnFade>();
				if (component != null)
				{
					component.dim = true;
					component.Apply();
				}
			}
		}

		private bool BuildPickerUI()
		{
			EnsureCanvas();
			LoadRecent();
			if (EventSystem.current == null)
			{
				GameObject gameObject = new GameObject("HideoutPosters_EventSystem");
				gameObject.AddComponent<EventSystem>();
				gameObject.AddComponent<StandaloneInputModule>();
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			if (pickerGo != null)
			{
				UnityEngine.Object.Destroy(pickerGo);
			}
			List<string> files = PostersPlugin.Files;
			if (selected == null || !files.Contains(selected))
			{
				selected = ((files.Count <= 0) ? null : files[0]);
			}
			pickerGo = new GameObject("Picker");
			Rt(pickerGo, canvasGo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
			Image image = Img("Back", pickerGo.transform, new Color(0f, 0f, 0f, 0.55f));
			Button button = image.gameObject.AddComponent<Button>();
			button.transition = Selectable.Transition.None;
			button.onClick.AddListener(() =>
			{
				ClosePicker();
			});
			Image image2 = Frame("Window", pickerGo.transform, Panel, Line, 1f);
			RectTransform rectTransform = (RectTransform)image2.transform;
			Vector2 anchorMin = (rectTransform.anchorMax = new Vector2(0.5f, 0.5f));
			rectTransform.anchorMin = anchorMin;
			rectTransform.sizeDelta = new Vector2(1380f, 820f);
			rectTransform.anchoredPosition = Vector2.zero;
			image2.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;
			Image image3 = Img("Head", image2.transform, new Color(0.065f, 0.068f, 0.072f));
			Place(image3, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, -64f), new Vector2(-1f, -1f));
			Image image4 = Img("Stripe", image3.transform, Gold);
			Place(image4, new Vector2(0f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 2f));
			image4.raycastTarget = false;
			TextMeshProUGUI c = Txt("Title", image3.transform, "HIDEOUT POSTERS", 27f, Gold, TextAlignmentOptions.Left, true);
			Place(c, Vector2.zero, new Vector2(0f, 1f), new Vector2(20f, 0f), new Vector2(285f, 0f));
			TextButton("TabAll", image3.transform, "ALL", 16f, () =>
			{
				tab = 0;
				RefreshGrid();
			}, out tabAllBg, out tabAllTx);
			Place(tabAllBg, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(292f, 12f), new Vector2(372f, -12f));
			TextButton("TabFav", image3.transform, "★ FAVORITES", 16f, () =>
			{
				tab = 2;
				RefreshGrid();
			}, out tabFavBg, out tabFavTx);
			Place(tabFavBg, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(378f, 12f), new Vector2(528f, -12f));
			TextButton("TabWall", image3.transform, "ON THE WALL", 16f, () =>
			{
				tab = 1;
				RefreshGrid();
			}, out tabWallBg, out tabWallTx);
			Place(tabWallBg, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(534f, 12f), new Vector2(684f, -12f));
			TextButton("Folder", image3.transform, string.Empty, 15f, () =>
			{
				List<string> list = Categories();
				int num = list.IndexOf(category);
				category = list[(num + 1) % list.Count];
				RefreshGrid();
			}, out var bg, out folderTx);
			Place(bg, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-668f, 12f), new Vector2(-478f, -12f));
			Image image5 = Frame("Search", image3.transform, new Color(0.04f, 0.04f, 0.045f), Line, 1f);
			Place(image5, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-470f, 12f), new Vector2(-282f, -12f));
			GameObject gameObject2 = new GameObject("TextArea");
			Rt(gameObject2, image5.transform, Vector2.zero, Vector2.one, new Vector2(12f, 2f), new Vector2(-10f, -2f));
			gameObject2.AddComponent<RectMask2D>();
			TextMeshProUGUI textMeshProUGUI = Txt("Placeholder", gameObject2.transform, "Search...", 18f, Dim, TextAlignmentOptions.Left, false);
			textMeshProUGUI.fontStyle = FontStyles.Italic;
			TextMeshProUGUI textMeshProUGUI2 = Txt("Text", gameObject2.transform, string.Empty, 18f, TextC, TextAlignmentOptions.Left, false);
			search = image5.gameObject.AddComponent<TMP_InputField>();
			search.textViewport = (RectTransform)gameObject2.transform;
			search.textComponent = textMeshProUGUI2;
			search.placeholder = textMeshProUGUI;
			search.fontAsset = textMeshProUGUI2.font;
			search.pointSize = 18f;
			search.text = query;
			search.onValueChanged.AddListener((string v) =>
			{
				query = v ?? string.Empty;
				RefreshGrid();
			});
			TextButton("Sort", image3.transform, string.Empty, 16f, () =>
			{
				sortMode = (sortMode + 1) % 3;
				RefreshGrid();
			}, out var bg2, out sortTx);
			Place(bg2, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-274f, 12f), new Vector2(-88f, -12f));
			TextButton("Close", image3.transform, "×", 26f, () =>
			{
				ClosePicker();
			}, out var bg3, out var tx);
			RectTransform rectTransform2 = (RectTransform)bg3.transform;
			anchorMin = (rectTransform2.anchorMax = new Vector2(1f, 0.5f));
			rectTransform2.anchorMin = anchorMin;
			rectTransform2.pivot = new Vector2(1f, 0.5f);
			rectTransform2.anchoredPosition = new Vector2(-18f, 0f);
			rectTransform2.sizeDelta = new Vector2(34f, 34f);
			bg3.color = new Color(0.02f, 0.02f, 0.022f, 1f);
			tx.fontStyle = FontStyles.Normal;
			tx.color = new Color(0.86f, 0.85f, 0.8f);
			Place(tx, Vector2.zero, Vector2.one, new Vector2(0f, 2f), Vector2.zero);
			Image xb0 = bg3;
			TextMeshProUGUI xt0 = tx;
			CardHover cardHover = bg3.gameObject.AddComponent<CardHover>();
			cardHover.enter = () =>
			{
				xb0.color = new Color(0.22f, 0.22f, 0.23f);
				xt0.color = Color.white;
			};
			cardHover.exit = () =>
			{
				xb0.color = new Color(0.02f, 0.02f, 0.022f, 1f);
				xt0.color = new Color(0.86f, 0.85f, 0.8f);
			};
			GameObject gameObject3 = new GameObject("Scroll");
			Rt(gameObject3, image2.transform, Vector2.zero, Vector2.one, new Vector2(16f, 70f), new Vector2(-400f, -78f));
			ScrollRect scrollRect = gameObject3.AddComponent<ScrollRect>();
			scrollRect.horizontal = false;
			scrollRect.scrollSensitivity = 50f;
			scrollRect.movementType = ScrollRect.MovementType.Clamped;
			Image image6 = Img("Viewport", gameObject3.transform, new Color(0f, 0f, 0f, 0.01f));
			image6.gameObject.AddComponent<RectMask2D>();
			((RectTransform)image6.transform).offsetMax = new Vector2(-18f, 0f);
			GameObject gameObject4 = new GameObject("Content");
			RectTransform rectTransform3 = Rt(gameObject4, image6.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
			rectTransform3.pivot = new Vector2(0.5f, 1f);
			GridLayoutGroup gridLayoutGroup = gameObject4.AddComponent<GridLayoutGroup>();
			gridLayoutGroup.cellSize = new Vector2(176f, 222f);
			gridLayoutGroup.spacing = new Vector2(12f, 12f);
			gridLayoutGroup.childAlignment = TextAnchor.UpperLeft;
			gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
			gridLayoutGroup.constraintCount = 5;
			gridLayoutGroup.padding = new RectOffset(6, 6, 6, 6);
			gameObject4.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
			scrollRect.viewport = (RectTransform)image6.transform;
			scrollRect.content = rectTransform3;
			gridScroll = scrollRect;
			// 0.7.6 : barre de defilement a attraper a la souris
			Image sbBg = Img("Scrollbar", gameObject3.transform, new Color(0.04f, 0.04f, 0.045f, 1f));
			Place(sbBg, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-12f, 0f), Vector2.zero);
			GameObject sbArea = new GameObject("Sliding Area");
			Rt(sbArea, sbBg.transform, Vector2.zero, Vector2.one, new Vector2(1f, 1f), new Vector2(-1f, -1f));
			Image sbHandle = Img("Handle", sbArea.transform, new Color(0.55f, 0.545f, 0.51f, 1f));
			Scrollbar sb = sbBg.gameObject.AddComponent<Scrollbar>();
			sb.handleRect = (RectTransform)sbHandle.transform;
			sb.targetGraphic = sbHandle;
			sb.direction = Scrollbar.Direction.BottomToTop;
			ColorBlock sbc = sb.colors;
			sbc.normalColor = new Color(0.55f, 0.545f, 0.51f, 1f);
			sbc.highlightedColor = Gold;
			sbc.pressedColor = Gold;
			sbc.selectedColor = new Color(0.55f, 0.545f, 0.51f, 1f);
			sb.colors = sbc;
			scrollRect.verticalScrollbar = sb;
			scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
			gridContent = gameObject4.transform;
			countTx = Txt("Count", image2.transform, string.Empty, 16f, Dim, TextAlignmentOptions.Left, false);
			Place(countTx, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(22f, 38f), new Vector2(-580f, 64f));
			TextButton("HideLocked", image2.transform, string.Empty, 14f, () =>
			{
				hideLocked = !hideLocked;
				RefreshGrid();
			}, out lockBg, out lockTx);
			Place(lockBg, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-570f, 38f), new Vector2(-404f, 64f));
			TextMeshProUGUI c2 = Txt("Help", image2.transform, string.Concat("Click: select  ·  Double-click / PLACE: hang it  ·  [Esc] / [", kMode.Value, "] close"), 16f, Dim, TextAlignmentOptions.Left, false);
			Place(c2, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(22f, 10f), new Vector2(-400f, 36f));
			Image image7 = Frame("Preview", image2.transform, new Color(0.07f, 0.075f, 0.08f), Line, 1f);
			Place(image7, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-384f, 16f), new Vector2(-16f, -78f));
			GameObject gameObject5 = new GameObject("Pic");
			Rt(gameObject5, image7.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(16f, -356f), new Vector2(-16f, -16f));
			GameObject gameObject6 = new GameObject("Img");
			Rt(gameObject6, gameObject5.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
			pvImg = gameObject6.AddComponent<RawImage>();
			pvImg.raycastTarget = false;
			pvFit = gameObject6.AddComponent<AspectRatioFitter>();
			pvFit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
			pvName = Txt("Name", image7.transform, string.Empty, 24f, Gold, TextAlignmentOptions.Left, true);
			Place(pvName, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(18f, -398f), new Vector2(-18f, -364f));
			pvInfo = Txt("Info", image7.transform, string.Empty, 16f, Dim, TextAlignmentOptions.TopLeft, false);
			Place(pvInfo, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(18f, -462f), new Vector2(-18f, -402f));
			pvInfo.enableWordWrapping = true;
			pvSize = Txt("SizeLbl", image7.transform, string.Empty, 17f, TextC, TextAlignmentOptions.Left, true);
			Place(pvSize, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(18f, -494f), new Vector2(-18f, -468f));
			pvSlider = MakeSlider(image7.transform);
			Place(pvSlider, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(18f, -520f), new Vector2(-18f, -500f));
			pvSlider.onValueChanged.AddListener((float v) =>
			{
				if (!sliderLock && selected != null)
				{
					PostersPlugin.NudgeSize(selected, v - PostersPlugin.SizeOf(selected));
					pvSize.text = "SIZE  x" + PostersPlugin.SizeOf(selected).ToString("0.00");
				}
			});
			TextButton("FavBtn", image7.transform, string.Empty, 16f, () =>
			{
				if (selected != null)
				{
					ToggleFav(selected);
					RefreshGrid();
				}
			}, out var bg4, out favTx);
			Place(bg4, new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(18f, -572f), new Vector2(-4f, -536f));
			TextButton("RenameBtn", image7.transform, "RENAME", 16f, () =>
			{
				StartRename();
			}, out var bg5, out var _d1);
			Place(bg5, new Vector2(0.5f, 1f), new Vector2(1f, 1f), new Vector2(4f, -572f), new Vector2(-18f, -536f));
			Image image8 = Frame("RenameBox", image7.transform, new Color(0.04f, 0.04f, 0.045f), Gold, 1f);
			Place(image8, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(18f, -398f), new Vector2(-18f, -364f));
			renameRow = image8.gameObject;
			GameObject gameObject7 = new GameObject("TextArea");
			Rt(gameObject7, image8.transform, Vector2.zero, Vector2.one, new Vector2(10f, 2f), new Vector2(-10f, -2f));
			gameObject7.AddComponent<RectMask2D>();
			TextMeshProUGUI placeholder = Txt("Placeholder", gameObject7.transform, "New name + Enter", 18f, Dim, TextAlignmentOptions.Left, false);
			TextMeshProUGUI textMeshProUGUI3 = Txt("Text", gameObject7.transform, string.Empty, 18f, TextC, TextAlignmentOptions.Left, false);
			renameField = image8.gameObject.AddComponent<TMP_InputField>();
			renameField.textViewport = (RectTransform)gameObject7.transform;
			renameField.textComponent = textMeshProUGUI3;
			renameField.placeholder = placeholder;
			renameField.fontAsset = textMeshProUGUI3.font;
			renameField.pointSize = 18f;
			renameField.onSubmit.AddListener((string v) =>
			{
				ApplyRename(v);
			});
			renameRow.SetActive(false);
			TextButton("Reload", image7.transform, "↻ RELOAD", 16f, () =>
			{
				DoReload();
			}, out var bg6, out var _d2);
			Place(bg6, new Vector2(0f, 0f), new Vector2(0.5f, 0f), new Vector2(18f, 82f), new Vector2(-4f, 118f));
			TextButton("OpenFolder", image7.transform, "OPEN FOLDER", 16f, () =>
			{
				try
				{
					Process.Start("explorer.exe", "\"" + PostersPlugin.FolderPath + "\"");
				}
				catch (Exception ex)
				{
					PostersPlugin.Log.LogWarning((object)("[pose] dossier : " + ex.Message));
				}
			}, out var bg7, out var _d3);
			Place(bg7, new Vector2(0.5f, 0f), new Vector2(1f, 0f), new Vector2(4f, 82f), new Vector2(-18f, 118f));
			TextButton("PlaceBtn", image7.transform, "PLACE", 24f, () =>
			{
				if (selected != null)
				{
					ChooseFile(selected);
				}
			}, out var bg8, out var tx5);
			Place(bg8, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(18f, 18f), new Vector2(-18f, 72f));
			Active(bg8, tx5, false);
			plTxt = tx5;
			plImg = bg8;
			btnOn.Clear();
			if (tabAllBg != null)
			{
				btnOn[tabAllBg] = () => tab == 0;
			}
			if (tabWallBg != null)
			{
				btnOn[tabWallBg] = () => tab == 1;
			}
			if (tabFavBg != null)
			{
				btnOn[tabFavBg] = () => tab == 2;
			}
			RefreshGrid();
			return true;
		}

		private Slider MakeSlider(Transform parent)
		{
			GameObject gameObject = new GameObject("Slider");
			Rt(gameObject, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
			Image c = Img("Bg", gameObject.transform, new Color(0.18f, 0.185f, 0.19f));
			Place(c, new Vector2(0f, 0.35f), new Vector2(1f, 0.65f), Vector2.zero, Vector2.zero);
			GameObject gameObject2 = new GameObject("FillArea");
			Rt(gameObject2, gameObject.transform, new Vector2(0f, 0.35f), new Vector2(1f, 0.65f), Vector2.zero, Vector2.zero);
			Image image = Img("Fill", gameObject2.transform, Gold);
			GameObject gameObject3 = new GameObject("HandleArea");
			Rt(gameObject3, gameObject.transform, Vector2.zero, Vector2.one, new Vector2(8f, 0f), new Vector2(-8f, 0f));
			Image image2 = Img("Handle", gameObject3.transform, new Color(0.9f, 0.89f, 0.84f));
			((RectTransform)image2.transform).sizeDelta = new Vector2(16f, 0f);
			Slider slider = gameObject.AddComponent<Slider>();
			slider.fillRect = (RectTransform)image.transform;
			slider.handleRect = (RectTransform)image2.transform;
			slider.targetGraphic = image2;
			slider.minValue = 0.25f;
			slider.maxValue = 4f;
			slider.direction = Slider.Direction.LeftToRight;
			return slider;
		}

		private void Select(string file)
		{
			selected = file;
			Texture2D texture2D = ((file == null) ? null : Thumb(file));
			if (pvImg != null)
			{
				pvImg.texture = texture2D;
				pvImg.enabled = texture2D != null;
				if (texture2D != null)
				{
					pvFit.aspectRatio = (float)texture2D.width / (float)texture2D.height;
				}
			}
			int iw = 0, ih = 0;
			if (file != null)
			{
				if (file.EndsWith(".gif", StringComparison.OrdinalIgnoreCase))
				{
					Texture2D tg = PostersPlugin.LoadImage(file);
					if (tg != null)
					{
						iw = tg.width;
						ih = tg.height;
					}
				}
				else
				{
					try
					{
						ImgSize(file, out iw, out ih);
					}
					catch
					{
					}
					if (iw <= 0 || ih <= 0)
					{
						bool had0 = PostersPlugin.IsLoaded(file);
						Texture2D tl = PostersPlugin.LoadImage(file);
						if (tl != null)
						{
							iw = tl.width;
							ih = tl.height;
						}
						if (!had0)
						{
							PostersPlugin.Release(file);
						}
					}
				}
			}
			int num = ((file != null) ? Enumerable.Count(placed, (Placed pp) => string.Equals(pp.File, file, StringComparison.OrdinalIgnoreCase)) : 0);
			if (pvName != null)
			{
				pvName.text = ((file == null) ? string.Empty : (((!PostersPlugin.IsLocked(file)) ? string.Empty : "[LOCKED] ") + Path.GetFileNameWithoutExtension(file)));
			}
			bool flag = file != null && PostersPlugin.IsLocked(file);
			if (plTxt != null)
			{
				plTxt.text = ((!flag) ? "PLACE" : "LOCKED");
			}
			Active(plImg, plTxt, false);
			if (plImg != null)
			{
				BtnFade component = plImg.GetComponent<BtnFade>();
				if (component != null)
				{
					component.dim = flag;
					component.Apply();
				}
			}
			if (pvInfo != null)
			{
				pvInfo.text = ((file != null) ? (FmtOf(file) + "   ·   " + ((iw <= 0) ? "?" : (iw + " x " + ih + " px")) + ((PostersPlugin.AnimOf(file) == null) ? string.Empty : ("   ·   GIF " + PostersPlugin.AnimOf(file).Frames.Length + " frames")) + "\nOn the wall: " + num + ((iw <= 0 || Mathf.Max(iw, ih) >= 800) ? string.Empty : "\n<color=#e6a05a>Small image: may look blurry when big</color>")) : string.Empty);
			}
			if (pvSize != null)
			{
				pvSize.text = ((file == null) ? string.Empty : ("SIZE  x" + PostersPlugin.SizeOf(file).ToString("0.00")));
			}
			if (favTx != null)
			{
				bool flag2 = file != null && IsFav(file);
				favTx.text = ((!flag2) ? "☆ FAVORITE" : "★ FAVORITE");
				favTx.color = ((!flag2) ? TextC : Gold);
			}
			if (renameRow != null && renameRow.activeSelf)
			{
				renameRow.SetActive(false);
			}
			if (pvSlider != null)
			{
				sliderLock = true;
				pvSlider.value = ((file == null) ? 1f : PostersPlugin.SizeOf(file));
				sliderLock = false;
			}
		}

		// 0.7.5 : big folders -> cards are made in small batches while scrolling, not all at once
		private void MoreCards(int n)
		{
			if (pendingCards == null || gridContent == null)
			{
				return;
			}
			int end = Mathf.Min(pendingCards.Count, pendingIdx + n);
			for (; pendingIdx < end; pendingIdx++)
			{
				MakeCard(pendingCards[pendingIdx], null);
			}
			if (pendingIdx >= pendingCards.Count)
			{
				pendingCards = null;
			}
		}

		private void FeedCards()
		{
			if (pendingCards == null || gridScroll == null || gridContent == null || !gridScroll.gameObject.activeInHierarchy)
			{
				return;
			}
			RectTransform content = gridScroll.content, view = gridScroll.viewport;
			if (content == null || view == null)
			{
				return;
			}
			float below = content.rect.height - view.rect.height - content.anchoredPosition.y;
			if (below < 700f)
			{
				MoreCards(20);
			}
		}

		// 0.7.5 : picture shape read from the file header (no full image load)
		private static string FmtOf(string file)
		{
			if (fmtCache.TryGetValue(file, out var v))
			{
				return v;
			}
			int w = 0, h = 0;
			try
			{
				ImgSize(file, out w, out h);
			}
			catch
			{
			}
			string r;
			if (w > 0 && h > 0)
			{
				float a = (float)w / (float)h;
				r = (a > 1.08f) ? "LANDSCAPE" : ((a < 0.92f) ? "PORTRAIT" : "SQUARE");
			}
			else
			{
				r = Fmt(PostersPlugin.LoadImage(file));
			}
			fmtCache[file] = r;
			return r;
		}

		private static void ImgSize(string file, out int w, out int h)
		{
			w = 0;
			h = 0;
			using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				byte[] b = new byte[Math.Min(65536L, fs.Length)];
				int n = fs.Read(b, 0, b.Length);
				if (n >= 24 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47)
				{
					w = (b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19];
					h = (b[20] << 24) | (b[21] << 16) | (b[22] << 8) | b[23];
					return;
				}
				if (n >= 10 && b[0] == (byte)'G' && b[1] == (byte)'I' && b[2] == (byte)'F')
				{
					w = b[6] | (b[7] << 8);
					h = b[8] | (b[9] << 8);
					return;
				}
				if (n >= 4 && b[0] == 0xFF && b[1] == 0xD8)
				{
					int i = 2;
					while (i + 9 < n)
					{
						if (b[i] != 0xFF)
						{
							i++;
							continue;
						}
						byte m = b[i + 1];
						if (m == 0xD8 || m == 0x01 || (m >= 0xD0 && m <= 0xD7))
						{
							i += 2;
							continue;
						}
						int len = (b[i + 2] << 8) | b[i + 3];
						if ((m >= 0xC0 && m <= 0xC3) || (m >= 0xC5 && m <= 0xC7) || (m >= 0xC9 && m <= 0xCB) || (m >= 0xCD && m <= 0xCF))
						{
							h = (b[i + 5] << 8) | b[i + 6];
							w = (b[i + 7] << 8) | b[i + 8];
							return;
						}
						i += 2 + len;
					}
				}
			}
		}

		private void RefreshGrid()
		{
			if (gridContent == null)
			{
				return;
			}
			for (int num = gridContent.childCount - 1; num >= 0; num--)
			{
				UnityEngine.Object.Destroy(gridContent.GetChild(num).gameObject);
			}
			cards.Clear();
			Active(tabAllBg, tabAllTx, tab == 0);
			Active(tabWallBg, tabWallTx, tab == 1);
			Active(tabFavBg, tabFavTx, tab == 2);
			if (category != null && !Categories().Contains(category))
			{
				category = null;
			}
			if (folderTx != null)
			{
				TextMeshProUGUI textMeshProUGUI = folderTx;
				string text;
				if (category == null)
				{
					text = "ALL";
				}
				else
				{
					text = ((category.Length != 0) ? category.ToUpperInvariant() : "MAIN");
				}
				textMeshProUGUI.text = "FOLDER: " + text;
			}
			if (sortTx != null)
			{
				TextMeshProUGUI textMeshProUGUI2 = sortTx;
				string text2;
				if (sortMode != 0)
				{
					text2 = ((sortMode != 1) ? "RECENT" : "FORMAT");
				}
				else
				{
					text2 = "NAME";
				}
				textMeshProUGUI2.text = "SORT: " + text2;
			}
			if (lockBg != null)
			{
				bool coll = PostersPlugin.Collection.Value && (tab == 0 || tab == 2);
				lockBg.gameObject.SetActive(coll);
				if (lockTx != null)
				{
					lockTx.text = hideLocked ? "LOCKED: HIDDEN" : "LOCKED: SHOWN";
				}
			}
			pendingCards = null;
			string q = (query ?? string.Empty).Trim();
			if (tab == 0 || tab == 2)
			{
				List<string> list = PostersPlugin.Files.Where((string f) => (tab != 2 || IsFav(f)) && (category == null || string.Equals(PostersPlugin.Category(f), category, StringComparison.OrdinalIgnoreCase)) && (q.Length == 0 || Path.GetFileNameWithoutExtension(f).IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) && (!hideLocked || !PostersPlugin.Collection.Value || !PostersPlugin.IsLocked(f))).ToList();
				if (sortMode == 1)
				{
					list = list.OrderBy((string f) => FmtOf(f)).ThenBy(Path.GetFileNameWithoutExtension, StringComparer.OrdinalIgnoreCase).ToList();
				}
				else if (sortMode == 2)
				{
					list = list.OrderByDescending((string f) => (!recent.TryGetValue(Path.GetFileName(f), out var value)) ? 0 : value).ThenBy(Path.GetFileNameWithoutExtension, StringComparer.OrdinalIgnoreCase).ToList();
				}
				int had = keepCards;
				keepCards = 0;
				pendingCards = list;
				pendingIdx = 0;
				MoreCards(Mathf.Max(40, had));
				if (gridScroll != null && had == 0)
				{
					gridScroll.verticalNormalizedPosition = 1f;
				}
				if (countTx != null)
				{
					countTx.text = ((tab != 2 || list.Count != 0) ? (list.Count + " / " + PostersPlugin.Files.Count + " poster(s)" + ((!PostersPlugin.Collection.Value) ? string.Empty : ("   ·   collection: " + PostersPlugin.UnlockedCount + " / " + PostersPlugin.Files.Count + " unlocked"))) : "No favorite yet: click ☆ on a poster") + "    ·    <color=#c7c4b5>P</color> = portrait   <color=#c7c4b5>L</color> = landscape   <color=#c7c4b5>S</color> = square";
				}
			}
			else
			{
				List<Placed> list2 = placed.Where((Placed pp) => q.Length == 0 || Path.GetFileNameWithoutExtension(pp.File).IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
				Camera cam = Camera.main;
				if (cam != null)
				{
					list2 = list2.OrderBy((Placed pp) => Vector3.Distance(cam.transform.position, pp.Pos)).ToList();
				}
				foreach (Placed item2 in list2)
				{
					MakeCard(item2.File, item2);
				}
				if (countTx != null)
				{
					countTx.text = list2.Count + " free poster(s) on your walls";
				}
			}
			Select(selected);
		}

		private IEnumerator ThumbQueue()
		{
			thumbRun = true;
			while (thumbQ.Count > 0)
			{
				KeyValuePair<Image, KeyValuePair2> it = thumbQ[0];
				thumbQ.RemoveAt(0);
				if (!(it.Key == null) && !(it.Value.pic == null))
				{
					try
					{
						FillCard(it.Key, it.Value.pic, it.Value.file);
					}
					catch (Exception ex)
					{
						PostersPlugin.Log.LogWarning((object)("[menu] " + ex.Message));
					}
					yield return null;
				}
			}
			thumbRun = false;
		}

		private void FillCard(Image card, Transform pic, string file)
		{
			Texture2D texture2D = Thumb(file);
			if (texture2D != null)
			{
				GameObject gameObject = new GameObject("Img");
				Rt(gameObject, pic, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
				gameObject.transform.SetAsFirstSibling();
				RawImage rawImage = gameObject.AddComponent<RawImage>();
				rawImage.texture = texture2D;
				rawImage.raycastTarget = false;
				AspectRatioFitter aspectRatioFitter = gameObject.AddComponent<AspectRatioFitter>();
				aspectRatioFitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
				aspectRatioFitter.aspectRatio = (float)texture2D.width / (float)texture2D.height;
			}
			string text = FmtOf(file);
			Transform parent = card.transform;
			string text2 = ((!PostersPlugin.IsSticker(file)) ? string.Empty : "STICKER ");
			string text3 = ((!file.EndsWith(".gif", StringComparison.OrdinalIgnoreCase)) ? string.Empty : "GIF ");
			string text4;
			if (text == "LANDSCAPE")
			{
				text4 = "L";
			}
			else
			{
				text4 = ((!(text == "PORTRAIT")) ? "S" : "P");
			}
			TextMeshProUGUI c = Txt("Fmt", parent, text2 + text3 + text4, 16f, Gold, TextAlignmentOptions.TopRight, true);
			Place(c, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-150f, -26f), new Vector2(-6f, -4f));
		}

		private void MakeCard(string file, Placed onWall)
		{
			Image card = Frame("Card", gridContent, Card, Line, 1f);
			Button button = card.gameObject.AddComponent<Button>();
			button.transition = Selectable.Transition.None;
			CardHover cardHover = card.gameObject.AddComponent<CardHover>();
			cardHover.enter = () =>
			{
				card.color = Gold;
			};
			cardHover.exit = () =>
			{
				card.color = ((!(file == selected)) ? Line : new Color(0.55f, 0.545f, 0.51f));
			};
			cards[card] = file;
			if (file == selected)
			{
				card.color = new Color(0.55f, 0.545f, 0.51f);
			}
			button.onClick.AddListener(() =>
			{
				bool flag = lastClickFile == file && Time.unscaledTime - lastClick < 0.35f;
				lastClick = Time.unscaledTime;
				lastClickFile = file;
				Select(file);
				foreach (KeyValuePair<Image, string> card2 in cards)
				{
					if (card2.Key != null)
					{
						card2.Key.color = ((!(card2.Value == file)) ? Line : Gold);
					}
				}
				if (flag && onWall == null)
				{
					ChooseFile(file);
				}
			});
			GameObject gameObject = new GameObject("Pic");
			Rt(gameObject, card.transform, Vector2.zero, Vector2.one, new Vector2(10f, 46f), new Vector2(-10f, -10f));
			if (thumbs.TryGetValue(file, out var value) && value != null)
			{
				FillCard(card, gameObject.transform, file);
			}
			else
			{
				thumbQ.Add(new KeyValuePair<Image, KeyValuePair2>(card, new KeyValuePair2
				{
					pic = gameObject.transform,
					file = file
				}));
				if (!thumbRun)
				{
					StartCoroutine(ThumbQueue());
				}
			}
			if (onWall == null && PostersPlugin.IsLocked(file))
			{
				Image image = Img("Locked", gameObject.transform, new Color(0.02f, 0.02f, 0.025f, 0.82f));
				Place(image, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
				image.raycastTarget = false;
				TextMeshProUGUI c = Txt("LockTx", image.transform, "LOCKED", 20f, Dim, TextAlignmentOptions.Center, true);
				Place(c, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
			}
			Image image2 = Img("Strip", card.transform, new Color(0.06f, 0.065f, 0.07f));
			Place(image2, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-1f, 38f));
			image2.raycastTarget = false;
			TextMeshProUGUI c2 = Txt("Name", image2.transform, Path.GetFileNameWithoutExtension(file), 17f, TextC, TextAlignmentOptions.Center, true);
			Place(c2, Vector2.zero, Vector2.one, new Vector2(6f, 0f), new Vector2(-6f, 0f));
			if (onWall == null)
			{
				TextButton("Star", card.transform, (!IsFav(file)) ? "☆" : "★", 20f, () =>
				{
					ToggleFav(file);
					keepCards = cards.Count;
					RefreshGrid();
				}, out var bg, out var tx);
				Place(bg, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(4f, -32f), new Vector2(32f, -4f));
				bg.color = new Color(0f, 0f, 0f, 0.45f);
				tx.color = ((!IsFav(file)) ? Dim : Gold);
			}
			if (onWall == null)
			{
				return;
			}
			Camera main = Camera.main;
			float num = ((!(main != null)) ? 0f : Vector3.Distance(main.transform.position, onWall.Pos));
			TextMeshProUGUI c3 = Txt("Dist", card.transform, num.ToString("0") + " m", 15f, Gold, TextAlignmentOptions.TopLeft, true);
			Place(c3, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(6f, -26f), new Vector2(80f, -4f));
			TextButton("Remove", card.transform, "TAKE DOWN", 15f, () =>
			{
				if (onWall.Go != null)
				{
					UnityEngine.Object.Destroy(onWall.Go);
				}
				placed.Remove(onWall);
				Save();
				Note("poster taken down: " + Path.GetFileNameWithoutExtension(onWall.File));
				RefreshGrid();
			}, out var bg2, out var _d4);
			Place(bg2, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(10f, 46f), new Vector2(-10f, 76f));
			bg2.color = new Color(0.45f, 0.12f, 0.1f);
		}

		private void StartRename()
		{
			if (selected != null && !(renameRow == null))
			{
				renameRow.SetActive(true);
				renameField.text = Path.GetFileNameWithoutExtension(selected);
				renameField.ActivateInputField();
				renameField.Select();
			}
		}

		private void ApplyRename(string v)
		{
			if (selected == null)
			{
				return;
			}
			renameRow.SetActive(false);
			string text = new string((from ch in (v ?? string.Empty).Trim()
				where Array.IndexOf(Path.GetInvalidFileNameChars(), ch) < 0
				select ch).ToArray()).Trim();
			if (text.Length == 0 || text == Path.GetFileNameWithoutExtension(selected))
			{
				return;
			}
			string text2 = Path.Combine(Path.GetDirectoryName(selected), text + Path.GetExtension(selected));
			if (File.Exists(text2))
			{
				Note("a poster is already called " + text);
				return;
			}
			try
			{
				string text3 = selected;
				File.Move(text3, text2);
				foreach (Placed item in placed)
				{
					if (string.Equals(item.File, text3, StringComparison.OrdinalIgnoreCase))
					{
						item.File = text2;
					}
				}
				Save();
				PostersPlugin.MoveUnlock(text3, text2);
				LoadFavs();
				if (favs.Remove(PostersPlugin.Rel(text3)))
				{
					favs.Add(PostersPlugin.Rel(text2));
					SaveFavs();
				}
				LoadRecent();
				if (recent.TryGetValue(Path.GetFileName(text3), out var value))
				{
					recent.Remove(Path.GetFileName(text3));
					recent[Path.GetFileName(text2)] = value;
				}
				if (thumbs.TryGetValue(text3, out var value2))
				{
					thumbs.Remove(text3);
					thumbs[text2] = value2;
				}
				PostersPlugin.BuildMap();
				PostersPlugin.CopySize(text3, text2);
				selected = text2;
				RefreshGrid();
				Note("renamed to " + text + " (restart the server to update it at Ragman)");
			}
			catch (Exception ex)
			{
				Note("rename failed: " + ex.Message);
			}
		}

		private void DoReload()
		{
			int count = PostersPlugin.Files.Count;
			try
			{
				PostersPlugin.BuildMap();
			}
			catch (Exception ex)
			{
				PostersPlugin.Log.LogWarning((object)("[pose] reload : " + ex.Message));
			}
			int count2 = PostersPlugin.Files.Count;
			RefreshGrid();
			if (countTx != null)
			{
				countTx.text = count2 + " poster(s) found (" + ((count2 - count < 0) ? string.Empty : "+") + (count2 - count) + ")  ·  restart the server to sell new ones at Ragman";
			}
		}

		private void ChooseFile(string file)
		{
			List<string> files = PostersPlugin.Files;
			int num = files.IndexOf(file);
			if (num >= 0)
			{
				if (PostersPlugin.IsLocked(file))
				{
					Toast("LOCKED: find this poster in a raid and tear it down", 3f);
					return;
				}
				Touch(file);
				Choose(num);
			}
		}

		private void Choose(int i)
		{
			idx = i;
			ClosePicker();
			Start2();
		}

		internal static Font GameFont()
		{
			if (fontSearched)
			{
				return gameFont;
			}
			fontSearched = true;
			try
			{
				Font[] array = Resources.FindObjectsOfTypeAll<Font>();
				foreach (Font font in array)
				{
					if (font != null && font.name.IndexOf("bender", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						gameFont = font;
						if (font.name.IndexOf("bold", StringComparison.OrdinalIgnoreCase) < 0)
						{
							break;
						}
					}
				}
				if (gameFont == null)
				{
					TMP_FontAsset[] array2 = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
					foreach (TMP_FontAsset tMP_FontAsset in array2)
					{
						if (tMP_FontAsset != null && tMP_FontAsset.name.IndexOf("bender", StringComparison.OrdinalIgnoreCase) >= 0 && tMP_FontAsset.sourceFontFile != null)
						{
							gameFont = tMP_FontAsset.sourceFontFile;
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				PostersPlugin.Log.LogWarning((object)("[pose] police : " + ex.Message));
			}
			return gameFont;
		}

		private static GUIStyle Styled(GUIStyle st)
		{
			Font font = GameFont();
			if (font != null)
			{
				st.font = font;
			}
			return st;
		}

		private static Texture2D Solid()
		{
			if (solid == null)
			{
				solid = new Texture2D(1, 1);
				solid.SetPixel(0, 0, Color.white);
				solid.Apply();
				solid.hideFlags = HideFlags.DontUnloadUnusedAsset;
			}
			return solid;
		}

		private static void Box(Rect r, Color c)
		{
			Color color = GUI.color;
			GUI.color = c;
			GUI.DrawTexture(r, Solid());
			GUI.color = color;
		}

		private void DrawPicker()
		{
			List<string> files = PostersPlugin.Files;
			float num = Mathf.Min((float)Screen.width - 80f, 1100f);
			float num2 = Mathf.Min((float)Screen.height - 120f, 760f);
			Rect r = new Rect(((float)Screen.width - num) / 2f, ((float)Screen.height - num2) / 2f, num, num2);
			Box(new Rect(r.x - 2f, r.y - 2f, r.width + 4f, r.height + 4f), new Color(0.3f, 0.3f, 0.3f, 0.9f));
			Box(r, new Color(0.04f, 0.045f, 0.05f, 0.97f));
			GUIStyle gUIStyle = new GUIStyle(GUI.skin.label);
			gUIStyle.fontSize = 26;
			gUIStyle.fontStyle = FontStyle.Bold;
			gUIStyle.alignment = TextAnchor.MiddleLeft;
			GUIStyle gUIStyle2 = Styled(gUIStyle);
			gUIStyle2.normal.textColor = new Color(0.78f, 0.77f, 0.71f);
			GUI.Label(new Rect(r.x + 20f, r.y + 10f, num - 40f, 40f), "HIDEOUT POSTERS  —  " + files.Count + " poster(s)", gUIStyle2);
			gUIStyle = new GUIStyle(GUI.skin.label);
			gUIStyle.fontSize = 16;
			gUIStyle.alignment = TextAnchor.MiddleRight;
			GUIStyle gUIStyle3 = Styled(gUIStyle);
			gUIStyle3.normal.textColor = new Color(0.75f, 0.75f, 0.75f);
			GUI.Label(new Rect(r.x + 20f, r.y + 10f, num - 40f, 40f), string.Concat("Click a poster to place it   ·   [Esc] / [", kMode.Value, "] close"), gUIStyle3);
			int num3 = Mathf.Max(1, (int)((num - 40f + 14f) / 184f));
			int num4 = (files.Count + num3 - 1) / num3;
			Rect position = new Rect(r.x + 20f, r.y + 60f, num - 40f, num2 - 80f);
			Rect viewRect = new Rect(0f, 0f, position.width - 20f, (float)num4 * 224f);
			pickScroll = GUI.BeginScrollView(position, pickScroll, viewRect);
			gUIStyle = new GUIStyle(GUI.skin.label);
			gUIStyle.fontSize = 16;
			gUIStyle.fontStyle = FontStyle.Bold;
			gUIStyle.alignment = TextAnchor.MiddleCenter;
			gUIStyle.wordWrap = false;
			gUIStyle.clipping = TextClipping.Clip;
			GUIStyle gUIStyle4 = Styled(gUIStyle);
			float num5 = (viewRect.width - ((float)num3 * 170f + (float)(num3 - 1) * 14f)) / 2f;
			Event current = Event.current;
			hover = -1;
			for (int i = 0; i < files.Count; i++)
			{
				int num6 = i % num3;
				int num7 = i / num3;
				Rect r2 = new Rect(num5 + (float)num6 * 184f, (float)num7 * 224f, 170f, 210f);
				if (!(r2.yMax < pickScroll.y) && !(r2.y > pickScroll.y + position.height))
				{
					bool flag = r2.Contains(current.mousePosition);
					if (flag)
					{
						hover = i;
					}
					Box(r2, (!flag) ? new Color(0.16f, 0.17f, 0.18f, 1f) : new Color(0.78f, 0.77f, 0.71f, 1f));
					Rect r3 = new Rect(r2.x + 3f, r2.y + 3f, r2.width - 6f, r2.height - 6f);
					Box(r3, new Color(0.08f, 0.085f, 0.09f, 1f));
					Texture2D texture2D = PostersPlugin.LoadImage(files[i]);
					Rect position2 = new Rect(r3.x + 8f, r3.y + 8f, r3.width - 16f, r3.height - 46f);
					if (texture2D != null)
					{
						GUI.DrawTexture(position2, texture2D, ScaleMode.ScaleToFit, false);
					}
					gUIStyle4.normal.textColor = ((!flag) ? new Color(0.92f, 0.92f, 0.92f) : new Color(0.78f, 0.77f, 0.71f));
					GUI.Label(new Rect(r3.x + 4f, r3.yMax - 36f, r3.width - 8f, 30f), Path.GetFileNameWithoutExtension(files[i]), gUIStyle4);
					if (current.type == EventType.MouseDown && current.button == 0 && flag)
					{
						current.Use();
						Choose(i);
						GUI.EndScrollView();
						return;
					}
				}
			}
			GUI.EndScrollView();
			if (current.type == EventType.MouseDown && current.button == 0 && !r.Contains(current.mousePosition))
			{
				current.Use();
				ClosePicker();
			}
		}

		private void Stop()
		{
			mode = false;
			if (ghost != null)
			{
				UnityEngine.Object.Destroy(ghost);
			}
			ghost = null;
			ghostFile = null;
			ghostScale = -1f;
			if (editBackup != null)
			{
				Placed placed = editBackup;
				editBackup = null;
				FreePlace.placed.Add(placed);
				Spawn(placed);
				Note("edit cancelled: poster put back");
			}
		}

		private float GhostSize(string file)
		{
			return (!(ghostScale > 0f)) ? PostersPlugin.SizeOf(file) : ghostScale;
		}

		private static bool Aim(out RaycastHit hit)
		{
			hit = default(RaycastHit);
			Camera main = Camera.main;
			if (main == null)
			{
				return false;
			}
			RaycastHit[] array = Physics.RaycastAll(main.transform.position, main.transform.forward, 8f, -1, QueryTriggerInteraction.Ignore);
			float num = float.MaxValue;
			bool result = false;
			RaycastHit[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				RaycastHit raycastHit = array2[i];
				if (!(raycastHit.distance < 0.35f) && raycastHit.distance < num)
				{
					num = raycastHit.distance;
					hit = raycastHit;
					result = true;
				}
			}
			return result;
		}

		internal static Quaternion Orient(Vector3 normal)
		{
			Vector3 vector = Vector3.ProjectOnPlane(Vector3.up, normal);
			if (vector.sqrMagnitude < 0.01f)
			{
				vector = Vector3.ProjectOnPlane((!(Camera.main != null)) ? Vector3.forward : Camera.main.transform.up, normal);
			}
			return Quaternion.LookRotation(-normal, vector.normalized);
		}

		internal static Material MakeMaterial(Texture2D img)
		{
			if (template == null)
			{
				Renderer[] array = UnityEngine.Object.FindObjectsOfType<Renderer>();
				foreach (Renderer renderer in array)
				{
					Material sharedMaterial = renderer.sharedMaterial;
					if (sharedMaterial != null && sharedMaterial.shader != null && sharedMaterial.shader.name == "p0/Reflective/Bumped Specular")
					{
						template = sharedMaterial;
						break;
					}
				}
				if (template == null)
				{
					Shader shader = Shader.Find("p0/Reflective/Bumped Specular");
					if (shader != null)
					{
						template = new Material(shader);
					}
				}
				if (template == null)
				{
					Shader shader2 = Shader.Find("Standard");
					if (shader2 != null)
					{
						template = new Material(shader2);
					}
				}
			}
			if (template == null)
			{
				return null;
			}
			Material material = new Material(template);
			material.mainTexture = img;
			material.mainTextureScale = Vector2.one;
			material.mainTextureOffset = Vector2.zero;
			string[] array2 = new string[2] { "_ReflectColor", "_SpecColor" };
			foreach (string text in array2)
			{
				if (material.HasProperty(text))
				{
					material.SetColor(text, Color.black);
				}
			}
			if (material.HasProperty("_Color"))
			{
				material.SetColor("_Color", Color.white);
			}
			if (material.HasProperty("_BumpMap"))
			{
				material.SetTexture("_BumpMap", null);
			}
			if (material.HasProperty("_BumpTex"))
			{
				material.SetTexture("_BumpTex", null);
			}
			if (material.HasProperty("_NormalMap"))
			{
				material.SetTexture("_NormalMap", null);
			}
			return material;
		}

		private static Mesh Quad(float aspect, float scale)
		{
			float num = 0.995f * scale;
			float num2;
			float num3;
			if (aspect >= 1f)
			{
				num2 = num;
				num3 = num / aspect;
			}
			else
			{
				num3 = num;
				num2 = num * aspect;
			}
			float num4 = num2 * 0.5f;
			float num5 = num3 * 0.5f;
			float z = -0.006f;
			Mesh mesh = new Mesh();
			mesh.name = "HideoutPosterFree";
			Mesh mesh2 = mesh;
			mesh2.vertices = new Vector3[4]
			{
				new Vector3(0f - num4, 0f - num5, z),
				new Vector3(num4, 0f - num5, z),
				new Vector3(num4, num5, z),
				new Vector3(0f - num4, num5, z)
			};
			mesh2.uv = new Vector2[4]
			{
				new Vector2(0f, 0f),
				new Vector2(1f, 0f),
				new Vector2(1f, 1f),
				new Vector2(0f, 1f)
			};
			mesh2.colors32 = new Color32[4]
			{
				new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue),
				new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue),
				new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue),
				new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue)
			};
			mesh2.triangles = new int[6] { 0, 2, 1, 0, 3, 2 };
			mesh2.normals = new Vector3[4]
			{
				Vector3.back,
				Vector3.back,
				Vector3.back,
				Vector3.back
			};
			mesh2.RecalculateTangents();
			mesh2.RecalculateBounds();
			return mesh2;
		}

		internal static GameObject Build(string file)
		{
			return Build(file, PostersPlugin.SizeOf(file), UnityEngine.Random.Range(1, int.MaxValue));
		}

		internal static GameObject Build(string file, float own)
		{
			return Build(file, own, UnityEngine.Random.Range(1, int.MaxValue));
		}

		internal static GameObject Build(string file, float own, int seed)
		{
			return Build(file, own, seed, 0);
		}

		internal static GameObject Build(string file, float own, int seed, int light)
		{
			return Build(file, own, seed, light, 0, 0, 0);
		}

		internal static GameObject Build(string file, float own, int seed, int light, int fix, int curl)
		{
			return Build(file, own, seed, light, fix, curl, 0);
		}

		internal static GameObject Build(string file, float own, int seed, int light, int fix, int curl, int col)
		{
			Glow.Pick = col;
			try
			{
				return BuildCore(file, own, seed, light, fix, curl);
			}
			finally
			{
				Glow.Pick = 0;
			}
		}

		private static GameObject BuildCore(string file, float own, int seed, int light, int fix, int curl)
		{
			bool flag = light == 1;
			Texture2D texture2D = PostersPlugin.LoadImage(file);
			if (texture2D == null)
			{
				return null;
			}
			bool flag2 = PostersPlugin.IsSticker(file);
			Material material = ((!flag) ? null : Glow.LitMat(file, texture2D, flag2));
			if (material == null)
			{
				material = ((!flag2) ? MakeMaterial(texture2D) : Look.StickerMat(texture2D));
			}
			if (material == null)
			{
				return null;
			}
			GameObject gameObject = new GameObject("HideoutPosterFree_" + Path.GetFileNameWithoutExtension(file));
			gameObject.AddComponent<PosterTag>().File = file;
			Look.L l = Look.Roll(seed);
			Look.Choose(l, fix, curl);
			if (flag2)
			{
				l.Fix = 0;
				l.CurlCorner = -1;
				l.Wave = 0f;
				l.Flat = true;
			}
			gameObject.AddComponent<MeshFilter>().sharedMesh = Look.Paper((float)texture2D.width / (float)texture2D.height, ((PostersPlugin.Size == null) ? 1f : PostersPlugin.Size.Value) * own, l, out var w, out var h);
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			Material material2 = ((!flag2) ? Look.BackMat() : null);
			meshRenderer.sharedMaterials = ((material2 != null) ? new Material[2] { material, material2 } : new Material[1] { material });
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			GifPlayer.Attach(meshRenderer, file);
			try
			{
				Look.Fixings(gameObject.transform, w, h, l);
			}
			catch (Exception ex)
			{
				PostersPlugin.Log.LogWarning((object)("[look] " + ex.Message));
			}
			if (flag)
			{
				try
				{
					Glow.AddLight(gameObject.transform, file, texture2D, w, h);
				}
				catch (Exception ex2)
				{
					PostersPlugin.Log.LogWarning((object)("[glow] " + ex2.Message));
				}
			}
			if (light == 2)
			{
				try
				{
					Glow.AddLamp(gameObject.transform, w, h);
				}
				catch (Exception ex3)
				{
					PostersPlugin.Log.LogWarning((object)("[lampe] " + ex3.Message));
				}
			}
			if (light == 9 || light == 10)
			{
				try
				{
					Glow.AddNeon(gameObject.transform, file, texture2D, w, h, false, seed);
					GameObject gameObject2 = gameObject.transform.Find("NeonFrame").gameObject;
					NeonFx neonFx = gameObject2.AddComponent<NeonFx>();
					neonFx.rainbow = light == 9;
					neonFx.baseCol = Glow.NeonColor(file, texture2D);
				}
				catch (Exception ex4)
				{
					PostersPlugin.Log.LogWarning((object)("[neon] " + ex4.Message));
				}
			}
			if (light == 12)
			{
				try
				{
					Glow.AddLamp(gameObject.transform, w, h, new Color(0.55f, 0.2f, 1f), new Color(0.7f, 0.35f, 1f));
				}
				catch (Exception ex5)
				{
					PostersPlugin.Log.LogWarning((object)("[uv] " + ex5.Message));
				}
			}
			if (light == 13)
			{
				try
				{
					Glow.AddUplight(gameObject.transform, w, h);
				}
				catch (Exception ex6)
				{
					PostersPlugin.Log.LogWarning((object)("[uplight] " + ex6.Message));
				}
			}
			if (light == 14)
			{
				try
				{
					Glow.AddNeon(gameObject.transform, file, texture2D, w, h, false, seed);
					gameObject.transform.Find("NeonFrame").gameObject.AddComponent<NeonPolice>();
				}
				catch (Exception ex7)
				{
					PostersPlugin.Log.LogWarning((object)("[police] " + ex7.Message));
				}
			}
			if (light == 15)
			{
				try
				{
					Glow.AddFire(gameObject.transform, w, h, seed);
				}
				catch (Exception ex8)
				{
					PostersPlugin.Log.LogWarning((object)("[feu] " + ex8.Message));
				}
			}
			if (light == 11)
			{
				try
				{
					Glow.AddString(gameObject.transform, w, h, seed, true);
					Twinkle component = gameObject.transform.Find("StringLights").GetComponent<Twinkle>();
					if (component != null)
					{
						component.chase = true;
					}
				}
				catch (Exception ex9)
				{
					PostersPlugin.Log.LogWarning((object)("[chase] " + ex9.Message));
				}
			}
			if (light == 3 || light == 4 || light == 6 || light == 8)
			{
				try
				{
					Glow.AddNeon(gameObject.transform, file, texture2D, w, h, light == 4, seed);
					if (light == 6)
					{
						gameObject.transform.Find("NeonFrame").gameObject.AddComponent<NeonBlink>();
					}
					if (light == 8)
					{
						gameObject.transform.Find("NeonFrame").gameObject.AddComponent<NeonFaulty>().seed = seed;
					}
				}
				catch (Exception ex10)
				{
					PostersPlugin.Log.LogWarning((object)("[neon] " + ex10.Message));
				}
			}
			if (light == 5 || light == 7)
			{
				try
				{
					Glow.AddString(gameObject.transform, w, h, seed, light == 7);
				}
				catch (Exception ex11)
				{
					PostersPlugin.Log.LogWarning((object)("[guirlande] " + ex11.Message));
				}
			}
			return gameObject;
		}

		private static void Spawn(Placed p)
		{
			if (p.Go != null)
			{
				return;
			}
			if (p.Scale <= 0f)
			{
				p.Scale = PostersPlugin.SizeOf(p.File);
			}
			if (p.Seed == 0)
			{
				p.Seed = (p.File.GetHashCode() ^ p.Pos.GetHashCode()) | 1;
			}
			p.Go = Build(p.File, p.Scale, p.Seed, (!p.Off || p.Lit != 1) ? p.Lit : 0, p.Fix, p.Curl, p.Col);
			Transform transform = null;
			if (!string.IsNullOrEmpty(p.Anchor))
			{
				transform = FindAnchor(p.Anchor);
			}
			if (transform != null && !p.Anchor.StartsWith("@") && (transform.TransformPoint(p.LPos) - p.Pos).sqrMagnitude > 9f)
			{
				transform = null;
			}
			if (!string.IsNullOrEmpty(p.Anchor))
			{
			}
			if (p.Go != null && transform != null)
			{
				p.Go.transform.SetPositionAndRotation(transform.TransformPoint(p.LPos), transform.rotation * p.LRot);
				p.Go.transform.SetParent(transform, true);
			}
			if (p.Go != null)
			{
				if (transform == null)
				{
					p.Go.transform.SetPositionAndRotation(p.Pos, p.Rot);
				}
				if (p.Off && p.Lit >= 2)
				{
					p.Go.AddComponent<LightsOff>().Apply();
				}
				BulletHoles.Rebuild(p.Go, p.Holes);
			}
		}

		internal static void Resize(string file)
		{
			foreach (Placed item in placed)
			{
				if (!(item.Go == null) && (file == null || (item.Scale <= 0f && string.Equals(item.File, file, StringComparison.OrdinalIgnoreCase))))   // 0.7.6 : la taille d une image change aussi ses posters libres qui suivent sa taille
				{
					MeshFilter component = item.Go.GetComponent<MeshFilter>();
					Mesh mesh = ((!(component != null)) ? null : component.sharedMesh);
					UnityEngine.Object.Destroy(item.Go);
					item.Go = null;
					if (mesh != null)
					{
						UnityEngine.Object.Destroy(mesh);
					}
					Spawn(item);
				}
			}
		}

		private static void SetOff(Placed p, bool off)
		{
			if (p.Lit == 0 || p.Off == off)
			{
				return;
			}
			p.Off = off;
			if (p.Lit == 1 || p.Go == null)
			{
				if (p.Go != null)
				{
					UnityEngine.Object.Destroy(p.Go);
				}
				p.Go = null;
				Spawn(p);
				return;
			}
			LightsOff component = p.Go.GetComponent<LightsOff>();
			if (off)
			{
				if (component == null)
				{
					p.Go.AddComponent<LightsOff>().Apply();
				}
			}
			else if (component != null)
			{
				component.Restore();
			}
		}

		private void SwitchLooked()
		{
			Placed placed = LookedPlaced();
			if (placed == null)
			{
				Note("no free poster in front of you");
			}
			else if (placed.Lit == 0)
			{
				Note("this poster has no light (set one with [" + K(kEdit.Value) + "] then [" + K(kLight.Value) + "])");
			}
			else
			{
				SetOff(placed, !placed.Off);
				Save();
				Note(Path.GetFileNameWithoutExtension(placed.File) + ": light " + ((!placed.Off) ? "ON" : "OFF"));
			}
		}

		private void SwitchAll()
		{
			List<Placed> list = placed.Where((Placed x) => x.Lit != 0).ToList();
			if (list.Count == 0)
			{
				Note("no lit poster in the hideout");
				return;
			}
			bool flag = list.Any((Placed x) => !x.Off);
			foreach (Placed item in list)
			{
				SetOff(item, flag);
			}
			Save();
			Note(((!flag) ? "all poster lights ON" : "all poster lights OFF") + " (" + list.Count + ")");
		}

		internal static void HitPosters(Vector3 o, Vector3 d, float maxD)
		{
			Placed placed = null;
			float num = maxD;
			Vector3 vector = Vector3.zero;
			foreach (Placed item in FreePlace.placed)
			{
				if (item.Go == null || item.Fallen)
				{
					continue;
				}
				MeshFilter component = item.Go.GetComponent<MeshFilter>();
				if (component == null || component.sharedMesh == null)
				{
					continue;
				}
				Plane plane = new Plane(item.WRot * Vector3.back, item.WPos);
				Ray ray = new Ray(o, d);
				if (plane.Raycast(ray, out var enter) && !(enter > num))
				{
					Vector3 vector2 = Quaternion.Inverse(item.WRot) * (ray.GetPoint(enter) - item.WPos);
					Vector3 extents = component.sharedMesh.bounds.extents;
					if (Mathf.Abs(vector2.x) <= extents.x && Mathf.Abs(vector2.y) <= extents.y)
					{
						num = enter;
						placed = item;
						vector = vector2;
					}
				}
			}
			if (placed == null)
			{
				return;
			}
			Vector3 size = placed.Go.GetComponent<MeshFilter>().sharedMesh.bounds.size;
			BulletHoles.Impact(placed.Holes, new Vector2(vector.x / size.x, vector.y / size.y), size);
			while (placed.Holes.Count > 120)
			{
				placed.Holes.RemoveAt(0);
			}
			BulletHoles.Rebuild(placed.Go, placed.Holes);
			Save();
			try
			{
				float num2 = ((cFall == null) ? 30f : cFall.Value);
				if (num2 <= 0f)
				{
					return;
				}
				float num3 = 0f;
				foreach (Vector3 hole in placed.Holes)
				{
					num3 += Mathf.Max(0.3f, hole.z);
				}
				if (!(num3 < num2))
				{
					placed.Fallen = true;
					placed.Holes.Clear();
					Save();
					((MonoBehaviour)(object)PostersPlugin.Inst).StartCoroutine(Fall(placed.Go));
				}
			}
			catch (Exception ex)
			{
				PostersPlugin.Log.LogWarning((object)("[chute] " + ex.Message));
			}
		}

		private static IEnumerator Fall(GameObject go)
		{
			if (go == null)
			{
				yield break;
			}
			Transform tr = go.transform;
			tr.SetParent(null, true);
			IEnumerator enumerator = tr.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					Transform transform = (Transform)enumerator.Current;
					if (transform.name != "BulletHoles")
					{
						transform.gameObject.SetActive(false);
					}
				}
			}
			finally
			{
				IDisposable disposable2;
				IDisposable disposable = (disposable2 = enumerator as IDisposable);
				if (disposable2 != null)
				{
					disposable.Dispose();
				}
			}
			Vector3 p0 = tr.position;
			Quaternion r0 = tr.rotation;
			Vector3 img = r0 * Vector3.back;
			Vector3 flat = new Vector3(img.x, 0f, img.z);
			if (flat.sqrMagnitude < 0.0001f)
			{
				flat = Vector3.forward;
			}
			flat.Normalize();
			Vector3 right = Vector3.Cross(Vector3.up, flat);
			float floorY = p0.y - 1.5f;
			RaycastHit h;
			if (Physics.Raycast(p0 + img * 0.35f, Vector3.down, out h, 12f, -1, QueryTriggerInteraction.Ignore))
			{
				floorY = h.point.y;
			}
			float side = ((!(UnityEngine.Random.value < 0.5f)) ? 1f : (-1f));
			Vector3 pEnd = new Vector3(p0.x, floorY + 0.006f, p0.z) + flat * UnityEngine.Random.Range(0.3f, 0.7f) + right * side * UnityEngine.Random.Range(0.05f, 0.3f);
			float tiltX = UnityEngine.Random.Range(2f, 4.5f) * ((!(UnityEngine.Random.value < 0.5f)) ? 1f : (-1f));
			float tiltY = UnityEngine.Random.Range(1.5f, 3.5f) * side;
			Quaternion rFlat = Quaternion.LookRotation(Vector3.down, flat) * Quaternion.Euler(0f, 0f, side * UnityEngine.Random.Range(5f, 35f));
			Quaternion rEnd = rFlat * Quaternion.Euler(tiltX, tiltY, 0f);
			MeshFilter mfF = go.GetComponent<MeshFilter>();
			Vector3 ext = ((!(mfF != null) || !(mfF.sharedMesh != null)) ? new Vector3(0.3f, 0.4f, 0f) : Vector3.Scale(mfF.sharedMesh.bounds.extents, tr.lossyScale));
			pEnd.y += Mathf.Sin(Mathf.Abs(tiltX) * (MathF.PI / 180f)) * ext.y + Mathf.Sin(Mathf.Abs(tiltY) * (MathF.PI / 180f)) * ext.x;
			float fallH = Mathf.Max(0.2f, p0.y - pEnd.y);
			float T = Mathf.Clamp(0.7f + fallH * 0.45f, 0.9f, 2.2f);
			for (float t = 0f; t < T; t += Time.deltaTime)
			{
				if (go == null)
				{
					yield break;
				}
				float u = t / T;
				float e = u * u * (3f - 2f * u);
				float damp = 1f - u;
				float fy = u * u * u * (u * (u * 6f - 15f) + 10f);
				float y = Mathf.Lerp(p0.y, pEnd.y, fy);
				float glide = Mathf.Clamp01((u - 0.7f) / 0.3f);
				glide *= glide;
				Vector3 hz = Vector3.Lerp(new Vector3(p0.x, 0f, p0.z), new Vector3(pEnd.x, 0f, pEnd.z), e) + right * Mathf.Sin(u * MathF.PI * 2.5f) * 0.14f * damp * side - flat * (1f - glide) * 0.12f * Mathf.Clamp01((u - 0.55f) / 0.15f);
				tr.position = new Vector3(hz.x, y, hz.z);
				tr.rotation = Quaternion.Slerp(r0, rEnd, e) * Quaternion.Euler(Mathf.Sin(u * MathF.PI * 3f) * 22f * damp, 0f, Mathf.Sin(u * MathF.PI * 2.2f + 1f) * 16f * damp * side);
				yield return null;
			}
			if (go == null)
			{
				yield break;
			}
			for (float t2 = 0f; t2 < 0.7f; t2 += Time.deltaTime)
			{
				if (go == null)
				{
					yield break;
				}
				float u2 = t2 / 0.7f;
				float a = Mathf.Exp((0f - u2) * 4.5f) * Mathf.Sin(u2 * MathF.PI * 5f) * 5f;
				tr.rotation = rEnd * Quaternion.Euler(a, a * 0.4f * side, 0f);
				tr.position = pEnd + Vector3.up * Mathf.Abs(Mathf.Sin(a * (MathF.PI / 180f))) * ext.y * 0.5f;
				yield return null;
			}
			if (!(go == null))
			{
				tr.position = pEnd;
				tr.rotation = rEnd;
			}
		}

		private void EditLooked()
		{
			Placed p = LookedPlaced();
			if (p == null)
			{
				Note("no free poster in front of you");
				return;
			}
			List<string> files = PostersPlugin.Files;
			int num = files.FindIndex((string f) => string.Equals(f, p.File, StringComparison.OrdinalIgnoreCase));
			if (num < 0)
			{
				Note("its image is missing from the folder");
				return;
			}
			if (PostersPlugin.IsLocked(p.File))
			{
				Note("LOCKED: find this poster in a raid first");
				return;
			}
			Vector3 normal = -(p.Rot * Vector3.forward);
			Quaternion quaternion = Orient(normal);
			roll = Vector3.SignedAngle(quaternion * Vector3.up, p.Rot * Vector3.up, quaternion * Vector3.forward);
			if (p.Off)
			{
				p.Off = false;
			}
			idx = num;
			ghostSeed = p.Seed;
			ghostLit = p.Lit;
			ghostFix = p.Fix;
			ghostCurl = p.Curl;
			ghostCol = p.Col;
			ghostScale = ((!(p.Scale > 0f)) ? PostersPlugin.SizeOf(p.File) : p.Scale);
			if (p.Go != null)
			{
				UnityEngine.Object.Destroy(p.Go);
			}
			p.Go = null;
			placed.Remove(p);
			editBackup = p;
			editHoles = new List<Vector3>(p.Holes);
			ghost = null;
			ghostFile = p.File;
			mode = true;
			Note("editing " + Path.GetFileNameWithoutExtension(p.File) + ": [" + K(kPlace.Value) + "] confirm   [" + K(kMode.Value) + "] cancel");
		}

		private Placed LookedPlaced()
		{
			Camera main = Camera.main;
			if (main == null)
			{
				return null;
			}
			Placed result = null;
			float num = float.MaxValue;
			foreach (Placed item in placed)
			{
				if (item.Go == null)
				{
					continue;
				}
				MeshFilter component = item.Go.GetComponent<MeshFilter>();
				if (component == null || component.sharedMesh == null)
				{
					continue;
				}
				Plane plane = new Plane(item.WRot * Vector3.back, item.WPos);
				Ray ray = new Ray(main.transform.position, main.transform.forward);
				if (plane.Raycast(ray, out var enter) && !(enter > 8f))
				{
					Vector3 vector = Quaternion.Inverse(item.WRot) * (ray.GetPoint(enter) - item.WPos);
					Vector3 extents = component.sharedMesh.bounds.extents;
					if (Mathf.Abs(vector.x) <= extents.x && Mathf.Abs(vector.y) <= extents.y && enter < num)
					{
						num = enter;
						result = item;
					}
				}
			}
			return result;
		}

		private void RepairAll()
		{
			Camera main = Camera.main;
			int num = 0;
			int num2 = 0;
			foreach (Placed item in placed)
			{
				if (item != null && !(item.Go == null) && item.Holes.Count != 0 && (!(main != null) || !((item.Go.transform.position - main.transform.position).sqrMagnitude > 6400f)))
				{
					num += item.Holes.Count;
					item.Holes.Clear();
					BulletHoles.Rebuild(item.Go, item.Holes);
					num2++;
				}
			}
			if (num2 > 0)
			{
				Save();
			}
			Note((num2 <= 0) ? "no bullet hole to repair" : (num2 + " poster(s) repaired (" + num + " hole(s) removed)"));
		}

		private void RepairLooked()
		{
			Placed placed = LookedPlaced();
			if (placed == null)
			{
				Note("no free poster in front of you");
				return;
			}
			if (placed.Holes.Count == 0)
			{
				Note(Path.GetFileNameWithoutExtension(placed.File) + " has no bullet hole");
				return;
			}
			int count = placed.Holes.Count;
			placed.Holes.Clear();
			BulletHoles.Rebuild(placed.Go, placed.Holes);
			Save();
			Note(Path.GetFileNameWithoutExtension(placed.File) + " repaired (" + count + " hole(s) removed)");
		}

		private void RemoveLooked()
		{
			Camera main = Camera.main;
			if (main == null)
			{
				return;
			}
			Placed placed = null;
			float num = float.MaxValue;
			foreach (Placed item in FreePlace.placed)
			{
				if (item.Go == null)
				{
					continue;
				}
				MeshFilter component = item.Go.GetComponent<MeshFilter>();
				if (component == null || component.sharedMesh == null)
				{
					continue;
				}
				Plane plane = new Plane(item.WRot * Vector3.back, item.WPos);
				Ray ray = new Ray(main.transform.position, main.transform.forward);
				if (plane.Raycast(ray, out var enter) && !(enter > 8f))
				{
					Vector3 vector = Quaternion.Inverse(item.WRot) * (ray.GetPoint(enter) - item.WPos);
					Vector3 extents = component.sharedMesh.bounds.extents;
					if (Mathf.Abs(vector.x) <= extents.x && Mathf.Abs(vector.y) <= extents.y && enter < num)
					{
						num = enter;
						placed = item;
					}
				}
			}
			if (placed == null)
			{
				Note("no free poster in front of you");
				return;
			}
			UnityEngine.Object.Destroy(placed.Go);
			FreePlace.placed.Remove(placed);
			Save();
			Note("poster taken down: " + Path.GetFileNameWithoutExtension(placed.File));
		}

		private static string V3(Vector3 v)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			return v.x.ToString("R", invariantCulture) + ";" + v.y.ToString("R", invariantCulture) + ";" + v.z.ToString("R", invariantCulture);
		}

		private static string Q4(Quaternion q)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			return q.x.ToString("R", invariantCulture) + ";" + q.y.ToString("R", invariantCulture) + ";" + q.z.ToString("R", invariantCulture) + ";" + q.w.ToString("R", invariantCulture);
		}

		private static void ReadAnchor(Placed p, string s)
		{
			try
			{
				string[] array = s.Split('#');
				if (array.Length >= 3 && array[0].Length != 0)
				{
					CultureInfo ic = CultureInfo.InvariantCulture;
					float[] array2 = (from x in array[1].Split(';')
						select float.Parse(x, ic)).ToArray();
					float[] array3 = (from x in array[2].Split(';')
						select float.Parse(x, ic)).ToArray();
					p.Anchor = array[0];
					p.LPos = new Vector3(array2[0], array2[1], array2[2]);
					p.LRot = new Quaternion(array3[0], array3[1], array3[2], array3[3]);
				}
			}
			catch
			{
				p.Anchor = null;
			}
		}

		private static bool OnRangeTarget(Collider c)
		{
			if (c == null || MovingAnchor(c) == null)
			{
				return false;
			}
			for (Transform t = c.transform; t != null; t = t.parent)
			{
				if (t.name.IndexOf("target", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
			}
			return false;
		}

		private static Transform MovingAnchor(Collider c)
		{
			if (c == null)
			{
				return null;
			}
			Transform parent = c.transform;
			while (parent != null)
			{
				if (parent.GetComponent<Animator>() != null || parent.GetComponent<Animation>() != null || parent.GetComponent<Rigidbody>() != null || parent.GetComponent<HingeJoint>() != null)
				{
					return c.transform;
				}
				MonoBehaviour[] components = parent.GetComponents<MonoBehaviour>();
				foreach (MonoBehaviour monoBehaviour in components)
				{
					if (!(monoBehaviour == null))
					{
						string text = monoBehaviour.GetType().Namespace ?? string.Empty;
						if (text.StartsWith("EFT.Hideout.ShootingRange", StringComparison.Ordinal))
						{
							return c.transform;
						}
					}
				}
				parent = parent.parent;
			}
			return null;
		}

		private static string PathOf(Transform t)
		{
			List<string> list = new List<string>();
			while (t != null)
			{
				list.Insert(0, ((!(t.parent != null)) ? "r" : t.GetSiblingIndex().ToString(CultureInfo.InvariantCulture)) + ":" + t.name);
				t = t.parent;
			}
			return "@" + string.Join("/", list.ToArray());
		}

		private static Transform FindAnchor(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return null;
			}
			if (!path.StartsWith("@"))
			{
				GameObject gameObject = GameObject.Find(path);
				return (!(gameObject != null)) ? null : gameObject.transform;
			}
			string[] array = path.Substring(1).Split('/');
			if (array.Length == 0)
			{
				return null;
			}
			string text = array[0].Substring(array[0].IndexOf(':') + 1);
			for (int i = 0; i < SceneManager.sceneCount; i++)
			{
				Scene sceneAt = SceneManager.GetSceneAt(i);
				if (!sceneAt.isLoaded)
				{
					continue;
				}
				GameObject[] rootGameObjects = sceneAt.GetRootGameObjects();
				foreach (GameObject gameObject2 in rootGameObjects)
				{
					if (gameObject2.name != text)
					{
						continue;
					}
					Transform transform = gameObject2.transform;
					bool flag = true;
					for (int k = 1; k < array.Length; k++)
					{
						if (!flag)
						{
							break;
						}
						int num = array[k].IndexOf(':');
						string text2 = array[k].Substring(num + 1);
						int.TryParse(array[k].Substring(0, num), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result);
						Transform transform2 = ((result < 0 || result >= transform.childCount) ? null : transform.GetChild(result));
						if (transform2 == null || transform2.name != text2)
						{
							transform2 = null;
							for (int l = 0; l < transform.childCount; l++)
							{
								if (transform.GetChild(l).name == text2)
								{
									transform2 = transform.GetChild(l);
									break;
								}
							}
						}
						if (transform2 == null)
						{
							flag = false;
						}
						else
						{
							transform = transform2;
						}
					}
					if (flag)
					{
						return transform;
					}
				}
			}
			return null;
		}

		private static void Save()
		{
			try
			{
				string[] contents = placed.Select((Placed p) => string.Join("|", PostersPlugin.Rel(p.File), p.Pos.x.ToString("R", CultureInfo.InvariantCulture), p.Pos.y.ToString("R", CultureInfo.InvariantCulture), p.Pos.z.ToString("R", CultureInfo.InvariantCulture), p.Rot.x.ToString("R", CultureInfo.InvariantCulture), p.Rot.y.ToString("R", CultureInfo.InvariantCulture), p.Rot.z.ToString("R", CultureInfo.InvariantCulture), p.Rot.w.ToString("R", CultureInfo.InvariantCulture), ((!(p.Scale > 0f)) ? PostersPlugin.SizeOf(p.File) : p.Scale).ToString("R", CultureInfo.InvariantCulture), p.Seed.ToString(CultureInfo.InvariantCulture), p.Lit.ToString(), p.Fix.ToString(), p.Curl.ToString(), p.Col.ToString(), (!p.Off) ? "0" : "1", string.Join(";", p.Holes.Select((Vector3 h) => h.x.ToString("0.###", CultureInfo.InvariantCulture) + ":" + h.y.ToString("0.###", CultureInfo.InvariantCulture) + ":" + h.z.ToString("0.##", CultureInfo.InvariantCulture)).ToArray()), (p.Anchor ?? string.Empty) + "#" + V3(p.LPos) + "#" + Q4(p.LRot))).ToArray();
				File.WriteAllLines(SaveFile, contents);
			}
			catch (Exception ex)
			{
				PostersPlugin.Log.LogWarning((object)("[pose] sauvegarde : " + ex.Message));
			}
		}

		private static void Load()
		{
			placed.Clear();
			try
			{
				if (!File.Exists(SaveFile))
				{
					return;
				}
				string path = Path.Combine(BepInEx.Paths.ConfigPath, "HideoutPosters");
				string[] array = File.ReadAllLines(SaveFile);
				foreach (string text in array)
				{
					string[] a = text.Split('|');
					if (a.Length >= 8)
					{
						Func<int, float> func = (int num) => float.Parse(a[num], CultureInfo.InvariantCulture);
						placed.Add(new Placed
						{
							File = Path.Combine(path, a[0]),
							Pos = new Vector3(func(1), func(2), func(3)),
							Rot = new Quaternion(func(4), func(5), func(6), func(7)),
							Scale = ((a.Length < 9) ? (-1f) : func(8)),
							Seed = ((a.Length < 10) ? ((text.GetHashCode() & 0x7FFFFFFF) | 1) : int.Parse(a[9], CultureInfo.InvariantCulture)),
							Lit = ((a.Length >= 11) ? Mathf.Clamp(int.Parse(a[10], CultureInfo.InvariantCulture), 0, Glow.Names.Length - 1) : 0),
							Fix = ((a.Length >= 12) ? Mathf.Clamp(int.Parse(a[11], CultureInfo.InvariantCulture), 0, Look.FixNames.Length - 1) : 0),
							Curl = ((a.Length >= 13) ? Mathf.Clamp(int.Parse(a[12], CultureInfo.InvariantCulture), 0, Look.CurlNames.Length - 1) : 0),
							Col = ((a.Length >= 14) ? Mathf.Clamp(int.Parse(a[13], CultureInfo.InvariantCulture), 0, Glow.ColNames.Length - 1) : 0),
							Off = (a.Length >= 15 && a[14] == "1"),
							Holes = new List<Vector3>()
						});
						if (a.Length >= 17)
						{
							ReadAnchor(placed[placed.Count - 1], a[16]);
						}
					}
				}
			}
			catch (Exception ex)
			{
				PostersPlugin.Log.LogWarning((object)("[pose] chargement : " + ex.Message));
			}
		}

		private void OnGUI()
		{
			if (pick && !uiOk)
			{
				GUI.depth = -1000;
				DrawPicker();
			}
			else if (!pick && !(hudText != null) && (mode || !(Time.time > msgUntil)))
			{
				GUIStyle gUIStyle = new GUIStyle(GUI.skin.label);
				gUIStyle.fontSize = 20;
				gUIStyle.alignment = TextAnchor.MiddleCenter;
				gUIStyle.richText = true;
				GUIStyle gUIStyle2 = Styled(gUIStyle);
				string text2;
				if (mode)
				{
					List<string> files = PostersPlugin.Files;
					string text = ((files.Count <= 0) ? "-" : Path.GetFileNameWithoutExtension(files[Mathf.Clamp(idx, 0, files.Count - 1)]));
					text2 = string.Concat("<b>POSTER: ", text, "</b>  (", idx + 1, "/", files.Count, ")\n[", kPrev.Value, "/", kNext.Value, "] change   [WHEEL] size x", PostersPlugin.SizeOf(files[Mathf.Clamp(idx, 0, files.Count - 1)]).ToString("0.00"), "   [", kPlace.Value, "] hang   [", kBack.Value, "] list   [", kMode.Value, "] cancel");
				}
				else
				{
					text2 = msg;
				}
				Rect position = new Rect(0f, (float)Screen.height * 0.78f, Screen.width, 70f);
				GUIStyle gUIStyle3 = new GUIStyle(gUIStyle2);
				gUIStyle3.normal.textColor = Color.black;
				GUI.Label(new Rect(position.x + 2f, position.y + 2f, position.width, position.height), text2, gUIStyle3);
				gUIStyle2.normal.textColor = new Color(0.85f, 0.84f, 0.79f);
				GUI.Label(position, text2, gUIStyle2);
			}
		}
	}
}
