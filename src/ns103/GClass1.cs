using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;
using ns104;
using ns105;
using ns106;

namespace ns103;

public static class GClass1
{
	private static readonly string string_0 = "TbT2025SuperSecureKey_OnlyServerAndClientKnow_v1_DoNotShareThis_AutoVL_License__System_Key_2025X9f4K2mQ7vV1pL3tC6yN8bR5wH0aZ3sD7";

	public static string smethod_0()
	{
		try
		{
			string text = smethod_2();
			string text2 = smethod_3();
			string text3 = smethod_4();
			string text4 = smethod_5();
			string string_ = text + "|" + text2 + "|" + text3 + "|" + text4 + "|" + string_0;
			string text5 = smethod_1(string_);
			return text5.Substring(0, 16).ToUpper();
		}
		catch
		{
			return "UNKNOWN_MACHINE";
		}
	}

	public static string smethod_1(string string_1)
	{
		using MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(string_1);
		byte[] array = mD.ComputeHash(bytes);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	private static string smethod_2()
	{
		try
		{
			string pathRoot = Path.GetPathRoot(Environment.SystemDirectory);
			DriveInfo driveInfo = new DriveInfo(pathRoot);
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\Disk\\Enum");
				if (registryKey != null)
				{
					string[] valueNames = registryKey.GetValueNames();
					string[] array = valueNames;
					foreach (string name in array)
					{
						string text = registryKey.GetValue(name)?.ToString();
						if (!string.IsNullOrEmpty(text))
						{
							return $"{text}_{driveInfo.TotalSize}";
						}
					}
				}
			}
			catch
			{
			}
			return $"{driveInfo.Name}_{driveInfo.TotalSize}";
		}
		catch
		{
			return "UNKNOWN_HDD";
		}
	}

	private static string smethod_3()
	{
		try
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0");
				object obj;
				if (registryKey != null)
				{
					object value = registryKey.GetValue("ProcessorNameString");
					if (value == null)
					{
						obj = null;
					}
					else
					{
						obj = value.ToString();
						if (obj != null)
						{
							goto IL_0038;
						}
					}
					obj = "";
					goto IL_0038;
				}
				goto end_IL_0012;
				IL_0038:
				string text = (string)obj;
				object value2 = registryKey.GetValue("Identifier");
				object obj2;
				if (value2 == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = value2.ToString();
					if (obj2 != null)
					{
						goto IL_0059;
					}
				}
				obj2 = "";
				goto IL_0059;
				IL_0059:
				string text2 = (string)obj2;
				if (!string.IsNullOrEmpty(text))
				{
					return text2 + "_" + text;
				}
				end_IL_0012:;
			}
			catch
			{
			}
			return string.Format("{0}_{1}", Environment.ProcessorCount, Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER"));
		}
		catch
		{
			return "UNKNOWN_CPU";
		}
	}

	private static string smethod_4()
	{
		try
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\BIOS");
				object obj;
				if (registryKey != null)
				{
					object value = registryKey.GetValue("BaseBoardManufacturer");
					if (value == null)
					{
						obj = null;
					}
					else
					{
						obj = value.ToString();
						if (obj != null)
						{
							goto IL_003b;
						}
					}
					obj = "";
					goto IL_003b;
				}
				goto end_IL_0012;
				IL_003b:
				string text = (string)obj;
				object value2 = registryKey.GetValue("BaseBoardProduct");
				object obj2;
				if (value2 == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = value2.ToString();
					if (obj2 != null)
					{
						goto IL_005c;
					}
				}
				obj2 = "";
				goto IL_005c;
				IL_005c:
				string text2 = (string)obj2;
				object value3 = registryKey.GetValue("BaseBoardVersion");
				object obj3;
				if (value3 == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = value3.ToString();
					if (obj3 != null)
					{
						goto IL_007d;
					}
				}
				obj3 = "";
				goto IL_007d;
				IL_007d:
				string text3 = (string)obj3;
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
				{
					return text + "_" + text2 + "_" + text3;
				}
				end_IL_0012:;
			}
			catch
			{
			}
			return $"{Environment.MachineName}_{Environment.OSVersion}";
		}
		catch
		{
			return "UNKNOWN_MB";
		}
	}

	private static string smethod_5()
	{
		try
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\BIOS");
				object obj;
				if (registryKey != null)
				{
					object value = registryKey.GetValue("BIOSVendor");
					if (value == null)
					{
						obj = null;
					}
					else
					{
						obj = value.ToString();
						if (obj != null)
						{
							goto IL_003b;
						}
					}
					obj = "";
					goto IL_003b;
				}
				goto end_IL_0012;
				IL_003b:
				string text = (string)obj;
				object value2 = registryKey.GetValue("BIOSVersion");
				object obj2;
				if (value2 == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = value2.ToString();
					if (obj2 != null)
					{
						goto IL_005c;
					}
				}
				obj2 = "";
				goto IL_005c;
				IL_005c:
				string text2 = (string)obj2;
				object value3 = registryKey.GetValue("BIOSReleaseDate");
				object obj3;
				if (value3 == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = value3.ToString();
					if (obj3 != null)
					{
						goto IL_007d;
					}
				}
				obj3 = "";
				goto IL_007d;
				IL_007d:
				string text3 = (string)obj3;
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
				{
					return text + "_" + text2 + "_" + text3;
				}
				end_IL_0012:;
			}
			catch
			{
			}
			return $"{Environment.OSVersion}_{Environment.MachineName}";
		}
		catch
		{
			return "UNKNOWN_BIOS";
		}
	}

	public static string smethod_6(object object_0)
	{
		if (object_0 is GClass2 gClass)
		{
			return $"{{\"MachineId\":\"{gClass.String_0}\",\"UserName\":\"{gClass.String_1}\",\"ComputerName\":\"{gClass.String_2}\",\"OSVersion\":\"{gClass.String_3}\",\"Timestamp\":{gClass.Int64_0},\"Signature\":\"{gClass.String_4}\",\"ProductName\":\"{gClass.String_5}\"}}";
		}
		if (object_0 is GClass3 gClass2)
		{
			return $"{{\"MachineId\":\"{gClass2.String_0}\",\"Timestamp\":{gClass2.Int64_0},\"Signature\":\"{gClass2.String_1}\"}}";
		}
		if (object_0 is GClass4 gClass3)
		{
			return "{\"MachineId\":\"" + gClass3.String_0 + "\",\"Status\":\"" + gClass3.String_1 + "\",\"RegisteredAt\":\"" + gClass3.String_2 + "\",\"ServerUrl\":\"" + gClass3.String_3 + "\"}";
		}
		return "{}";
	}
}
