using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Threading.Tasks;

public class GameController :Singleton<GameController>
{
	public CharacterQueueManager queueManager;
	[Header("UI References")]
	public Image characterDisplay;
	public Text nameText;
	public Text birthDateText;
	public Text addressText;
	public Text occupationText;
	public Text hobbyText;
	public Text marrieConditionText;
	public Text nameOfSoulmate;
	public Text pet;
	public Text fear;

	public CharacterData currentCharacter;

	[Header("UI References")]
	public Text dialogueText;

	private int currentDialogueIndex = 0;
	public string[] preparedAnswers = new string[9];

	public int badPerson = 0;
	public int correctPerson = 0;

	void Start()
	{
		NextPerson();
	}

	public void OnclickGetIn()
	{
		if (currentCharacter != null)
		{
			if (currentCharacter.isGuilty)
			{
				badPerson++;
			}
			else
			{
				correctPerson++;
			}
		}
		UIManager.Instance.ResetUI();
		NextPerson();
	}

	public void OnClickGetOut()
	{
		UIManager.Instance.ResetUI();
		NextPerson();
	}
	public void NextPerson()
	{
		currentCharacter = queueManager.GetNextCharacter();

		if (currentCharacter != null)
		{
			PrepareCharacterAnswers();
			for (int i = 0; i < 9; i++)
			{
				Debug.Log("Câu trả lời " + i + ": " + preparedAnswers[i]);
			}
			characterDisplay.sprite = currentCharacter.visual;
			nameText.text = "Tên: " + currentCharacter.charName;
			birthDateText.text = "Tuổi: " + currentCharacter.birthDay;
			addressText.text = "Địa chỉ: " + currentCharacter.address;
			occupationText.text = "Nghề nghiệp: " + currentCharacter.occupation;
			hobbyText.text = "Sở thích: " + currentCharacter.hobby;
			marrieConditionText.text = "Tình trạng hôn nhân: " + (currentCharacter.marrieCondition ? "Đã kết hôn" : "Chưa kết hôn");
			nameOfSoulmate.text = "Tên người thương: " + (string.IsNullOrEmpty(currentCharacter.nameOfSoulmate) ? "Chưa có" : currentCharacter.nameOfSoulmate);
			pet.text = "Thú cưng: " + currentCharacter.pet;
			fear.text = "Nỗi sợ hãi: " + currentCharacter.fear;
		}
		else
		{
			nameText.text = "HẾT DANH SÁCH";
			birthDateText.text = "Không còn ai đợi bên ngoài.";
			characterDisplay.gameObject.SetActive(false);
			Debug.Log("Đã hết nhân vật trong Queue.");
			UnityEngine.SceneManagement.SceneManager.LoadScene("Temp");
            

            if (badPerson < correctPerson)
			{
				UnityEngine.SceneManagement.SceneManager.LoadScene("GoodEnding");
			}
			else
			{
				UnityEngine.SceneManagement.SceneManager.LoadScene("BadEnding");
			}
		}
	}
    
    private void PrepareCharacterAnswers()
	{
		int i = 0;
		foreach (var c in currentCharacter.truthSpeechs)
		{
			preparedAnswers[i] = c;
			i++;
		}
	}
}