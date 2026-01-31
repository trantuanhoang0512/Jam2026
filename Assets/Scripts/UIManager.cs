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
	public RectTransform infoUI;

	public void OnclickIdentity()
	{
		firstUi.gameObject.SetActive(false);
		askUI.gameObject.SetActive(true);
	}
	public void OnclickEyeCheck()
	{
		firstUi.gameObject.SetActive(false); 
		infoUI.gameObject.SetActive(false);
		eyeCheckUI.gameObject.SetActive(true);
		eyeCheckUI.GetComponentsInChildren<Image>()[1].sprite = GameController.Instance.currentCharacter.eye;
	}
	public void OnclickMouth()
	{
		firstUi.gameObject.SetActive(false);
		infoUI.gameObject.SetActive(false);
		mounthCheckUI.gameObject.SetActive(true);
		mounthCheckUI.GetComponentsInChildren<Image>()[1].sprite = GameController.Instance.currentCharacter.mouth;
	}
	public void OnClickQuit()
	{
		askUI.gameObject.SetActive(false);
		eyeCheckUI.gameObject.SetActive(false);
		mounthCheckUI.gameObject.SetActive(false);
		firstUi.gameObject.SetActive(true);
		infoUI.gameObject.SetActive(true);
	}

}