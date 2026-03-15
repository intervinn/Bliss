using System.Numerics;

namespace Bliss.Graphics;

public struct Color
{
    public byte R = 0;
    public byte G = 0;
    public byte B = 0;
    public byte A = 0;
    
    Vector4 Normalized => new Vector4(R / 255f, G / 255f, B / 255f, A / 255f);

    public Color(byte r, byte g, byte b)
    {
        R = r;
        G = g;
        B = b;
    }

    public Color(byte r, byte g, byte b, byte a)
    {
        R = r;
        G = g;
        B = b;
        A = a;
    }

    static Color FromNormalized(float r, float g, float b, float a)
    {
        return new Color(
            (byte)(Math.Clamp(r, 0f, 1f) * 255f),
            (byte)(Math.Clamp(g, 0f, 1f) * 255f),
            (byte)(Math.Clamp(b, 0f, 1f) * 255f),
            (byte)(Math.Clamp(a, 0f, 1f) * 255f)
        );
    }

    static Color FromNormalized(Vector4 vector)
    {
        return FromNormalized(vector.X, vector.Y, vector.Z, vector.W);
    }
}