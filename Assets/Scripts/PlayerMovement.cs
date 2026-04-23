using Fusion;
using UnityEngine;

public class PlayerMovement : NetworkBehaviour
{
    public float velocidad = 5f;
    private NetworkCharacterController _cc;

    public override void Spawned()
    {
        _cc = GetComponent<NetworkCharacterController>();
    }

    public override void FixedUpdateNetwork()
    {
        if (!GetInput(out MyNetworkInput input)) return;

        transform.rotation = Quaternion.Euler(0, input.RotacionY, 0);

        Vector3 dir = transform.forward * input.DireccionMovimiento.z + transform.right * input.DireccionMovimiento.x;

        _cc.Move(dir * velocidad * Runner.DeltaTime);
    }
}