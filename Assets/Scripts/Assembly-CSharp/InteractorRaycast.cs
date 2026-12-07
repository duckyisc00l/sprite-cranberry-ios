using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractorRaycast : MonoBehaviour
{
	public LayerMask layer;

	[SerializeField]
	private GameObject pointer;

	[SerializeField]
	private GameObject indicator;

	private GamepadXBox gamepad;

	private bool buttonX;

	private void Awake()
	{
		gamepad = new GamepadXBox();
		gamepad.XBoxAction.ButtonX.performed += (InputAction.CallbackContext e) =>
		{
			StartCoroutine(SetButtonX());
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

	private IEnumerator SetButtonX()
	{
		buttonX = true;
		yield return new WaitForEndOfFrame();
		buttonX = false;
	}

	private void Update()
	{
		bool num = Physics.Raycast(base.transform.position, base.transform.forward, out var hitInfo, 2f, layer);
		indicator.SetActive(!pointer.activeSelf);
		if (num)
		{
			KeyCode keyAction = hitInfo.collider.GetComponent<InteractEvent>().keyAction;
			bool clickAction = hitInfo.collider.GetComponent<InteractEvent>().clickAction;
			if ((bool)hitInfo.collider.GetComponent<InteractEvent>())
			{
				pointer.SetActive(value: false);
				if (TInput.GetKeyDown(keyAction) || buttonX || (clickAction && TInput.GetMouseButtonDown(0)))
				{
					hitInfo.collider.GetComponent<InteractEvent>().Event.Invoke();
				}
			}
		}
		else
		{
			pointer.SetActive(value: true);
		}
	}
}
