using TMPro;
using UnityEngine;

public class MenuControlsLable : MonoBehaviour
{
	private TextMeshProUGUI textMesh;

	private bool usingGamepad;

	private void Start()
	{
		textMesh = GetComponent<TextMeshProUGUI>();
	}

	private void Update()
	{
		usingGamepad = PlayerPrefs.GetInt("usingGamepad", 0) == 1;
		if (Application.isMobilePlatform && !usingGamepad) { textMesh.text = TouchControls.MenuControlsText; return; }   // iPhone port
		textMesh.text = ((!usingGamepad) ? "Here's The  Controls:  [ SPACE ] OR [ LMB ] <b>USE</b>,  [ RMB ] <b>SHAKE SODA</b>,  [ E ] <b>TAKE/USE</b>,<br>[ 1 ] OR [ 2 ] OR [ WHEEL ] <b>SELECT ITEMS</b>,  [ L SHIFT ] <b>RUN</b>" : "Here's The  Controls:  [ RT ] OR [ A ] <b>USE</b>,  [ Y ] <b>SHAKE SODA</b>,  [ X ] <b>TAKE/USE</b>,<br>[ RB ] OR [ LB ] <b>SELECT ITEMS</b>,  [ LT ] <b>RUN</b>");
	}
}
