using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
	private int levelIndex;

	[Header("ANIMATE")]
	[SerializeField]
	private float smooth;

	private float valueTo = 0.1f;

	[Header("SOUNDS")]
	[SerializeField]
	private AudioClip hoverSound;

	[SerializeField]
	private AudioClip selectSound;

	[Header("BUTTONS")]
	[SerializeField]
	private List<GameObject> buttons = new List<GameObject>();

	private bool notAllow;

	[SerializeField]
	private LayerMask layer;

	private Camera cameraMain;

	private AudioSource audioSrc;

	[Header("GAMEPAD")]
	public bool usingGamepad;

	private GamepadXBox gamepad;

	private GameObject soda;

	private bool soundDeb;

	private int buttonIndex;

	private bool allowSelect;

	private bool selected;

	private bool buttonDeb;

	[SerializeField]
	private GameObject Fadeout;

	[SerializeField]
	private GameObject menuOptions;

	private bool menuOptionsDeb;

	private bool menuOptionsOpened;

	private void Awake()
	{
		cameraMain = GetComponent<Camera>();
		audioSrc = GetComponent<AudioSource>();
		Cursor.lockState = CursorLockMode.None;
		usingGamepad = false;
		PlayerPrefs.SetInt("usingGamepad", 0);
		gamepad = new GamepadXBox();
		gamepad.XBoxAction.JoystickROnce.performed += (InputAction.CallbackContext e) =>
		{
			if (!selected)
			{
				buttonIndex++;
				allowSelect = true;
				DoSound();
			}
		};
		gamepad.XBoxAction.JoystickLOnce.performed += (InputAction.CallbackContext e) =>
		{
			if (!selected)
			{
				buttonIndex--;
				allowSelect = true;
				DoSound();
			}
		};
		gamepad.XBoxAction.ButtonA.performed += (InputAction.CallbackContext e) =>
		{
			PlayerPrefs.SetInt("usingGamepad", 1);
			usingGamepad = true;
			if (!selected && !buttonDeb)
			{
				StartCoroutine(FireButton(buttons[buttonIndex]));
				selected = true;
			}
		};
		gamepad.XBoxAction.ButtonB.performed += (InputAction.CallbackContext e) =>
		{
			if (selected && !buttonDeb)
			{
				StartCoroutine(FireButton(buttons[buttonIndex]));
				selected = false;
			}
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

	private void DoSound()
	{
		if (!soundDeb)
		{
			soundDeb = true;
			audioSrc.clip = hoverSound;
			audioSrc.pitch = 1f + (float)Random.Range(0, 4) / 10f;
			audioSrc.Play();
		}
	}

	private void Update()
	{
		levelIndex = PlayerPrefs.GetInt("levelIndex", 1);
		cameraMain.transform.localPosition = Vector3.Lerp(cameraMain.transform.localPosition, Vector3.forward * (TInput.mousePosition.x - (float)(Screen.width / 2)) / 1875f + Vector3.left * (TInput.mousePosition.y - (float)(Screen.width / 2)) / 1250f, 0.1f);
		if (notAllow)
		{
			return;
		}
		if (Physics.Raycast(cameraMain.ScreenPointToRay(TInput.mousePosition), out var hitInfo, (int)layer) && hitInfo.collider.CompareTag("FantaButton"))
		{
			soda = hitInfo.collider.gameObject;
			DoSound();
			allowSelect = false;
		}
		else
		{
			soundDeb = false;
			soda = null;
		}
		buttonIndex = ((buttonIndex <= 2) ? ((buttonIndex < 0) ? 2 : buttonIndex) : 0);
		int count = buttons.Count;
		for (int i = 0; i < count; i++)
		{
			if (soda == buttons[i])
			{
				buttons[i].transform.localPosition = Vector3.Lerp(buttons[i].transform.localPosition, base.transform.up * valueTo, smooth);
			}
			if (soda != buttons[i] || buttons[buttonIndex] != buttons[i])
			{
				buttons[i].transform.localPosition = Vector3.Lerp(buttons[i].transform.localPosition, Vector3.zero, smooth);
			}
			if (buttons[buttonIndex] == buttons[i] && allowSelect)
			{
				buttons[buttonIndex].transform.localPosition = Vector3.Lerp(buttons[buttonIndex].transform.localPosition, base.transform.up * valueTo, smooth);
			}
			if (TInput.GetMouseButtonDown(0) && soda == buttons[i])
			{
				StartCoroutine(FireButton(buttons[i]));
			}
		}
	}

	private IEnumerator FireButton(GameObject button)
	{
		if (!buttonDeb)
		{
			buttonDeb = true;
			button.GetComponent<SodaButtonEvent>().sodaButtonEvent.Invoke();
			audioSrc.clip = selectSound;
			audioSrc.Play();
			yield return new WaitForSeconds(1f);
			buttonDeb = false;
		}
	}

	private IEnumerator DoStartGameRaw()
	{
		notAllow = true;
		Fadeout.SetActive(value: true);
		yield return new WaitForSeconds(0.25f);
		SceneManager.LoadScene(levelIndex);
	}

	private IEnumerator DoMenuOptionsRaw()
	{
		if (!menuOptionsDeb)
		{
			if (!menuOptionsOpened)
			{
				menuOptionsOpened = true;
				menuOptions.GetComponent<Animator>().Play("EnableMenuOptions");
			}
			else
			{
				menuOptionsOpened = false;
				menuOptions.GetComponent<Animator>().Play("DisableMenuOptions");
			}
			yield return new WaitForSeconds(0.25f);
			menuOptionsDeb = false;
		}
	}

	private IEnumerator DoQuitGameRaw()
	{
		notAllow = true;
		Fadeout.SetActive(value: true);
		Fadeout.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "GAME END";
		yield return new WaitForSeconds(0.2f);
		Application.Quit();
		MonoBehaviour.print("CLOSE APPLICATION");
	}

	public void DoStartGame()
	{
		StartCoroutine(DoStartGameRaw());
	}

	public void DoMenuOptions()
	{
		StartCoroutine(DoMenuOptionsRaw());
	}

	public void DoQuitGame()
	{
		StartCoroutine(DoQuitGameRaw());
	}
}
