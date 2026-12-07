using UnityEngine;

public class ItemQuantity : MonoBehaviour
{
	public int quantity = 1;

	public void Add()
	{
		quantity++;
	}

	private void Update()
	{
		if (quantity == 0)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
