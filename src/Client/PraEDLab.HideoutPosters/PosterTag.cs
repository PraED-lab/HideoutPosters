using UnityEngine;

namespace PraEDLab.HideoutPosters
{
	public class PosterTag : MonoBehaviour
	{
		public string File;

		public Texture2D Baked;

		public int Stamped;

		public bool Dirty;

		private float nextApply;

		private void Update()
		{
			if (Dirty && !(Baked == null) && !(Time.unscaledTime < nextApply))
			{
				Baked.Apply(true);
				Dirty = false;
				nextApply = Time.unscaledTime + 0.2f;
			}
		}

		private void OnDestroy()
		{
			if (Baked != null)
			{
				Object.Destroy(Baked);
			}
		}
	}
}
