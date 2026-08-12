using UnityEngine;
using UnityEngine.SceneManagement;

public class GameClear : MonoBehaviour
{
    [Header("Scene Game Clear")]
    [SerializeField] private string clearSceneName = "Game Clear";

    private bool hasCleared = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Có vật thể đi vào Game Clear: " + other.name);

        if (hasCleared)
            return;

        if (other.CompareTag("Player"))
        {
            hasCleared = true;

            Debug.Log("🎉 PLAYER ĐÃ VỀ ĐÍCH!");
            Debug.Log("➡ Đang chuyển sang scene: " + clearSceneName);

            SceneManager.LoadScene(clearSceneName);
        }
        else
        {
            Debug.Log("❌ Vật thể không phải Player. Tag hiện tại: " + other.tag);
        }
    }
}