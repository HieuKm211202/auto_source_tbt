using System;
using System.Threading;
using ns22;

namespace ns99;

public static class GClass0
{
	private static readonly Random random_0 = new Random();

	private static readonly object object_0 = new object();

	private static void smethod_0()
	{
		lock (object_0)
		{
			int num = random_0.Next(1, 8);
			if (num > 1)
			{
				Thread.Sleep(num);
			}
		}
	}

	public static bool smethod_1(int int_0, uint uint_0, byte[] byte_0, int int_1, ref int int_2)
	{
		try
		{
			smethod_0();
			return Class22.ReadProcessMemory(int_0, uint_0, byte_0, int_1, ref int_2);
		}
		catch
		{
			return false;
		}
	}

	public static bool smethod_2(int int_0, uint uint_0, byte[] byte_0, int int_1, ref int int_2)
	{
		try
		{
			smethod_0();
			return Class22.WriteProcessMemory(int_0, uint_0, byte_0, int_1, ref int_2);
		}
		catch
		{
			return false;
		}
	}

	public static bool smethod_3(int int_0, uint uint_0, ref ListViewItemInfo listViewItemInfo_0, int int_1, int int_2 = 0)
	{
		try
		{
			smethod_0();
			return Class22.WriteProcessMemory_1(int_0, uint_0, ref listViewItemInfo_0, int_1, int_2);
		}
		catch
		{
			return false;
		}
	}

	public static int smethod_4(int int_0, bool bool_0 = false)
	{
		try
		{
			smethod_0();
			int num = Class22.OpenProcess(2035711, bool_0, int_0);
			if (num == 0)
			{
				Thread.Sleep(random_0.Next(5, 15));
				num = Class22.OpenProcess(2035711, bool_0, int_0);
			}
			return num;
		}
		catch
		{
			return 0;
		}
	}

	public static bool smethod_5(IntPtr intptr_0)
	{
		try
		{
			if (intptr_0 != IntPtr.Zero)
			{
				smethod_0();
				return Class22.CloseHandle(intptr_0);
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static uint smethod_6(int int_0, uint uint_0, uint uint_1, VirtualAllocAllocationType virtualAllocAllocationType_0, MemoryProtection memoryProtection_0)
	{
		try
		{
			smethod_0();
			return Class22.VirtualAllocEx(int_0, uint_0, uint_1, virtualAllocAllocationType_0, memoryProtection_0);
		}
		catch
		{
			return 0u;
		}
	}

	public static uint smethod_7(int int_0, IntPtr intptr_0, uint uint_0, uint uint_1, uint uint_2, uint uint_3, out uint uint_4)
	{
		try
		{
			smethod_0();
			return Class22.CreateRemoteThread(int_0, intptr_0, uint_0, uint_1, uint_2, uint_3, out uint_4);
		}
		catch
		{
			uint_4 = 0u;
			return 0u;
		}
	}
}
