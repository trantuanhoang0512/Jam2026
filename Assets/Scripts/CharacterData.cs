using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Game/Character Data")]
public class CharacterData : ScriptableObject
{
	public string charName; 
	public string birthDay;
	public string address;
	public string occupation;
	public string hobby;
	public bool marrieCondition;
	public string nameOfSoulmate;
	public Sprite visual;
	public Sprite eye;
	public Sprite mouth;
	public bool isGuilty;

	[Header("Hội Thoại")]
	[TextArea(3, 10)] 
	public List<string> truthSpeechs;

	[TextArea(3, 10)]
	public List<string> lieSpeechs;

	public string GetTruth(int i)
	{
		return truthSpeechs[i];
	}

	public string GetLie(int i)
	{
		return lieSpeechs[i];
	}
}