using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using UnityEngine;

namespace PraEDLab.HideoutPosters
{
	public class RaidPosters : MonoBehaviour
	{
		private static ConfigEntry<bool> cOn;

		private static ConfigEntry<int> cCount;

		private readonly List<GameObject> spawned = new List<GameObject>();

		private readonly Dictionary<GameObject, string> fileOf = new Dictionary<GameObject, string>();

		private float nextLook;

		private GameObject hinted;

		private object world;

		private float next;

		private float lastPlaced;

		private int tries;


		private System.Random rng = new System.Random();

		internal static RaidPosters Me;

		internal readonly Dictionary<GameObject, List<Vector3>> raidHoles = new Dictionary<GameObject, List<Vector3>>();

		private void Awake()
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected Obj, but got Unknown
			Me = this;
			ConfigFile config = ((BaseUnityPlugin)PostersPlugin.Inst).Config;
			cOn = config.Bind<bool>("In raid", "Posters in raids", true, "Your posters appear at random on walls during raids, around you as you explore");
			cCount = config.Bind<int>("In raid", "Posters per raid", 12, new ConfigDescription("How many of your posters are put up during a raid", (AcceptableValueBase)(object)new AcceptableValueRange<int>(1, 50), Array.Empty<object>()));
		}

		internal static void HitPosters(Vector3 o, Vector3 d, float maxD)
		{
			if (Me == null)
			{
				return;
			}
			GameObject gameObject = null;
			float num = maxD;
			Vector3 vector = Vector3.zero;
			foreach (GameObject item in Me.spawned)
			{
				if (item == null)
				{
					continue;
				}
				MeshFilter component = item.GetComponent<MeshFilter>();
				if (component == null || component.sharedMesh == null)
				{
					continue;
				}
				Plane plane = new Plane(item.transform.rotation * Vector3.back, item.transform.position);
				Ray ray = new Ray(o, d);
				if (plane.Raycast(ray, out var enter) && !(enter > num))
				{
					Vector3 vector2 = Quaternion.Inverse(item.transform.rotation) * (ray.GetPoint(enter) - item.transform.position);
					Vector3 vector3 = Vector3.Scale(component.sharedMesh.bounds.extents, item.transform.localScale);
					if (Mathf.Abs(vector2.x) <= vector3.x && Mathf.Abs(vector2.y) <= vector3.y)
					{
						num = enter;
						gameObject = item;
						vector = vector2;
					}
				}
			}
			if (!(gameObject == null))
			{
				Vector3 size = gameObject.GetComponent<MeshFilter>().sharedMesh.bounds.size;
				if (!Me.raidHoles.TryGetValue(gameObject, out var value))
				{
					value = (Me.raidHoles[gameObject] = new List<Vector3>());
				}
				BulletHoles.Impact(value, new Vector2(vector.x / (size.x * gameObject.transform.localScale.x), vector.y / (size.y * gameObject.transform.localScale.y)), Vector3.Scale(size, gameObject.transform.localScale));
				BulletHoles.Rebuild(gameObject, value);
			}
		}

		private void Clear()
		{
			foreach (GameObject item in spawned)
			{
				if (item != null)
				{
					UnityEngine.Object.Destroy(item);
				}
			}
			spawned.Clear();
			raidHoles.Clear();
			fileOf.Clear();
			hinted = null;
			tries = 0;
		}

		private GameObject Looked(Camera cam)
		{
			GameObject result = null;
			float num = 3f;
			Ray ray = new Ray(cam.transform.position, cam.transform.forward);
			foreach (GameObject item in spawned)
			{
				if (item == null)
				{
					continue;
				}
				MeshFilter component = item.GetComponent<MeshFilter>();
				if (!(component == null) && !(component.sharedMesh == null) && new Plane(item.transform.rotation * Vector3.back, item.transform.position).Raycast(ray, out var enter) && !(enter > num))
				{
					Vector3 vector = Quaternion.Inverse(item.transform.rotation) * (ray.GetPoint(enter) - item.transform.position);
					Vector3 vector2 = Vector3.Scale(component.sharedMesh.bounds.extents, item.transform.localScale);
					if (Mathf.Abs(vector.x) <= vector2.x + 0.05f && Mathf.Abs(vector.y) <= vector2.y + 0.05f)
					{
						num = enter;
						result = item;
					}
				}
			}
			return result;
		}

		private void Collect(Camera cam)
		{
			if (!PostersPlugin.Collection.Value || cam == null)
			{
				return;
			}
			if (Time.time >= nextLook)
			{
				nextLook = Time.time + 0.25f;
				GameObject gameObject = Looked(cam);
				if (gameObject != null && gameObject != hinted && fileOf.TryGetValue(gameObject, out var value))
				{
					FreePlace.Toast((!PostersPlugin.IsLocked(value)) ? ("« " + Path.GetFileNameWithoutExtension(value) + " » already in your collection") : string.Concat("[", PostersPlugin.TakeKey.Value, "] tear down « ", Path.GetFileNameWithoutExtension(value), " »"), 1.5f);
				}
				hinted = gameObject;
			}
			if (Input.GetKeyDown(PostersPlugin.TakeKey.Value))
			{
				GameObject gameObject2 = Looked(cam);
				if (!(gameObject2 == null) && fileOf.TryGetValue(gameObject2, out var value2))
				{
					bool flag = PostersPlugin.Unlock(value2);
					spawned.Remove(gameObject2);
					fileOf.Remove(gameObject2);
					UnityEngine.Object.Destroy(gameObject2);
					hinted = null;
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(value2);
					FreePlace.Toast((!flag) ? ("« " + fileNameWithoutExtension + " » torn down (already unlocked)") : ("UNLOCKED: « " + fileNameWithoutExtension + " »  (" + PostersPlugin.UnlockedCount + " / " + PostersPlugin.Files.Count + ")"), 4f);
				}
			}
		}

		private void Update()
		{
			GameWorld gameWorld = null;
			try
			{
				if (Singleton<GameWorld>.Instantiated)
				{
					gameWorld = Singleton<GameWorld>.Instance;
				}
			}
			catch
			{
			}
			if (gameWorld == null || gameWorld is HideoutGameWorld)
			{
				if (spawned.Count > 0 || world != null)
				{
					Clear();
					world = null;
				}
				return;
			}
			if (!object.ReferenceEquals(world, gameWorld))
			{
				Clear();
				world = gameWorld;
				next = Time.time + 8f;
			}
			Collect(Camera.main);
			if (!cOn.Value || Time.time < next || spawned.Count >= cCount.Value)
			{
				return;
			}
			next = Time.time + 1.2f;
			if (Time.time < lastPlaced + 6f)
			{
				return;
			}
			Player mainPlayer = gameWorld.MainPlayer;
			Camera main = Camera.main;
			if (mainPlayer == null || main == null)
			{
				return;
			}
			List<string> list = PostersPlugin.Files;
			if (list.Count == 0)
			{
				return;
			}
			if (PostersPlugin.Collection.Value)
			{
				List<string> list2 = list.Where(PostersPlugin.IsLocked).ToList();
				if (list2.Count > 0 && rng.NextDouble() < 0.75)
				{
					list = list2;
				}
			}
			for (int i = 0; i < 6; i++)
			{
				if (spawned.Count >= cCount.Value)
				{
					break;
				}
				tries++;
				if (TryPlace(mainPlayer.Position, main, list[rng.Next(list.Count)]))
				{
					break;
				}
			}
		}

		private static bool Visible(Collider col, Vector3 pt)
		{
			try
			{
				Renderer component = col.GetComponent<Renderer>();
				if (component != null && component.enabled && component.bounds.SqrDistance(pt) < 0.09f)
				{
					return true;
				}
				Transform parent = col.transform;
				int num = 0;
				while (num < 3 && parent != null && parent.childCount <= 300)
				{
					Renderer[] componentsInChildren = parent.GetComponentsInChildren<Renderer>(false);
					foreach (Renderer renderer in componentsInChildren)
					{
						if (!(renderer == null) && renderer.enabled && !(renderer is ParticleSystemRenderer) && !(renderer is TrailRenderer) && !(renderer is LineRenderer) && renderer.bounds.SqrDistance(pt) < 0.09f)
						{
							return true;
						}
					}
					num++;
					parent = parent.parent;
				}
			}
			catch
			{
			}
			return false;
		}

		private static bool Bad(Collider col)
		{
			if (col == null || col.isTrigger || col.attachedRigidbody != null)
			{
				return true;
			}
			if (col.GetComponentInParent<Player>() != null)
			{
				return true;
			}
			if (col.GetComponentInParent<WorldInteractiveObject>() != null)
			{
				return true;
			}
			if (col.GetComponentInParent<LootItem>() != null)
			{
				return true;
			}
			string text = col.gameObject.name.ToLowerInvariant();
			if (text.Contains("glass") || text.Contains("window") || text.Contains("fence") || text.Contains("grid") || text.Contains("net"))
			{
				return true;
			}
			if (text.StartsWith("cube") || text.Contains("obstruct") || text.Contains("exit") || text.Contains("sniper") || text.Contains("blocker") || text.Contains("invisible") || text.Contains("border") || text.Contains("bound"))
			{
				return true;
			}
			return false;
		}

		private bool TryPlace(Vector3 me, Camera cam, string file)
		{
			float f = (float)(rng.NextDouble() * Math.PI * 2.0);
			float num = 12f + (float)rng.NextDouble() * 48f;
			Vector3 vector = me + new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f)) * num;
			if (!Physics.Raycast(vector + Vector3.up * 25f, Vector3.down, out var hitInfo, 60f, -1, QueryTriggerInteraction.Ignore))
			{
				return false;
			}
			if (hitInfo.normal.y < 0.7f || Bad(hitInfo.collider))
			{
				return false;
			}
			float f2 = (float)(rng.NextDouble() * Math.PI * 2.0);
			Vector3 direction = new Vector3(Mathf.Cos(f2), 0f, Mathf.Sin(f2));
			Vector3 origin = hitInfo.point + Vector3.up * (1.5f + (float)rng.NextDouble() * 0.6f);
			if (!Physics.Raycast(origin, direction, out var hitInfo2, 8f, -1, QueryTriggerInteraction.Ignore))
			{
				return false;
			}
			if (hitInfo2.distance < 0.6f || Mathf.Abs(hitInfo2.normal.y) > 0.15f || Bad(hitInfo2.collider) || !Visible(hitInfo2.collider, hitInfo2.point))
			{
				return false;
			}
			Vector3 vector2 = cam.WorldToViewportPoint(hitInfo2.point);
			if (vector2.z > 0f && vector2.x > -0.1f && vector2.x < 1.1f && vector2.y > -0.1f && vector2.y < 1.1f)
			{
				return false;
			}
			Texture2D texture2D = PostersPlugin.LoadImage(file);
			if (texture2D == null)
			{
				return false;
			}
			float num2 = (float)texture2D.width / (float)texture2D.height;
			float num3 = 0.995f * Mathf.Min(PostersPlugin.ScaleFor(file), 1.6f);
			float num4 = ((!(num2 >= 1f)) ? (num3 * num2) : num3) * 0.5f;
			float num5 = ((!(num2 >= 1f)) ? num3 : (num3 / num2)) * 0.5f;
			Quaternion quaternion = FreePlace.Orient(hitInfo2.normal);
			Vector3 vector3 = quaternion * Vector3.right;
			Vector3 vector4 = quaternion * Vector3.up;
			Vector3[] array = new Vector3[4]
			{
				vector3 * num4 + vector4 * num5,
				-vector3 * num4 + vector4 * num5,
				vector3 * num4 - vector4 * num5,
				-vector3 * num4 - vector4 * num5
			};
			foreach (Vector3 vector5 in array)
			{
				Vector3 origin2 = hitInfo2.point + vector5 + hitInfo2.normal * 0.25f;
				if (!Physics.Raycast(origin2, -hitInfo2.normal, out var hitInfo3, 0.5f, -1, QueryTriggerInteraction.Ignore))
				{
					return false;
				}
				if (Vector3.Dot(hitInfo3.normal, hitInfo2.normal) < 0.97f || Mathf.Abs(hitInfo3.distance - 0.25f) > 0.06f)
				{
					return false;
				}
			}
			foreach (GameObject item in spawned)
			{
				if (item != null && Vector3.Distance(item.transform.position, hitInfo2.point) < 15f)
				{
					return false;
				}
			}
			GameObject gameObject = FreePlace.Build(file);
			if (gameObject == null)
			{
				return false;
			}
			lastPlaced = Time.time;
			gameObject.transform.SetPositionAndRotation(hitInfo2.point + hitInfo2.normal * 0.004f, quaternion);
			if (PostersPlugin.ScaleFor(file) > 1.6f)
			{
				gameObject.transform.localScale = Vector3.one * (1.6f / PostersPlugin.ScaleFor(file));
			}
			spawned.Add(gameObject);
			fileOf[gameObject] = file;
			return true;
		}
	}
}
