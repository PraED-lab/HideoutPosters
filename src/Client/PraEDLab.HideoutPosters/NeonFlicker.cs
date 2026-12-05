using System;
using System.Linq;
using UnityEngine;

namespace PraEDLab.HideoutPosters
{
	public class NeonFlicker : MonoBehaviour
	{
		public Light l;

		public int seed;

		private Renderer[] rs;

		private Renderer poster;

		private float next;

		private float until;

		private bool dark;

		private System.Random r;

		private float baseI;

		private void Start()
		{
			rs = (from x in GetComponentsInChildren<Renderer>()
				where x.gameObject.name == "Neon" || x.gameObject.name == "Halo"
				select x).ToArray();
			poster = ((!(transform.parent != null)) ? null : transform.parent.GetComponent<Renderer>());
			r = new System.Random(seed);
			if (l != null)
			{
				baseI = l.intensity;
			}
			next = Time.time + 1f;
		}

		private void Update()
		{
			if (rs == null || rs.Length == 0 || Time.time < next || (poster != null && !poster.isVisible && !dark))
			{
				return;
			}
			if (!dark && Time.time >= until)
			{
				dark = r.NextDouble() < 0.5;
				next = Time.time + ((!dark) ? (0.05f + (float)r.NextDouble() * ((!(r.NextDouble() < 0.2)) ? 0.25f : 4f)) : (0.04f + (float)r.NextDouble() * 0.12f));
			}
			else
			{
				dark = !dark;
				next = Time.time + ((!dark) ? (0.05f + (float)r.NextDouble() * 3f) : (0.05f + (float)r.NextDouble() * 0.6f));
				if (!dark)
				{
					until = Time.time + (float)r.NextDouble() * 6f;
				}
			}
			Renderer[] array = rs;
			foreach (Renderer renderer in array)
			{
				if (renderer != null)
				{
					renderer.enabled = !dark;
				}
			}
			if (l != null)
			{
				l.intensity = ((!dark) ? baseI : (baseI * 0.08f));
			}
		}
	}
}
