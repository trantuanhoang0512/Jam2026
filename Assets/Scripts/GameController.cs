using UnityEngine;
using UnityEngine.UI;

public class GameController: MonoBehaviour
{
	public CharacterQueueManager queueManager;
	[Header("UI References")]
	public Image characterDisplay;
	public Text nameText;
	public Text infoText;
	public CharacterData currentCharacter; // Nhân vật hiện tại đang đứng trước mặt

	[Header("UI References")]
	public Text dialogueText; // Ô text để hiện lời thoại

	private int currentDialogueIndex = 0; // Biến đếm câu thoại

	void Start()
	{
		SpawnNextCharacter();
	}

	public void SpawnNextCharacter()
	{
		currentCharacter = queueManager.GetNextCharacter();

		if (currentCharacter != null)
		{
			// Cập nhật UI với dữ liệu của nhân vật
			characterDisplay.sprite = currentCharacter.visual;
			nameText.text = "Tên: " + currentCharacter.name;
			infoText.text = "Tuổi: " + currentCharacter.birthDay + "\nNghề: " + currentCharacter.occupation;

			Debug.Log("Đang hiển thị: " + currentCharacter.name);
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

	// Hàm này sẽ gán vào nút bấm "DiaTest" của bạn
	public void OnClickDiaTest()
	{
		if (currentCharacter == null) return;

		// Lấy danh sách câu trả lời đúng từ nhân vật hiện tại
		var speeches = currentCharacter.truthSpeechs;

		if (speeches != null && speeches.Count > 0)
		{
			// 1. Hiển thị câu thoại tại vị trí index hiện tại
			dialogueText.text = speeches[currentDialogueIndex];

			// 2. Tăng index lên để lần sau bấm sẽ ra câu tiếp theo
			currentDialogueIndex++;

			// 3. Kiểm tra nếu đi hết danh sách thì quay lại từ đầu (Vòng lặp)
			if (currentDialogueIndex >= speeches.Count)
			{
				currentDialogueIndex = 0;
				// Hoặc bạn có thể để thông báo "Hết câu hỏi rồi" tùy ý bạn
			}
		}
		else
		{
			dialogueText.text = "Nhân vật này không có gì để nói.";
		}
	}
}