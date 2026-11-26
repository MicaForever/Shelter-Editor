using System;
using System.Runtime.InteropServices;
using System.Text;

namespace ShelteredSE.Core
{
    /// <summary>
    /// 用 Win32 通用对话框替代 WinRT FileOpenPicker。
    /// WinUI 3 非打包应用里 FileOpenPicker 依赖窗口句柄与前台状态，
    /// 失败时常常静默返回 null（表现为点了没反应），原生对话框没有这个问题。
    /// </summary>
    public static class FileDialogs
    {
        private const int OFN_READONLY = 0x00000001;
        private const int OFN_OVERWRITEPROMPT = 0x00000002;
        private const int OFN_NOCHANGEDIR = 0x00000008;
        private const int OFN_PATHMUSTEXIST = 0x00000800;
        private const int OFN_FILEMUSTEXIST = 0x00001000;
        private const int OFN_EXPLORER = 0x00080000;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct OpenFileName
        {
            public int lStructSize;
            public IntPtr hwndOwner;
            public IntPtr hInstance;
            public string lpstrFilter;
            public string lpstrCustomFilter;
            public int nMaxCustFilter;
            public int nFilterIndex;
            public IntPtr lpstrFile;
            public int nMaxFile;
            [MarshalAs(UnmanagedType.LPWStr)] public string lpstrFileTitle;
            public int nMaxFileTitle;
            public string lpstrInitialDir;
            public string lpstrTitle;
            public int Flags;
            public short nFileOffset;
            public short nFileExtension;
            public string lpstrDefExt;
            public IntPtr lCustData;
            public IntPtr lpfnHook;
            public string lpTemplateName;
            public IntPtr pvReserved;
            public int dwReserved;
            public int flagsEx;
        }

        [DllImport("comdlg32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool GetOpenFileNameW(ref OpenFileName ofn);

        [DllImport("comdlg32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool GetSaveFileNameW(ref OpenFileName ofn);

        public static string ShowOpen(IntPtr owner, string title, string initialFile = null)
        {
            return Show(owner, title, false, initialFile, null);
        }

        public static string ShowSave(IntPtr owner, string title, string suggestedName, string initialDir = null)
        {
            return Show(owner, title, true, suggestedName, initialDir);
        }

        private static string Show(IntPtr owner, string title, bool save, string fileName, string initialDir)
        {
            const int bufferChars = 4096;
            var buffer = Marshal.AllocHGlobal(bufferChars * 2);
            try
            {
                for (int i = 0; i < bufferChars * 2; i++) Marshal.WriteByte(buffer, i, 0);
                if (!string.IsNullOrEmpty(fileName))
                {
                    var bytes = Encoding.Unicode.GetBytes(fileName);
                    Marshal.Copy(bytes, 0, buffer, Math.Min(bytes.Length, bufferChars * 2 - 2));
                }

                var filter = "Sheltered 存档 (*.dat)\0*.dat\0所有文件 (*.*)\0*.*\0\0";

                var ofn = new OpenFileName
                {
                    lStructSize = Marshal.SizeOf<OpenFileName>(),
                    hwndOwner = owner,
                    lpstrFilter = filter,
                    nFilterIndex = 1,
                    lpstrFile = buffer,
                    nMaxFile = bufferChars,
                    lpstrTitle = title,
                    lpstrInitialDir = initialDir,
                    lpstrDefExt = "dat",
                    Flags = OFN_EXPLORER | OFN_NOCHANGEDIR | OFN_PATHMUSTEXIST
                            | (save ? OFN_OVERWRITEPROMPT : OFN_FILEMUSTEXIST)
                };

                bool ok = save ? GetSaveFileNameW(ref ofn) : GetOpenFileNameW(ref ofn);
                if (!ok) return null;

                var result = Marshal.PtrToStringUni(buffer);
                return string.IsNullOrWhiteSpace(result) ? null : result;
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }
    }
}
