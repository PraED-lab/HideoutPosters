using System;
using UnityEngine;

namespace PraEDLab.HideoutPosters
{
	public class Twinkle : MonoBehaviour
	{
		public Renderer[] bulbs;

		public GameObject[] halos;

		public Light[] lights;

		public Material[] on;

		public Material[] off;

		public Light l;

		private float[] baseI;

		public bool chase;

		public int seed;

		private float next;

		private int step;

		private System.Random r;

		private void Start()
		{
			r = new System.Random(seed);
		}

		private void Update()
		{
			if (bulbs == null || bulbs.Length == 0 || bulbs[0] == null || !bulbs[0].isVisible || Time.time < next)
			{
				return;
			}
			next = Time.time + ((!chase) ? 0.4f : 0.13f) * Glow.Slow;
			step++;
			int num = ((!chase) ? (step / 30 % 3) : 3);
			for (int i = 0; i < bulbs.Length; i++)
			{
				bool num2;
				switch (num)
				{
				case 3:
					num2 = ((i - step) % 5 + 5) % 5 == 0 || ((i - step) % 5 + 5) % 5 == 1;
					break;
				case 0:
					num2 = (i + step) % 3 != 0;
					break;
				case 1:
					num2 = r.NextDouble() < 0.75;
					break;
				default:
					num2 = step % 2 == 0 == (i % 2 == 0);
					break;
				}
				bool flag = num2;
				if (bulbs[i] != null)
				{
					bulbs[i].sharedMaterial = ((!flag) ? off[i] : on[i]);
				}
				if (halos != null && i < halos.Length && halos[i] != null && halos[i].activeSelf != flag)
				{
					halos[i].SetActive(flag);
				}
				if (lights == null || i >= lights.Length || !(lights[i] != null))
				{
					continue;
				}
				if (baseI == null)
				{
					baseI = new float[lights.Length];
					for (int j = 0; j < lights.Length; j++)
					{
						baseI[j] = ((!(lights[j] != null)) ? 0f : lights[j].intensity);
					}
				}
				lights[i].intensity = ((!flag) ? (baseI[i] * 0.15f) : baseI[i]);
			}
			if (l != null)
			{
				l.intensity = Mathf.Lerp(l.intensity, 0.55f + (float)r.NextDouble() * 0.3f, 0.5f);
			}
		}
	}
}
