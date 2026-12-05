using System;
using UnityEngine;

namespace PraEDLab.HideoutPosters
{
	public class PosterKeeper : MonoBehaviour
	{
		private Renderer r;

		private MeshFilter mf;

		private Mesh quad;

		private Texture2D img;

		private float next;

		private int fixes;

		private Bounds b0;

		public string File;

		public Bounds Bounds0 => b0;

		public bool Ok => r != null && img != null && quad != null;

		public void Init(Renderer r0, MeshFilter mf0, Mesh q, Texture2D t, Bounds b, string file)
		{
			File = file;
			r = r0;
			mf = mf0;
			quad = q;
			img = t;
			b0 = b;
			next = 0f;
			if (!PostersPlugin.Keepers.Contains(this))
			{
				PostersPlugin.Keepers.Add(this);
			}
		}

		public void Rebuild()
		{
			if (!(mf == null) && !(img == null))
			{
				Mesh mesh = quad;
				quad = PostersPlugin.BuildQuad(b0, (float)img.width / (float)img.height, PostersPlugin.ScaleFor(File));
				mf.sharedMesh = quad;
				if (mesh != null && mesh != quad)
				{
					UnityEngine.Object.Destroy(mesh);
				}
			}
		}

		private void OnDestroy()
		{
			PostersPlugin.Keepers.Remove(this);
		}

		private void Update()
		{
			if (r == null || Time.time < next)
			{
				return;
			}
			next = Time.time + 0.5f;
			try
			{
				if (r.HasPropertyBlock())
				{
					r.SetPropertyBlock(null);
					Note("le jeu avait pose un reglage par-dessus le materiau : retire");
				}
				if (mf != null && quad != null && mf.sharedMesh != quad)
				{
					mf.sharedMesh = quad;
					Note("la forme avait ete remplacee : remise");
				}
				Material sharedMaterial = r.sharedMaterial;
				if (sharedMaterial == null)
				{
					return;
				}
				if (r.sharedMaterials.Length > 1)
				{
					r.sharedMaterials = new Material[1] { sharedMaterial };
					Note("le papier blanc etait revenu : retire");
				}
				if (img == null)
				{
					img = PostersPlugin.ReloadImage(File);
					Note("l'image avait ete detruite par le jeu : rechargee");
					if (img == null)
					{
						return;
					}
				}
				if (sharedMaterial.mainTexture != img && !PostersPlugin.IsFrame(File, sharedMaterial.mainTexture))
				{
					Note("le materiau avait change (" + ((!(sharedMaterial.mainTexture != null)) ? "aucune texture" : sharedMaterial.mainTexture.name) + ") : image remise");
					sharedMaterial.mainTexture = img;
					sharedMaterial.mainTextureScale = Vector2.one;
					sharedMaterial.mainTextureOffset = Vector2.zero;
				}
			}
			catch (Exception ex)
			{
				if (fixes < 20)
				{
					fixes++;
					PostersPlugin.Log.LogWarning((object)("[poster] gardien : " + ex.Message));
				}
			}
		}

		private void Note(string s)
		{
			if (fixes < 20)
			{
				fixes++;
			}
		}
	}
}
