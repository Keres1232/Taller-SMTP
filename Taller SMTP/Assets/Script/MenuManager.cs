using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuManager : MonoBehaviour
{
    public TMP_InputField emailInput;
    public TMP_Text statusText;

    public void StartGame()
    {
        if (emailInput.text == "")
        {
            statusText.text = "Ingrese un correo";
            return;
        }

        GameData.playerEmail = emailInput.text;
        Debug.Log("Correo guardado: " + GameData.playerEmail);
        SceneManager.LoadScene("GameScene");
    }
}