using TMPro;
using UnityEngine;

public class CubeEvent : MonoBehaviour
{
    public string cubeuColor;

    public SimpleEmailSender1 emailSender;


    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        EmailMessageBuilder.destination = GameData.playerEmail;

        EmailMessageBuilder.subject = "Evento del juego";

        EmailMessageBuilder.body =
            "El jugador tocó el cubo " + cubeuColor;

        emailSender.SendEmail();
    }
}