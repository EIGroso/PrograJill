using Fusion;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
    [Networked] public TickTimer Timer { get; set; }
    [Networked] public bool JuegoTerminado { get; set; }
    [Networked] public PlayerRef Ganador { get; set; }

    [Networked, Capacity(10)]
    public NetworkDictionary<PlayerRef, int> Kills => default;

    const int KILLS_PARA_GANAR = 5;

    public override void Spawned()
    {
        if (Object.HasStateAuthority)
            Timer = TickTimer.CreateFromSeconds(Runner, 60);
    }

    public void SumarKill(PlayerRef player)
    {
        if (!Object.HasStateAuthority) return;
        if (JuegoTerminado) return;

        int killsActuales = 0;

        if (Kills.ContainsKey(player))
        {
            killsActuales = Kills.Get(player) + 1;
            Kills.Set(player, killsActuales);
        }
        else
        {
            killsActuales = 1;
            Kills.Add(player, killsActuales);
        }

        if (killsActuales >= KILLS_PARA_GANAR)
        {
            JuegoTerminado = true;
            Ganador = player;
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasStateAuthority) return;
        if (JuegoTerminado) return;

        if (Timer.Expired(Runner))
        {
            JuegoTerminado = true;
            Ganador = CalcularGanadorPorKills();
        }
    }

    PlayerRef CalcularGanadorPorKills()
    {
        int max = -1;
        PlayerRef ganador = PlayerRef.None;

        foreach (var kvp in Kills)
        {
            if (kvp.Value > max)
            {
                max = kvp.Value;
                ganador = kvp.Key;
            }
        }

        return ganador;
    }

    public int GetKills(PlayerRef player)
    {
        if (Kills.ContainsKey(player))
            return Kills.Get(player);

        return 0;
    }
}