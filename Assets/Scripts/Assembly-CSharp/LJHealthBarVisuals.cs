using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LJHealthBarVisuals : MonoBehaviour
{
	[SerializeField]
	private GameObject LJ;

	[SerializeField]
	private bool clampHealth = true;

	private GameObject bar;

	private bool showUp;

	private Image image;

	private Animator animator;

	private float health;

	private float healthLast;

	private void Start()
	{
		bar = base.transform.GetChild(0).gameObject;
		animator = bar.GetComponent<Animator>();
		image = bar.GetComponent<Image>();
		health = LJ.GetComponent<NavigationScriptEnding>().health;
		healthLast = health;
	}

	private void Update()
	{
		if (clampHealth)
		{
			LJ.GetComponent<NavigationScriptEnding>().health = Mathf.Clamp(LJ.GetComponent<NavigationScriptEnding>().health, -2f, float.PositiveInfinity);
		}
		health = LJ.GetComponent<NavigationScriptEnding>().health;
		if (health != healthLast)
		{
			animator.Play("LJHealHealthBar");
			if (!showUp)
			{
				showUp = true;
				StartCoroutine(ShowUp(0f));
			}
		}
		healthLast = health;
		image.fillAmount = Mathf.Lerp(image.fillAmount, Mathf.Clamp01((health - 2f) / -4f), 0.25f);
	}

	private IEnumerator ShowUp(float timeout)
	{
		bar.SetActive(value: false);
		GetComponent<Image>().enabled = false;
		yield return new WaitForSeconds(timeout);
		bar.SetActive(value: true);
		GetComponent<Image>().enabled = true;
		animator.Play("LJHealHealthBar");
	}
}
