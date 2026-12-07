using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
	[Header("DEATH")]
	[SerializeField]
	private GameObject restartLabel;

	private AudioSource audioSrc;

	public bool skipAudio;

	[Header("END")]
	[SerializeField]
	private GameObject fade;

	private GamepadXBox gamepad;

	private bool buttonA;

	private bool usingGamepad;

	private bool death;

	private void Awake()
	{
		Time.timeScale = 1f;
		audioSrc = GetComponent<AudioSource>();
		gamepad = new GamepadXBox();
		usingGamepad = PlayerPrefs.GetInt("usingGamepad", 0) == 1;
		gamepad.XBoxAction.ButtonA.performed += (InputAction.CallbackContext e) =>
		{
			StartCoroutine(SetButtonA());
		};
	}

	private IEnumerator SetButtonA()
	{
		buttonA = true;
		yield return new WaitForEndOfFrame();
		buttonA = false;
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
		if ((TInput.GetKeyDown(KeyCode.Space) || buttonA) && death)
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		}
	}

	public IEnumerator Death()
	{
		if (!skipAudio)
		{
			audioSrc.Play();
		}
		Time.timeScale = 0.75f;
		death = true;
		while (audioSrc.isPlaying)
		{
			yield return null;
		}
		restartLabel.GetComponent<TextMeshProUGUI>().text = ((!usingGamepad) ? "[ SPACE ]" : "[ A ]");
		restartLabel.SetActive(value: true);
		Time.timeScale = 0f;
	}

	public IEnumerator DoEnd()
	{
		yield return new WaitForSeconds(5f);
		fade.GetComponent<Animator>().Play("EndOfGame");
		Time.timeScale = 0.9f;
	}
}
