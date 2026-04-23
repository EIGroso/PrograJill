using Fusion;
using UnityEngine;

public class HealthHandler : NetworkBehaviour
{
    [Networked] public int Vida { get; set; } = 100;
    [Networked] public bool Muerto { get; set; }
    [Networked] public PlayerRef UltimoAtacante { get; set; }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasStateAuthority) return;

        if (!Muerto && Vida <= 0)
        {
            Muerto = true;

            var playerRef = Object.InputAuthority;

            if (UltimoAtacante != PlayerRef.None)
            {
                var gm = FindFirstObjectByType<GameManager>();
                if (gm != null)
                    gm.SumarKill(UltimoAtacante);
            }

            Runner.Despawn(Object);

            var callbacks = FindFirstObjectByType<RunnerCallbacks>();
            if (callbacks != null)
                callbacks.RespawnPlayer(playerRef);
        }
    }

    public void AplicarDaño(int daño, PlayerRef atacante)
    {
        if (!Object.HasStateAuthority) return;
        if (Muerto) return;

        Vida -= daño;
        UltimoAtacante = atacante;
    }
}