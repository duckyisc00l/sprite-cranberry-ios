using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Freeroam : MonoBehaviour
{
	private CharacterController controller;

	[SerializeField]
	private Camera cameraMain;

	private Animator animator;

	[SerializeField]
	private float speed;

	private float defaultSpeed;

	private bool buttonLTDown;

	private bool buttonLTUp;

	private GamepadXBox gamepad;

	public Vector2 move;

	public bool moving;

	private float velo;

	[SerializeField]
	private float force = 0.15f;

	[SerializeField]
	private float jumpHeight;

	public int addFov;

	private float valueTo;

	private float sprintBlend;

	private float newSprintBlend;

	private bool shiftDown;

	private void Awake()
	{
		controller = GetComponent<CharacterController>();
		animator = cameraMain.transform.parent.GetComponent<Animator>();
		defaultSpeed = speed;
		gamepad = new GamepadXBox();
		gamepad.XBoxAction.ButtonLT.performed += (InputAction.CallbackContext e) =>
		{
			StartCoroutine(SetButtonLT(order: true));
		};
		gamepad.XBoxAction.ButtonLT.canceled += (InputAction.CallbackContext e) =>
		{
			StartCoroutine(SetButtonLT(order: false));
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

	private IEnumerator SetButtonLT(bool order)
	{
		if (order)
		{
			buttonLTDown = true;
			yield return new WaitForEndOfFrame();
			buttonLTDown = false;
		}
		else
		{
			buttonLTUp = true;
			yield return new WaitForEndOfFrame();
			buttonLTUp = false;
		}
	}

	private void Update()
	{
		if (!(Time.timeScale < 1f))
		{
			Sprint();
			move = new Vector2(TInput.GetAxisRaw("Horizontal"), TInput.GetAxisRaw("Vertical"));
			moving = move.magnitude > 0f;
			Vector3 normalized = (base.transform.forward * move.y + base.transform.right * move.x).normalized;
			controller.Move(normalized * speed * Time.deltaTime);
			Vector3 vector = base.transform.up * velo;
			controller.Move(vector * Time.deltaTime);
			if (Physics.SphereCast(base.transform.position, 0.4f, -Vector3.up, out var _, 0.7f))
			{
				velo = -5f;
			}
			else
			{
				velo -= force;
			}
		}
	}

	private void sprint()
	{
		if (TInput.GetKeyDown(KeyCode.LeftShift) || buttonLTDown)
		{
			if (!moving || move.y < 0f)
			{
				return;
			}
			shiftDown = true;
			DoSprint(true);
		}
		if (TInput.GetKeyUp(KeyCode.LeftShift) || buttonLTUp)
		{
			shiftDown = false;
			DoSprint(false);
		}
		if ((!moving && !shiftDown) || (!moving && shiftDown))
		{
			DoSprint(null);
		}
		else if ((moving && !shiftDown) || move.y < 0f)
		{
			DoSprint(false);
		}
		void DoSprint(bool? boolean)
		{
			if (boolean == true)
			{
				valueTo = defaultSpeed * 1.25f;
				newSprintBlend = 1f;
				animator.Play("FootstepSprint", 1);
				if (addFov > -1)
				{
					addFov = 5;
				}
			}
			else if (boolean == false)
			{
				valueTo = defaultSpeed / 1.25f;
				newSprintBlend = 0.5f;
				animator.Play("FootstepWalk", 1);
				if (addFov > -1)
				{
					addFov = 0;
				}
			}
			else
			{
				valueTo = defaultSpeed / 1.25f;
				newSprintBlend = 0f;
				animator.Play("Empty", 1);
				if (addFov > -1)
				{
					addFov = 0;
				}
			}
		}
	}

	private void Sprint()
	{
		cameraMain.fieldOfView = Mathf.Lerp(cameraMain.fieldOfView, 75 + addFov, 0.25f);
		sprintBlend = Mathf.Lerp(sprintBlend, newSprintBlend, 0.1f);
		animator.SetFloat("Sprint Blend", sprintBlend);
		animator.SetFloat("Sprint Blend", sprintBlend);
		speed = Mathf.Lerp(speed, valueTo, 0.25f);
		sprint();
	}
}
