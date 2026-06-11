using Microsoft.Win32;
using ns0;
using ns10;
using ns102;
using ns103;
using ns109;
using ns156;
using ns158;
using ns159;
using ns160;
using ns22;
using ns28;
using ns29;
using ns48;
using ns51;
using ns53;
using ns63;
using ns70;
using ns8;
using ns80;
using System;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ns157;

public class GClass9
{
	public struct ServerLicenseInfo
	{
		public string ServerOrGuildName;

		public string CharacterName;

		public uint Checksum;

		public long ExpiryTimeTicks;

		public string LicenseKey;

		public int MaxGameInstancesLimit;

		public bool IsActive;

		public uint[] AllowedRemoteIpHashes;

		public string ExtraData;

		public long TimeDelaySendProtocol;
	}

	public struct ServerFeatureLockRule
	{
		public long LockUntilTicks;

		public int int_0;

		public int int_1;

		public int int_2;

		public string GroupName;

		public int int_3;

		public string NoteOrOwnerName;

		public uint NameChecksum;

		public string ExtraData;
	}

	public static string string_0 = null;

	public static string string_1 = null;

	public static string string_2 = null;

	public static int int_0 = 0;

	public static long long_0 = -1L;

	public static int int_1 = 0;

	public static ServerFeatureLockRule[] serverFeatureLockRule_0 = null;

	public static int int_2 = 0;

	public static bool bool_0 = false;

	public static long long_1 = 0L;

	public static long long_2 = 0L;

	public static long long_3 = 0L;

	public static bool bool_1 = false;

	public static string string_3 = null;

	public static string string_4 = null;

	public static string string_5 = null;

	public static int int_3 = 0;

	public static ServerLicenseInfo serverLicenseInfo_0 = default(ServerLicenseInfo);

	public static int int_4 = 0;

	public static int int_5 = -1;

	public static int int_6 = 0;

	public static int int_7 = 1000;

	public static string string_6 = string.Empty;

	public static bool bool_2 = false;

	public static string string_7 = "\\script\\allowauto.lua";

	public static string string_8 = "RecvResult";

	public static string string_9 = "d";

	public static void smethod_0()
	{
		bool_0 = true;
		int_2 = 1;
		long_1 = DateTime.Now.Ticks;
		long_2 = long_1;
		string_3 = Form1.string_0;
		string_4 = Form1.string_48;
		return;
		byte[] array = null;
		int int_ = 0;
		byte[] array2 = new byte[4];
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		Class80[] array3 = null;
		Class70[] array4 = null;
		Class70[] array5 = null;
		Class70[] array6 = null;
		long num8 = 0L;
		while (true)
		{
			serverLicenseInfo_0 = new ServerLicenseInfo
			{
				ServerOrGuildName = null,
				CharacterName = null,
				IsActive = false,
				LicenseKey = string.Empty,
				ExpiryTimeTicks = 0L,
				MaxGameInstancesLimit = 0,
				Checksum = 0u
			};
			int_4 = 0;
			num5 = 0;
			num6 = 0;
			long_2 = 0L;
			int_2 = 0;
			while (true)
			{
				Thread.Sleep(1300);
				if (Class10.bool_0)
				{
					return;
				}
				if (int_2 == 2)
				{
					break;
				}
				num--;
				if (num <= 0)
				{
					num = 1800;
				}
				if (!Form1.bool_16 || Class10.uint_0 == 0)
				{
					continue;
				}
				if (bool_1)
				{
					Form1.characterAccountConfig_1 = null;
					continue;
				}
				int num9 = Class10.int_1;
				uint uint_ = Class10.uint_0;
				if (array3 == null || array == null)
				{
					array = new byte[8];
					array3 = new Class80[Class8.string_0.Length];
					int num10 = Class8.string_1.Length;
					array4 = new Class70[num10];
					array5 = new Class70[num10];
					array6 = new Class70[num10];
					Class29.smethod_0();
					long_3 = 0L;
					string text = smethod_1(num9, uint_ + 256);
					text = Class10.smethod_54(smethod_1(num9, uint_ + 768));
					if (text != string.Empty)
					{
						array = Encoding.ASCII.GetBytes(text);
					}
					uint num11 = uint_ + 1024 + 8;
					Class22.ReadProcessMemory(num9, num11, array2, 4, ref int_);
					int num12 = BitConverter.ToInt32(array2, 0);
					if (num12 > 0)
					{
						text = smethod_1(num9, num11, bool_3: true);
						Class10.long_0 = Class10.smethod_37(text);
					}
				}
				if (num3 == 0)
				{
					num3 = 1;
					if (num6 == 0)
					{
						Class10.string_17 = new string[1] { "Đang kiểm tra phiên bản, xin chờ chút xíu..." };
					}
					else
					{
						Class10.string_17 = new string[1] { "Đang thử kiểm tra phiên bản lần thứ " + (num3 + 1) };
					}
					for (int i = 0; i < array4.Length; i++)
					{
						array4[i] = new Class70
						{
							object_0 = "version.txt",
							string_1 = Class8.string_1[i],
							bool_0 = false,
							int_0 = i + 1
						};
						new Thread(array4[i].method_6).Start();
					}
					Thread.Sleep(800);
				}
				if (num3 == 1 || num3 == -1)
				{
					if (string_4 == null || string_4 == string.Empty)
					{
						if (num3 == -1)
						{
							if (num6 < 3)
							{
								num6++;
								num3 = 0;
								continue;
							}
							if (bool_0)
							{
								num3 = 2;
								continue;
							}
							Class10.string_17 = new string[1] { "Không thể kiểm tra phiên bản. Qua phụ trợ bấm cập nhật auto mới." };
							return;
						}
						int num13 = array4.Length;
						for (int j = 0; j < array4.Length; j++)
						{
							if (array4[j] == null || array4[j].bool_0)
							{
								num13--;
							}
						}
						if (num13 <= 0)
						{
							num3 = -1;
						}
						continue;
					}
					num3 = 2;
				}
				switch (num3)
				{
				case 3:
					if (Class10.smethod_28(num8) > 43200000L)
					{
						num3 = 0;
						num8 = 0L;
					}
					break;
				case 2:
					Class10.smethod_29(ref Class10.string_17, Class10.smethod_0(Class10.char_22));
					int_2 = 1;
					bool_0 = true;
					num3 = 3;
					num6 = 0;
					num8 = Class10.smethod_27();
					break;
				}
				num2--;
				if (num2 <= 0 && (bool_0 || num3 == 3))
				{
					for (int k = 0; k < array3.Length; k++)
					{
						array3[k] = new Class80
						{
							string_0 = Class8.string_0[k]
						};
						long_1 = DateTime.Now.Ticks;
						new Thread(array3[k].method_0).Start();
						Thread.Sleep(150);
					}
					num2 = 1800;
					if (serverLicenseInfo_0.IsActive)
					{
						serverLicenseInfo_0.IsActive = !string.IsNullOrEmpty(serverLicenseInfo_0.LicenseKey) && serverLicenseInfo_0.Checksum != 0 && serverLicenseInfo_0.ExpiryTimeTicks > long_1 && long_1 > 636758336219996160L;
						int_2 = 1;
					}
				}
				if (long_1 <= 0L)
				{
					if (num2 > 100)
					{
						num2 = 100;
					}
					continue;
				}
				if (int_4 == 0)
				{
					int_4 = 2;
					int_2 = 1;
				}
				if (int_4 == 1)
				{
					bool flag = false;
					for (int l = 0; l < array5.Length; l++)
					{
						if (array5[l] != null && !array5[l].bool_0)
						{
							flag = true;
							break;
						}
					}
					if (!flag || serverLicenseInfo_0.Checksum != 0)
					{
						int_4 = 2;
						int_2 = 1;
					}
				}
				if (num5 == 0)
				{
					num5 = 1;
				}
				if (num7 < 3)
				{
					num7++;
					continue;
				}
				if (num7 < 20)
				{
					num7++;
					continue;
				}
				if (num4 <= 0)
				{
					num4 = 600;
					for (int m = 0; m < array6.Length; m++)
					{
						array6[m] = new Class70
						{
							string_1 = Class8.string_1[m],
							object_0 = "quangcao.txt",
							bool_0 = false,
							int_0 = m + 1
						};
						new Thread(array6[m].method_2).Start();
						Thread.Sleep(800);
					}
				}
				num4--;
			}
		}
	}

	private static string smethod_1(int int_8, uint uint_0, bool bool_3 = false)
	{
		int int_9 = 0;
		byte[] array = new byte[4];
		string result = string.Empty;
		Class22.ReadProcessMemory(int_8, uint_0, array, 4, ref int_9);
		int num = BitConverter.ToInt32(array, 0);
		if (num > 0)
		{
			byte[] array2 = new byte[num];
			Class22.ReadProcessMemory(int_8, uint_0 + 4, array2, num, ref int_9);
			result = ((!bool_3) ? Class0.smethod_4(array2) : Class0.smethod_3(array2));
			if (array2[0] != 0)
			{
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] = 0;
				}
				Class22.WriteProcessMemory(int_8, uint_0, array2, num, ref int_9);
			}
		}
		return result;
	}

	private static bool smethod_2()
	{
		bool flag = false;
		try
		{
			string environmentVariable = Environment.GetEnvironmentVariable(Class10.smethod_0(Class53.char_0));
			string path = environmentVariable + "\\" + Class10.smethod_72(Class10.smethod_54(Class10.string_14));
			string string_ = Class10.smethod_0(Class10.char_27);
			string text = Class10.smethod_16(string_);
			string[] files = Directory.GetFiles(path, Class10.smethod_0(Class10.char_25));
			if (files != null)
			{
				files = Directory.GetFiles(path, Class10.smethod_0(Class10.char_26));
			}
			if (files != null)
			{
				string[] array = files;
				foreach (string string_2 in array)
				{
					string text2 = Class10.smethod_33(string_2, 0, 0, 1);
					if (text2 != null && text2 != string.Empty)
					{
						for (int j = 0; j < Class10.string_15.Length; j++)
						{
							string object_ = Class10.smethod_72(Class10.smethod_54(Class10.string_15[j]));
							flag = flag || 0 <= Class10.smethod_1(text2, object_);
						}
						if (flag)
						{
							Class63.smethod_11(Class63.smethod_1(), text, Class10.smethod_27(), "", 0);
							Class10.smethod_20(string_2);
							Class10.smethod_34(string_2, string.Empty, 1);
						}
					}
				}
			}
			if (!flag)
			{
				long num = Class63.smethod_6(text, 0, "0");
				long num2 = Class10.smethod_28(num);
				if (num2 < 295000L)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				Class63.smethod_11(Class63.smethod_1(), string_, DateTime.Now.AddYears(15).Ticks, "", 0);
			}
			return flag;
		}
		catch
		{
			return flag;
		}
	}

	public static string[] smethod_3()
	{
		string text = Class10.smethod_0(Class10.char_15);
		if (!Class29.bool_0)
		{
			return new string[2]
			{
				text,
				Class10.smethod_0(Class10.char_16)
			};
		}
		DateTime dateTime = new DateTime(Class10.long_0);
		string text2 = Class10.smethod_0(Class10.char_17);
		if (long_1 > 0L)
		{
			text2 = ((int)new TimeSpan(Class10.long_0 - long_1).TotalDays).ToString();
		}
		string text3 = Class10.smethod_54(Class10.string_7);
		string text4 = null;
		for (int i = 0; i < Class29.string_1.Length; i++)
		{
			if (i > 0)
			{
				text4 += text3;
			}
			text4 += Class29.string_1[i];
		}
		Class10.smethod_6(text4 + text3 + Class29.long_0);
		Class29.smethod_8(text4).ToLower();
		if (Class29.string_0 == string.Empty || Class10.long_0 <= 0L)
		{
			text = Class10.smethod_0(Class10.char_18);
		}
		string text5 = Class10.smethod_0(Class10.char_19) + dateTime.Day + Class10.smethod_54(Class10.string_4) + dateTime.Month + Class10.smethod_54(Class10.string_4) + dateTime.Year + " " + Class10.smethod_54(Class10.string_8) + text2 + Class10.smethod_0(Class10.char_20) + Class10.smethod_54(Class10.string_9);
		return new string[2] { text, text5 };
	}

	public static string smethod_4()
	{
		try
		{
			if (serverLicenseInfo_0.ExpiryTimeTicks == 0L)
			{
				return Class10.smethod_0(Class10.char_16);
			}
			DateTime dateTime = new DateTime(long_1);
			DateTime dateTime2 = new DateTime(serverLicenseInfo_0.ExpiryTimeTicks);
			int num = (int)(dateTime2 - dateTime).TotalDays;
			return Class10.smethod_54(Class10.string_11) + Class0.smethod_1(serverLicenseInfo_0.CharacterName, 1) + Class10.smethod_54(Class10.string_12) + " " + num + Class10.smethod_0(Class10.char_20) + Class53.string_7 + Class10.smethod_0(Class10.char_19) + dateTime2.Day + Class10.smethod_54(Class10.string_4) + dateTime2.Month + Class10.smethod_54(Class10.string_4) + dateTime2.Year + " " + dateTime2.ToShortTimeString() + Class53.string_7 + Class10.smethod_0(Class10.char_21) + Form1.string_14;
		}
		catch
		{
		}
		return string.Concat('\u0001');
	}

	public static int smethod_5()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\AutoVL\\License");
			object obj;
			if (registryKey != null)
			{
				object value = registryKey.GetValue("Status");
				if (value == null)
				{
					obj = null;
				}
				else
				{
					obj = value.ToString();
					if (obj != null)
					{
						goto IL_003a;
					}
				}
				obj = "";
				goto IL_003a;
			}
			goto end_IL_0011;
			IL_003a:
			string text = (string)obj;
			object value2 = registryKey.GetValue("LicenseKey");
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
					goto IL_005b;
				}
			}
			obj2 = "";
			goto IL_005b;
			IL_005b:
			string value3 = (string)obj2;
			object value4 = registryKey.GetValue("ExpiryDate");
			object obj3;
			if (value4 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = value4.ToString();
				if (obj3 != null)
				{
					goto IL_007c;
				}
			}
			obj3 = "";
			goto IL_007c;
			IL_007c:
			string text2 = (string)obj3;
			if (text == "ACTIVE" && !string.IsNullOrEmpty(value3) && !string.IsNullOrEmpty(text2) && DateTime.TryParse(text2, out var result) && result > DateTime.Now.AddDays(-1.0))
			{
				return 2;
			}
			end_IL_0011:;
		}
		catch
		{
		}
		return 0;
	}

	public static int smethod_6(CharacterAccountConfig characterAccountConfig_0)
	{
		try
		{
			return smethod_7(characterAccountConfig_0);
		}
		catch
		{
		}
		return 0;
	}

	public static int smethod_7(CharacterAccountConfig characterAccountConfig_0)
    {
        
        return 2;
    }
	

	private static string smethod_8(string string_10, string string_11)
	{
		try
		{
			string text = "\"" + string_11 + "\":\"";
			int num = string_10.IndexOf(text);
			if (num >= 0)
			{
				num += text.Length;
				int num2 = string_10.IndexOf("\"", num);
				if (num2 >= 0)
				{
					return string_10.Substring(num, num2 - num);
				}
			}
		}
		catch
		{
		}
		return "";
	}

	private static DateTime? smethod_9()
	{
		try
		{
			GClass8.smethod_0();
			using WebClient webClient = new WebClient();
			webClient.Headers[HttpRequestHeader.Accept] = "application/json";
			ServicePointManager.DefaultConnectionLimit = 1;
			string text = webClient.DownloadString("http://103.167.89.105:7001/time");
			if (!string.IsNullOrEmpty(text) && text.Contains("\"serverTime\":"))
			{
				string s = smethod_8(text, "serverTime");
				if (DateTime.TryParse(s, out var result))
				{
					return result;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}
}
