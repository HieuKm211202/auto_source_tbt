using System;

[Flags]
public enum FileShareMode : uint
{
	None = 0u,
	FILE_SHARE_READ = 1u,
	FILE_SHARE_WRITE = 2u,
	FILE_SHARE_DELETE = 4u
}
