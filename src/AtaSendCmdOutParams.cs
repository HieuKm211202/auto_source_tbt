using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct AtaSendCmdOutParams
{
	public uint uint_0;

	public AtaDriverStatus ataDriverStatus_0;

	public AtaIdentifyDeviceData ataIdentifyDeviceData_0;
}
