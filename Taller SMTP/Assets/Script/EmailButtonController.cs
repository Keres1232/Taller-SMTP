using UnityEngine;

public class EmailButtonController : MonoBehaviour
{
    SimpleEmailSender emailSender;

    void Start()
    {
        emailSender = new SimpleEmailSender();
    }

    public void SendTestEmail()
    {
        emailSender.SendEmail();
    }
}