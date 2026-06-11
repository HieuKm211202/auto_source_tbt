using System;

[Serializable]
public struct HardDiskIdentity
{
	public string Model;

	public string FirmwareRevision;

	public string SerialNumber;

	public uint CapacityMb;
}
