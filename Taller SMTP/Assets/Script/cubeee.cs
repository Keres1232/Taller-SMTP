using UnityEngine;

public class cubeee : MonoBehaviour
{
    public string cubeColor;

    public SimpleEmailSender sender;

    void Start()
    {
        sender = new SimpleEmailSender();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        EmailMessageBuilder.destination = GameData.playerEmail;
        EmailMessageBuilder.subject = "Evento del videojuego";
        EmailMessageBuilder.body =
            "El jugador toco el cubo " + cubeColor;

        UIStatus.instance.SetStatus("Enviando correo...");

        sender.SendEmail();
    }
}
