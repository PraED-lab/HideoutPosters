using UnityEngine;

namespace PraEDLab.HideoutPosters
{
	public class FireFlicker : MonoBehaviour
	{
		public Light l;

		public float baseI;

		public int seed;

		private float t;

		private void Update()
		{
			if (!(l == null) && l.enabled)
			{
				t += Time.deltaTime;
				float num = Mathf.PerlinNoise(t * 3.1f + (float)(seed % 100), 0.37f) * 0.6f + Mathf.PerlinNoise(t * 9.3f, (float)(seed % 50) + 0.5f) * 0.4f;
				l.intensity = baseI * (0.55f + 0.9f * num);
				l.color = Color.Lerp(new Color(1f, 0.38f, 0.08f), new Color(1f, 0.62f, 0.25f), num);
			}
		}
	}
}
