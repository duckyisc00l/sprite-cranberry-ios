using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PublicHover : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public bool over;

	private Image frame;

	[SerializeField]
	private bool hoverColor;

	[SerializeField]
	private float smooth;

	private Color color0;

	[SerializeField]
	private Color color;

	private Color colorTo;

	private void Start()
	{
		frame = GetComponent<Image>();
		color0 = frame.color;
		colorTo = color0;
	}

	public void OnPointerEnter(PointerEventData e)
	{
		over = true;
	}

	public void OnPointerExit(PointerEventData e)
	{
		over = false;
	}

	private void Update()
	{
		if (hoverColor)
		{
			frame.color = Color.Lerp(GetComponent<Image>().color, colorTo, smooth);
			if (over)
			{
				colorTo = color;
			}
			else
			{
				colorTo = color0;
			}
		}
	}
}
