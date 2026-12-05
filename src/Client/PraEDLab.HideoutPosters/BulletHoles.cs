using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BepInEx.Configuration;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering;

namespace PraEDLab.HideoutPosters
{
	public class BulletHoles : MonoBehaviour
	{
		private static int lastShotFrame = -1;

		private static Vector3 lastHit;

		private static float caliberK = 1f;

		private static bool buckshot;

		private static readonly HashSet<string> logged = new HashSet<string>();

		private static Material mat;

		private static Texture2D mat0Tex;

		internal static Texture2D holeTex;

		internal static ConfigEntry<float> cHoleSize;

		private static float HoleK => (cHoleSize == null) ? 1.5f : cHoleSize.Value;

		internal static void Patch()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected Obj, but got Unknown
			try
			{
				Harmony val = new Harmony("praedlab.hideoutposters.holes");
				HarmonyMethod val2 = new HarmonyMethod(typeof(BulletHoles).GetMethod("ShotPostfix", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
				Type[] source;
				try
				{
					source = typeof(GameWorld).Assembly.GetTypes();
				}
				catch (ReflectionTypeLoadException ex)
				{
					source = ex.Types.Where((Type t) => t != null).ToArray();
				}
				int num = 0;
				foreach (Type item in source.Where((Type t) => typeof(GameWorld).IsAssignableFrom(t)))
				{
					MethodInfo method = item.GetMethod("ShotDelegate", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (method != null && !method.IsAbstract)
					{
						MethodInfo methodInfo = method;
						HarmonyMethod val3 = val2;
						val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, val3, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
						num++;
					}
				}
			}
			catch (Exception ex2)
			{
				PostersPlugin.Log.LogWarning((object)("[impacts] " + ex2.Message));
			}
		}

		private static void ShotPostfix(Shot shotResult)
		{
			try
			{
				if (shotResult == null || !shotResult.IsFirstHit || (Time.frameCount == lastShotFrame && (shotResult.HitPoint - lastHit).sqrMagnitude < 1E-06f))
				{
					return;
				}
				lastShotFrame = Time.frameCount;
				lastHit = shotResult.HitPoint;
				Vector3 startPosition = shotResult.StartPosition;
				Vector3 hitPoint = shotResult.HitPoint;
				Vector3 vector = hitPoint - startPosition;
				float magnitude = vector.magnitude;
				if (!(magnitude < 0.2f))
				{
					vector /= magnitude;
					Weapon weapon = shotResult.Weapon as Weapon;
					ReadCaliber((weapon == null) ? string.Empty : weapon.AmmoCaliber);
					AmmoSize(shotResult.Ammo, (weapon == null) ? string.Empty : weapon.AmmoCaliber);
					Vector3 vector2 = shotResult.CurrentDirection;
					if (vector2.sqrMagnitude < 0.01f)
					{
						vector2 = vector;
					}
					vector2.Normalize();
					Vector3 o = hitPoint - vector2 * magnitude;
					FreePlace.HitPosters(o, vector2, magnitude + 0.02f);
					RaidPosters.HitPosters(o, vector2, magnitude + 0.02f);
				}
			}
			catch
			{
			}
		}

		internal static bool Blocked(Vector3 o, Vector3 d, float dist)
		{
			Vector3 origin = o + d * 0.25f;
			RaycastHit hitInfo;
			return dist > 0.3f && Physics.Raycast(origin, d, out hitInfo, dist - 0.3f, -1, QueryTriggerInteraction.Ignore) && hitInfo.distance < dist - 0.3f - 0.04f;
		}

		internal static List<Vector3> Parse(string s)
		{
			List<Vector3> list = new List<Vector3>();
			if (string.IsNullOrEmpty(s))
			{
				return list;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string[] array = s.Split(';');
			foreach (string text in array)
			{
				string[] array2 = text.Split(':');
				float result = 1f;
				if (array2.Length >= 2 && float.TryParse(array2[0], NumberStyles.Float, invariantCulture, out var result2) && float.TryParse(array2[1], NumberStyles.Float, invariantCulture, out var result3))
				{
					if (array2.Length >= 3)
					{
						float.TryParse(array2[2], NumberStyles.Float, invariantCulture, out result);
					}
					list.Add(new Vector3(result2, result3, result));
				}
			}
			return list;
		}

		internal static void ReadCaliber(string cal)
		{
			caliberK = 1f;
			buckshot = false;
			try
			{
				string text = (cal ?? string.Empty).ToLowerInvariant();
				if (text.Contains("12g") || text.Contains("20g") || text.Contains("23x75"))
				{
					caliberK = 0.5f;
				}
				else if (text.Contains("127") || text.Contains("86x70") || text.Contains("338") || text.Contains("40x46") || text.Contains("26x75"))
				{
					caliberK = 1.9f;
				}
				else if (text.Contains("762x54") || text.Contains("762x51") || text.Contains("68x51") || text.Contains("366") || text.Contains("9x39"))
				{
					caliberK = 1.35f;
				}
				else if (text.Contains("46x30") || text.Contains("57x28") || text.Contains("9x18") || text.Contains("762x25"))
				{
					caliberK = 0.75f;
				}
			}
			catch
			{
			}
		}

		private static object Member(object o, string name)
		{
			if (o == null)
			{
				return null;
			}
			Type type = o.GetType();
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy;
			FieldInfo field = type.GetField(name, bindingAttr);
			if (field != null)
			{
				return field.GetValue(o);
			}
			PropertyInfo property = type.GetProperty(name, bindingAttr);
			return (!(property != null)) ? null : property.GetValue(o, null);
		}

		private static void AmmoSize(Item ammo, string cal)
		{
			try
			{
				object obj = Member(ammo, "Template");
				if (obj != null)
				{
					float num = 0f;
					int num2 = 1;
					object obj2 = Member(obj, "BulletDiameterMilimeters");
					if (obj2 != null)
					{
						num = Convert.ToSingle(obj2);
					}
					object obj3 = Member(obj, "ProjectileCount");
					if (obj3 != null)
					{
						num2 = Convert.ToInt32(obj3);
					}
					object obj4 = Member(obj, "buckshotBullets");
					if (obj4 != null && Convert.ToInt32(obj4) > num2)
					{
						num2 = Convert.ToInt32(obj4);
					}
					string text = (cal ?? string.Empty).ToLowerInvariant();
					bool flag = text.Contains("12g") || text.Contains("20g") || text.Contains("23x75");
					if (num < 0.5f)
					{
						if (flag)
						{
							if (text.Contains("23x75"))
							{
								num = 23f;
							}
							else
							{
								num = ((!text.Contains("20g")) ? 18.5f : 15.6f);
							}
						}
						else
						{
							num = 9f * caliberK;
						}
					}
					if (num2 > 1)
					{
						num = Mathf.Min(num, 8.5f);
					}
					caliberK = Mathf.Clamp(num / 9f, 0.4f, 2.8f);
					string item = ((ammo == null) ? "?" : ammo.TemplateId.ToString());
					if (logged.Add(item))
					{
					}
				}
			}
			catch (Exception ex)
			{
				PostersPlugin.Log.LogWarning((object)("[impacts] munition : " + ex.Message));
			}
		}

		internal static void Impact(List<Vector3> holes, Vector2 uv, Vector3 size)
		{
			if (!buckshot)
			{
				holes.Add(new Vector3(uv.x, uv.y, caliberK * (0.85f + UnityEngine.Random.value * 0.3f)));
				return;
			}
			for (int i = 0; i < 8; i++)
			{
				Vector2 vector = UnityEngine.Random.insideUnitCircle * 0.09f;
				holes.Add(new Vector3(uv.x + vector.x / Mathf.Max(0.05f, size.x), uv.y + vector.y / Mathf.Max(0.05f, size.y), 0.45f + UnityEngine.Random.value * 0.15f));
			}
		}

		private static Material Mat()
		{
			if (mat != null)
			{
				return mat;
			}
			Texture2D texture2D = new Texture2D(256, 256, TextureFormat.RGBA32, false);
			Color32[] array = new Color32[65536];
			for (int i = 0; i < 4; i++)
			{
				System.Random random = new System.Random(11 + i * 97);
				int num = i % 2 * 128;
				int num2 = i / 2 * 128;
				int num3 = 9 + random.Next(10);
				float[] array2 = new float[num3];
				for (int j = 0; j < num3; j++)
				{
					array2[j] = 0.5f + (float)random.NextDouble() * (0.28f + (float)i * 0.04f);
				}
				float[] array3 = new float[3];
				for (int k = 0; k < 3; k++)
				{
					array3[k] = (float)random.NextDouble();
				}
				float num4 = 0.085f + (float)i * 0.01f;
				for (int l = 0; l < 128; l++)
				{
					for (int m = 0; m < 128; m++)
					{
						float num5 = ((float)m + 0.5f) / 128f * 2f - 1f;
						float num6 = ((float)l + 0.5f) / 128f * 2f - 1f;
						float num7 = Mathf.Sqrt(num5 * num5 + num6 * num6);
						float num8 = Mathf.Atan2(num6, num5) / (MathF.PI * 2f) + 0.5f;
						float num9 = num8 * (float)num3;
						int num10 = (int)num9 % num3;
						int num11 = (num10 + 1) % num3;
						float num12 = Mathf.Lerp(array2[num10], array2[num11], num9 - Mathf.Floor(num9));
						float num13 = 0f;
						float[] array4 = array3;
						foreach (float num14 in array4)
						{
							float num15 = Mathf.Abs(Mathf.DeltaAngle(num8 * 360f, num14 * 360f));
							if (num15 < 9f)
							{
								num13 = Mathf.Max(num13, (1f - num15 / 9f) * 0.42f);
							}
						}
						float num16 = num4 + num13 * 0.35f;
						float num17 = (float)random.NextDouble();
						Color32 color;
						if (num7 < num16)
						{
							color = new Color32((byte)(6f + num17 * 8f), (byte)(5f + num17 * 6f), 4, byte.MaxValue);
						}
						else if (num7 < num16 + 0.03f)
						{
							color = new Color32((byte)(70f + num17 * 30f), (byte)(60f + num17 * 24f), (byte)(48f + num17 * 16f), byte.MaxValue);
						}
						else if (num7 < num12 + num13 * 0.5f)
						{
							byte b = (byte)(238f + num17 * 17f);
							color = new Color32(b, b, (byte)(b - 6), byte.MaxValue);
						}
						else if (!(num7 < num12 + 0.1f) || !(num17 < 0.12f))
						{
							color = ((!(num7 < num12 + 0.16f) || !(num17 < 0.025f)) ? new Color32(0, 0, 0, 0) : new Color32(70, 62, 52, byte.MaxValue));
						}
						else
						{
							byte b2 = (byte)(230f + num17 * 200f);
							color = new Color32(b2, b2, (byte)(b2 - 8), byte.MaxValue);
						}
						array[(num2 + l) * 256 + num + m] = color;
					}
				}
			}
			texture2D.SetPixels32(array);
			texture2D.Apply(false);
			texture2D.wrapMode = TextureWrapMode.Clamp;
			texture2D.filterMode = FilterMode.Bilinear;
			texture2D.anisoLevel = 8;
			texture2D.hideFlags = HideFlags.DontUnloadUnusedAsset;
			mat0Tex = texture2D;
			mat = new Material(Look.StickerMat(texture2D));
			if (mat.HasProperty("_Cutoff"))
			{
				mat.SetFloat("_Cutoff", 0.3f);
			}
			return mat;
		}

		internal static void EnsureHoleTex()
		{
			if (holeTex == null)
			{
				Mat();
				holeTex = mat0Tex;
			}
		}

		private static bool Bake(GameObject poster, PosterTag tag, List<Vector3> holes)
		{
			try
			{
				MeshRenderer component = poster.GetComponent<MeshRenderer>();
				MeshFilter component2 = poster.GetComponent<MeshFilter>();
				if (component == null || component2 == null || component2.sharedMesh == null)
				{
					return false;
				}
				Texture2D texture2D = PostersPlugin.LoadImage(tag.File);
				if (texture2D == null)
				{
					return false;
				}
				Material material = ((component.sharedMaterials.Length <= 0) ? null : component.sharedMaterials[0]);
				if (material == null)
				{
					return false;
				}
				Transform transform = poster.transform.Find("BulletHoles");
				if (transform != null)
				{
					transform.name = "old";
					UnityEngine.Object.Destroy(transform.gameObject);
				}
				if (holes == null || holes.Count == 0)
				{
					if (tag.Baked != null)
					{
						if (material.mainTexture == tag.Baked)
						{
							material.mainTexture = texture2D;
						}
						UnityEngine.Object.Destroy(tag.Baked);
						tag.Baked = null;
					}
					tag.Stamped = 0;
					return true;
				}
				if (holeTex == null)
				{
					Mat();
					holeTex = mat0Tex;
				}
				if (holeTex == null)
				{
					return false;
				}
				int width = texture2D.width;
				int height = texture2D.height;
				if (tag.Baked == null || holes.Count < tag.Stamped || tag.Baked.width != width)
				{
					if (tag.Baked != null)
					{
						UnityEngine.Object.Destroy(tag.Baked);
					}
					tag.Baked = new Texture2D(width, height, TextureFormat.RGBA32, true);
					tag.Baked.SetPixels32(texture2D.GetPixels32());
					tag.Baked.wrapMode = TextureWrapMode.Clamp;
					tag.Baked.anisoLevel = 16;
					tag.Baked.mipMapBias = -0.35f;
					tag.Stamped = 0;
				}
				Vector3 size = component2.sharedMesh.bounds.size;
				bool sticker = PostersPlugin.IsSticker(tag.File);
				Color32[] pixels = tag.Baked.GetPixels32();
				for (int i = tag.Stamped; i < holes.Count; i++)
				{
					Stamp(pixels, tag.Baked.width, tag.Baked.height, holes[i], i, size, sticker);
				}
				tag.Baked.SetPixels32(pixels);
				tag.Stamped = holes.Count;
				tag.Dirty = true;
				if (material.mainTexture != tag.Baked)
				{
					material.mainTexture = tag.Baked;
				}
				return true;
			}
			catch (Exception ex)
			{
				PostersPlugin.Log.LogWarning((object)("[impacts] peinture : " + ex.Message));
				return false;
			}
		}

		internal static void Stamp(Color32[] px, int W, int H, Vector3 hd, int h, Vector3 size, bool sticker, bool overlay = false)
		{
			System.Random random = new System.Random(h * 7919 + (int)(hd.x * 1000f) * 31 + (int)(hd.y * 1000f));
			float num = (0.028f + (float)random.NextDouble() * 0.01f) * Mathf.Max(0.3f, hd.z) * HoleK;
			float num2 = (float)random.NextDouble() * MathF.PI * 2f;
			int num3 = random.Next(4);
			float num4 = (float)(num3 % 2) * 0.5f;
			float num5 = (float)(num3 / 2) * 0.5f;
			float num6 = (hd.x + 0.5f) * (float)W;
			float num7 = (hd.y + 0.5f) * (float)H;
			float num8 = num / size.x * (float)W * 0.5f;
			float num9 = num / size.y * (float)H * 0.5f;
			int num10 = Mathf.Max(0, (int)(num6 - num8 * 1.5f));
			int num11 = Mathf.Min(W - 1, (int)(num6 + num8 * 1.5f));
			int num12 = Mathf.Max(0, (int)(num7 - num9 * 1.5f));
			int num13 = Mathf.Min(H - 1, (int)(num7 + num9 * 1.5f));
			if (num11 <= num10 || num13 <= num12)
			{
				return;
			}
			float num14 = Mathf.Cos(0f - num2);
			float num15 = Mathf.Sin(0f - num2);
			float num16 = (float)random.NextDouble() * 6.28f;
			float num17 = (float)random.NextDouble() * 6.28f;
			for (int i = num12; i <= num13; i++)
			{
				for (int j = num10; j <= num11; j++)
				{
					float num18 = ((float)j - num6) / num8;
					float num19 = ((float)i - num7) / num9;
					float num20 = Mathf.Sqrt(num18 * num18 + num19 * num19);
					float num21 = Mathf.Atan2(num19, num18);
					float num22 = 0.36f + 0.035f * Mathf.Sin(num21 * 3f + num16) + 0.02f * Mathf.Sin(num21 * 7f + num17);
					float num23 = ((!(num20 < num22)) ? Mathf.Clamp01(1f - (num20 - num22) / 0.3f) : Mathf.Clamp01(1f - (num22 - num20) / 0.1f));
					if (num23 <= 0f)
					{
						continue;
					}
					num23 = Mathf.Min(0.92f, num23 * (0.6f + 0.4f * num23) * 0.95f);
					int num24 = i * W + j;
					Color32 color = px[num24];
					if (overlay)
					{
						if (color.a != byte.MaxValue)
						{
							ref Color32 reference = ref px[num24];
							reference = new Color32(22, 21, 20, (byte)Mathf.Max(color.a, (int)(num23 * 255f)));
						}
					}
					else
					{
						ref Color32 reference2 = ref px[num24];
						reference2 = new Color32((byte)((float)(int)color.r * (1f - num23) + 22f * num23), (byte)((float)(int)color.g * (1f - num23) + 21f * num23), (byte)((float)(int)color.b * (1f - num23) + 20f * num23), color.a);
					}
				}
			}
			for (int k = num12; k <= num13; k++)
			{
				for (int l = num10; l <= num11; l++)
				{
					float num25 = ((float)l - num6) / num8;
					float num26 = ((float)k - num7) / num9;
					float num27 = num25 * num14 - num26 * num15;
					float num28 = num25 * num15 + num26 * num14;
					if (!(num27 < -1f) && !(num27 > 1f) && !(num28 < -1f) && !(num28 > 1f))
					{
						Color pixelBilinear = holeTex.GetPixelBilinear(num4 + (num27 * 0.5f + 0.5f) * 0.5f, num5 + (num28 * 0.5f + 0.5f) * 0.5f);
						if (!(pixelBilinear.a < 0.35f))
						{
							int num29 = k * W + l;
							Color32 color2 = px[num29];
							byte a = ((!sticker && !overlay) ? color2.a : byte.MaxValue);
							ref Color32 reference3 = ref px[num29];
							reference3 = new Color32((byte)(pixelBilinear.r * 255f), (byte)(pixelBilinear.g * 255f), (byte)(pixelBilinear.b * 255f), a);
						}
					}
				}
			}
		}

		internal static void Rebuild(GameObject poster, List<Vector3> holes)
		{
			if (poster == null)
			{
				return;
			}
			PosterTag component = poster.GetComponent<PosterTag>();
			if (component != null && PostersPlugin.AnimOf(component.File) == null && Bake(poster, component, holes))
			{
				return;
			}
			if (component != null && PostersPlugin.AnimOf(component.File) != null && GifPlayer.SetHoles(poster, holes))
			{
				Transform transform = poster.transform.Find("BulletHoles");
				if (transform != null)
				{
					MeshFilter component2 = transform.GetComponent<MeshFilter>();
					if (component2 != null && component2.sharedMesh != null)
					{
						UnityEngine.Object.Destroy(component2.sharedMesh);
					}
					transform.name = "old";
					UnityEngine.Object.Destroy(transform.gameObject);
				}
				return;
			}
			Transform transform2 = poster.transform.Find("BulletHoles");
			if (transform2 != null)
			{
				MeshFilter component3 = transform2.GetComponent<MeshFilter>();
				if (component3 != null && component3.sharedMesh != null)
				{
					UnityEngine.Object.Destroy(component3.sharedMesh);
				}
				transform2.name = "old";
				UnityEngine.Object.Destroy(transform2.gameObject);
			}
			if (holes == null || holes.Count == 0)
			{
				return;
			}
			MeshFilter component4 = poster.GetComponent<MeshFilter>();
			if (component4 == null || component4.sharedMesh == null)
			{
				return;
			}
			Mesh sharedMesh = component4.sharedMesh;
			Vector3 size = sharedMesh.bounds.size;
			Vector3[] vertices = sharedMesh.vertices;
			int num = ((sharedMesh.subMeshCount <= 1) ? vertices.Length : (vertices.Length / 2));
			Vector3 localScale = poster.transform.localScale;
			List<Vector3> list = new List<Vector3>();
			List<Vector2> list2 = new List<Vector2>();
			List<int> list3 = new List<int>();
			List<Vector3> list4 = new List<Vector3>();
			for (int i = 0; i < holes.Count; i++)
			{
				Vector3 vector = holes[i];
				Vector3 vector2 = new Vector3(vector.x * size.x, vector.y * size.y, 0f);
				float num2 = -0.006f;
				float num3 = float.MaxValue;
				float num4 = 0f;
				for (int j = 0; j < num; j++)
				{
					float num5 = (vertices[j].x - vector2.x) * (vertices[j].x - vector2.x) + (vertices[j].y - vector2.y) * (vertices[j].y - vector2.y);
					if (num5 < num3)
					{
						num3 = num5;
						num2 = vertices[j].z;
					}
				}
				for (int k = 0; k < num; k++)
				{
					float num6 = (vertices[k].x - vector2.x) * (vertices[k].x - vector2.x) + (vertices[k].y - vector2.y) * (vertices[k].y - vector2.y);
					if (num6 < 0.0025f)
					{
						num4 = Mathf.Min(num4, vertices[k].z - num2);
					}
				}
				vector2.z = num2 + num4 - 0.0035f;
				System.Random random = new System.Random(i * 7919 + (int)(vector.x * 1000f) * 31 + (int)(vector.y * 1000f));
				float num7 = (0.028f + (float)random.NextDouble() * 0.01f) * Mathf.Max(0.3f, vector.z) * HoleK;
				float f = (float)random.NextDouble() * MathF.PI * 2f;
				int num8 = random.Next(4);
				float num9 = (float)(num8 % 2) * 0.5f;
				float num10 = (float)(num8 / 2) * 0.5f;
				Vector3 vector3 = new Vector3(Mathf.Cos(f) * num7 * 0.5f / localScale.x, Mathf.Sin(f) * num7 * 0.5f / localScale.y, 0f);
				Vector3 vector4 = new Vector3((0f - Mathf.Sin(f)) * num7 * 0.5f / localScale.x, Mathf.Cos(f) * num7 * 0.5f / localScale.y, 0f);
				int count = list.Count;
				list.Add(vector2 - vector3 - vector4);
				list.Add(vector2 + vector3 - vector4);
				list.Add(vector2 + vector3 + vector4);
				list.Add(vector2 - vector3 + vector4);
				list2.Add(new Vector2(num9, num10));
				list2.Add(new Vector2(num9 + 0.5f, num10));
				list2.Add(new Vector2(num9 + 0.5f, num10 + 0.5f));
				list2.Add(new Vector2(num9, num10 + 0.5f));
				for (int l = 0; l < 4; l++)
				{
					list4.Add(Vector3.back);
				}
				list3.Add(count);
				list3.Add(count + 2);
				list3.Add(count + 1);
				list3.Add(count);
				list3.Add(count + 3);
				list3.Add(count + 2);
			}
			Mesh mesh = new Mesh();
			mesh.name = "BulletHoles";
			Mesh mesh2 = mesh;
			mesh2.SetVertices(list);
			mesh2.SetUVs(0, list2);
			mesh2.SetNormals(list4);
			mesh2.SetTriangles(list3, 0);
			mesh2.RecalculateTangents();
			mesh2.RecalculateBounds();
			GameObject gameObject = new GameObject("BulletHoles");
			gameObject.transform.SetParent(poster.transform, false);
			gameObject.AddComponent<MeshFilter>().sharedMesh = mesh2;
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = Mat();
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		}
	}
}
