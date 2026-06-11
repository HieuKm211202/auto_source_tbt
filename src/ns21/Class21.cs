using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ns21;

[ComImport]
[Guid("00021401-0000-0000-C000-000000000046")]
internal class Class21
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	public extern void CreateShellObject();
}
