using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class FantaGun : MonoBehaviour
{
	[SerializeField]
	private Camera cameraMain;

	[SerializeField]
	private float force;

	private Animator animator;

	[SerializeField]
	private GameObject previews;

	[SerializeField]
	private GameObject can;

	[SerializeField]
	private float damage = 0.1f;

	private GamepadXBox gamepad;

	private bool buttonRT;

	private bool deb;

	[SerializeField]
	private AudioClip sound;

	private void Awake()
	{
		animator = GetComponent<Animator>();
		animator.enabled = true;
		can.GetComponent<SodaCollision>().damage = damage;
		gamepad = new GamepadXBox();
		gamepad.XBoxAction.ButtonRT.performed += (InputAction.CallbackContext e) =>
		{
			StartCoroutine(SetButtonRT());
		};
	}

	private IEnumerator SetButtonRT()
	{
		buttonRT = true;
		yield return new WaitForEndOfFrame();
		buttonRT = false;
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
		if ((TInput.GetKeyDown(KeyCode.Space) || TInput.GetMouseButtonDown(0) || buttonRT) && !deb)
		{
			StartCoroutine(FireAnim());
		}
	}

	private IEnumerator FireAnim()
	{
		deb = true;
		animator.SetTrigger("Fire");
		yield return new WaitForSeconds(0.27f);
		deb = false;
	}

	private void FireSoda()
	{
		GameObject obj = Object.Instantiate(can, null);
		obj.GetComponent<AudioSource>().clip = sound;
		obj.GetComponent<AudioSource>().volume = 0.75f;
		obj.SetActive(value: true);
		obj.GetComponent<Rigidbody>().isKinematic = false;
		obj.GetComponent<BoxCollider>().isTrigger = false;
		obj.GetComponent<AudioSource>().pitch = (float)Random.Range(-2, 3) / 10f + 1f;
		obj.transform.position = cameraMain.transform.position + cameraMain.transform.forward / 2f;
		obj.GetComponent<Rigidbody>().AddForce(cameraMain.transform.forward * force, ForceMode.Acceleration);
		cameraMain.transform.parent.parent.GetComponent<ShakeAbove>().DoShakeCamera();
	}
}
