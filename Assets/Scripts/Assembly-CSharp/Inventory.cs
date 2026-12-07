using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> slots = new List<GameObject>();

	[SerializeField]
	private GameObject viewModel;

	private int index = -1;

	public List<GameObject> items = new List<GameObject>();

	private GamepadXBox gamepad;

	private bool buttonUp;

	private bool buttonDown;

	private bool buttonB;

	private bool usingGamepad;

	private int scrollIndex = 2;

	private int min;

	private int max = 2;

	private bool lableTriggered;

	private void Awake()
	{
		gamepad = new GamepadXBox();
		gamepad.XBoxAction.ButtonRB.performed += (InputAction.CallbackContext e) =>
		{
			StartCoroutine(SetButton(true));
		};
		gamepad.XBoxAction.ButtonLB.performed += (InputAction.CallbackContext e) =>
		{
			StartCoroutine(SetButton(false));
		};
		gamepad.XBoxAction.ButtonB.performed += (InputAction.CallbackContext e) =>
		{
			StartCoroutine(SetButton(null));
		};
		usingGamepad = PlayerPrefs.GetInt("usingGamepad", 0) == 1;
	}

	private void OnEnable()
	{
		gamepad.Enable();
	}

	private void OnDisable()
	{
		gamepad.Disable();
	}

	private IEnumerator SetButton(bool? order)
	{
		if (order == true)
		{
			buttonUp = true;
			yield return new WaitForEndOfFrame();
			buttonUp = false;
		}
		else if (order == false)
		{
			buttonDown = true;
			yield return new WaitForEndOfFrame();
			buttonDown = false;
		}
		else
		{
			buttonB = true;
			yield return new WaitForEndOfFrame();
			buttonB = false;
		}
	}

	private void Update()
	{
		if (items.Count == 0)
		{
			return;
		}
		slots[0].transform.parent.gameObject.SetActive(value: true);
		for (int i = 0; i < slots.Count; i++)
		{
			GameObject obj = slots[(scrollIndex < 0) ? 2 : scrollIndex];
			GameObject gameObject = slots[i].transform.GetChild(0).gameObject;
			if (items.Count - 1 < scrollIndex || items[scrollIndex] == null)
			{
				scrollIndex = 2;
			}
			if (obj == slots[i])
			{
				slots[i].GetComponent<PublicHover>().over = true;
				slots[i].transform.GetChild(0).gameObject.SetActive(value: true);
				gameObject.GetComponent<TextMeshProUGUI>().text = ((gameObject.GetComponent<TextMeshProUGUI>().text == "HOLD NONE") ? "HOLD NONE" : (items[i].CompareTag("Fanta") ? "FANTA" : items[i].name.ToUpper()));
			}
			else
			{
				slots[i].GetComponent<PublicHover>().over = false;
				slots[i].transform.GetChild(0).gameObject.SetActive(value: false);
			}
		}
		CheckNull();
		if (TInput.GetKeyDown(KeyCode.Alpha1))
		{
			SetSlot(0);
		}
		if (TInput.GetKeyDown(KeyCode.Alpha2))
		{
			SetSlot(1);
		}
		if (TInput.mouseScrollDelta.y > 0f || buttonUp)
		{
			scrollIndex++;
			if (scrollIndex > max)
			{
				scrollIndex = min;
			}
			SetSlot(scrollIndex);
		}
		if (TInput.mouseScrollDelta.y < 0f || buttonDown)
		{
			if (scrollIndex == max)
			{
				scrollIndex = min;
			}
			else
			{
				scrollIndex--;
			}
			if (scrollIndex < min)
			{
				scrollIndex = max;
			}
			SetSlot(scrollIndex);
		}
		if (TInput.GetMouseButtonDown(2) || buttonB)
		{
			SetSlot(scrollIndex);
		}
	}

	private void SetSlot(int index)
	{
		scrollIndex = index;
		if (items.Count - 1 < index)
		{
			ResetSlots();
			this.index = -1;
			return;
		}
		if (this.index > 0)
		{
			if (!lableTriggered && !items[index].CompareTag("Fanta"))
			{
				lableTriggered = true;
				GetComponent<GuidePlayer>().AssignNew((!usingGamepad) ? "USE <i>[ SPACE ]</i> OR <i>[ LMB ]</i> TO UTILIZE THE CURRENT ITEM" : "USE <i>[ RT ]</i> OR <i>[ A ]</i> TO UTILIZE THE CURRENT ITEM", 0);
			}
			else if (!lableTriggered && items[index].CompareTag("Fanta"))
			{
				lableTriggered = true;
				GetComponent<GuidePlayer>().AssignNew((!usingGamepad) ? "USE <i>[ RMB ]</i> SHAKE THE SODA SO IT'S MORE EFFECTIVE<br><i>[ SPACE ]</i> OR <i>[ LMB ]</i> TO USE IT" : "USE <i> [ Y ]</i> SHAKE THE SODA SO IT'S MORE EFFECTIVE<br><i>[ RT ]</i> OR <i>[ A ]</i> TO USE IT", 0);
			}
		}
		ResetSlots();
		if (this.index == index)
		{
			this.index = -1;
			scrollIndex = 2;
		}
		else
		{
			this.index = index;
			items[index].SetActive(value: true);
			viewModel.GetComponent<ViewModelSway>().AnimateUp();
		}
	}

	private void ResetSlots()
	{
		int count = items.Count;
		for (int i = 0; i < count; i++)
		{
			items[i].SetActive(value: false);
		}
	}

	private void CheckNull()
	{
		int count = items.Count;
		for (int i = 0; i < count; i++)
		{
			if (items[i] == null)
			{
				items.RemoveAt(i);
				index = -1;
			}
		}
	}
}
