using UnityEngine;

public class GetMenu : MonoBehaviour
{
	[SerializeField]
	private GameObject menu;

	public void MenuDeath()
	{
		StartCoroutine(menu.GetComponent<Menu>().Death());
	}
}
