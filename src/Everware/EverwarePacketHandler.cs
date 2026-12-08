using Everware.Common;
using System.Collections.Generic;
using System.IO;

namespace Everware;

public static class EverwarePacketHandler
{
    public delegate void ReadFunction(Mod mod, BinaryReader reader, int playerID);
    public static List<ReadFunction> CustomPacketReaders = [];
    public static List<string> CustomPacketNames = [];
    public static void SendPacket(EverPacket packet)
    {
        ModPacket p = ModImpl.Instance.GetPacket();

        int ind = CustomPacketNames.FindIndex(A =>
        {
            return A == packet.GetType().Name;
        });

        p.Write(ind);

        packet.Write(p);

        p.Send();
    }
    public static void HandleAllPackets(Mod mod, BinaryReader reader, int whoAmI)
    {
        int id = reader.ReadInt32();

        CustomPacketReaders[id](mod, reader, whoAmI);
    }
}
