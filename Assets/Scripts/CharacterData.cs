using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Game/Character Data")]
public class CharacterData : ScriptableObject
{
	public string charName; // Tránh trùng tên với biến 'name' mặc định của Object
	public string birthDay;
	public string address;
	public string occupation;
	public string hobby;
	public bool marrieCondition;
	public string nameOfSoulmate;
	public Sprite visual;
	public bool isGuilty;

	[Header("Hội Thoại")]
	[TextArea(3, 10)] // Giúp ô nhập liệu to và dễ nhìn hơn
	public List<string> truthSpeechs;

	[TextArea(3, 10)]
	public List<string> lieSpeechs;

	// Hàm bổ trợ để lấy ngẫu nhiên một câu thoại
	public string GetRandomTruth()
	{
		if (truthSpeechs.Count == 0) return "...";
		return truthSpeechs[Random.Range(0, truthSpeechs.Count)];
	}

	public string GetRandomLie()
	{
		if (lieSpeechs.Count == 0) return "...";
		return lieSpeechs[Random.Range(0, lieSpeechs.Count)];
	}
}