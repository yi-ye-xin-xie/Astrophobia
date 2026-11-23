using Godot;

namespace Astrophobia.Heal
{
    public enum BodyPartType
    {
        None   = 0,
        Torso  = 1 << 0,
        Head   = 1 << 1,
        Arms   = 1 << 2,
        Hands  = 1 << 3,
        Legs   = 1 << 4,
        Feet   = 1 << 5,
        Tail   = 1 << 6,
        Wings  = 1 << 7,
    }
    public partial class Heal : Node
    {
    }
}
