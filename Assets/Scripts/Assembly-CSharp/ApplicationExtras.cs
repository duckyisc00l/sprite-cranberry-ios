using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ApplicationExtras : MonoBehaviour
{
	public bool dontMenu;

	private bool ctrlDown;

	private bool shiftDown;

	private bool fpsLock;

	private int modeIndex;

	private GamepadXBox gamepad;

	private void Awake()
	{
		fpsLock = PlayerPrefs.GetInt("fpsLock", 1) == 1;
		if (fpsLock)
		{
			Application.targetFrameRate = 60;
		}
		else
		{
			Application.targetFrameRate = -1;
		}
		modeIndex = PlayerPrefs.GetInt("modeIndex", 1);
		gamepad = new GamepadXBox();
		gamepad.XBoxAction.ButtonMenu.performed += (InputAction.CallbackContext e) =>
		{
			SceneManager.LoadScene(0);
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
		if (Input.GetKeyDown(KeyCode.Escape) && !dontMenu)
		{
			SceneManager.LoadScene(0);
		}
		if (ctrlDown && shiftDown && Input.GetKeyDown(KeyCode.R))
		{
			if (dontMenu)
			{
				SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
			}
			else
			{
				if (base.name != "UICanvas")
				{
					return;
				}
				PlayerPrefs.DeleteAll();
			}
		}
		if (Input.GetKeyDown(KeyCode.LeftControl))
		{
			ctrlDown = true;
		}
		if (Input.GetKeyUp(KeyCode.LeftControl))
		{
			ctrlDown = false;
		}
		if (Input.GetKeyDown(KeyCode.LeftShift))
		{
			shiftDown = true;
		}
		if (Input.GetKeyUp(KeyCode.LeftShift))
		{
			shiftDown = false;
		}
	}

	private void DoCloseApplication()
	{
		MonoBehaviour.print("CLOSE APPLICATION");
		Application.Quit();
	}

	private void DoFirstEnd()
	{
		if (modeIndex > 1)
		{
			SceneManager.LoadScene(2);
		}
		else
		{
			SceneManager.LoadScene(0);
		}
	}
}
