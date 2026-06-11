using System;
using System.Threading;
using ns0;
using ns10;
using ns22;
using ns53;
using ns71;

namespace ns90;

internal class Class90
{
	public class DialogTypeA
	{
		public static int GetMenuEntryCount(CharacterAccountConfig account)
		{
			int int_ = 0;
			byte[] array = new byte[4];
			uint uint_ = account.uint_7 + Class53.memorySignatureScanConfig_147.uint_0;
			Class22.ReadProcessMemory(account.int_140, uint_, array, 4, ref int_);
			uint num = BitConverter.ToUInt32(array, 0);
			Class22.ReadProcessMemory(account.int_140, num + Class53.memorySignatureScanConfig_148.uint_0 + Class53.memorySignatureScanConfig_146.uint_0, array, 4, ref int_);
			return BitConverter.ToInt32(array, 0);
		}

		public static string GetDialogText(CharacterAccountConfig account, int maxLength = 96)
		{
			uint num = Class22.smethod_30(account.uint_7 + Class53.memorySignatureScanConfig_147.uint_0, account.int_140);
			uint num2 = num + Class53.memorySignatureScanConfig_148.uint_0 + Class53.memorySignatureScanConfig_146.uint_0;
			uint num3 = num2 + 2712;
			return Class22.smethod_29(num3 + 4, account.int_140, maxLength);
		}
	}

	public class DialogTypeB
	{
		public static int GetMenuEntryCount(CharacterAccountConfig account)
		{
			int int_ = 0;
			byte[] array = new byte[4];
			Class22.ReadProcessMemory(account.int_140, account.uint_7 + Class53.memorySignatureScanConfig_149.uint_0, array, 4, ref int_);
			uint num = BitConverter.ToUInt32(array, 0);
			uint uint_ = num + Class53.memorySignatureScanConfig_150.uint_0 + Class53.memorySignatureScanConfig_146.uint_0;
			Class22.ReadProcessMemory(account.int_140, uint_, array, 4, ref int_);
			return BitConverter.ToInt32(array, 0);
		}

		public static string GetDialogText(CharacterAccountConfig account)
		{
			uint num = Class22.smethod_30(account.uint_7 + Class53.memorySignatureScanConfig_149.uint_0, account.int_140);
			uint num2 = Class22.smethod_30(num + Class53.memorySignatureScanConfig_156.uint_0, account.int_140);
			uint num3 = Class22.smethod_30(num2 + Class53.memorySignatureScanConfig_156.uint_0 - 4, account.int_140);
			uint num4 = Class22.smethod_30(num3 + Class53.memorySignatureScanConfig_157.uint_0, account.int_140);
			int num5 = (int)Class22.smethod_30(num4 - 12, account.int_140);
			if (num5 > 10 && num5 > 0)
			{
				if (num5 > 65536)
				{
					num5 = 8192;
				}
			}
			else
			{
				num5 = 8192;
			}
			return Class22.smethod_29(num4, account.int_140, num5);
		}

		public static bool SetDialogText(CharacterAccountConfig account, string dialogText = null)
		{
			uint num = Class22.smethod_30(account.uint_7 + Class53.memorySignatureScanConfig_149.uint_0, account.int_140);
			uint num2 = Class22.smethod_30(num + Class53.memorySignatureScanConfig_156.uint_0, account.int_140);
			uint num3 = Class22.smethod_30(num2 + Class53.memorySignatureScanConfig_156.uint_0 - 4, account.int_140);
			uint uint_ = Class22.smethod_30(num3 + Class53.memorySignatureScanConfig_157.uint_0, account.int_140);
			int int_ = 0;
			byte[] array = Class10.smethod_47(dialogText);
			return Class22.WriteProcessMemory(account.int_140, uint_, array, array.Length, ref int_);
		}
	}

	public class ModalDialogTextBox
	{
		public static string GetDialogText(CharacterAccountConfig account)
		{
			uint num = Class22.smethod_30(account.uint_7 + Class53.memorySignatureScanConfig_153.uint_0 + Class53.memorySignatureScanConfig_156.uint_0, account.int_140);
			uint num2 = Class22.smethod_30(num + Class53.memorySignatureScanConfig_157.uint_0, account.int_140);
			int num3 = (int)Class22.smethod_30(num2 - 12, account.int_140);
			if (num3 <= 0)
			{
				return Class22.smethod_28(num2, account.int_140, 512);
			}
			return Class22.smethod_29(num2, account.int_140, num3);
		}

		public static bool SetDialogText(CharacterAccountConfig account, string dialogText = null)
		{
			uint num = Class22.smethod_30(account.uint_7 + Class53.memorySignatureScanConfig_153.uint_0 + Class53.memorySignatureScanConfig_156.uint_0, account.int_140);
			uint num2 = Class22.smethod_30(num + Class53.memorySignatureScanConfig_157.uint_0, account.int_140);
			int int_ = 0;
			byte[] array = Class10.smethod_47(dialogText);
			Class22.WriteProcessMemory(account.int_140, num2, array, array.Length, ref int_);
			byte[] array2 = new byte[4];
			array = array2;
			return Class22.WriteProcessMemory(account.int_140, num2 - 12, array, array.Length, ref int_);
		}

		public static int GetDialogCount(CharacterAccountConfig account)
		{
			return (int)Class22.smethod_30(account.uint_7 + Class53.memorySignatureScanConfig_153.uint_0 + Class53.memorySignatureScanConfig_155.uint_0, account.int_140);
		}

		public static int GetDialogIndex(CharacterAccountConfig account)
		{
			return (int)Class22.smethod_30(account.uint_7 + Class53.memorySignatureScanConfig_153.uint_0 + Class53.memorySignatureScanConfig_154.uint_0, account.int_140);
		}

		public static bool IsDialogOpen(CharacterAccountConfig account)
		{
			int dialogCount = GetDialogCount(account);
			if (dialogCount > 0)
			{
				int dialogIndex = GetDialogIndex(account);
				if (dialogIndex <= dialogCount)
				{
					return true;
				}
			}
			int int_ = 0;
			byte[] array = new byte[4];
			Class22.ReadProcessMemory(account.int_140, account.uint_7 + Class53.memorySignatureScanConfig_151.uint_0, array, 4, ref int_);
			uint num = BitConverter.ToUInt32(array, 0);
			if (num != 0 && DialogTypeB.GetMenuEntryCount(account) > 0)
			{
				num = 0u;
			}
			return num != 0;
		}

		public static bool CloseDialog(CharacterAccountConfig account)
		{
			int num = 0;
			while (IsDialogOpen(account) && num < 20)
			{
				Class22.smethod_4(account.uint_4, 32u);
				Thread.Sleep(100);
				num++;
			}
			return !IsDialogOpen(account);
		}
	}

	public static uint uint_0 = 2685128u;

	public static int int_0 = -1;

	private static string[] string_0 = new string[16]
	{
		"Õt thóc", "Ta quªn", "êi khái", "nghÜ l¹i", "suy nghÜ k", "h«ng muèn", "Ch\u00ada Muèn", "h©n tiÖn", "Ta kh«ng", "Kh«ng ®",
		"Kh«ng", "L\u00b8t n÷a", "§\u00adîc råi", "biÕt råi", "Mét L\u00b8t", "chuÈn bÞ chót"
	};

	public static int smethod_0(CharacterAccountConfig characterAccountConfig_0)
	{
		int int_ = 0;
		byte[] array = new byte[4];
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, characterAccountConfig_0.uint_7 + Class53.memorySignatureScanConfig_147.uint_0, array, 4, ref int_);
		uint num = BitConverter.ToUInt32(array, 0);
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, characterAccountConfig_0.uint_7 + Class53.memorySignatureScanConfig_151.uint_0, array, 4, ref int_);
		uint num2 = BitConverter.ToUInt32(array, 0);
		int result = -1;
		if (num != 0 && num2 != 0)
		{
			result = 2;
		}
		else if (num != 0)
		{
			result = 0;
		}
		else if (num2 != 0 && DialogTypeB.GetMenuEntryCount(characterAccountConfig_0) > 0)
		{
			result = 1;
		}
		return result;
	}

	public static int smethod_1(CharacterAccountConfig characterAccountConfig_0, int int_1 = -1)
	{
		if (int_1 < 0 || int_1 > 1)
		{
			int_1 = smethod_0(characterAccountConfig_0);
		}
		if (int_1 != 0)
		{
			if (int_1 > 0)
			{
				return DialogTypeB.GetMenuEntryCount(characterAccountConfig_0);
			}
			return 0;
		}
		return DialogTypeA.GetMenuEntryCount(characterAccountConfig_0);
	}

	public static string smethod_2(CharacterAccountConfig characterAccountConfig_0, int int_1 = -1)
	{
		if (int_1 < 0 || int_1 > 1)
		{
			int_1 = smethod_0(characterAccountConfig_0);
		}
		if (int_1 == 0)
		{
			return DialogTypeA.GetDialogText(characterAccountConfig_0);
		}
		if (int_1 <= 0)
		{
			return string.Empty;
		}
		return DialogTypeB.GetDialogText(characterAccountConfig_0);
	}

	public static string smethod_3(CharacterAccountConfig characterAccountConfig_0, int int_1, int int_2 = -1, byte byte_0 = 128)
	{
		if (int_2 < 0 || int_2 > 1)
		{
			int_2 = smethod_0(characterAccountConfig_0);
		}
		if (int_2 != 0)
		{
			if (int_2 <= 0)
			{
				return string.Empty;
			}
			return smethod_4(characterAccountConfig_0, int_1, 1, byte_0);
		}
		return smethod_4(characterAccountConfig_0, int_1, 0, byte_0);
	}

	public static string smethod_4(CharacterAccountConfig characterAccountConfig_0, int int_1, int int_2, byte byte_0 = 128)
	{
		uint num = Class53.memorySignatureScanConfig_147.uint_0;
		uint num2 = Class53.memorySignatureScanConfig_148.uint_0;
		if (int_2 > 0)
		{
			num = Class53.memorySignatureScanConfig_149.uint_0;
			num2 = Class53.memorySignatureScanConfig_150.uint_0;
		}
		if (characterAccountConfig_0.uint_7 != 0 && num != 0 && num2 != 0 && Class53.memorySignatureScanConfig_146.uint_0 != 0)
		{
			int int_3 = 0;
			byte[] array = new byte[4];
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, characterAccountConfig_0.uint_7 + num, array, 4, ref int_3);
			uint num3 = BitConverter.ToUInt32(array, 0);
			if (num3 != 0)
			{
				uint uint_ = num3 + num2 + (Class53.memorySignatureScanConfig_146.uint_0 - 4);
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, uint_, array, 4, ref int_3);
				uint num4 = BitConverter.ToUInt32(array, 0);
				uint uint_2 = num4 + (uint)(int_1 * 4);
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, uint_2, array, 4, ref int_3);
				uint num5 = BitConverter.ToUInt32(array, 0);
				uint uint_3 = num5 + 28;
				int int_4 = 0;
				byte[] byte_1 = new byte[byte_0];
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, uint_3, byte_1, byte_0, ref int_4);
				return Class0.smethod_3(byte_1);
			}
			return string.Empty;
		}
		return string.Empty;
	}

	public static bool smethod_5(CharacterAccountConfig characterAccountConfig_0, int int_1)
	{
		int num = smethod_0(characterAccountConfig_0);
		if (0 > num)
		{
			return false;
		}
		return Class71.smethod_59(characterAccountConfig_0, int_1, Convert.ToByte(num == 1));
	}

	public static int smethod_6(CharacterAccountConfig characterAccountConfig_0, string string_1, bool bool_0 = false, bool bool_1 = false, bool bool_2 = false, bool bool_3 = false)
	{
		int i = 0;
		int int_ = 0;
		byte[] array = new byte[1];
		for (; i < 150; i++)
		{
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, characterAccountConfig_0.uint_16 + Class71.uint_39 * 4, array, 1, ref int_);
			if (array[0] == 0)
			{
				break;
			}
			Thread.Sleep(10);
		}
		i = 0;
		array[0] = 1;
		Class22.WriteProcessMemory(characterAccountConfig_0.int_140, characterAccountConfig_0.uint_16 + Class71.uint_39 * 4, array, 1, ref int_);
		try
		{
			i = smethod_7(characterAccountConfig_0, string_1, bool_0, bool_1, bool_2, bool_3);
		}
		catch
		{
		}
		array[0] = 0;
		Class22.WriteProcessMemory(characterAccountConfig_0.int_140, characterAccountConfig_0.uint_16 + Class71.uint_39 * 4, array, 1, ref int_);
		return i;
	}

	private static int smethod_7(CharacterAccountConfig characterAccountConfig_0, string string_1, bool bool_0 = false, bool bool_1 = false, bool bool_2 = false, bool bool_3 = false)
	{
		if (string_1 != null && !(string_1 == string.Empty))
		{
			string[] string_2 = Class10.smethod_68(string_1, '\0', '\u0006', ' ').Split('|');
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			string text = null;
			byte[] array = new byte[4];
			num3 = 0;
			while (true)
			{
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_27.uint_0, array, 4, ref num3);
				int num5 = BitConverter.ToInt32(array, 0);
				if (num4 != 0)
				{
					if (num4 != num5)
					{
						break;
					}
				}
				else
				{
					num4 = num5;
				}
				num = smethod_0(characterAccountConfig_0);
				if (num < 0)
				{
					break;
				}
				if (num > 0)
				{
					num = 1;
				}
				num3 = smethod_1(characterAccountConfig_0, num);
				if (num3 <= 0)
				{
					break;
				}
				int num6 = 0;
				string text2 = null;
				string[] array2 = new string[num3];
				int i;
				while (!Class10.bool_0)
				{
					for (i = 0; i < num3; i++)
					{
						string text3 = smethod_3(characterAccountConfig_0, i, num, 128);
						array2[i] = Class10.smethod_68(text3, '\0', '\u0006', ' ');
						text2 += text3;
					}
					if (text != null && !(text != text2))
					{
						num6++;
						if (num6 > 10)
						{
							goto end_IL_0366;
						}
						text2 = null;
						continue;
					}
					text = text2;
					break;
				}
				int num7 = 0;
				string text4 = null;
				if (bool_3)
				{
					while (array2 != null && string_2 != null && string_2.Length > num7)
					{
						text4 = string_2[num7];
						if (text4 != null && !(text4 == string.Empty))
						{
							i = 0;
							while (i < array2.Length)
							{
								string text5 = array2[i];
								if (text5 == null || text5 == string.Empty || !Class10.smethod_2(text5, text4) || ((text4 == "®«ng" || text4 == "§«ng") && 0 <= text5.IndexOf("Ho¹t ") && 0 <= string_1.IndexOf("hµnh ")))
								{
									i++;
									continue;
								}
								goto IL_01de;
							}
						}
						num7++;
					}
					break;
				}
				while (array2 != null && array2.Length > num7 && string_2 != null)
				{
					string text6 = array2[num7];
					if (text6 != null && !(text6 == string.Empty))
					{
						i = 0;
						while (i < string_2.Length)
						{
							text4 = string_2[i];
							if (text4 == null || text4 == string.Empty || !Class10.smethod_2(text6, text4) || ((text4 == "®«ng" || text4 == "§«ng") && 0 <= text6.IndexOf("Ho¹t ") && 0 <= string_1.IndexOf("hµnh ")))
							{
								i++;
								continue;
							}
							goto IL_02fe;
						}
					}
					num7++;
				}
				break;
				IL_01de:
				num2++;
				Class71.smethod_59(characterAccountConfig_0, i, num);
				if (bool_2)
				{
					break;
				}
				num6 = 0;
				int num8 = num;
				while (num == num8 && num6 < 60)
				{
					num6++;
					Thread.Sleep(10);
					num = smethod_0(characterAccountConfig_0);
				}
				Thread.Sleep(250 + int_0);
				if (bool_1)
				{
					Class10.smethod_30(ref string_2, text4, bool_1: true);
				}
				continue;
				IL_02fe:
				num2++;
				Class71.smethod_59(characterAccountConfig_0, num7, num);
				if (bool_2)
				{
					break;
				}
				num6 = 0;
				num8 = num;
				while (num == num8 && num6 < 60)
				{
					num6++;
					Thread.Sleep(10);
					num = smethod_0(characterAccountConfig_0);
				}
				Thread.Sleep(250 + int_0);
				if (bool_1)
				{
					Class10.smethod_30(ref string_2, text4, bool_1: true);
				}
				continue;
				end_IL_0366:
				break;
			}
			return num2;
		}
		return 0;
	}

	public static void smethod_8(CharacterAccountConfig characterAccountConfig_0, int int_1 = -1)
	{
		int int_2 = 0;
		byte[] array = new byte[4];
		byte[] array2 = new byte[1];
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, characterAccountConfig_0.uint_16 + Class71.uint_39 * 4, array2, 1, ref int_2);
		if (array2[0] > 0)
		{
			return;
		}
		array2[0] = 1;
		Class22.WriteProcessMemory(characterAccountConfig_0.int_140, characterAccountConfig_0.uint_16 + Class71.uint_39 * 4, array2, 1, ref int_2);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		while (ModalDialogTextBox.IsDialogOpen(characterAccountConfig_0))
		{
			if (num3 < 100)
			{
				if (num3 % 10 == 0)
				{
					Class22.smethod_4(characterAccountConfig_0.uint_4, 32u);
				}
				Thread.Sleep(10);
				num3++;
				continue;
			}
			num2 = 1;
			break;
		}
		int num4 = 0;
		while (true)
		{
			num4++;
			if (num4 > 6)
			{
				break;
			}
			int num5 = smethod_0(characterAccountConfig_0);
			if (num5 < 0)
			{
				break;
			}
			int num6 = smethod_1(characterAccountConfig_0, num5);
			if (num6 <= 0)
			{
				break;
			}
			string[] array3 = new string[num6];
			for (int i = 0; i < num6; i++)
			{
				array3[i] = smethod_4(characterAccountConfig_0, i, num5, 128);
				if (0 <= Class10.smethod_1(array3[i], "100 m¶nh") || (0 <= Class10.smethod_1(array3[i], "Öm vô lÇn nµy khã qu\u00b8") && 0 <= Class10.smethod_1(array3[i], "a muèn hñy bá kh«ng lµm n")))
				{
					goto end_IL_01de;
				}
			}
			int num7 = num6 - 1;
			for (int j = 0; j < num6; j++)
			{
				string string_ = Class10.smethod_68(array3[num6 - j - 1], '\0', '\u0006', ' ').ToLower();
				int num8 = 0;
				while (num8 < string_0.Length)
				{
					if (0 > Class10.smethod_1(string_, string_0[num8].ToLower()))
					{
						num8++;
						continue;
					}
					goto IL_01a6;
				}
				continue;
				IL_01a6:
				num7 = num6 - j - 1;
				break;
			}
			Class71.smethod_59(characterAccountConfig_0, num7, num5);
			if (0 <= int_1)
			{
				Thread.Sleep(1 + int_1);
			}
			else
			{
				Thread.Sleep(10 + int_0);
			}
			num++;
			continue;
			end_IL_01de:
			break;
		}
		if (num2 > 0)
		{
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, characterAccountConfig_0.uint_7 + Class53.memorySignatureScanConfig_151.uint_0, array, 4, ref int_2);
			if (BitConverter.ToUInt32(array, 0) != 0)
			{
				Class71.smethod_59(characterAccountConfig_0, 0, 1);
				Class71.smethod_12(characterAccountConfig_0.int_140, characterAccountConfig_0.uint_74);
			}
		}
		array2[0] = 0;
		Class22.WriteProcessMemory(characterAccountConfig_0.int_140, characterAccountConfig_0.uint_16 + Class71.uint_39 * 4, array2, 1, ref int_2);
	}
}
