namespace Markwardt.ZombieSurvival;

/// <summary>One player as the host sends them to everyone at 20 Hz: where they are, what they do and hold, their health, their work and the tells other peers see. New fields are only ever appended.</summary>
/// <param name="Peer">The network id.</param>
/// <param name="Zone">The zone the player is in.</param>
/// <param name="Position">The foot position.</param>
/// <param name="FacingRight">Whether the player faces right.</param>
/// <param name="Clip">The animation clip, die for a dead player.</param>
/// <param name="Flags">Bit 0 hiding, bit 1 crouched, bit 2 poisoned.</param>
/// <param name="Weapon">The style of the weapon in the hand.</param>
/// <param name="WeaponWire">The look code of the weapon with its mods, see <see cref="ModLook"/>.</param>
/// <param name="Health">The health.</param>
/// <param name="Work">The work byte, see <see cref="PlayerActor.WorkWire"/>.</param>
/// <param name="Tells">The tells word, see <see cref="FigureTellRules.ToWire"/>.</param>
/// <param name="Kit">What the figure wears for its numbers, see <see cref="FigureKit"/>.</param>
/// <param name="View">The width of the player's view in world pixels, or 0 for the standard width.</param>
/// <param name="Needs">The tells of hunger, thirst and the other needs, see <see cref="FigureTellRules.NeedsToWire"/>.</param>
public readonly record struct PlayerWire(int Peer, int Zone, Vector2 Position, bool FacingRight, AnimClip Clip, int Flags, WeaponStyle Weapon, int WeaponWire, float Health, byte Work, uint Tells, uint Kit = 0, ushort View = 0, byte Needs = 0)
{
    /// <summary>Writes one player to a snapshot.</summary>
    public void Write(BinaryWriter writer)
    {
        writer.Write(Peer);
        writer.Write((short)Zone);
        writer.Write(Position.X);
        writer.Write(Position.Y);
        writer.Write(FacingRight);
        writer.Write((byte)Clip);
        writer.Write((byte)Flags);
        writer.Write((byte)Weapon);
        writer.Write((ushort)WeaponWire);
        writer.Write(Health);
        writer.Write(Work);
        writer.Write(Tells);
        writer.Write(Kit);
        writer.Write(View);
        writer.Write(Needs);
    }

    /// <summary>Reads one player from a snapshot.</summary>
    public static PlayerWire Read(BinaryReader reader)
    {
        int peer = reader.ReadInt32();
        int zone = reader.ReadInt16();
        Vector2 position = new(reader.ReadSingle(), reader.ReadSingle());
        bool right = reader.ReadBoolean();
        AnimClip clip = (AnimClip)reader.ReadByte();
        int flags = reader.ReadByte();
        WeaponStyle held = (WeaponStyle)reader.ReadByte();
        int heldWire = reader.ReadUInt16();
        float health = reader.ReadSingle();
        byte work = reader.ReadByte();
        uint tells = reader.ReadUInt32();
        uint kit = reader.ReadUInt32();
        ushort view = reader.ReadUInt16();
        byte needs = reader.ReadByte();
        return new PlayerWire(peer, zone, position, right, clip, flags, held, heldWire, health, work, tells, kit, view, needs);
    }
}
