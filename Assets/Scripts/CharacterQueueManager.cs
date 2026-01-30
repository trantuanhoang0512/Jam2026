using System.Collections.Generic;
using UnityEngine;

public class CharacterQueueManager : MonoBehaviour
{
	[Header("Danh sách nhân vật (Kéo các file ScriptableObject vào đây)")]
	public List<CharacterData> allCharacters;

	private int currentIndex = 0; // Chỉ số để biết đang ở nhân vật nào

	// Hàm lấy nhân vật hiện tại
	public CharacterData GetNextCharacter()
	{
		if (currentIndex < allCharacters.Count)
		{
			CharacterData data = allCharacters[currentIndex];
			currentIndex++; // Tăng chỉ số cho lượt sau
			return data;
		}
		else
		{
			Debug.Log("Hết nhân vật trong danh sách!");
			return null; // Hoặc bạn có thể reset currentIndex = 0 để lặp lại
		}
	}

	// Kiểm tra xem còn nhân vật không
	public bool HasCharactersLeft()
	{
		return currentIndex < allCharacters.Count;
	}
}