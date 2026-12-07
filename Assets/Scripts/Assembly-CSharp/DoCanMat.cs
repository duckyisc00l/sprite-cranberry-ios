using UnityEngine;

public class DoCanMat : MonoBehaviour
{
	private int modeIndex;

	[SerializeField]
	private Material fantaMat;

	private void Awake()
	{
		modeIndex = PlayerPrefs.GetInt("modeIndex", 1);
		if (modeIndex >= 2)
		{
			MeshRenderer component = GetComponent<MeshRenderer>();
			Texture2D mainTexture = Resources.Load<Texture2D>("Fanta");
			component.material.mainTexture = mainTexture;
		}
	}
}
