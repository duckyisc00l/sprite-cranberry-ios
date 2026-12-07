using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Fanta : MonoBehaviour
{
	[SerializeField]
	private Camera cameraMain;

	[SerializeField]
	private GameObject items;

	[SerializeField]
	private float force;

	[SerializeField]
	private bool keep;

	[SerializeField]
	private bool noShake;

	private Animator animator;

	[SerializeField]
	private GameObject previews;

	[SerializeField]
	private GameObject can;

	private GameObject sodaCan;

	private GamepadXBox gamepad;

	private bool buttonRT;

	private bool buttonY;

	private int countShake;

	private bool shaken;

	private bool deb;

	private void Start()
	{
		animator = GetComponent<Animator>();
		animator.enabled = true;
		if (previews.transform.Find("Soda Fanta") != null)
		{
			sodaCan = previews.transform.Find("Soda Fanta").gameObject;
		}
	}

	private void Awake()
	{
		gamepad = new GamepadXBox();
		gamepad.XBoxAction.ButtonRT.performed += (InputAction.CallbackContext e) =>
		{
			StartCoroutine(SetButton(order: true));
		};
		gamepad.XBoxAction.ButtonY.performed += (InputAction.CallbackContext e) =>
		{
			StartCoroutine(SetButton(order: false));
		};
	}

	private void OnEnable()
	{
		gamepad.Enable();
	}

	private void OnDisable()
	{
		gamepad.Disable();
		GetComponent<Rigidbody>().isKinematic = true;
	}

	private IEnumerator SetButton(bool order)
	{
		if (order)
		{
			buttonRT = true;
			yield return new WaitForEndOfFrame();
			buttonRT = false;
		}
		else
		{
			buttonY = true;
			yield return new WaitForEndOfFrame();
			buttonY = false;
		}
	}

	private void Update()
	{
		if (noShake)
		{
			shaken = true;
		}
		if (TInput.GetMouseButtonDown(1) || buttonY)
		{
			if (shaken)
			{
				return;
			}
			animator.Play("Shake");
			countShake++;
			shaken = countShake > Random.Range(5, 11);
		}
		if (TInput.GetKeyDown(KeyCode.Space) || TInput.GetMouseButtonDown(0) || buttonRT)
		{
			StartCoroutine(ThrowFanta());
		}
	}

	private IEnumerator ThrowFanta()
	{
		if (!deb)
		{
			deb = true;
			GameObject gameObject = ((!shaken) ? Object.Instantiate(sodaCan, items.transform) : Object.Instantiate(can, null));
			gameObject.SetActive(value: true);
			gameObject.GetComponent<Rigidbody>().isKinematic = false;
			gameObject.GetComponent<BoxCollider>().isTrigger = false;
			shaken = false;
			countShake = 0;
			gameObject.GetComponent<AudioSource>().pitch = (float)Random.Range(-2, 3) / 10f + 1f;
			gameObject.transform.position = cameraMain.transform.position + cameraMain.transform.forward / 2f;
			gameObject.GetComponent<Rigidbody>().AddForce(cameraMain.transform.forward * force, ForceMode.Acceleration);
			cameraMain.transform.parent.parent.GetComponent<ShakeAbove>().DoShakeCamera();
			if (!keep)
			{
				GetComponent<ItemQuantity>().quantity--;
			}
			yield return new WaitForSeconds(0.15f);
			deb = false;
		}
	}
}
