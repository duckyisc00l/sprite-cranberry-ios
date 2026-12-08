using System.Collections;
using TMPro;
using UnityEngine;

public class GuidePlayer : MonoBehaviour
{
	[SerializeField]
	private GameObject taskLable;

	[SerializeField]
	private AudioClip taskSound;

	public GameObject hintLable;

	[SerializeField]
	private AudioClip hintSound;

	public bool lableTriggered1;

	public bool lableTriggered2;

	private int noHideOnNew;

	public void AssignNew(string str, int index)
	{
		str = TouchControls.Touchify(str);   // iPhone port: name the touch buttons, not PC keys
		switch (index)
		{
		case 1:
			taskLable.SetActive(value: true);
			taskLable.GetComponent<Animator>().Play("NewTask");
			if (str != "")
			{
				taskLable.GetComponent<AudioSource>().clip = taskSound;
				taskLable.GetComponent<AudioSource>().Play();
			}
			taskLable.GetComponent<TextMeshProUGUI>().text = str;
			break;
		case 0:
			noHideOnNew++;
			hintLable.SetActive(value: true);
			hintLable.GetComponent<Animator>().Play("NewHint");
			hintLable.GetComponent<AudioSource>().clip = hintSound;
			hintLable.GetComponent<AudioSource>().Play();
			hintLable.GetComponent<TextMeshProUGUI>().text = str;
			StartCoroutine(HideHint());
			break;
		case -1:
			noHideOnNew++;
			hintLable.SetActive(value: true);
			hintLable.GetComponent<TextMeshProUGUI>().text = str;
			StartCoroutine(HideHint());
			break;
		}
	}

	private IEnumerator HideHint()
	{
		int noHideOnNewLast = noHideOnNew;
		yield return new WaitForSeconds(15f);
		if (noHideOnNewLast == noHideOnNew)
		{
			hintLable.GetComponent<Animator>().Play("HideHint");
		}
	}
}
