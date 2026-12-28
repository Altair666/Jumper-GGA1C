using System;
internal static class __RvaInit
{
    public static void Load(Array a, string hex)
    {
        byte[] b = Convert.FromHexString(hex);
        Buffer.BlockCopy(b, 0, a, 0, b.Length);
    }
}
