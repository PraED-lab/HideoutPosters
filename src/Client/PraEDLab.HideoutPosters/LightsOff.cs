using System.Collections.Generic;
using UnityEngine;

namespace PraEDLab.HideoutPosters
{
	public class LightsOff : MonoBehaviour
	{
		private readonly List<KeyValuePair<Renderer, Material>> mats = new List<KeyValuePair<Renderer, Material>>();

		private readonly List<Behaviour> stopped = new List<Behaviour>();

		private readonly List<Renderer> hidden = new List<Renderer>();

		public void Apply()
		{
			Material material = Glow.DarkGlass();
			Behaviour[] componentsInChildren = GetComponentsInChildren<Behaviour>(true);
			foreach (Behaviour behaviour in componentsInChildren)
			{
				if ((behaviour is NeonFlicker || behaviour is NeonBlink || behaviour is NeonFaulty || behaviour is NeonFx || behaviour is NeonPolice || behaviour is Twinkle || behaviour is FireFlicker) && behaviour.enabled)
				{
					behaviour.enabled = false;
					stopped.Add(behaviour);
				}
			}
			Light[] componentsInChildren2 = GetComponentsInChildren<Light>(true);
			foreach (Light light in componentsInChildren2)
			{
				light.enabled = false;
			}
			Renderer[] componentsInChildren3 = GetComponentsInChildren<Renderer>(true);
			foreach (Renderer renderer in componentsInChildren3)
			{
				if (renderer.gameObject.name == "Halo")
				{
					if (renderer.enabled)
					{
						renderer.enabled = false;
						hidden.Add(renderer);
					}
					continue;
				}
				if (Glow.IsBright(renderer.sharedMaterial))
				{
					mats.Add(new KeyValuePair<Renderer, Material>(renderer, renderer.sharedMaterial));
					if (material != null)
					{
						renderer.sharedMaterial = material;
					}
				}
				if (!renderer.enabled && renderer.gameObject.name == "Neon")
				{
					renderer.enabled = true;
					hidden.Add(null);
				}
			}
		}

		public void Restore()
		{
			foreach (KeyValuePair<Renderer, Material> mat in mats)
			{
				if (mat.Key != null)
				{
					mat.Key.sharedMaterial = mat.Value;
				}
			}
			foreach (Renderer item in hidden)
			{
				if (item != null)
				{
					item.enabled = true;
				}
			}
			foreach (Behaviour item2 in stopped)
			{
				if (item2 != null)
				{
					item2.enabled = true;
				}
			}
			Light[] componentsInChildren = GetComponentsInChildren<Light>(true);
			foreach (Light light in componentsInChildren)
			{
				light.enabled = true;
			}
			Object.Destroy(this);
		}
	}
}
