using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Choices : MonoBehaviour
{
	[SerializeField] List<Button> buttons = new List<Button>();

	void Start()
	{
		for (int i = 0; i < buttons.Count; i++)
		{
			int index = i;
			buttons[i].onClick.AddListener(() => {
				OnButtonClick(index);
			});
		}
	}

	void OnButtonClick(int id)
	{
		GameController.Instance.dialogueText.text = "";
		GameController.Instance.dialogueText.text = GameController.Instance.preparedAnswers[id];
	}
}