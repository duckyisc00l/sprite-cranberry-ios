using UnityEngine;

public class HardOnly : MonoBehaviour
{
	private int modeIndex;

	private void Start()
	{
		modeIndex = PlayerPrefs.GetInt("modeIndex", 1);
		if (modeIndex < 2)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
