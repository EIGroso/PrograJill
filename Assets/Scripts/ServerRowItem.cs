using TMPro;
using UnityEngine;

public class ServerRowItem : MonoBehaviour
{
    public TextMeshProUGUI serverNameText;
    public TextMeshProUGUI maxPlayersText;
    public TextMeshProUGUI typeText;
    public TextMeshProUGUI statusText;

    public void Setup(string serverName, int maxPlayers, bool isPrivate, bool isAvailable)
    {
        serverNameText.text = serverName.ToUpper();
        maxPlayersText.text = "CAP: " + maxPlayers;
        typeText.text = isPrivate ? "PRIVADO" : "PUBLICO";
        statusText.text = isAvailable ? "DISPONIBLE" : "NO DISPONIBLE";
        statusText.color = isAvailable
            ? new Color(0.29f, 0.69f, 0.31f, 1f)
            : new Color(0.96f, 0.26f, 0.21f, 1f);
    }
}
