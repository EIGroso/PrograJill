using Fusion;
using UnityEngine;
using TMPro;
using System.Text;

public class UIScoreboard : NetworkBehaviour
{
    public TMP_Text texto;

    private GameManager gm;

    public override void Spawned()
    {
        gm = FindFirstObjectByType<GameManager>();
    }

    public override void Render()
    {
        if (gm == null) return;

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Puntuacion");

        foreach (var kvp in gm.Kills)
        {
            if (kvp.Key == Runner.LocalPlayer)
                sb.AppendLine("TU : " + kvp.Value);
            else
                sb.AppendLine("Jugador " + kvp.Key.PlayerId + " : " + kvp.Value);
        }

        texto.text = sb.ToString();
    }
}