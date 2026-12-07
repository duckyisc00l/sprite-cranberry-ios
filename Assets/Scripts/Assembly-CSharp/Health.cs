using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
	public float hurt;

	[SerializeField]
	private GameObject indicator;

	[SerializeField]
	private GameObject menu;

	[SerializeField]
	private GameObject cameraAnimated;

	[SerializeField]
	private GameObject viewModel;

	private Animator animator;

	private AudioSource audioSrc;

	[SerializeField]
	private AudioClip deathSound;

	private ParticleSystem spriteSpread;

	private void Start()
	{
		spriteSpread = base.transform.Find("SpriteSpread").GetComponent<ParticleSystem>();
		animator = cameraAnimated.GetComponent<Animator>();
		audioSrc = GetComponent<AudioSource>();
	}

	private IEnumerator TakeDamage(float amount)
	{
		if (!(hurt >= 2f))
		{
			hurt += amount;
			cameraAnimated.transform.parent.GetComponent<ShakeAbove>().DoShakeCamera();
			spriteSpread.Play();
			LeanTween.value(indicator, new Color(1f, 1f, 1f, 0f), Color.white, 0.25f).setOnUpdate((Color v) =>
			{
				indicator.GetComponent<Image>().color = v;
			});
			if (hurt >= 2f)
			{
				animator.Play("Fall");
				audioSrc.pitch = 1f;
				audioSrc.clip = deathSound;
				audioSrc.Play();
				viewModel.SetActive(value: false);
			}
			else
			{
				audioSrc.pitch = 1f + (float)Random.Range(0, 3) / 10f;
				audioSrc.Play();
			}
			yield return new WaitForSeconds(0.75f);
			LeanTween.value(indicator, Color.white, new Color(1f, 1f, 1f, 0f), 0.25f).setOnUpdate((Color v) =>
			{
				indicator.GetComponent<Image>().color = v;
			});
		}
	}

	public void DoTakeDamage(float amount)
	{
		StartCoroutine(TakeDamage(amount));
	}
}
