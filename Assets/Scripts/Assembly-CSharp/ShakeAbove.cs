using System.Collections.Generic;
using EZCameraShake;
using UnityEngine;

public class ShakeAbove : MonoBehaviour
{
	public List<float> values = new List<float>();

	public bool disabled;

	public void DoShakeCamera()
	{
		if (!disabled)
		{
			CameraShaker.Instance.ShakeOnce(values[0], values[1], values[2], values[3]);
		}
	}
}
