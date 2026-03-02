using System;
using UnityEngine;
using System.Net;
using System.Net.Mail;

public class SimpleEmailSender_p : MonoBehaviour
{
    public void SendEmail()
    {
        string fromEmail = "keresjuan3@gmail.com";
        string password = "kbod dbiw zjat wgzr";
        string toEmail = "j.davidhernandez3d@gmail.com";

        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(fromEmail);
        mail.To.Add(toEmail);
        mail.Subject = "Subject";
        mail.Body = "se envio el mensaje";

        SmtpClient smtp = new SmtpClient("smtp.gmail.com")
        {
            Port = 587,
            Credentials = new NetworkCredential(fromEmail, password),
            EnableSsl = true
        };

        try
        {
            smtp.Send(mail);
            Debug.Log("Email sended succesfuly");
        }
        catch (Exception ex)
        {
            Debug.Log("Error: " + ex.Message);
        }
    }
}