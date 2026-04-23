using Fusion;
using UnityEngine;
using TMPro;

public class UITimer : NetworkBehaviour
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

        float tiempo = gm.Timer.RemainingTime(Runner) ?? 0;
        texto.text = Mathf.CeilToInt(tiempo).ToString();
    }
}