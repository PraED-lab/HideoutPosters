using System;
using System.Collections.Generic;
using UnityEngine;

namespace PraEDLab.HideoutPosters
{
	public class GifPlayer : MonoBehaviour
	{
		private Renderer r;

		private PostersPlugin.Anim a;

		private int i;

		private float t;

		private RenderTexture rt;

		private Texture2D over;

		private static Material blend;

		private static bool blendTried;

		internal static bool SetHoles(GameObject poster, List<Vector3> holes)
		{
			try
			{
				GifPlayer component = poster.GetComponent<GifPlayer>();
				if (component == null || component.a == null || component.a.Frames.Length == 0 || component.a.Frames[0] == null)
				{
					return false;
				}
				if (!blendTried)
				{
					blendTried = true;
					Shader shader = Shader.Find("Sprites/Default") ?? Shader.Find("UI/Default");
					if (shader != null)
					{
						blend = new Material(shader);
					}
				}
				if (blend == null)
				{
					return false;
				}
				if (holes == null || holes.Count == 0)
				{
					component.Free();
					component.Show();
					return true;
				}
				if (BulletHoles.holeTex == null)
				{
					BulletHoles.EnsureHoleTex();
				}
				if (BulletHoles.holeTex == null)
				{
					return false;
				}
				MeshFilter component2 = poster.GetComponent<MeshFilter>();
				if (component2 == null || component2.sharedMesh == null)
				{
					return false;
				}
				Texture2D texture2D = component.a.Frames[0];
				int width = texture2D.width;
				int height = texture2D.height;
				Color32[] array = new Color32[width * height];
				Vector3 size = component2.sharedMesh.bounds.size;
				for (int i = 0; i < holes.Count; i++)
				{
					BulletHoles.Stamp(array, width, height, holes[i], i, size, false, true);
				}
				if (component.over == null || component.over.width != width || component.over.height != height)
				{
					if (component.over != null)
					{
						UnityEngine.Object.Destroy(component.over);
					}
					component.over = new Texture2D(width, height, TextureFormat.RGBA32, false);
					component.over.wrapMode = TextureWrapMode.Clamp;
				}
				component.over.SetPixels32(array);
				component.over.Apply(false);
				if (component.rt == null || component.rt.width != width || component.rt.height != height)
				{
					if (component.rt != null)
					{
						component.rt.Release();
						UnityEngine.Object.Destroy(component.rt);
					}
					component.rt = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
					{
						useMipMap = true,
						autoGenerateMips = true,
						wrapMode = TextureWrapMode.Clamp,
						anisoLevel = 16,
						name = "PosterGifHoles"
					};
					component.rt.Create();
				}
				component.Show();
				return true;
			}
			catch (Exception ex)
			{
				PostersPlugin.Log.LogWarning((object)("[impacts] calque GIF : " + ex.Message));
				return false;
			}
		}

		private void Show()
		{
			Material material = ((!(r != null)) ? null : r.sharedMaterial);
			if (material == null || a == null || a.Frames[i] == null)
			{
				return;
			}
			if (rt == null || over == null)
			{
				material.mainTexture = a.Frames[i];
				return;
			}
			Graphics.Blit(a.Frames[i], rt);
			Graphics.Blit(over, rt, blend);
			if (material.mainTexture != rt)
			{
				material.mainTexture = rt;
			}
		}

		private void Free()
		{
			if (rt != null)
			{
				rt.Release();
				UnityEngine.Object.Destroy(rt);
				rt = null;
			}
			if (over != null)
			{
				UnityEngine.Object.Destroy(over);
				over = null;
			}
		}

		private void OnDestroy()
		{
			Free();
		}

		internal static void Attach(Renderer rr, string file)
		{
			if (!(rr == null) && file != null && file.EndsWith(".gif", StringComparison.OrdinalIgnoreCase))
			{
				PostersPlugin.Anim anim = PostersPlugin.AnimOf(file);
				if (anim != null && anim.Frames.Length >= 2)
				{
					GifPlayer gifPlayer = rr.gameObject.GetComponent<GifPlayer>() ?? rr.gameObject.AddComponent<GifPlayer>();
					gifPlayer.r = rr;
					gifPlayer.a = anim;
					gifPlayer.i = 0;
					gifPlayer.t = UnityEngine.Random.value * anim.Delays[0];
				}
			}
		}

		private void Update()
		{
			if (!(r == null) && a != null && r.isVisible)
			{
				t += Time.deltaTime;
				bool flag = false;
				int num = 0;
				while (t >= a.Delays[i] && num++ < 50)
				{
					t -= a.Delays[i];
					i = (i + 1) % a.Frames.Length;
					flag = true;
				}
				if (flag)
				{
					Show();
				}
			}
		}
	}
}
