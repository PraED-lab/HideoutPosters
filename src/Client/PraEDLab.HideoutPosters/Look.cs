using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using UnityEngine;
using UnityEngine.Rendering;

namespace PraEDLab.HideoutPosters
{
	internal static class Look
	{
		internal class L
		{
			public int Fix;

			public bool Four;

			public int CurlCorner = -1;

			public float Wave;

			public float P1;

			public float P2;

			public float K1;

			public float K2;

			public Color Pin;

			public Color Tape;

			public float[] TapeAng = new float[4];

			public bool Flat;

			public int Curl2 = -1;

			public Color Mag;

			public Color Washi;
		}

		internal static ConfigEntry<string> cFix;

		internal static ConfigEntry<bool> cWave;

		internal static ConfigEntry<bool> cCurl;

		internal static ConfigEntry<float> cWaveK;

		private static readonly Color[] PinCols = new Color[6]
		{
			new Color(0.75f, 0.1f, 0.08f),
			new Color(0.12f, 0.25f, 0.7f),
			new Color(0.85f, 0.75f, 0.1f),
			new Color(0.9f, 0.9f, 0.88f),
			new Color(0.12f, 0.5f, 0.2f),
			new Color(0.7f, 0.6f, 0.3f)
		};

		private static readonly Color[] TapeCols = new Color[4]
		{
			new Color(0.86f, 0.81f, 0.64f),
			new Color(0.82f, 0.78f, 0.6f),
			new Color(0.58f, 0.59f, 0.6f),
			new Color(0.9f, 0.9f, 0.88f)
		};

		internal static readonly string[] FixNames = new string[17]
		{
			"AUTO", "4 PINS", "2 PINS", "4 TAPE", "2 TAPE", "NAILS", "STAPLES", "BINDER CLIPS", "MAGNETS", "DUCT TAPE",
			"NONE", "CLOTHESPINS", "HANGING STRING", "WASHI TAPE", "CHEWING GUM", "TAPE X", "BOLTS"
		};

		internal static readonly string[] CurlNames = new string[7] { "AUTO", "FLAT", "BOTTOM LEFT", "BOTTOM RIGHT", "TOP LEFT", "TOP RIGHT", "BOTH BOTTOM" };

		private static Mesh pinMesh;

		private static Mesh tapeMesh;

		private static readonly Dictionary<Color, Material> mats = new Dictionary<Color, Material>();

		private static Shader cutSh;

		private static bool cutTried;

		private static Material shadowMat;

		private static bool shadowTried;

		private static Mesh cylM;

		private static Mesh cubeM;

		internal static void Bind(ConfigFile c)
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected Obj, but got Unknown
			cFix = c.Bind<string>("Look", "Fixings", "Random", new ConfigDescription("How free and raid posters hold on the wall", (AcceptableValueBase)(object)new AcceptableValueList<string>(new string[4] { "Random", "Pins", "Tape", "None" }), Array.Empty<object>()));
			cCurl = c.Bind<bool>("Look", "Curled corner", true, "One corner sometimes comes unstuck from the wall");
			EventHandler eventHandler = (object a, EventArgs b) =>
			{
				try
				{
					FreePlace.Resize(null);
				}
				catch
				{
				}
			};
			cFix.SettingChanged += eventHandler;
			cCurl.SettingChanged += eventHandler;
		}

		internal static void Choose(L l, int fix, int curl)
		{
			switch (fix)
			{
			case 1:
				l.Fix = 1;
				l.Four = true;
				break;
			case 2:
				l.Fix = 1;
				l.Four = false;
				break;
			case 3:
				l.Fix = 2;
				l.Four = true;
				break;
			case 4:
				l.Fix = 2;
				l.Four = false;
				break;
			case 5:
				l.Fix = 3;
				break;
			case 6:
				l.Fix = 4;
				break;
			case 7:
				l.Fix = 5;
				l.Four = false;
				break;
			case 8:
				l.Fix = 6;
				break;
			case 9:
				l.Fix = 7;
				break;
			case 10:
				l.Fix = 0;
				break;
			case 11:
				l.Fix = 8;
				break;
			case 12:
				l.Fix = 9;
				break;
			case 13:
				l.Fix = 2;
				l.Four = true;
				l.Tape = l.Washi;
				break;
			case 14:
				l.Fix = 10;
				break;
			case 15:
				l.Fix = 11;
				break;
			case 16:
				l.Fix = 12;
				break;
			}
			l.Curl2 = -1;
			switch (curl)
			{
			case 1:
				l.CurlCorner = -1;
				return;
			case 2:
			case 3:
			case 4:
			case 5:
				l.CurlCorner = curl - 2;
				return;
			}
			if (curl == 6)
			{
				l.CurlCorner = 0;
				l.Curl2 = 1;
			}
		}

		internal static L Roll(int seed)
		{
			System.Random random = new System.Random(seed);
			L l = new L();
			string text = ((cFix == null) ? "Random" : cFix.Value);
			double num = random.NextDouble();
			int fix;
			switch (text)
			{
			case "Pins":
				fix = 1;
				break;
			case "Tape":
				fix = 2;
				break;
			case "None":
				fix = 0;
				break;
			default:
				fix = ((num < 0.3) ? 1 : ((!(num < 0.6)) ? ((!(num < 0.75)) ? ((!(num < 0.85)) ? ((!(num < 0.95)) ? 5 : 7) : 3) : 4) : 2));
				break;
			}
			l.Fix = fix;
			l.Four = random.NextDouble() < 0.55;
			if (cCurl == null || cCurl.Value)
			{
				double num2 = random.NextDouble();
				if (l.Fix == 0 || !l.Four)
				{
					if (num2 < 0.7)
					{
						l.CurlCorner = ((l.Fix != 0) ? random.Next(2) : random.Next(4));
					}
				}
				else if (num2 < 0.25)
				{
					l.CurlCorner = random.Next(4);
				}
			}
			l.Wave = 0f;
			random.NextDouble();
			l.P1 = (float)random.NextDouble() * 6.28f;
			l.P2 = (float)random.NextDouble() * 6.28f;
			l.K1 = 1f + (float)random.NextDouble() * 2f;
			l.K2 = 1f + (float)random.NextDouble() * 2f;
			l.Washi = (new Color[5]
			{
				new Color(0.95f, 0.6f, 0.7f),
				new Color(0.55f, 0.8f, 0.95f),
				new Color(0.7f, 0.9f, 0.6f),
				new Color(0.98f, 0.85f, 0.5f),
				new Color(0.8f, 0.7f, 0.95f)
			})[random.Next(5)];
			l.Mag = (new Color[5]
			{
				new Color(0.8f, 0.12f, 0.1f),
				new Color(0.12f, 0.3f, 0.8f),
				new Color(0.95f, 0.8f, 0.1f),
				new Color(0.08f, 0.08f, 0.09f),
				new Color(0.15f, 0.6f, 0.25f)
			})[random.Next(5)];
			l.Pin = PinCols[random.Next(PinCols.Length)];
			l.Tape = TapeCols[random.Next(TapeCols.Length)];
			for (int i = 0; i < 4; i++)
			{
				l.TapeAng[i] = (float)(random.NextDouble() * 20.0 - 10.0);
			}
			return l;
		}

		private static Vector2 Corner(int c, float x, float y)
		{
			return new Vector2((c % 2 != 0) ? x : (0f - x), (c >= 2) ? y : (0f - y));
		}

		internal static Mesh Paper(float aspect, float scale, L l, out float w, out float h)
		{
			float num = 0.995f * scale;
			if (aspect >= 1f)
			{
				w = num;
				h = num / aspect;
			}
			else
			{
				h = num;
				w = num * aspect;
			}
			int num2 = (l.Flat ? 1 : 24);
			float num3 = w * 0.5f;
			float num4 = h * 0.5f;
			float num5 = ((!l.Flat) ? (-0.006f) : (-0.003f));
			float num6 = Mathf.Min(w, h);
			Vector3[] array = new Vector3[(num2 + 1) * (num2 + 1)];
			Vector2[] array2 = new Vector2[array.Length];
			Color32[] array3 = new Color32[array.Length];
			float num7 = Mathf.Clamp(num6 * 0.2f, 0.05f, 0.18f);
			Vector2 vector = ((l.CurlCorner < 0) ? Vector2.zero : Corner(l.CurlCorner, num3, num4));
			for (int i = 0; i <= num2; i++)
			{
				for (int j = 0; j <= num2; j++)
				{
					float num8 = (float)j / (float)num2;
					float num9 = (float)i / (float)num2;
					float num10 = 0f - num3 + num8 * w;
					float num11 = 0f - num4 + num9 * h;
					float num12 = Mathf.Clamp01((Mathf.Min(Mathf.Min(num8, 1f - num8), Mathf.Min(num9, 1f - num9)) - 0.08f) * 6f);
					float num13 = ((cWaveK == null) ? 1f : cWaveK.Value);
					float num14 = l.Wave * num13 * 0.012f * Mathf.Clamp(num6, 0.4f, 1.2f) * num12 * (0.55f + 0.45f * Mathf.Sin(num8 * MathF.PI * (l.K1 + 1f) + l.P1)) * (0.55f + 0.45f * Mathf.Sin(num9 * MathF.PI * (l.K2 + 1.5f) + l.P2)) + l.Wave * num13 * 0.003f * num12 * Mathf.Sin(num8 * 17f + num9 * 11f + l.P1);
					float num15 = 0f;
					if (l.CurlCorner >= 0)
					{
						float num16 = Mathf.Abs(num10 - vector.x);
						float num17 = Mathf.Abs(num11 - vector.y);
						float num18 = (num16 + num17) * 0.7071f;
						float num19 = Mathf.Clamp01(1f - num18 / num7);
						num15 = num7 * 0.55f * num19 * num19;
					}
					if (l.Curl2 >= 0)
					{
						Vector2 vector2 = Corner(l.Curl2, num3, num4);
						float num20 = Mathf.Abs(num10 - vector2.x);
						float num21 = Mathf.Abs(num11 - vector2.y);
						float num22 = (num20 + num21) * 0.7071f;
						float num23 = Mathf.Clamp01(1f - num22 / num7);
						num15 = Mathf.Max(num15, num7 * 0.55f * num23 * num23);
					}
					int num24 = i * (num2 + 1) + j;
					ref Vector3 reference = ref array[num24];
					reference = new Vector3(num10, num11, num5 - num14 - num15);
					ref Vector2 reference2 = ref array2[num24];
					reference2 = new Vector2(num8, num9);
					ref Color32 reference3 = ref array3[num24];
					reference3 = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
				}
			}
			int[] array4 = new int[num2 * num2 * 6];
			int num25 = 0;
			for (int k = 0; k < num2; k++)
			{
				for (int m = 0; m < num2; m++)
				{
					int num26 = k * (num2 + 1) + m;
					int num27 = num26 + 1;
					int num28 = num26 + num2 + 1;
					int num29 = num28 + 1;
					array4[num25++] = num26;
					array4[num25++] = num29;
					array4[num25++] = num27;
					array4[num25++] = num26;
					array4[num25++] = num28;
					array4[num25++] = num29;
				}
			}
			Mesh mesh;
			if (l.Flat)
			{
				mesh = new Mesh();
				mesh.name = "HideoutPosterFree";
				Mesh mesh2 = mesh;
				mesh2.vertices = array;
				mesh2.uv = array2;
				mesh2.colors32 = array3;
				mesh2.triangles = array4;
				mesh2.RecalculateNormals();
				mesh2.RecalculateTangents();
				mesh2.RecalculateBounds();
				return mesh2;
			}
			int num30 = array.Length;
			Vector3[] array5 = new Vector3[num30 * 2];
			Vector2[] array6 = new Vector2[num30 * 2];
			Color32[] array7 = new Color32[num30 * 2];
			for (int n = 0; n < num30; n++)
			{
				ref Vector3 reference4 = ref array5[n];
				reference4 = array[n];
				ref Vector3 reference5 = ref array5[n + num30];
				reference5 = array[n];
				ref Vector2 reference6 = ref array6[n];
				reference6 = array2[n];
				ref Vector2 reference7 = ref array6[n + num30];
				reference7 = array2[n];
				ref Color32 reference8 = ref array7[n];
				reference8 = array3[n];
				ref Color32 reference9 = ref array7[n + num30];
				reference9 = array3[n];
			}
			int[] array8 = new int[array4.Length];
			for (int num31 = 0; num31 < array4.Length; num31 += 3)
			{
				array8[num31] = array4[num31] + num30;
				array8[num31 + 1] = array4[num31 + 2] + num30;
				array8[num31 + 2] = array4[num31 + 1] + num30;
			}
			mesh = new Mesh();
			mesh.name = "HideoutPosterFree";
			Mesh mesh3 = mesh;
			mesh3.vertices = array5;
			mesh3.uv = array6;
			mesh3.colors32 = array7;
			mesh3.subMeshCount = 2;
			mesh3.SetTriangles(array4, 0);
			mesh3.SetTriangles(array8, 1);
			mesh3.RecalculateNormals();
			mesh3.RecalculateTangents();
			mesh3.RecalculateBounds();
			return mesh3;
		}

		internal static Material Mat(Color c, byte gloss)
		{
			if (mats.TryGetValue(c, out var value) && value != null)
			{
				return value;
			}
			Texture2D texture2D = new Texture2D(4, 4, TextureFormat.RGBA32, false);
			Color32[] array = new Color32[16];
			Color32 color = c;
			color.a = gloss;
			for (int i = 0; i < 16; i++)
			{
				array[i] = color;
			}
			texture2D.SetPixels32(array);
			texture2D.Apply(false);
			texture2D.hideFlags = HideFlags.DontUnloadUnusedAsset;
			value = FreePlace.MakeMaterial(texture2D);
			if (value != null)
			{
				mats[c] = value;
			}
			return value;
		}

		private static Mesh PinMesh()
		{
			if (pinMesh != null)
			{
				return pinMesh;
			}
			List<Vector3> list = new List<Vector3>();
			List<int> list2 = new List<int>();
			list.Add(new Vector3(0f, 0f, -1f));
			for (int i = 0; i < 12; i++)
			{
				float f = (float)i * MathF.PI * 2f / 12f;
				list.Add(new Vector3(Mathf.Cos(f) * 0.75f, Mathf.Sin(f) * 0.75f, -0.75f));
			}
			for (int j = 0; j < 12; j++)
			{
				float f2 = (float)j * MathF.PI * 2f / 12f;
				list.Add(new Vector3(Mathf.Cos(f2), Mathf.Sin(f2), 0f));
			}
			for (int k = 0; k < 12; k++)
			{
				int num = 1 + k;
				int num2 = 1 + (k + 1) % 12;
				list2.Add(0);
				list2.Add(num2);
				list2.Add(num);
				int item = num + 12;
				int item2 = num2 + 12;
				list2.Add(num);
				list2.Add(num2);
				list2.Add(item2);
				list2.Add(num);
				list2.Add(item2);
				list2.Add(item);
			}
			Mesh mesh = new Mesh();
			mesh.name = "HideoutPosterPin";
			pinMesh = mesh;
			pinMesh.SetVertices(list);
			pinMesh.SetTriangles(list2, 0);
			Vector2[] uv = new Vector2[list.Count];
			pinMesh.uv = uv;
			pinMesh.RecalculateNormals();
			pinMesh.RecalculateBounds();
			pinMesh.hideFlags = HideFlags.DontUnloadUnusedAsset;
			return pinMesh;
		}

		private static Mesh TapeMesh()
		{
			if (tapeMesh != null)
			{
				return tapeMesh;
			}
			Mesh mesh = new Mesh();
			mesh.name = "HideoutPosterTape";
			tapeMesh = mesh;
			tapeMesh.vertices = new Vector3[4]
			{
				new Vector3(-0.5f, -0.5f, 0f),
				new Vector3(0.5f, -0.5f, 0f),
				new Vector3(0.5f, 0.5f, 0f),
				new Vector3(-0.5f, 0.5f, 0f)
			};
			tapeMesh.uv = new Vector2[4]
			{
				Vector2.zero,
				Vector2.right,
				Vector2.one,
				Vector2.up
			};
			tapeMesh.triangles = new int[6] { 0, 2, 1, 0, 3, 2 };
			tapeMesh.normals = new Vector3[4]
			{
				Vector3.back,
				Vector3.back,
				Vector3.back,
				Vector3.back
			};
			tapeMesh.RecalculateBounds();
			tapeMesh.hideFlags = HideFlags.DontUnloadUnusedAsset;
			return tapeMesh;
		}

		internal static Material StickerMat(Texture2D img)
		{
			if (!cutTried)
			{
				cutTried = true;
				Shader[] source = Resources.FindObjectsOfTypeAll<Shader>();
				List<string> source2 = (from x in source
					where x != null && x.name.IndexOf("cutout", StringComparison.OrdinalIgnoreCase) >= 0
					select x.name).Distinct().ToList();
				string[] array = new string[8] { "p0/Cutout/Reflective/Bumped Specular", "p0/Cutout/Reflective/Bumped Specular SMap", "p0/Cutout/Bumped Specular", "p0/Cutout/Bumped Diffuse", "p0/Cutout/Diffuse", "Legacy Shaders/Transparent/Cutout/Bumped Diffuse", "Legacy Shaders/Transparent/Cutout/Diffuse", "Transparent/Cutout/Diffuse" };
				foreach (string n in array)
				{
					cutSh = source.FirstOrDefault((Shader x) => x != null && x.name == n) ?? Shader.Find(n);
					if (cutSh != null)
					{
						break;
					}
				}
				if (cutSh == null)
				{
					Shader shader = source.FirstOrDefault((Shader x) => x != null && x.name.StartsWith("p0/Cutout", StringComparison.OrdinalIgnoreCase));
					if (shader != null)
					{
						cutSh = shader;
					}
				}
			}
			if (cutSh == null)
			{
				return FreePlace.MakeMaterial(img);
			}
			Material material = new Material(cutSh);
			material.mainTexture = img;
			material.mainTextureScale = Vector2.one;
			material.mainTextureOffset = Vector2.zero;
			if (material.HasProperty("_Cutoff"))
			{
				material.SetFloat("_Cutoff", 0.5f);
			}
			string[] array2 = new string[2] { "_ReflectColor", "_SpecColor" };
			foreach (string name in array2)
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
			return material;
		}

		internal static Material BackMat()
		{
			return Mat(new Color(0.86f, 0.84f, 0.78f), 8);
		}

		private static Material ShadowMat()
		{
			if (shadowTried)
			{
				return shadowMat;
			}
			shadowTried = true;
			Shader shader = null;
			string[] array = new string[4] { "Sprites/Default", "Legacy Shaders/Particles/Alpha Blended", "Particles/Alpha Blended", "UI/Default" };
			foreach (string name in array)
			{
				shader = Shader.Find(name);
				if (shader != null)
				{
					break;
				}
			}
			if (shader == null)
			{
				return null;
			}
			Texture2D texture2D = new Texture2D(64, 64, TextureFormat.RGBA32, true);
			Color32[] array2 = new Color32[4096];
			for (int j = 0; j < 64; j++)
			{
				for (int k = 0; k < 64; k++)
				{
					float num = ((float)k + 0.5f) / 64f * 2f - 1f;
					float num2 = ((float)j + 0.5f) / 64f * 2f - 1f;
					float num3 = Mathf.Clamp01(Mathf.Sqrt(num * num + num2 * num2));
					float num4 = (1f - num3) * (1f - num3);
					ref Color32 reference = ref array2[j * 64 + k];
					reference = new Color32(0, 0, 0, (byte)(num4 * 255f));
				}
			}
			texture2D.SetPixels32(array2);
			texture2D.Apply(true);
			texture2D.wrapMode = TextureWrapMode.Clamp;
			texture2D.hideFlags = HideFlags.DontUnloadUnusedAsset;
			shadowMat = new Material(shader);
			shadowMat.mainTexture = texture2D;
			if (shadowMat.HasProperty("_Color"))
			{
				shadowMat.color = new Color(1f, 1f, 1f, 0.55f);
			}
			shadowMat.hideFlags = HideFlags.DontUnloadUnusedAsset;
			return shadowMat;
		}

		private static void Shadow(Transform poster, Vector3 pos, float sx, float sy, float ang)
		{
			Material material = ShadowMat();
			if (!(material == null))
			{
				GameObject gameObject = new GameObject("Shadow");
				gameObject.transform.SetParent(poster, false);
				gameObject.transform.localPosition = pos;
				gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, ang);
				gameObject.transform.localScale = new Vector3(sx, sy, 1f);
				gameObject.AddComponent<MeshFilter>().sharedMesh = TapeMesh();
				MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
				meshRenderer.sharedMaterial = material;
				meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
				meshRenderer.receiveShadows = false;
			}
		}

		private static Mesh CylM()
		{
			if (cylM == null)
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
				cylM = gameObject.GetComponent<MeshFilter>().sharedMesh;
				UnityEngine.Object.Destroy(gameObject);
			}
			return cylM;
		}

		private static Mesh CubeM()
		{
			if (cubeM == null)
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
				cubeM = gameObject.GetComponent<MeshFilter>().sharedMesh;
				UnityEngine.Object.Destroy(gameObject);
			}
			return cubeM;
		}

		private static GameObject Piece(Transform parent, string name, Mesh mesh, Vector3 pos, Quaternion rot, Vector3 scale, Material mat)
		{
			GameObject gameObject = new GameObject(name);
			gameObject.transform.SetParent(parent, false);
			gameObject.transform.localPosition = pos;
			gameObject.transform.localRotation = rot;
			gameObject.transform.localScale = scale;
			gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = mat;
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			return gameObject;
		}

		private static void Extra(Transform poster, float w, float h, L l)
		{
			float num = w * 0.5f;
			float num2 = h * 0.5f;
			float num3 = Mathf.Min(w, h);
			Quaternion quaternion = Quaternion.Euler(90f, 0f, 0f);
			for (int i = 0; i < 4; i++)
			{
				Vector2 vector = Corner(i, num, num2);
				float num4 = Mathf.Sign(vector.x);
				float num5 = Mathf.Sign(vector.y);
				if (l.Fix == 3 && i != l.CurlCorner && i != l.Curl2)
				{
					float num6 = Mathf.Clamp(num3 * 0.03f, 0.012f, 0.025f);
					float num7 = 0.0045f;
					Vector3 pos = new Vector3(vector.x - num4 * num6, vector.y - num5 * num6, -0.0072f);
					Piece(poster, "Nail", CylM(), pos, quaternion, new Vector3(num7 * 2f, 0.0012f, num7 * 2f), Mat(new Color(0.42f, 0.42f, 0.44f), 110));
					Shadow(poster, new Vector3(pos.x + num7 * 0.4f, pos.y - num7 * 0.6f, -0.0064f), num7 * 4f, num7 * 4f, 0f);
				}
				if (l.Fix == 4 && i != l.CurlCorner && i != l.Curl2)
				{
					float num8 = Mathf.Clamp(num3 * 0.025f, 0.01f, 0.02f);
					Vector3 pos2 = new Vector3(vector.x - num4 * num8, vector.y - num5 * num8, -0.007f);
					float z = ((i != 0 && i != 3) ? (-45f) : 45f) + l.TapeAng[i];
					Piece(poster, "Staple", CubeM(), pos2, Quaternion.Euler(0f, 0f, z), new Vector3(0.014f, 0.0016f, 0.0012f), Mat(new Color(0.75f, 0.76f, 0.78f), 140));
				}
				if (l.Fix == 6 && i != l.CurlCorner && i != l.Curl2)
				{
					float num9 = Mathf.Clamp(num3 * 0.04f, 0.015f, 0.03f);
					float num10 = 0.011f;
					Vector3 pos3 = new Vector3(vector.x - num4 * num9, vector.y - num5 * num9, -0.0085f);
					Piece(poster, "Magnet", CylM(), pos3, quaternion, new Vector3(num10 * 2f, 0.0025f, num10 * 2f), Mat(l.Mag, 90));
					Shadow(poster, new Vector3(pos3.x + num10 * 0.3f, pos3.y - num10 * 0.5f, -0.0064f), num10 * 3.4f, num10 * 3.4f, 0f);
				}
			}
			if (l.Fix == 5)
			{
				Material mat = Mat(new Color(0.06f, 0.06f, 0.065f), 70);
				Material mat2 = Mat(new Color(0.7f, 0.71f, 0.73f), 150);
				float num11 = Mathf.Clamp(num3 * 0.09f, 0.03f, 0.05f);
				float[] array = new float[2] { -0.28f, 0.28f };
				foreach (float num12 in array)
				{
					Vector3 vector2 = new Vector3(w * num12, num2 - num11 * 0.3f, -0.009f);
					Piece(poster, "Clip", CubeM(), vector2, Quaternion.identity, new Vector3(num11, num11 * 0.6f, 0.006f), mat);
					Piece(poster, "ClipWire", CubeM(), vector2 + new Vector3((0f - num11) * 0.3f, num11 * 0.45f, -0.003f), Quaternion.Euler(-35f, 0f, 0f), new Vector3(0.0015f, num11 * 0.6f, 0.0015f), mat2);
					Piece(poster, "ClipWire", CubeM(), vector2 + new Vector3(num11 * 0.3f, num11 * 0.45f, -0.003f), Quaternion.Euler(-35f, 0f, 0f), new Vector3(0.0015f, num11 * 0.6f, 0.0015f), mat2);
					Shadow(poster, new Vector3(vector2.x + 0.003f, vector2.y - num11 * 0.35f, -0.0064f), num11 * 1.4f, num11 * 0.9f, 0f);
				}
			}
			if (l.Fix == 8)
			{
				Material mat3 = Mat(new Color(0.55f, 0.48f, 0.36f), 20);
				Material mat4 = Mat(new Color(0.72f, 0.56f, 0.36f), 30);
				Material mat5 = Mat(new Color(0.7f, 0.71f, 0.73f), 150);
				Material mat6 = Mat(new Color(0.4f, 0.4f, 0.42f), 110);
				float num13 = w + 0.16f;
				float num14 = num2 - 0.005f;
				Piece(poster, "Cord", CubeM(), new Vector3(0f, num14, -0.009f), Quaternion.identity, new Vector3(num13, 0.003f, 0.003f), mat3);
				float[] array2 = new float[2]
				{
					(0f - num13) * 0.5f,
					num13 * 0.5f
				};
				foreach (float x in array2)
				{
					Piece(poster, "Nail", CylM(), new Vector3(x, num14, -0.007f), quaternion, new Vector3(0.008f, 0.0012f, 0.008f), mat6);
				}
				float[] array3 = new float[2] { -0.3f, 0.3f };
				foreach (float num15 in array3)
				{
					Vector3 vector3 = new Vector3(w * num15, num14 - 0.012f, -0.0105f);
					float num16 = l.TapeAng[(!(num15 < 0f)) ? 1u : 0u] * 0.5f;
					Piece(poster, "Clothespin", CubeM(), vector3, Quaternion.Euler(0f, 0f, num16), new Vector3(0.011f, 0.07f, 0.007f), mat4);
					Piece(poster, "Spring", CubeM(), vector3 + new Vector3(0f, 0.008f, -0.004f), Quaternion.Euler(0f, 0f, num16), new Vector3(0.013f, 0.006f, 0.002f), mat5);
					Shadow(poster, new Vector3(vector3.x + 0.003f, vector3.y - 0.004f, -0.0064f), 0.025f, 0.08f, num16);
				}
			}
			if (l.Fix == 10 || l.Fix == 12)
			{
				for (int n = 0; n < 4; n++)
				{
					if (n != l.CurlCorner && n != l.Curl2)
					{
						Vector2 vector4 = Corner(n, num, num2);
						float num17 = Mathf.Sign(vector4.x);
						float num18 = Mathf.Sign(vector4.y);
						if (l.Fix == 10)
						{
							float num19 = Mathf.Clamp(num3 * 0.02f, 0.008f, 0.016f);
							float num20 = 0.012f + l.TapeAng[n] * 0.0004f;
							Piece(pos: new Vector3(vector4.x - num17 * num19, vector4.y - num18 * num19, -0.0075f), parent: poster, name: "Gum", mesh: Glow.SphereMesh(), rot: Quaternion.Euler(0f, 0f, l.TapeAng[n] * 4f), scale: new Vector3(num20 * 1.6f, num20 * 1.2f, num20 * 0.45f), mat: Mat(new Color(0.95f, 0.5f, 0.68f), 50));
							continue;
						}
						float num21 = Mathf.Clamp(num3 * 0.035f, 0.015f, 0.03f);
						Vector3 vector5 = new Vector3(vector4.x - num17 * num21, vector4.y - num18 * num21, -0.0075f);
						Piece(poster, "Washer", CylM(), vector5, quaternion, new Vector3(0.024f, 0.0015f, 0.024f), Mat(new Color(0.5f, 0.5f, 0.52f), 120));
						Piece(poster, "Bolt", CylM(), vector5 + new Vector3(0f, 0f, -0.004f), quaternion * Quaternion.Euler(0f, 30f, 0f), new Vector3(0.015f, 0.004f, 0.015f), Mat(new Color(0.35f, 0.33f, 0.3f), 90));
						Shadow(poster, new Vector3(vector5.x + 0.003f, vector5.y - 0.005f, -0.0064f), 0.04f, 0.04f, 0f);
					}
				}
			}
			if (l.Fix == 11)
			{
				Material mat7 = Mat(l.Tape, 14);
				float num22 = Mathf.Clamp(num3 * 0.16f, 0.06f, 0.13f);
				float num23 = num22 * 0.32f;
				for (int num24 = 0; num24 < 4; num24++)
				{
					if (num24 != l.CurlCorner && num24 != l.Curl2)
					{
						Vector2 vector6 = Corner(num24, num, num2);
						float num25 = ((num24 != 0 && num24 != 3) ? 45f : (-45f));
						for (int num26 = 0; num26 < 2; num26++)
						{
							float num27 = num25 + ((num26 != 0) ? 90f : 0f) + l.TapeAng[num24] * 0.5f;
							Piece(poster, "Tape", TapeMesh(), new Vector3(vector6.x, vector6.y, -0.0068f - (float)num26 * 0.0003f), Quaternion.Euler(0f, 0f, num27), new Vector3(num22, num23, 1f), mat7);
							Shadow(poster, new Vector3(vector6.x, vector6.y - num23 * 0.08f, -0.0064f), num22 * 1.08f, num23 * 1.5f, num27);
						}
					}
				}
			}
			if (l.Fix == 9)
			{
				Material mat8 = Mat(new Color(0.62f, 0.55f, 0.42f), 20);
				Material mat9 = Mat(new Color(0.4f, 0.4f, 0.42f), 110);
				Material mat10 = Mat(new Color(0.08f, 0.08f, 0.08f), 20);
				float num28 = num2 + Mathf.Clamp(h * 0.18f, 0.07f, 0.22f);
				float num29 = 0.02f;
				Piece(poster, "Nail", CylM(), new Vector3(0f, num28, -0.008f), quaternion, new Vector3(0.01f, 0.0015f, 0.01f), mat9);
				Shadow(poster, new Vector3(0.002f, num28 - 0.004f, -0.0064f), 0.025f, 0.025f, 0f);
				float[] array4 = new float[2] { -1f, 1f };
				foreach (float num31 in array4)
				{
					Vector2 vector7 = new Vector2(num31 * (num - num29), num2 - num29);
					Vector2 vector8 = new Vector2(0f, num28);
					Vector2 vector9 = (vector7 + vector8) * 0.5f;
					Vector2 vector10 = vector8 - vector7;
					Piece(poster, "String", CubeM(), new Vector3(vector9.x, vector9.y, -0.0085f), Quaternion.Euler(0f, 0f, Mathf.Atan2(vector10.y, vector10.x) * 57.29578f), new Vector3(vector10.magnitude, 0.0025f, 0.0025f), mat8);
					Piece(poster, "Eyelet", CylM(), new Vector3(vector7.x, vector7.y, -0.0068f), quaternion, new Vector3(0.008f, 0.0008f, 0.008f), mat10);
				}
			}
			if (l.Fix == 7)
			{
				Material mat11 = Mat(new Color(0.55f, 0.56f, 0.57f), 40);
				float num32 = Mathf.Clamp(num3 * 0.2f, 0.07f, 0.15f);
				float num33 = num32 * 0.45f;
				Vector3[] array5 = new Vector3[4]
				{
					new Vector3(0f, num2, 90f),
					new Vector3(0f, 0f - num2, 90f),
					new Vector3(0f - num, 0f, 0f),
					new Vector3(num, 0f, 0f)
				};
				for (int num34 = 0; num34 < 4; num34++)
				{
					Vector3 vector11 = array5[num34];
					float num35 = vector11.z + l.TapeAng[num34] * 0.6f;
					Piece(poster, "Tape", TapeMesh(), new Vector3(vector11.x, vector11.y, -0.0068f), Quaternion.Euler(0f, 0f, num35), new Vector3(num32, num33, 1f), mat11);
					Shadow(poster, new Vector3(vector11.x, vector11.y - num33 * 0.06f, -0.0064f), num32 * 1.05f, num33 * 1.4f, num35);
				}
			}
		}

		internal static void Fixings(Transform poster, float w, float h, L l)
		{
			float x = w * 0.5f;
			float y = h * 0.5f;
			float num = Mathf.Min(w, h);
			if (l.CurlCorner >= 0)
			{
				float num2 = Mathf.Clamp(num * 0.2f, 0.05f, 0.18f);
				Vector2 vector = Corner(l.CurlCorner, x, y);
				Vector2 vector2 = new Vector2(0f - Mathf.Sign(vector.x), 0f - Mathf.Sign(vector.y)) * num2 * 0.18f;
				Shadow(poster, new Vector3(vector.x + vector2.x, vector.y + vector2.y - num2 * 0.08f, -0.002f), num2 * 1.5f, num2 * 1.5f, 0f);
			}
			if (l.Curl2 >= 0)
			{
				float num3 = Mathf.Clamp(num * 0.2f, 0.05f, 0.18f);
				Vector2 vector3 = Corner(l.Curl2, x, y);
				Vector2 vector4 = new Vector2(0f - Mathf.Sign(vector3.x), 0f - Mathf.Sign(vector3.y)) * num3 * 0.18f;
				Shadow(poster, new Vector3(vector3.x + vector4.x, vector3.y + vector4.y - num3 * 0.08f, -0.002f), num3 * 1.5f, num3 * 1.5f, 0f);
			}
			if (l.Fix == 0)
			{
				return;
			}
			if (l.Fix >= 3)
			{
				Extra(poster, w, h, l);
				return;
			}
			for (int i = 0; i < 4; i++)
			{
				if ((l.Four || i >= 2) && i != l.CurlCorner && i != l.Curl2)
				{
					Vector2 vector5 = Corner(i, x, y);
					GameObject gameObject = new GameObject((l.Fix != 1) ? "Tape" : "Pin");
					gameObject.transform.SetParent(poster, false);
					MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
					meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
					MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
					if (l.Fix == 1)
					{
						float num4 = Mathf.Clamp(num * 0.035f, 0.012f, 0.03f);
						float num5 = Mathf.Clamp(num * 0.012f, 0.005f, 0.009f);
						Vector3 localPosition = new Vector3(vector5.x - Mathf.Sign(vector5.x) * num4, vector5.y - Mathf.Sign(vector5.y) * num4, -0.0068f);
						gameObject.transform.localPosition = localPosition;
						gameObject.transform.localScale = new Vector3(num5, num5, num5 * 0.9f);
						Shadow(poster, new Vector3(localPosition.x + num5 * 0.35f, localPosition.y - num5 * 0.55f, -0.0063f), num5 * 3.2f, num5 * 3.2f, 0f);
						meshFilter.sharedMesh = PinMesh();
						meshRenderer.sharedMaterial = Mat(l.Pin, 60);
					}
					else
					{
						float num6 = Mathf.Clamp(num * 0.16f, 0.06f, 0.13f);
						float num7 = num6 * 0.32f;
						gameObject.transform.localPosition = new Vector3(vector5.x, vector5.y, -0.0068f);
						float num8 = ((i != 0 && i != 3) ? 45f : (-45f)) + l.TapeAng[i];
						gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, num8);
						gameObject.transform.localScale = new Vector3(num6, num7, 1f);
						meshFilter.sharedMesh = TapeMesh();
						meshRenderer.sharedMaterial = Mat(l.Tape, 14);
						Shadow(poster, new Vector3(vector5.x, vector5.y - num7 * 0.08f, -0.0064f), num6 * 1.08f, num7 * 1.5f, num8);
					}
				}
			}
		}
	}
}
