using System;
using System.Linq;
using UnityEngine;

namespace PraEDLab.HideoutPosters
{
	public class NeonFaulty : MonoBehaviour
	{
		public int seed;

		private Renderer[] a;

		private Renderer[] b;

		private Light l;

		private float baseI;

		private float phA;

		private float phB;

		private float pb = 0.62f;

		private float glitch;

		private float synced;

		private System.Random r;

		private Renderer poster;

		private void Start()
		{
			Renderer[] source = (from x in GetComponentsInChildren<Renderer>()
				where x.gameObject.name == "Neon"
				select x).ToArray();
			Renderer[] source2 = (from x in GetComponentsInChildren<Renderer>()
				where x.gameObject.name == "Halo"
				select x).ToArray();
			r = new System.Random(seed);
			int side = r.Next(4);
			a = source.Where((Renderer x, int i) => i != side).Concat(source2.Where((Renderer x, int i) => i != side)).ToArray();
			b = source.Where((Renderer x, int i) => i == side).Concat(source2.Where((Renderer x, int i) => i == side)).ToArray();
			l = GetComponentInChildren<Light>();
			if (l != null)
			{
				baseI = l.intensity;
			}
			poster = ((!(transform.parent != null)) ? null : transform.parent.GetComponent<Renderer>());
			phB = (float)r.NextDouble();
		}

		private void Update()
		{
			if (poster != null && !poster.isVisible)
			{
				return;
			}
			float num = 0.85f * Glow.Slow;
			float deltaTime = Time.deltaTime;
			phA = Mathf.Repeat(phA + deltaTime / num, 1f);
			phB = Mathf.Repeat(phB + deltaTime / pb, 1f);
			float num2 = Mathf.Repeat(phB - phA, 1f);
			if (synced > 0f)
			{
				synced -= deltaTime;
				pb = num;
				if (synced <= 0f)
				{
					pb = num * (0.72f + (float)r.NextDouble() * 0.1f);
				}
			}
			else if (num2 < 0.04f || num2 > 0.96f)
			{
				synced = 1.5f + (float)r.NextDouble() * 3f;
				phB = phA;
			}
			bool flag = phA < 0.6f;
			bool flag2 = phB < 0.6f;
			if (glitch > 0f)
			{
				glitch -= deltaTime;
				flag2 = r.NextDouble() < 0.5;
			}
			else if (r.NextDouble() < (double)deltaTime * 0.25)
			{
				glitch = 0.15f + (float)r.NextDouble() * 0.25f;
			}
			Renderer[] array = a;
			foreach (Renderer renderer in array)
			{
				if (renderer != null && renderer.enabled != flag)
				{
					renderer.enabled = flag;
				}
			}
			Renderer[] array2 = b;
			foreach (Renderer renderer2 in array2)
			{
				if (renderer2 != null && renderer2.enabled != flag2)
				{
					renderer2.enabled = flag2;
				}
			}
			if (l != null)
			{
				l.intensity = baseI * (((!flag) ? 0.08f : 0.75f) + ((!flag2) ? 0f : 0.25f));
			}
		}
	}
}
