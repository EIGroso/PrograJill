using Fusion;
using UnityEngine;

public class PlayerShoot : NetworkBehaviour
{
    public float rango = 100f;
    public int daño = 25;
    public Transform puntoDisparo;

    [Networked] private TickTimer Cooldown { get; set; }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasInputAuthority) return;

        if (!GetInput(out MyNetworkInput input)) return;
        if (!input.Botones.IsSet(MyButtons.Disparo)) return;

        if (!Cooldown.ExpiredOrNotRunning(Runner)) return;
        Cooldown = TickTimer.CreateFromSeconds(Runner, 0.2f);

        Disparar();
    }

    void Disparar()
    {
        Ray ray = new Ray(puntoDisparo.position, puntoDisparo.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, rango))
        {
            if (hit.collider.transform.root == transform) return;

            if (hit.collider.TryGetComponent<HealthHandler>(out var salud))
            {
                RPC_HacerDaño(salud.Object, daño);
            }
        }
    }

    [Rpc(RpcSources.InputAuthority, RpcTargets.StateAuthority)]
    void RPC_HacerDaño(NetworkObject objetivo, int daño)
    {
        if (objetivo == null) return;

        var salud = objetivo.GetComponent<HealthHandler>();
        if (salud != null)
        {
            salud.AplicarDaño(daño, Object.InputAuthority);
        }
    }
}