using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameController : Singleton<GameController>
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

	public CharacterData currentCharacter;

	[Header("UI References")]
	public Text dialogueText;

	private int currentDialogueIndex = 0;
	public string[] preparedAnswers = new string[7];

	void Start()
	{
		SpawnNextCharacter();
	}

	public void SpawnNextCharacter()
	{
		currentCharacter = queueManager.GetNextCharacter();

		if (currentCharacter != null)
		{
			PrepareCharacterAnswers();
			for (int i = 0; i < 7; i++)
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

			Debug.Log("Đang hiển thị: " + currentCharacter.name);
		}
		else
		{
			nameText.text = "HẾT DANH SÁCH";
			birthDateText.text = "Không còn ai đợi bên ngoài.";
			characterDisplay.gameObject.SetActive(false);
			Debug.Log("Đã hết nhân vật trong Queue.");
		}
	}

	public void OnClickDiaTest()
	{
		if (currentCharacter == null) return;

		var speeches = currentCharacter.truthSpeechs;

		if (speeches != null && speeches.Count > 0)
		{
			dialogueText.text = speeches[currentDialogueIndex];

			currentDialogueIndex++;

			if (currentDialogueIndex >= speeches.Count)
			{
				currentDialogueIndex = 0;
			}
		}
		else
		{
			dialogueText.text = "Nhân vật này không có gì để nói.";
		}
	}
	public void PrepareCharacterAnswers()
	{
		for (int i = 0; i < 7; i++)
		{
			preparedAnswers[i] = "";
		}

		if (currentCharacter == null) return;

		if (currentCharacter.isGuilty)
		{
			int numberOflies = UnityEngine.Random.Range(1, 5);
			for (int i = 0; i < numberOflies; i++)
			{
				int l = UnityEngine.Random.Range(0, 7);
				if (preparedAnswers[l] != "")
				{
					i--;
					continue;
				}
				string lie = currentCharacter.GetLie(l);
				preparedAnswers[l] = lie;
			}
			int numberOfTruths = 7 - numberOflies;
			for (int i = 0; i < numberOfTruths; i++)
			{
				int t = UnityEngine.Random.Range(0, 7);
				if (preparedAnswers[t] != "")
				{
					i--;
					continue;
				}
				string truth = currentCharacter.GetTruth(t);
				preparedAnswers[t] = truth;
			}
		}
		else
		{
			int numberOflies = UnityEngine.Random.Range(1, 4);
			for (int i = 0; i < numberOflies; i++)
			{
				int l = UnityEngine.Random.Range(0, 7);
				if (preparedAnswers[l] != "")
				{
					i--;
					continue;
				}
				string lie = currentCharacter.GetLie(l);
				preparedAnswers[l] = lie;
			}
			int numberOfTruths = 7 - numberOflies;
			for (int i = 0; i < numberOfTruths; i++)
			{
				int t = UnityEngine.Random.Range(0, 7);
				if (preparedAnswers[t] != "")
				{
					i--;
					continue;
				}
				string truth = currentCharacter.GetTruth(t);
				preparedAnswers[t] = truth;
			}
		}
	}
}