using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Flashlight : MonoBehaviour
{
	[SerializeField]
	private List<AudioClip> toggleSounds = new List<AudioClip>();

	private AudioSource audioSrc;

	private GamepadXBox gamepad;

	private bool buttonRT;

	private void Awake()
	{
		audioSrc = GetComponent<AudioSource>();
		gamepad = new GamepadXBox();
		gamepad.XBoxAction.ButtonRT.performed += (InputAction.CallbackContext e) =>
		{
			StartCoroutine(SetButtonRT());
		};
	}

	private void OnEnable()
	{
		gamepad.Enable();
	}

	private void OnDisable()
	{
		gamepad.Disable();
	}

	private IEnumerator SetButtonRT()
	{
		buttonRT = true;
		yield return new WaitForEndOfFrame();
		buttonRT = false;
	}

	private void Update()
	{
		if (TInput.GetKeyDown(KeyCode.Space) || TInput.GetMouseButtonDown(0) || buttonRT)
		{
			audioSrc.clip = toggleSounds[Random.Range(0, toggleSounds.Count)];
			audioSrc.Play();
			int childCount = base.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				GameObject obj = base.transform.GetChild(i).gameObject;
				obj.SetActive(!obj.activeSelf);
			}
		}
	}
}
