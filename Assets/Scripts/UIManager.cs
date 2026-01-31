using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
	[Header("UI Panels")]
	public RectTransform firstUi;
	public RectTransform askUI;
	public RectTransform eyeCheckUI;
	public RectTransform mounthCheckUI;

	public void OnclickIdentity()
	{
		firstUi.gameObject.SetActive(false);
		askUI.gameObject.SetActive(true);
	}
	public void OnclickEyeCheck()
	{
		firstUi.gameObject.SetActive(false);
		eyeCheckUI.gameObject.SetActive(true);
	}
	public void OnclickMouth()
	{
		firstUi.gameObject.SetActive(false);
		mounthCheckUI.gameObject.SetActive(true);
	}
	public void OnClickQuit()
	{
		askUI.gameObject.SetActive(false);
		eyeCheckUI.gameObject.SetActive(false);
		mounthCheckUI.gameObject.SetActive(false);
		firstUi.gameObject.SetActive(true);
	}

}