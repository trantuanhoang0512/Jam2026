using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
	public Text nameText;
	public Text dialogueText;
	public Image characterImage;

	public void DisplayCharacter(CharacterData data)
	{
		nameText.text = "Tên: " + data.charName;
		characterImage.sprite = data.visual;
		dialogueText.text = "... (Đang chờ câu hỏi)";
	}

	public void ShowResponse(string speech)
	{
		dialogueText.text = speech;
	}
}