using System;

namespace ShelteredSE.Core
{
    /// <summary>
    /// Sheltered 存档的"加密"：整份文件按 17 字节固定密钥逐字节异或。
    /// 异或自反，因此加解密是同一个函数。
    /// </summary>
    public static class SaveCipher
    {
        private static readonly byte[] Key =
        {
            172, 115, 254, 242, 170, 186, 109, 171, 48, 58, 139, 167, 222, 13, 21, 33, 74
        };

        public static byte[] Transform(byte[] data)
        {
            var result = new byte[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                result[i] = (byte)(data[i] ^ Key[i % Key.Length]);
            }
            return result;
        }
    }
}
