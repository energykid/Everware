using System.IO;

namespace Everware;

partial class ModImpl
{
    public static ModImpl Instance { get; private set; }

    public ModImpl()
    {
        MusicAutoloadingEnabled = false;
        Instance = this;
    }

    public override void HandlePacket(BinaryReader reader, int whoAmI)
    {
        EverwarePacketHandler.HandleAllPackets(Instance, reader, whoAmI);
    }
}
