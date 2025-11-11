using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public enum PacketType
{
    Connected = 0,
    Login,
    PlayVideo,
    StopVideo,
    Message,

    Max
}

[Serializable]
public class Packet
{
    public PacketType type;
    public int id;
    public int data;
}

[Serializable]
public class PacketPlayerDirection : Packet
{
    public int direction;
}
