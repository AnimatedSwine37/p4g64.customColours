using System.Runtime.InteropServices;

namespace p4g64.customColours;
internal class Native
{
    [StructLayout(LayoutKind.Explicit, Size = 0x18)]
    internal struct RenderPrimitive
    {
        [FieldOffset(8)]
        internal Colour Colour;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 0)]
    internal struct Colour
    {
        internal byte R;
        internal byte G;
        internal byte B;
        internal byte A;
    }
}
