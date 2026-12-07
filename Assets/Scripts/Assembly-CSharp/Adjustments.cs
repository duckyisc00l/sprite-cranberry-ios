using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Adjustments : MonoBehaviour
{
	[Header("SENS")]
	[SerializeField]
	private GameObject sensLable;

	[SerializeField]
	private GameObject up;

	[SerializeField]
	private GameObject down;

	private float sens;

	[Header("FPS LOCK")]
	[SerializeField]
	private GameObject lockBtn;

	[SerializeField]
	private GameObject lockLable;

	private bool fpsLocked;

	[Header("MODE")]
	[SerializeField]
	private GameObject modeBtn;

	[SerializeField]
	private GameObject modeLable;

	private int modeIndex;

	[Header("LEVEL")]
	[SerializeField]
	private GameObject levelBtn;

	[SerializeField]
	private GameObject levelLable;

	private int levelIndex;

	private string forestName;

	private bool forestUnlocked;

	[Header("GAMEPAD")]
	private bool usingGamepad;

	private int buttonIndex;

	[SerializeField]
	private List<GameObject> buttons = new List<GameObject>();

	private bool buttonA;

	private GamepadXBox gamepad;

	private bool ignore;

	private void Awake()
	{
		sens = PlayerPrefs.GetFloat("cameraSens", 0.8f);
		fpsLocked = PlayerPrefs.GetInt("fpsLock", 1) == 1;
		modeIndex = PlayerPrefs.GetInt("modeIndex", 1);
		levelIndex = PlayerPrefs.GetInt("levelIndex", 1);
		forestUnlocked = PlayerPrefs.GetInt("forestUnlocked", 0) == 1;
		PlayerPrefs.SetInt("diedGun", 0);
		PlayerPrefs.SetInt("diedAt", -1);
		gamepad = new GamepadXBox();
		gamepad.XBoxAction.ButtonB.performed += (InputAction.CallbackContext e) =>
		{
			CheckLevel();
		};
		gamepad.XBoxAction.ButtonA.performed += (InputAction.CallbackContext e) =>
		{
			StartCoroutine(InputButtonA());
		};
		gamepad.XBoxAction.JoystickROnce.performed += (InputAction.CallbackContext e) =>
		{
			if (!ignore)
			{
				buttonIndex++;
			}
		};
		gamepad.XBoxAction.JoystickLOnce.performed += (InputAction.CallbackContext e) =>
		{
			if (!ignore)
			{
				buttonIndex--;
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

	private IEnumerator InputButtonA()
	{
		if (!ignore)
		{
			buttonA = true;
			yield return new WaitForEndOfFrame();
			buttonA = false;
		}
	}

	private IEnumerator SetIgnore()
	{
		yield return new WaitForSeconds(0.1f);
		ignore = false;
	}

	private void UseSensUp()
	{
		sens += 0.1f;
		PlayerPrefs.SetFloat("cameraSens", sens);
	}

	private void UseSensDown()
	{
		sens -= 0.1f;
		PlayerPrefs.SetFloat("cameraSens", sens);
	}

	private void UseFpsLock()
	{
		fpsLocked = !fpsLocked;
		PlayerPrefs.SetInt("fpsLock", fpsLocked ? 1 : 0);
	}

	private void UseMode()
	{
		modeIndex++;
		if (modeIndex > 2)
		{
			modeIndex = 0;
		}
		PlayerPrefs.SetInt("modeIndex", modeIndex);
	}

	private void UseLevel()
	{
		levelIndex++;
		if (levelIndex > 2)
		{
			levelIndex = 1;
		}
		PlayerPrefs.SetInt("levelIndex", levelIndex);
	}

	private void CheckLevel()
	{
		if (!forestUnlocked && base.transform.parent.parent.GetComponent<CanvasGroup>().alpha != 0f)
		{
			levelIndex = 1;
			PlayerPrefs.SetInt("levelIndex", levelIndex);
		}
	}

	private void Update()
	{
		if (base.transform.parent.parent.GetComponent<CanvasGroup>().alpha == 0f)
		{
			ignore = true;
		}
		else
		{
			StartCoroutine(SetIgnore());
		}
		usingGamepad = Camera.main.GetComponent<MainMenu>().usingGamepad;
		if (usingGamepad)
		{
			buttonIndex = Mathf.Clamp(buttonIndex, 0, buttons.Count - 1);
			int count = buttons.Count;
			for (int i = 0; i < count; i++)
			{
				if (buttons[buttonIndex] == buttons[i])
				{
					buttons[i].GetComponent<PublicHover>().over = true;
				}
				else
				{
					buttons[i].GetComponent<PublicHover>().over = false;
				}
			}
		}
		sens = Mathf.Clamp(sens, 0.1f, 5f);
		sensLable.GetComponent<TextMeshProUGUI>().text = sens.ToString();
		bool over = up.GetComponent<PublicHover>().over;
		bool over2 = down.GetComponent<PublicHover>().over;
		if ((TInput.GetMouseButtonDown(0) & over) || (buttonA & over))
		{
			UseSensUp();
		}
		if ((TInput.GetMouseButtonDown(0) & over2) || (buttonA & over2))
		{
			UseSensDown();
		}
		lockLable.GetComponent<TextMeshProUGUI>().text = (fpsLocked ? "ON" : "OFF");
		bool over3 = lockBtn.GetComponent<PublicHover>().over;
		if ((TInput.GetMouseButtonDown(0) & over3) || (buttonA & over3))
		{
			UseFpsLock();
		}
		modeLable.GetComponent<TextMeshProUGUI>().text = ((modeIndex == 0) ? "EASY" : ((modeIndex == 1) ? "MEDIUM" : "HARD"));
		bool over4 = modeBtn.GetComponent<PublicHover>().over;
		if ((TInput.GetMouseButtonDown(0) & over4) || (buttonA & over4))
		{
			UseMode();
		}
		forestName = (forestUnlocked ? "FOREST" : "FOREST (LOCKED)");
		levelLable.GetComponent<TextMeshProUGUI>().text = ((levelIndex == 1) ? "HOME" : forestName);
		bool over5 = levelBtn.GetComponent<PublicHover>().over;
		if ((TInput.GetMouseButtonDown(0) & over5) || (buttonA & over5))
		{
			UseLevel();
		}
		if (!over5)
		{
			CheckLevel();
		}
	}
}
