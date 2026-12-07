using UnityEngine;
using UnityEngine.InputSystem;

public class Freelook : MonoBehaviour
{
	[SerializeField]
	private GameObject body;

	private float height;

	private float sens;

	private bool usingGamepad;

	private GamepadXBox gamepad;

	private Vector2 stickDeltaRead;

	private Vector2 stickDelta;

	[SerializeField]
	private float smooth;

	public Vector2 mouseDelta;

	private void Awake()
	{
		Cursor.lockState = CursorLockMode.Locked;
		height = base.transform.localPosition.y;
		sens = PlayerPrefs.GetFloat("cameraSens", 0.8f);
		usingGamepad = PlayerPrefs.GetInt("usingGamepad", 0) == 1;
		gamepad = new GamepadXBox();
		gamepad.XBoxAction.JoystickLook.performed += (InputAction.CallbackContext e) =>
		{
			stickDeltaRead = e.ReadValue<Vector2>();
		};
		gamepad.XBoxAction.JoystickLook.canceled += (InputAction.CallbackContext e) =>
		{
			stickDeltaRead = Vector2.zero;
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

	private void Update()
	{
		if (!(Time.timeScale < 1f))
		{
			if (!usingGamepad)
			{
				mouseDelta += new Vector2(TInput.GetAxis("Mouse X"), TInput.GetAxis("Mouse Y")) * sens;
				mouseDelta.y = Mathf.Clamp(mouseDelta.y, -75f, 75f);
				Vector2 vector = new Vector2(Mathf.LerpAngle(base.transform.localEulerAngles.x, 0f - mouseDelta.y, smooth), Mathf.LerpAngle(body.transform.localEulerAngles.y, mouseDelta.x, smooth));
				base.transform.localRotation = Quaternion.AngleAxis(vector.x, Vector2.right);
				body.transform.rotation = Quaternion.AngleAxis(vector.y, Vector3.up);
			}
			else
			{
				stickDelta += stickDeltaRead * sens;
				stickDelta.y = Mathf.Clamp(stickDelta.y, -75f, 75f);
				Vector2 vector2 = new Vector2(Mathf.LerpAngle(base.transform.localEulerAngles.x, 0f - stickDelta.y, smooth), Mathf.LerpAngle(body.transform.localEulerAngles.y, stickDelta.x, smooth));
				base.transform.localRotation = Quaternion.AngleAxis(vector2.x, Vector2.right);
				body.transform.rotation = Quaternion.AngleAxis(vector2.y, Vector3.up);
			}
			base.transform.localPosition = new Vector3(0f, height, 0f);
		}
	}
}
