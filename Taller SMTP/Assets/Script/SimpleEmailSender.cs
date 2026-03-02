using System;
using System.Net;
using System.Net.Mail;
using UnityEngine;

public class SimpleEmailSender1 : MonoBehaviour
{
    public void SendEmail()
    {
        string fromEmail = "keresjuan3@gmail.com";
        string password = "kbod dbiw zjat wgzr";

        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(fromEmail);
        mail.To.Add(EmailMessageBuilder.destination);
        mail.Subject = EmailMessageBuilder.subject;
        mail.Body = EmailMessageBuilder.body;

        SmtpClient smtp = new SmtpClient("smtp.gmail.com")
        {
            Port = 587,
            Credentials = new NetworkCredential(fromEmail, password),
            EnableSsl = true
        };

        try
        {
            smtp.Send(mail);
            Debug.Log("Email enviado correctamente");
            UIStatus.instance.SetStatus("Envio exitoso");
        }
        catch (Exception ex)
        {
            Debug.Log("Error: " + ex.Message);
            UIStatus.instance.SetStatus("Error al enviar");
        }
    }
}