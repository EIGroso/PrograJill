using Fusion;
using UnityEngine;

[System.Flags]
public enum MyButtons { Disparo = 1 << 0 }

public struct MyNetworkInput : INetworkInput
{
    public NetworkButtons Botones;
    public Vector3 DireccionMovimiento;
    public float RotacionY;
}