using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PraEDLab.HideoutPosters
{
	public class CardHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IEventSystemHandler
	{
		public Action enter;

		public Action exit;

		public void OnPointerEnter(PointerEventData e)
		{
			if (enter != null)
			{
				enter();
			}
		}

		public void OnPointerExit(PointerEventData e)
		{
			if (exit != null)
			{
				exit();
			}
		}
	}
}
