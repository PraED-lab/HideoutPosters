using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PraEDLab.HideoutPosters
{
	public class BtnFade : MonoBehaviour
	{
		public Image bg;

		public TextMeshProUGUI tx;

		public float v;

		public float target;

		public bool dim;

		private static readonly Color Light = new Color(0.82f, 0.81f, 0.76f);

		private static readonly Color Dark = new Color(0.07f, 0.07f, 0.07f);

		private static readonly Color DimC = new Color(0.4f, 0.4f, 0.38f);

		private void Update()
		{
			if (!Mathf.Approximately(v, target))
			{
				v = Mathf.MoveTowards(v, target, Time.unscaledDeltaTime * 7f);
				Apply();
			}
		}

		public void Apply()
		{
			if (!(bg == null))
			{
				Sprite sprite = FreePlace.TkBtn();
				bg.sprite = sprite;
				bg.type = Image.Type.Simple;
				float num = v * v * (3f - 2f * v);
				bg.color = ((!(sprite != null)) ? new Color(0.78f, 0.77f, 0.71f, num) : new Color(1f, 1f, 1f, num));
				if (tx != null)
				{
					tx.color = ((!dim) ? Color.Lerp(Light, Dark, num) : DimC);
				}
				bg.transform.localScale = Vector3.one * (0.97f + 0.03f * num);
			}
		}
	}
}
