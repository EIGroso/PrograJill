using Fusion;
using UnityEngine;
using TMPro;

public class UIWinner : NetworkBehaviour
{
    public GameObject panel;
    public TMP_Text texto;

    private GameManager gm;

    public override void Spawned()
    {
        gm = FindFirstObjectByType<GameManager>();
        panel.SetActive(false);
    }

    public override void Render()
    {
        if (gm == null) return;

        if (gm.JuegoTerminado)
        {
            panel.SetActive(true);

            var ganador = gm.Ganador;
            int kills = gm.GetKills(ganador);

            texto.text = "Ganador: Jugador " + ganador.PlayerId + " (" + kills + " kills)";
        }
    }
}