using TMPro;
using UnityEngine;

public class UIStatus : MonoBehaviour
{
    public static UIStatus instance;

    public TMP_Text statusText;

    void Awake()
    {
        instance = this;
    }

    public void SetStatus(string message)
    {
        statusText.text = message;
    }
}