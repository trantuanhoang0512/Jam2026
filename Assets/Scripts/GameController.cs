using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
	public CharacterQueueManager queueManager;

	[Header("UI References")]
	public Image characterDisplay;
	public Text nameText;
	public Text infoText;

	void Start()
	{
		// Khi nhấn Play, tự động gọi nhân vật đầu tiên
		SpawnNextCharacter();
	}

	public void SpawnNextCharacter()
	{
		CharacterData nextChar = queueManager.GetNextCharacter();

		if (nextChar != null)
		{
			// Cập nhật UI với dữ liệu của nhân vật
			characterDisplay.sprite = nextChar.visual;
			nameText.text = "Tên: " + nextChar.name;
			infoText.text = "Tuổi: " + nextChar.age + "\nNghề: " + nextChar.occupation;

			Debug.Log("Đang hiển thị: " + nextChar.name);
		}
		else
		{
			// Khi hết nhân vật
			nameText.text = "HẾT DANH SÁCH";
			infoText.text = "Không còn ai đợi bên ngoài.";
			characterDisplay.gameObject.SetActive(false); // Ẩn ảnh đi
			Debug.Log("Đã hết nhân vật trong Queue.");
		}
	}
}