using System.Collections.Generic;
using UnityEngine;

public class CharacterQueueManager : MonoBehaviour
{
	[Header("Danh sách nhân vật (Kéo các file ScriptableObject vào đây)")]
	public List<CharacterData> allCharacters;

	private int currentIndex = 0; 

	public CharacterData GetNextCharacter()
	{
		if (currentIndex < allCharacters.Count)
		{
			CharacterData data = allCharacters[currentIndex];
			currentIndex++;
			return data;
		}
		else
		{
			Debug.Log("Hết nhân vật trong danh sách!");
			return null; 
		}
	}

	public bool HasCharactersLeft()
	{
		return currentIndex < allCharacters.Count;
	}
}