using System.Linq;
using UnityEngine;

namespace PraEDLab.HideoutPosters
{
	public class NeonBlink : MonoBehaviour
	{
		private Renderer[] rs;

		private Light l;

		private float baseI;

		private float next;

		private bool off;

		private void Start()
		{
			rs = (from x in GetComponentsInChildren<Renderer>()
				where x.gameObject.name == "Neon" || x.gameObject.name == "Halo"
				select x).ToArray();
			l = GetComponentInChildren<Light>();
			if (l != null)
			{
				baseI = l.intensity;
			}
			next = Time.time + 0.4f;
		}

		private void Update()
		{
			if (Time.time < next)
			{
				return;
			}
			off = !off;
			next = Time.time + ((!off) ? 0.55f : 0.3f) * Glow.Slow;
			Renderer[] array = rs;
			foreach (Renderer renderer in array)
			{
				if (renderer != null)
				{
					renderer.enabled = !off;
				}
			}
			if (l != null)
			{
				l.intensity = ((!off) ? baseI : (baseI * 0.05f));
			}
		}
	}
}
