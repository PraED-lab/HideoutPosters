using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using UnityEngine;
using UnityEngine.Rendering;

namespace PraEDLab.HideoutPosters
{
	internal static class Glow
	{
		internal static ConfigEntry<float> cPower;

		internal static ConfigEntry<float> cSpeed;

		private static Shader unlit;

		private static bool tried;

		private static bool uiShader;

		private static readonly Dictionary<string, Texture2D> opaque = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);

		private static readonly Dictionary<string, Color> avg = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);

		private static Mesh sphere;

		private static Mesh cyl;

		private static Mesh box;

		internal static int Pick;

		internal static readonly string[] ColNames = new string[13]
		{
			"AUTO", "MULTICOLOR", "WARM WHITE", "COLD WHITE", "CHRISTMAS", "RED", "ORANGE", "YELLOW", "GREEN", "CYAN",
			"BLUE", "PURPLE", "PINK"
		};

		private static readonly Color[] Single = new Color[13]
		{
			Color.white,
			Color.white,
			new Color(1f, 0.8f, 0.55f),
			new Color(0.75f, 0.88f, 1f),
			new Color(1f, 0.15f, 0.1f),
			new Color(1f, 0.1f, 0.08f),
			new Color(1f, 0.45f, 0.05f),
			new Color(1f, 0.85f, 0.15f),
			new Color(0.15f, 1f, 0.3f),
			new Color(0.1f, 0.95f, 1f),
			new Color(0.15f, 0.3f, 1f),
			new Color(0.65f, 0.2f, 1f),
			new Color(1f, 0.3f, 0.75f)
		};

		internal static readonly string[] Names = new string[16]
		{
			"off", "BACKLIT", "LAMP", "NEON", "BROKEN NEON", "STRING LIGHTS", "BLINKING NEON", "LIGHT FRAME", "FAULTY NEON", "RAINBOW NEON",
			"PULSE NEON", "CHASE FRAME", "UV BLACKLIGHT", "HORROR UPLIGHT", "POLICE NEON", "FIRE GLOW"
		};

		private static readonly Dictionary<Color, Material> glowMats = new Dictionary<Color, Material>();

		private static Material dark;

		private static Material haloBase;

		private static bool haloTried;

		private static Mesh haloQuad;

		private static readonly Dictionary<Color, Material> haloMats = new Dictionary<Color, Material>();

		private static Material roundBase;

		private static readonly Dictionary<Color, Material> roundMats = new Dictionary<Color, Material>();

		internal static float Slow => 1f / Mathf.Max(0.25f, (cSpeed == null) ? 1f : cSpeed.Value);

		internal static bool HasSingle => Pick >= 2 && Pick != 4;

		internal static Color SingleCol => Single[Mathf.Clamp(Pick, 0, Single.Length - 1)];

		internal static void Bind(ConfigFile c)
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected Obj, but got Unknown
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Expected Obj, but got Unknown
			cPower = c.Bind<float>("Look", "Light power", 1f, new ConfigDescription("Strength of all poster lights: backlight, neons and spots (0 = no light at all, 1 = normal, 3 = max)", (AcceptableValueBase)(object)new AcceptableValueRange<float>(0f, 3f), Array.Empty<object>()));
			cPower.SettingChanged += (object a, EventArgs b) =>
			{
				try
				{
					FreePlace.Resize(null);
				}
				catch
				{
				}
			};
			cSpeed = c.Bind<float>("Look", "Blinking speed", 1f, new ConfigDescription("Speed of blinking neons, police lights and chasing lights (0.25 = very slow, 1 = normal, 2 = very fast)", (AcceptableValueBase)(object)new AcceptableValueRange<float>(0.25f, 2f), Array.Empty<object>()));
		}

		private static Shader Unlit()
		{
			if (tried)
			{
				return unlit;
			}
			tried = true;
			string[] array = new string[4] { "Unlit/Texture", "Legacy Shaders/Self-Illumin/Diffuse", "Self-Illumin/Diffuse", "UI/Default" };
			foreach (string name in array)
			{
				unlit = Shader.Find(name);
				if (unlit != null)
				{
					break;
				}
			}
			uiShader = unlit != null && unlit.name == "UI/Default";
			return unlit;
		}

		internal static Material LitMat(string file, Texture2D img, bool sticker)
		{
			Shader shader = Unlit();
			if (shader == null)
			{
				return null;
			}
			if (PostersPlugin.AnimOf(file) != null && uiShader && !sticker)
			{
				return null;
			}
			Texture2D value = img;
			if (uiShader && !sticker && (!opaque.TryGetValue(file, out value) || value == null))
			{
				Color32[] pixels = img.GetPixels32();
				for (int i = 0; i < pixels.Length; i++)
				{
					pixels[i].a = byte.MaxValue;
				}
				value = new Texture2D(img.width, img.height, TextureFormat.RGBA32, true);
				value.SetPixels32(pixels);
				value.Apply(true, true);
				value.wrapMode = TextureWrapMode.Clamp;
				value.anisoLevel = 16;
				value.hideFlags = HideFlags.DontUnloadUnusedAsset;
				opaque[file] = value;
			}
			Material material = new Material(shader);
			material.mainTexture = value;
			if (material.HasProperty("_Color"))
			{
				material.color = new Color(0.92f, 0.92f, 0.92f, 1f);
			}
			if (material.HasProperty("_Illum"))
			{
				material.SetTexture("_Illum", value);
			}
			return material;
		}

		private static Color Average(string file, Texture2D img)
		{
			if (avg.TryGetValue(file, out var value))
			{
				return value;
			}
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			int num4 = 0;
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					Color pixelBilinear = img.GetPixelBilinear(((float)j + 0.5f) / 16f, ((float)i + 0.5f) / 16f);
					num += pixelBilinear.r;
					num2 += pixelBilinear.g;
					num3 += pixelBilinear.b;
					num4++;
				}
			}
			value = new Color(num / (float)num4, num2 / (float)num4, num3 / (float)num4);
			Color.RGBToHSV(value, out var H, out var S, out var _);
			value = Color.HSVToRGB(H, Mathf.Clamp01(S * 1.3f), 1f);
			avg[file] = value;
			return value;
		}

		internal static Mesh SphereMesh()
		{
			return Sphere();
		}

		private static Mesh Sphere()
		{
			if (sphere == null)
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				sphere = gameObject.GetComponent<MeshFilter>().sharedMesh;
				UnityEngine.Object.Destroy(gameObject);
			}
			return sphere;
		}

		private static Mesh Cyl()
		{
			if (cyl == null)
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
				cyl = gameObject.GetComponent<MeshFilter>().sharedMesh;
				UnityEngine.Object.Destroy(gameObject);
			}
			return cyl;
		}

		private static Mesh Box()
		{
			if (box != null)
			{
				return box;
			}
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			box = gameObject.GetComponent<MeshFilter>().sharedMesh;
			UnityEngine.Object.Destroy(gameObject);
			return box;
		}

		private static void Part(Transform parent, Vector3 pos, Vector3 scale, Material m, Quaternion rot)
		{
			GameObject gameObject = new GameObject("LampPart");
			gameObject.transform.SetParent(parent, false);
			gameObject.transform.localPosition = pos;
			gameObject.transform.localRotation = rot;
			gameObject.transform.localScale = scale;
			gameObject.AddComponent<MeshFilter>().sharedMesh = Box();
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = m;
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		}

		internal static void AddLamp(Transform poster, float w, float h)
		{
			if (HasSingle)
			{
				AddLamp(poster, w, h, SingleCol, SingleCol);
			}
			else
			{
				AddLamp(poster, w, h, new Color(1f, 0.92f, 0.78f), new Color(1f, 0.93f, 0.75f));
			}
		}

		internal static void AddLamp(Transform poster, float w, float h, Color lightCol, Color tubeCol)
		{
			float num = ((cPower == null) ? 1f : cPower.Value);
			Material m = Look.Mat(new Color(0.12f, 0.12f, 0.13f), 70);
			Material m2 = Bright(tubeCol);
			float num2 = h * 0.5f + 0.05f;
			float num3 = Mathf.Clamp(Mathf.Max(w, h) * 0.3f, 0.18f, 0.45f);
			float num4 = Mathf.Clamp(w * 0.35f, 0.12f, 0.6f);
			GameObject gameObject = new GameObject("Lamp");
			gameObject.transform.SetParent(poster, false);
			Part(gameObject.transform, new Vector3(0f, num2, -0.01f), new Vector3(0.06f, 0.04f, 0.02f), m, Quaternion.identity);
			Part(gameObject.transform, new Vector3(0f, num2 + 0.01f, (0f - num3) * 0.5f), new Vector3(0.012f, 0.012f, num3), m, Quaternion.identity);
			Part(gameObject.transform, new Vector3(0f, num2 - 0.005f, 0f - num3), new Vector3(num4, 0.035f, 0.05f), m, Quaternion.Euler(-25f, 0f, 0f));
			Part(gameObject.transform, new Vector3(0f, num2 - 0.022f, 0f - num3 + 0.008f), new Vector3(num4 * 0.92f, 0.004f, 0.03f), m2, Quaternion.Euler(-25f, 0f, 0f));
			if (!(num <= 0.01f))
			{
				GameObject gameObject2 = new GameObject("LampLight");
				gameObject2.transform.SetParent(gameObject.transform, false);
				gameObject2.transform.localPosition = new Vector3(0f, num2 - 0.03f, 0f - num3);
				gameObject2.transform.localRotation = Quaternion.LookRotation(new Vector3(0f, (0f - h) * 0.55f, num3), Vector3.up);
				Light light = gameObject2.AddComponent<Light>();
				light.type = LightType.Spot;
				light.shadows = LightShadows.None;
				light.color = lightCol;
				light.spotAngle = Mathf.Clamp(Mathf.Atan2(Mathf.Max(w, h), num3) * 57.29578f * 1.6f, 60f, 140f);
				light.range = Mathf.Clamp(h * 1.8f + num3, 1f, 6f);
				light.intensity = 1.6f * num;
				gameObject2.AddComponent<GlowCull>().l = light;
			}
		}

		internal static Material DarkGlass()
		{
			if (dark == null)
			{
				dark = Look.Mat(new Color(0.16f, 0.16f, 0.17f), 120);
			}
			return dark;
		}

		internal static bool IsBright(Material m)
		{
			return m != null && glowMats.ContainsValue(m);
		}

		internal static Material Bright(Color c)
		{
			if (glowMats.TryGetValue(c, out var value) && value != null)
			{
				return value;
			}
			Shader shader = Unlit();
			if (shader == null)
			{
				return Look.Mat(c, 8);
			}
			Texture2D texture2D = new Texture2D(4, 4, TextureFormat.RGBA32, false);
			Color32[] array = new Color32[16];
			Color32 color = c;
			color.a = byte.MaxValue;
			for (int i = 0; i < 16; i++)
			{
				array[i] = color;
			}
			texture2D.SetPixels32(array);
			texture2D.Apply(false);
			texture2D.hideFlags = HideFlags.DontUnloadUnusedAsset;
			value = new Material(shader);
			value.mainTexture = texture2D;
			if (value.HasProperty("_Color"))
			{
				value.color = Color.white;
			}
			if (value.HasProperty("_Illum"))
			{
				value.SetTexture("_Illum", texture2D);
			}
			value.hideFlags = HideFlags.DontUnloadUnusedAsset;
			glowMats[c] = value;
			return value;
		}

		private static GameObject Bar(Transform parent, Vector3 pos, Vector3 scale, Material m)
		{
			GameObject gameObject = new GameObject("Neon");
			gameObject.transform.SetParent(parent, false);
			gameObject.transform.localPosition = pos;
			gameObject.transform.localScale = scale;
			gameObject.AddComponent<MeshFilter>().sharedMesh = Box();
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = m;
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			return gameObject;
		}

		internal static Color NeonColor(string file, Texture2D img)
		{
			if (HasSingle)
			{
				return SingleCol;
			}
			if (Pick == 4)
			{
				return new Color(1f, 0.12f, 0.1f);
			}
			Color rgbColor = Average(file, img);
			Color.RGBToHSV(rgbColor, out var H, out var S, out var _);
			return Color.HSVToRGB(H, Mathf.Max(0.8f, S), 1f);
		}

		internal static Material TubeMat(Color c)
		{
			return Bright(Color.Lerp(c, Color.white, 0.25f));
		}

		internal static Material HaloMat(Color c)
		{
			if (haloBase == null)
			{
				return null;
			}
			if (!haloMats.TryGetValue(c, out var value) || value == null)
			{
				value = new Material(haloBase);
				Color color = c;
				color.a = 0.55f;
				if (value.HasProperty("_TintColor"))
				{
					value.SetColor("_TintColor", new Color(c.r * 0.5f, c.g * 0.5f, c.b * 0.5f, 0.5f));
				}
				if (value.HasProperty("_Color"))
				{
					value.color = color;
				}
				haloMats[c] = value;
			}
			return value;
		}

		internal static void AddUplight(Transform poster, float w, float h)
		{
			float num = ((cPower == null) ? 1f : cPower.Value);
			Material m = Look.Mat(new Color(0.1f, 0.1f, 0.11f), 80);
			Material m2 = Bright(new Color(1f, 0.95f, 0.85f));
			GameObject gameObject = new GameObject("Uplight");
			gameObject.transform.SetParent(poster, false);
			float num2 = (0f - h) * 0.5f - 0.09f;
			Part(gameObject.transform, new Vector3(0f, num2 - 0.03f, -0.04f), new Vector3(0.05f, 0.012f, 0.06f), m, Quaternion.identity);
			Part(gameObject.transform, new Vector3(0f, num2, -0.06f), new Vector3(0.06f, 0.05f, 0.05f), m, Quaternion.Euler(35f, 0f, 0f));
			Part(gameObject.transform, new Vector3(0f, num2 + 0.012f, -0.07f), new Vector3(0.045f, 0.035f, 0.004f), m2, Quaternion.Euler(35f, 0f, 0f));
			if (!(num <= 0.01f))
			{
				GameObject gameObject2 = new GameObject("UpLight");
				gameObject2.transform.SetParent(gameObject.transform, false);
				gameObject2.transform.localPosition = new Vector3(0f, num2 + 0.02f, -0.12f);
				gameObject2.transform.localRotation = Quaternion.LookRotation(new Vector3(0f, h * 0.7f, 0.12f), Vector3.up);
				Light light = gameObject2.AddComponent<Light>();
				light.type = LightType.Spot;
				light.shadows = LightShadows.None;
				light.color = new Color(1f, 0.96f, 0.9f);
				light.spotAngle = 70f;
				light.range = Mathf.Clamp(h * 2f, 1.2f, 6f);
				light.intensity = 2.2f * num;
				gameObject2.AddComponent<GlowCull>().l = light;
			}
		}

		internal static void AddFire(Transform poster, float w, float h, int seed)
		{
			float num = ((cPower == null) ? 1f : cPower.Value);
			if (!(num <= 0.01f))
			{
				GameObject gameObject = new GameObject("FireLight");
				gameObject.transform.SetParent(poster, false);
				gameObject.transform.localPosition = new Vector3(0f, (0f - h) * 0.55f, -0.5f);
				Light light = gameObject.AddComponent<Light>();
				light.type = LightType.Point;
				light.shadows = LightShadows.None;
				light.color = new Color(1f, 0.5f, 0.15f);
				light.range = Mathf.Clamp(Mathf.Max(w, h) * 2.5f, 1.5f, 6f);
				light.intensity = 1.6f * num;
				gameObject.AddComponent<GlowCull>().l = light;
				FireFlicker fireFlicker = gameObject.AddComponent<FireFlicker>();
				fireFlicker.l = light;
				fireFlicker.baseI = light.intensity;
				fireFlicker.seed = seed;
			}
		}

		internal static void AddNeon(Transform poster, string file, Texture2D img, float w, float h, bool broken, int seed)
		{
			Color color = NeonColor(file, img);
			Material m = TubeMat(color);
			GameObject gameObject = new GameObject("NeonFrame");
			gameObject.transform.SetParent(poster, false);
			float num = Mathf.Clamp(Mathf.Min(w, h) * 0.018f, 0.009f, 0.02f);
			float num2 = 0.03f;
			float num3 = w * 0.5f + num2;
			float num4 = h * 0.5f + num2;
			float num5 = -0.015f;
			float num6 = num * 9f;
			Halo(gameObject.transform, new Vector3(0f, num4, num5 + 0.002f), 2f * num3 + num6, num6, 0f, color);
			Halo(gameObject.transform, new Vector3(0f, 0f - num4, num5 + 0.002f), 2f * num3 + num6, num6, 0f, color);
			Halo(gameObject.transform, new Vector3(0f - num3, 0f, num5 + 0.002f), 2f * num4 + num6, num6, 90f, color);
			Halo(gameObject.transform, new Vector3(num3, 0f, num5 + 0.002f), 2f * num4 + num6, num6, 90f, color);
			Bar(gameObject.transform, new Vector3(0f, num4, num5), new Vector3(2f * num3 + num, num, num), m);
			Bar(gameObject.transform, new Vector3(0f, 0f - num4, num5), new Vector3(2f * num3 + num, num, num), m);
			Bar(gameObject.transform, new Vector3(0f - num3, 0f, num5), new Vector3(num, 2f * num4, num), m);
			Bar(gameObject.transform, new Vector3(num3, 0f, num5), new Vector3(num, 2f * num4, num), m);
			Material m2 = Look.Mat(new Color(0.1f, 0.1f, 0.11f), 40);
			Vector2[] array = new Vector2[4]
			{
				new Vector2(0f - num3, num4),
				new Vector2(num3, num4),
				new Vector2(0f - num3, 0f - num4),
				new Vector2(num3, 0f - num4)
			};
			for (int i = 0; i < array.Length; i++)
			{
				Vector2 vector = array[i];
				Bar(gameObject.transform, new Vector3(vector.x, vector.y, -0.006f), new Vector3(num * 2.2f, num * 2.2f, 0.012f), m2).name = "Clip";
			}
			float num7 = ((cPower == null) ? 1f : cPower.Value);
			Light light = null;
			if (num7 > 0.01f)
			{
				GameObject gameObject2 = new GameObject("NeonLight");
				gameObject2.transform.SetParent(gameObject.transform, false);
				gameObject2.transform.localPosition = new Vector3(0f, 0f, 0f - Mathf.Clamp(Mathf.Max(w, h) * 0.25f, 0.15f, 0.6f));
				light = gameObject2.AddComponent<Light>();
				light.type = LightType.Point;
				light.shadows = LightShadows.None;
				light.color = color;
				light.range = Mathf.Clamp(Mathf.Max(w, h) * 2.8f, 1.2f, 7f);
				light.intensity = 1.8f * num7;
				gameObject2.AddComponent<GlowCull>().l = light;
			}
			if (broken)
			{
				NeonFlicker neonFlicker = gameObject.AddComponent<NeonFlicker>();
				neonFlicker.l = light;
				neonFlicker.seed = seed;
			}
		}

		private static void Halo(Transform parent, Vector3 pos, float len, float wid, float ang, Color c)
		{
			Halo(parent, pos, len, wid, ang, c, false);
		}

		private static void Halo(Transform parent, Vector3 pos, float len, float wid, float ang, Color c, bool round)
		{
			if (!haloTried)
			{
				haloTried = true;
				Shader shader = null;
				string[] array = new string[4] { "Legacy Shaders/Particles/Additive", "Particles/Additive", "Sprites/Default", "UI/Default" };
				foreach (string name in array)
				{
					shader = Shader.Find(name);
					if (shader != null)
					{
						break;
					}
				}
				if (shader != null)
				{
					Texture2D texture2D = new Texture2D(4, 64, TextureFormat.RGBA32, false);
					Color32[] array2 = new Color32[256];
					for (int j = 0; j < 64; j++)
					{
						float num = Mathf.Abs(((float)j + 0.5f) / 64f * 2f - 1f);
						float num2 = Mathf.Pow(1f - num, 2.2f);
						for (int k = 0; k < 4; k++)
						{
							ref Color32 reference = ref array2[j * 4 + k];
							reference = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(num2 * 255f));
						}
					}
					texture2D.SetPixels32(array2);
					texture2D.Apply(false);
					texture2D.wrapMode = TextureWrapMode.Clamp;
					texture2D.hideFlags = HideFlags.DontUnloadUnusedAsset;
					haloBase = new Material(shader);
					haloBase.mainTexture = texture2D;
					haloBase.hideFlags = HideFlags.DontUnloadUnusedAsset;
				}
				Mesh mesh = new Mesh();
				mesh.name = "HaloQuad";
				haloQuad = mesh;
				haloQuad.vertices = new Vector3[4]
				{
					new Vector3(-0.5f, -0.5f, 0f),
					new Vector3(0.5f, -0.5f, 0f),
					new Vector3(0.5f, 0.5f, 0f),
					new Vector3(-0.5f, 0.5f, 0f)
				};
				haloQuad.uv = new Vector2[4]
				{
					Vector2.zero,
					Vector2.right,
					Vector2.one,
					Vector2.up
				};
				haloQuad.triangles = new int[6] { 0, 2, 1, 0, 3, 2 };
				haloQuad.RecalculateNormals();
				haloQuad.RecalculateBounds();
				haloQuad.hideFlags = HideFlags.DontUnloadUnusedAsset;
			}
			if (haloBase == null)
			{
				return;
			}
			if (round && roundBase == null)
			{
				Texture2D texture2D2 = new Texture2D(64, 64, TextureFormat.RGBA32, false);
				Color32[] array3 = new Color32[4096];
				for (int l = 0; l < 64; l++)
				{
					for (int m = 0; m < 64; m++)
					{
						float num3 = ((float)m + 0.5f) / 64f * 2f - 1f;
						float num4 = ((float)l + 0.5f) / 64f * 2f - 1f;
						float num5 = Mathf.Clamp01(Mathf.Sqrt(num3 * num3 + num4 * num4));
						ref Color32 reference2 = ref array3[l * 64 + m];
						reference2 = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(Mathf.Pow(1f - num5, 2.5f) * 255f));
					}
				}
				texture2D2.SetPixels32(array3);
				texture2D2.Apply(false);
				texture2D2.wrapMode = TextureWrapMode.Clamp;
				texture2D2.hideFlags = HideFlags.DontUnloadUnusedAsset;
				roundBase = new Material(haloBase);
				roundBase.mainTexture = texture2D2;
				roundBase.hideFlags = HideFlags.DontUnloadUnusedAsset;
			}
			Dictionary<Color, Material> dictionary = ((!round) ? haloMats : roundMats);
			if (!dictionary.TryGetValue(c, out var value) || value == null)
			{
				value = new Material((!round) ? haloBase : roundBase);
				Color color = c;
				color.a = 0.55f;
				if (value.HasProperty("_TintColor"))
				{
					value.SetColor("_TintColor", new Color(c.r * 0.5f, c.g * 0.5f, c.b * 0.5f, 0.5f));
				}
				if (value.HasProperty("_Color"))
				{
					value.color = color;
				}
				dictionary[c] = value;
			}
			GameObject gameObject = new GameObject("Halo");
			gameObject.transform.SetParent(parent, false);
			gameObject.transform.localPosition = pos;
			gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, ang);
			gameObject.transform.localScale = new Vector3(len, wid, 1f);
			gameObject.AddComponent<MeshFilter>().sharedMesh = haloQuad;
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = value;
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			meshRenderer.receiveShadows = false;
		}

		internal static void AddString(Transform poster, float w, float h, int seed)
		{
			AddString(poster, w, h, seed, false);
		}

		internal static void AddString(Transform poster, float w, float h, int seed, bool frame)
		{
			System.Random random = new System.Random(seed);
			Color[] array = new Color[5]
			{
				new Color(1f, 0.25f, 0.2f),
				new Color(0.25f, 1f, 0.35f),
				new Color(0.3f, 0.5f, 1f),
				new Color(1f, 0.85f, 0.25f),
				new Color(1f, 0.4f, 0.9f)
			};
			bool flag = random.NextDouble() < 0.35;
			if (Pick == 1 || Pick == 4)
			{
				flag = false;
			}
			else if (Pick >= 2)
			{
				flag = false;
			}
			if (Pick == 4)
			{
				array = new Color[3]
				{
					new Color(1f, 0.12f, 0.1f),
					new Color(0.1f, 0.9f, 0.25f),
					new Color(1f, 0.8f, 0.2f)
				};
			}
			else if (HasSingle)
			{
				array = new Color[1] { SingleCol };
			}
			GameObject gameObject = new GameObject("StringLights");
			gameObject.transform.SetParent(poster, false);
			float num = w + 0.12f;
			float num2 = h * 0.5f + 0.04f;
			float num3 = Mathf.Clamp(w * 0.08f, 0.03f, 0.12f);
			List<Vector3> list = new List<Vector3>();
			if (!frame)
			{
				int num4 = Mathf.Clamp(Mathf.RoundToInt(num / 0.09f), 5, 40);
				for (int i = 0; i <= num4; i++)
				{
					float num5 = (float)i / (float)num4;
					list.Add(new Vector3((0f - num) * 0.5f + num5 * num, num2 - num3 * 4f * num5 * (1f - num5), -0.02f));
				}
			}
			else
			{
				float num6 = w * 0.5f + 0.045f;
				float num7 = h * 0.5f + 0.045f;
				float num8 = 4f * (num6 + num7);
				int num9 = Mathf.Clamp(Mathf.RoundToInt(num8 / 0.085f), 12, 90);
				for (int j = 0; j < num9; j++)
				{
					float num10 = num8 * (float)j / (float)num9;
					Vector2 vector;
					Vector2 vector2;
					if (num10 < 2f * num6)
					{
						vector = new Vector2(0f - num6 + num10, num7);
						vector2 = Vector2.up;
					}
					else if ((num10 -= 2f * num6) < 2f * num7)
					{
						vector = new Vector2(num6, num7 - num10);
						vector2 = Vector2.right;
					}
					else if ((num10 -= 2f * num7) < 2f * num6)
					{
						vector = new Vector2(num6 - num10, 0f - num7);
						vector2 = Vector2.down;
					}
					else
					{
						num10 -= 2f * num6;
						vector = new Vector2(0f - num6, 0f - num7 + num10);
						vector2 = Vector2.left;
					}
					float num11 = Mathf.Abs(Mathf.Sin((float)j * MathF.PI / 3f)) * 0.012f;
					vector += vector2 * num11;
					list.Add(new Vector3(vector.x, vector.y, -0.02f));
				}
				list.Add(list[0]);
			}
			Material sharedMaterial = Look.Mat(new Color(0.05f, 0.06f, 0.05f), 30);
			List<int> list2 = new List<int>();
			List<GameObject> list3 = new List<GameObject>();
			List<Renderer> list4 = new List<Renderer>();
			List<Material> list5 = new List<Material>();
			List<Material> list6 = new List<Material>();
			for (int k = 0; k < list.Count; k++)
			{
				Vector3 vector3 = list[k];
				if (k > 0)
				{
					Vector3 vector4 = list[k - 1];
					Vector3 localPosition = (vector4 + vector3) * 0.5f;
					Vector3 vector5 = vector3 - vector4;
					GameObject gameObject2 = new GameObject("Wire");
					gameObject2.transform.SetParent(gameObject.transform, false);
					gameObject2.transform.localPosition = localPosition;
					gameObject2.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(vector5.y, vector5.x) * 57.29578f);
					gameObject2.transform.localScale = new Vector3(vector5.magnitude, 0.0045f, 0.0045f);
					gameObject2.AddComponent<MeshFilter>().sharedMesh = Box();
					MeshRenderer meshRenderer = gameObject2.AddComponent<MeshRenderer>();
					meshRenderer.sharedMaterial = sharedMaterial;
					meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
				}
				if ((frame || (k != 0 && k != list.Count - 1)) && (!frame || k != list.Count - 1))
				{
					Color color = ((!flag) ? array[(k + seed) % array.Length] : new Color(1f, 0.82f, 0.55f));
					GameObject gameObject3 = new GameObject("Hang");
					gameObject3.transform.SetParent(gameObject.transform, false);
					gameObject3.transform.localPosition = vector3;
					gameObject3.transform.localRotation = Quaternion.Euler(0f, 0f, (float)(random.NextDouble() * 30.0 - 15.0));
					GameObject gameObject4 = new GameObject("Socket");
					gameObject4.transform.SetParent(gameObject3.transform, false);
					gameObject4.transform.localPosition = new Vector3(0f, -0.008f, 0f);
					gameObject4.transform.localScale = new Vector3(0.009f, 0.007f, 0.009f);
					gameObject4.AddComponent<MeshFilter>().sharedMesh = Cyl();
					MeshRenderer meshRenderer2 = gameObject4.AddComponent<MeshRenderer>();
					meshRenderer2.sharedMaterial = sharedMaterial;
					meshRenderer2.shadowCastingMode = ShadowCastingMode.Off;
					GameObject gameObject5 = new GameObject("Bulb");
					gameObject5.transform.SetParent(gameObject3.transform, false);
					gameObject5.transform.localPosition = new Vector3(0f, -0.025f, 0f);
					gameObject5.transform.localScale = new Vector3(0.016f, 0.024f, 0.016f);
					gameObject5.AddComponent<MeshFilter>().sharedMesh = Sphere();
					MeshRenderer meshRenderer3 = gameObject5.AddComponent<MeshRenderer>();
					meshRenderer3.sharedMaterial = Bright(color);
					meshRenderer3.shadowCastingMode = ShadowCastingMode.Off;
					Halo(gameObject3.transform, new Vector3(0f, -0.025f, 0.004f), 0.07f, 0.07f, 0f, color, true);
					Transform transform = gameObject3.transform.Find("Halo");
					list3.Add((!(transform != null)) ? null : transform.gameObject);
					list4.Add(meshRenderer3);
					list5.Add(Bright(color));
					list6.Add(Bright(color * 0.25f));
					list2.Add(k);
				}
			}
			float num12 = ((cPower == null) ? 1f : cPower.Value);
			Light l = null;
			Light[] array2 = new Light[list4.Count];
			if (num12 > 0.01f && list4.Count > 0)
			{
				int num13 = ((!frame) ? Mathf.Clamp(list4.Count / 3, 2, 5) : Mathf.Clamp(list4.Count / 5, 4, 8));
				if (frame)
				{
					num = 2f * (w + h);
				}
				for (int m = 0; m < num13; m++)
				{
					int num14 = Mathf.Clamp(Mathf.RoundToInt(((float)m + 0.5f) * (float)list4.Count / (float)num13 - 0.5f), 0, list4.Count - 1);
					GameObject gameObject6 = new GameObject("BulbLight");
					gameObject6.transform.SetParent(list4[num14].transform, false);
					gameObject6.transform.localPosition = Vector3.zero;
					gameObject6.transform.SetParent(gameObject.transform, true);
					gameObject6.transform.localPosition += new Vector3(0f, 0f, -0.08f);
					Light light = gameObject6.AddComponent<Light>();
					light.type = LightType.Point;
					light.shadows = LightShadows.None;
					Color color2 = ((!list5[num14].HasProperty("_MainTex") || !(list5[num14].mainTexture is Texture2D)) ? Color.white : ((Texture2D)list5[num14].mainTexture).GetPixel(0, 0));
					light.color = color2;
					light.range = Mathf.Clamp(num / (float)num13 * 1.4f, 0.5f, 1.6f);
					light.intensity = 0.9f * num12;
					gameObject6.AddComponent<GlowCull>().l = light;
					array2[num14] = light;
				}
			}
			Twinkle twinkle = gameObject.AddComponent<Twinkle>();
			twinkle.lights = array2;
			twinkle.halos = list3.ToArray();
			twinkle.bulbs = list4.ToArray();
			twinkle.on = list5.ToArray();
			twinkle.off = list6.ToArray();
			twinkle.l = l;
			twinkle.seed = seed;
		}

		internal static void AddLight(Transform poster, string file, Texture2D img, float w, float h)
		{
			float num = ((cPower == null) ? 1f : cPower.Value);
			if (!(num <= 0.01f))
			{
				GameObject gameObject = new GameObject("Backlight");
				gameObject.transform.SetParent(poster, false);
				gameObject.transform.localPosition = new Vector3(0f, 0f, 0f - Mathf.Clamp(Mathf.Max(w, h) * 0.35f, 0.2f, 0.8f));
				Light light = gameObject.AddComponent<Light>();
				light.type = LightType.Point;
				light.shadows = LightShadows.None;
				light.color = ((!HasSingle) ? Average(file, img) : SingleCol);
				light.range = Mathf.Clamp(Mathf.Max(w, h) * 2.2f, 1f, 5f);
				light.intensity = 0.9f * num;
				light.renderMode = LightRenderMode.Auto;
				gameObject.AddComponent<GlowCull>().l = light;
			}
		}
	}
}
