using System.Linq;
using UnityEngine;

namespace PraEDLab.HideoutPosters
{
	public class NeonFx : MonoBehaviour
	{
		public bool rainbow;

		public Color baseCol;

		private Renderer[] tubes;

		private Renderer[] halos;

		private Light l;

		private float baseI;

		private float t;

		private float next;

		private int lastKey = -1;

		private Renderer poster;

		private void Start()
		{
			tubes = (from x in GetComponentsInChildren<Renderer>()
				where x.gameObject.name == "Neon"
				select x).ToArray();
			halos = (from x in GetComponentsInChildren<Renderer>()
				where x.gameObject.name == "Halo"
				select x).ToArray();
			l = GetComponentInChildren<Light>();
			if (l != null)
			{
				baseI = l.intensity;
			}
			poster = ((!(transform.parent != null)) ? null : transform.parent.GetComponent<Renderer>());
		}

		private void Update()
		{
			if (poster != null && !poster.isVisible)
			{
				return;
			}
			t += Time.deltaTime;
			int num2;
			Color c;
			if (rainbow)
			{
				float num = Mathf.Repeat(t * 0.08f, 1f);
				num2 = Mathf.RoundToInt(num * 36f) % 36;
				c = Color.HSVToRGB((float)num2 / 36f, 0.9f, 1f);
				if (l != null)
				{
					l.color = Color.HSVToRGB(num, 0.9f, 1f);
				}
			}
			else
			{
				float num3 = 0.5f + 0.5f * Mathf.Sin(t * 2.2f);
				num2 = Mathf.RoundToInt(num3 * 8f);
				c = baseCol * (0.3f + 0.7f * (float)num2 / 8f);
				c.a = 1f;
				if (l != null)
				{
					l.intensity = baseI * (0.15f + 0.85f * num3);
				}
			}
			if (num2 == lastKey)
			{
				return;
			}
			lastKey = num2;
			Material sharedMaterial = Glow.TubeMat(c);
			Material material = Glow.HaloMat(c);
			Renderer[] array = tubes;
			foreach (Renderer renderer in array)
			{
				if (renderer != null)
				{
					renderer.sharedMaterial = sharedMaterial;
				}
			}
			if (!(material != null))
			{
				return;
			}
			Renderer[] array2 = halos;
			foreach (Renderer renderer2 in array2)
			{
				if (renderer2 != null)
				{
					renderer2.sharedMaterial = material;
				}
			}
		}
	}
}
