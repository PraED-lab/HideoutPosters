using UnityEngine;

namespace PraEDLab.HideoutPosters
{
	public class GlowCull : MonoBehaviour
	{
		public Light l;

		private float next;

		private void Update()
		{
			if (!(l == null) && !(Time.time < next))
			{
				next = Time.time + 0.5f;
				if (GetComponentInParent<LightsOff>() != null)
				{
					l.enabled = false;
				}
				else if (!l.enabled)
				{
					l.enabled = true;
				}
			}
		}
	}
}
