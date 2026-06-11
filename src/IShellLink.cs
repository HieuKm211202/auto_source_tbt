using System;
using System.Runtime.InteropServices;
using System.Text;

[ComImport]
[Guid("000214F9-0000-0000-C000-000000000013")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IShellLink
{
	void Resolve([Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder stringBuilder_0, int int_0, out IntPtr intptr_0, int int_1);

	void GetIDList(out IntPtr intptr_0);

	void SetIDList(IntPtr intptr_0);

	void GetDescription([Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder stringBuilder_0, int int_0);

	void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string string_0);

	void GetWorkingDirectory([Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder stringBuilder_0, int int_0);

	void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string string_0);

	void GetArguments([Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder stringBuilder_0, int int_0);

	void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string string_0);

	void GetHotkey(out short short_0);

	void SetHotkey(short short_0);

	void GetShowCmd(out int int_0);

	void SetShowCmd(int int_0);

	void GetIconLocation([Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder stringBuilder_0, int int_0, out int int_1);

	void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string string_0, int int_0);

	void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string string_0, int int_0);

	void SetPath(IntPtr intptr_0, int int_0);

	void SetPath([MarshalAs(UnmanagedType.LPWStr)] string string_0);
}
