using System.Linq;
using UnityEngine;

namespace PraEDLab.HideoutPosters
{
	public class NeonPolice : MonoBehaviour
	{
		private Renderer[] tubes;

		private Renderer[] halos;

		private Light l;

		private float next;

		private int phase;

		private Renderer poster;

		private static readonly Color Red = new Color(1f, 0.08f, 0.05f);

		private static readonly Color Blue = new Color(0.1f, 0.25f, 1f);

		private void Start()
		{
			tubes = (from x in GetComponentsInChildren<Renderer>()
				where x.gameObject.name == "Neon"
				select x).ToArray();
			halos = (from x in GetComponentsInChildren<Renderer>()
				where x.gameObject.name == "Halo"
				select x).ToArray();
			l = GetComponentInChildren<Light>();
			poster = ((!(transform.parent != null)) ? null : transform.parent.GetComponent<Renderer>());
		}

		private void Update()
		{
			if ((poster != null && !poster.isVisible) || Time.time < next)
			{
				return;
			}
			phase = (phase + 1) % 8;
			next = Time.time + 0.14f * Glow.Slow;
			bool flag = phase < 4 && phase % 2 == 0;
			bool flag2 = phase >= 4 && phase % 2 == 0;
			for (int i = 0; i < tubes.Length; i++)
			{
				bool flag3 = i == 0 || i == 2;
				bool flag4 = ((!flag3) ? flag2 : flag);
				if (tubes[i] != null)
				{
					tubes[i].enabled = flag4;
					tubes[i].sharedMaterial = Glow.TubeMat((!flag3) ? Blue : Red);
				}
			}
			for (int j = 0; j < halos.Length; j++)
			{
				bool flag5 = j == 0 || j == 2;
				bool flag6 = ((!flag5) ? flag2 : flag);
				Material material = Glow.HaloMat((!flag5) ? Blue : Red);
				if (halos[j] != null)
				{
					halos[j].enabled = flag6;
					if (material != null)
					{
						halos[j].sharedMaterial = material;
					}
				}
			}
			if (l != null)
			{
				Light light = l;
				Color color;
				if (flag)
				{
					color = Red;
				}
				else
				{
					color = ((!flag2) ? l.color : Blue);
				}
				light.color = color;
				l.intensity = ((!flag && !flag2) ? 0.2f : 2f);
			}
		}
	}
}
