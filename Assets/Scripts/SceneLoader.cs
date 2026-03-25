using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Метод для загрузки сцены по её названию 
    public void LoadScene()
    {
        SceneManager.LoadScene("Game");
    }
    public void LoadScene2()
    {
        SceneManager.LoadScene("Start");
    }
}