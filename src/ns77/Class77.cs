using System;
using System.Collections.Generic;
using System.Threading;
using ns0;
using ns10;
using ns2;
using ns22;
using ns27;
using ns33;
using ns35;
using ns41;
using ns42;
using ns44;
using ns53;
using ns61;
using ns71;
using ns83;
using ns90;
using ns93;

namespace ns77;

internal class Class77
{
	private static Dictionary<int, int> dictionary_0 = new Dictionary<int, int>();

	private static Dictionary<int, long> dictionary_1 = new Dictionary<int, long>();

	private static Dictionary<int, long> dictionary_2 = new Dictionary<int, long>();

	private static Dictionary<int, int> dictionary_3 = new Dictionary<int, int>();

	private static Dictionary<int, long> dictionary_4 = new Dictionary<int, long>();

	private const int int_0 = 540;

	private const int int_1 = 1;

	private const string string_0 = "Ph\u00adîng T\u00adêng";

	private const string string_1 = "Sø gi¶ liªn ®Êu ";

	private const string string_2 = "R\u00ad¬ng chøa ®å";

	private static readonly uint[] uint_0 = new uint[2] { 48704u, 98656u };

	private static readonly uint[] uint_1 = new uint[2] { 49792u, 97600u };

	private const string string_3 = "HIEUTHUOC|¤ng chñ d\u00adîc ®iÕm|Chñ d\u00adîc ®iÕm";

	private static readonly uint[] uint_2 = new uint[2] { 49088u, 97600u };

	private const string string_4 = "Quan viªn héi tr\u00adêng";

	private static bool smethod_0(CharacterAccountConfig characterAccountConfig_0, string string_5)
	{
		if (string.IsNullOrEmpty(string_5))
		{
			return false;
		}
		for (int i = 0; i < Class53.string_25.GetLength(0); i++)
		{
			for (int j = 0; j < Class53.string_25.GetLength(1); j++)
			{
				if (Class53.string_25[i, j] != null && string.Equals(string_5, Class53.string_25[i, j], StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool smethod_1(CharacterAccountConfig characterAccountConfig_0)
	{
		int num = Class83.smethod_4(characterAccountConfig_0);
		Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: HasItemsToStore: Inventory slot count = " + num);
		if (num <= 0)
		{
			Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: HasItemsToStore: No inventory slots, return false");
			return false;
		}
		int int_ = 0;
		byte[] array = new byte[1];
		byte[] array2 = new byte[4];
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_105.uint_0, array2, 4, ref int_);
		uint num2 = BitConverter.ToUInt32(array2, 0);
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_11.uint_0, array2, 4, ref int_);
		uint num3 = BitConverter.ToUInt32(array2, 0) + Class53.memorySignatureScanConfig_97.uint_0;
		int num4 = 0;
		for (uint num5 = 1u; num5 < Class53.int_1; num5++)
		{
			if (num <= num4)
			{
				break;
			}
			uint num6 = num3 + num5 * 20;
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num6 + Class53.memorySignatureScanConfig_99.uint_0 * 4, array2, 4, ref int_);
			uint num7 = BitConverter.ToUInt32(array2, 0);
			if (num7 == 0)
			{
				continue;
			}
			uint num8 = num2 + num7 * Class53.memorySignatureScanConfig_106.uint_0;
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num8, array2, 4, ref int_);
			if (BitConverter.ToInt32(array2, 0) == 0)
			{
				continue;
			}
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num8 + Class53.memorySignatureScanConfig_106.uint_0 - 4, array2, 4, ref int_);
			if (BitConverter.ToInt32(array2, 0) != 0)
			{
				continue;
			}
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num8 + Class53.memorySignatureScanConfig_107.uint_0, array, 1, ref int_);
			if (array[0] == 0)
			{
				continue;
			}
			num4++;
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num6 + Class53.memorySignatureScanConfig_100.uint_0 - 8, array, 1, ref int_);
			int num9 = array[0];
			if (num9 == 3)
			{
				string text = Class83.smethod_8(characterAccountConfig_0, num7);
				if (!string.IsNullOrEmpty(text) && !smethod_0(characterAccountConfig_0, text))
				{
					Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: HasItemsToStore: Tim thay vat pham can cat: " + text + " (itemId: " + num7 + ")");
					return true;
				}
			}
		}
		Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: HasItemsToStore: Khong co vat pham can cat, return false");
		return false;
	}

	public static void smethod_2(CharacterAccountConfig characterAccountConfig_0)
	{
		if (characterAccountConfig_0.int_79 <= 0)
		{
			if (dictionary_0.ContainsKey(characterAccountConfig_0.int_139))
			{
				dictionary_0[characterAccountConfig_0.int_139] = 0;
			}
			return;
		}
		int int_ = characterAccountConfig_0.int_139;
		if (!dictionary_1.ContainsKey(int_))
		{
			dictionary_1[int_] = 0L;
		}
		if (Class10.smethod_28(dictionary_1[int_]) < 2000L)
		{
			return;
		}
		dictionary_1[int_] = Class10.smethod_27();
		if (!dictionary_0.ContainsKey(int_))
		{
			dictionary_0[int_] = 0;
		}
		int num = dictionary_0[int_];
		Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: ProcessLienDau: State = " + num);
		if (dictionary_4.ContainsKey(int_) && dictionary_4[int_] > 0L)
		{
			long num2 = Class10.smethod_28(dictionary_4[int_]) / 60000L;
			if (num2 >= 60L)
			{
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: ProcessLienDau: Da qua 1 tieng, ket thuc chuc nang");
				dictionary_3[int_] = 0;
				dictionary_4[int_] = 0L;
				dictionary_2[int_] = 0L;
				if (dictionary_0.ContainsKey(int_))
				{
					dictionary_0[int_] = 0;
				}
				return;
			}
			if (dictionary_3.ContainsKey(int_) && dictionary_3[int_] >= 4)
			{
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: ProcessLienDau: Da chay du 4 lan, ket thuc chuc nang");
				dictionary_3[int_] = 0;
				dictionary_4[int_] = 0L;
				dictionary_2[int_] = 0L;
				if (dictionary_0.ContainsKey(int_))
				{
					dictionary_0[int_] = 0;
				}
				return;
			}
		}
		if (num == 0 && dictionary_2.ContainsKey(int_) && dictionary_2[int_] > 0L)
		{
			long num3 = Class10.smethod_28(dictionary_2[int_]) / 60000L;
			if (num3 < 15L)
			{
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: ProcessLienDau: Chua du 15 phut tu lan chay state 7 cuoi (" + num3 + " phut), cho doi...");
				return;
			}
			dictionary_2[int_] = 0L;
			Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: ProcessLienDau: Da du 15 phut, cho phep chay lai tu state 0");
		}
		int int_2 = 0;
		byte[] array = new byte[4];
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_27.uint_0, array, 4, ref int_2);
		if (int_2 != 4)
		{
			return;
		}
		int num4 = BitConverter.ToInt32(array, 0);
		Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: ProcessLienDau: Current Map ID = " + num4 + ", State = " + num);
		if (num == 0)
		{
			switch (num4)
			{
			case 1:
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: ProcessLienDau: Da o Phuong Tuong, chuyen sang state 2");
				dictionary_0[int_] = 2;
				num = 2;
				break;
			case 540:
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: ProcessLienDau: Da o map 540, chuyen sang state 4");
				dictionary_0[int_] = 4;
				num = 4;
				break;
			}
		}
		switch (num)
		{
		case 0:
		{
			if (Class27.smethod_7(characterAccountConfig_0, 1))
			{
				dictionary_0[int_] = 1;
				Thread.Sleep(1500);
				return;
			}
			uint[] array2 = new uint[2];
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref int_2);
			if (int_2 != 4)
			{
				return;
			}
			uint num5 = BitConverter.ToUInt32(array, 0);
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num5 + Class53.memorySignatureScanConfig_13.uint_0, array, 4, ref int_2);
			uint num6 = BitConverter.ToUInt32(array, 0);
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_14.uint_0, array, 4, ref int_2);
			if (int_2 != 4)
			{
				return;
			}
			uint num7 = BitConverter.ToUInt32(array, 0);
			uint num8 = num7 + num6 * Class53.memorySignatureScanConfig_15.uint_0;
			array2[0] = Class22.smethod_30(num8 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140);
			array2[1] = Class22.smethod_30(num8 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140);
			uint[] array3 = Class42.smethod_11(array2, num4, "Xa phu");
			if (array3 == null || array3[0] == 0 || array3[1] == 0)
			{
				return;
			}
			Class71.smethod_61(characterAccountConfig_0, array3);
			Thread.Sleep(500);
			uint[] array4 = null;
			int num9 = Class2.smethod_15(characterAccountConfig_0, "Xa phu", ref array4, 3, bool_0: false);
			if (num9 <= 0 || array4 == null)
			{
				return;
			}
			for (int i = 0; i < 20; i++)
			{
				uint[] array5 = new uint[2]
				{
					Class22.smethod_30(num8 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
					Class22.smethod_30(num8 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
				};
				long num10 = Class61.smethod_18(array5, array4);
				if (num10 < 11250L)
				{
					break;
				}
				Class71.smethod_61(characterAccountConfig_0, array4);
				Thread.Sleep(300);
			}
			Thread.Sleep(300);
			Class35.smethod_10(characterAccountConfig_0, (uint)num9);
			Thread.Sleep(600);
			if (Class90.smethod_0(characterAccountConfig_0) >= 0)
			{
				Class90.smethod_6(characterAccountConfig_0, "Ph\u00adîng T\u00adêng|hµnh thÞ");
				Thread.Sleep(1000);
				dictionary_0[int_] = 1;
			}
			return;
		}
		case 1:
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_27.uint_0, array, 4, ref int_2);
			if (int_2 == 4)
			{
				num4 = BitConverter.ToInt32(array, 0);
				if (num4 != 1)
				{
					Thread.Sleep(500);
					return;
				}
				dictionary_0[int_] = 2;
				num = 2;
			}
			break;
		}
		if (num == 2)
		{
			uint[] array6 = new uint[2];
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref int_2);
			if (int_2 == 4)
			{
				uint num11 = BitConverter.ToUInt32(array, 0);
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num11 + Class53.memorySignatureScanConfig_13.uint_0, array, 4, ref int_2);
				uint num12 = BitConverter.ToUInt32(array, 0);
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_14.uint_0, array, 4, ref int_2);
				if (int_2 == 4)
				{
					uint num13 = BitConverter.ToUInt32(array, 0);
					uint num14 = num13 + num12 * Class53.memorySignatureScanConfig_15.uint_0;
					array6[0] = Class22.smethod_30(num14 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140);
					array6[1] = Class22.smethod_30(num14 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140);
					uint[] array7 = Class42.smethod_11(array6, 1, "Sø gi¶ liªn ®Êu ", bool_0: false);
					if (array7 == null || array7[0] == 0 || array7[1] == 0)
					{
						uint[] array8 = null;
						int num15 = Class2.smethod_15(characterAccountConfig_0, "Sø gi¶ liªn ®Êu ", ref array8, 3, bool_0: false);
						if (num15 <= 0 || array8 == null)
						{
							return;
						}
						array7 = array8;
					}
					long num16 = Class61.smethod_18(array6, array7);
					if (num16 >= 11250L)
					{
						uint[] array9 = new uint[2]
						{
							array6[0],
							array6[1]
						};
						int num17 = 0;
						int num18 = 0;
						for (num18 = 0; num18 < 15; num18++)
						{
							uint[] array10 = new uint[2]
							{
								Class22.smethod_30(num14 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
								Class22.smethod_30(num14 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
							};
							num16 = Class61.smethod_18(array10, array7);
							if (num16 < 11250L)
							{
								break;
							}
							long num19 = Class61.smethod_18(array10, array9);
							if (num19 < 1000L && num18 > 2)
							{
								num17++;
								if (num17 >= 3)
								{
									Class61.smethod_12(characterAccountConfig_0);
									Thread.Sleep(200);
									num17 = 0;
								}
							}
							else
							{
								num17 = 0;
							}
							array9[0] = array10[0];
							array9[1] = array10[1];
							Class71.smethod_61(characterAccountConfig_0, array7);
							Thread.Sleep(400);
						}
						uint[] array11 = new uint[2]
						{
							Class22.smethod_30(num14 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
							Class22.smethod_30(num14 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
						};
						num16 = Class61.smethod_18(array11, array7);
						if (num16 >= 11250L)
						{
							uint[,] array12 = Class41.smethod_1(1, array11, array7);
							if (array12 != null && array12.GetLength(0) > 0)
							{
								Class61.smethod_22(characterAccountConfig_0, array12, array11, array7, 1, bool_0: false, 16000);
								Thread.Sleep(500);
							}
							return;
						}
					}
					dictionary_0[int_] = 3;
					num = 3;
				}
			}
		}
		if (num == 3)
		{
			uint[] array13 = null;
			int num20 = Class2.smethod_15(characterAccountConfig_0, "Sø gi¶ liªn ®Êu ", ref array13, 3, bool_0: false);
			if (num20 <= 0)
			{
				dictionary_0[int_] = 2;
				return;
			}
			if (Class90.smethod_0(characterAccountConfig_0) < 0)
			{
				Class90.smethod_8(characterAccountConfig_0);
				Thread.Sleep(100);
				Class35.smethod_10(characterAccountConfig_0, (uint)num20);
				Thread.Sleep(600);
			}
			if (Class90.smethod_0(characterAccountConfig_0) >= 0)
			{
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 3: Click menu entry 0");
				Class90.smethod_5(characterAccountConfig_0, 0);
				Thread.Sleep(1000);
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 3: Chuyen sang state 4 de cat do");
				dictionary_0[int_] = 4;
				return;
			}
		}
		if (num == 4)
		{
			Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Bat dau xu ly cat do");
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_27.uint_0, array, 4, ref int_2);
			if (int_2 == 4)
			{
				num4 = BitConverter.ToInt32(array, 0);
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Current Map ID = " + num4);
				if (num4 != 540)
				{
					Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Chua o map 540, di chuyen den...");
					Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Thu teleport bang Than Hanh phu...");
					if (Class27.smethod_7(characterAccountConfig_0, 540))
					{
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Teleport thanh cong, cho 1.5s...");
						Thread.Sleep(1500);
						return;
					}
					Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Teleport that bai, thu dung xa phu...");
					uint[] array14 = new uint[2];
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref int_2);
					if (int_2 != 4)
					{
						return;
					}
					uint num21 = BitConverter.ToUInt32(array, 0);
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num21 + Class53.memorySignatureScanConfig_13.uint_0, array, 4, ref int_2);
					uint num22 = BitConverter.ToUInt32(array, 0);
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_14.uint_0, array, 4, ref int_2);
					if (int_2 != 4)
					{
						return;
					}
					uint num23 = BitConverter.ToUInt32(array, 0);
					uint num24 = num23 + num22 * Class53.memorySignatureScanConfig_15.uint_0;
					array14[0] = Class22.smethod_30(num24 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140);
					array14[1] = Class22.smethod_30(num24 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140);
					uint[] array15 = Class42.smethod_11(array14, num4, "Xa phu");
					if (array15 == null || array15[0] == 0 || array15[1] == 0)
					{
						return;
					}
					Class71.smethod_61(characterAccountConfig_0, array15);
					Thread.Sleep(500);
					uint[] array16 = null;
					int num25 = Class2.smethod_15(characterAccountConfig_0, "Xa phu", ref array16, 3, bool_0: false);
					if (num25 <= 0 || array16 == null)
					{
						return;
					}
					for (int j = 0; j < 20; j++)
					{
						uint[] array17 = new uint[2]
						{
							Class22.smethod_30(num24 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
							Class22.smethod_30(num24 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
						};
						long num26 = Class61.smethod_18(array17, array16);
						if (num26 < 11250L)
						{
							break;
						}
						Class71.smethod_61(characterAccountConfig_0, array16);
						Thread.Sleep(300);
					}
					Thread.Sleep(300);
					Class35.smethod_10(characterAccountConfig_0, (uint)num25);
					Thread.Sleep(600);
					if (Class90.smethod_0(characterAccountConfig_0) >= 0)
					{
						Class90.smethod_6(characterAccountConfig_0, "liªn ®Êu|540");
						Thread.Sleep(1000);
					}
					return;
				}
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Da o map 540, kiem tra inventory...");
				bool flag = smethod_1(characterAccountConfig_0);
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: HasItemsToStore = " + flag);
				if (!flag)
				{
					Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Khong co vat pham can cat, chuyen sang state 6");
					dictionary_0[int_] = 6;
					return;
				}
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Co vat pham can cat, di chuyen den NPC Ruong chua do...");
				uint[] array18 = new uint[2];
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref int_2);
				if (int_2 == 4)
				{
					uint num27 = BitConverter.ToUInt32(array, 0);
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num27 + Class53.memorySignatureScanConfig_13.uint_0, array, 4, ref int_2);
					uint num28 = BitConverter.ToUInt32(array, 0);
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_14.uint_0, array, 4, ref int_2);
					if (int_2 == 4)
					{
						uint num29 = BitConverter.ToUInt32(array, 0);
						uint num30 = num29 + num28 * Class53.memorySignatureScanConfig_15.uint_0;
						array18[0] = Class22.smethod_30(num30 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140);
						array18[1] = Class22.smethod_30(num30 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140);
						uint[] array19 = Class42.smethod_11(array18, 540, "R\u00ad¬ng chøa ®å", bool_0: false);
						if (array19 != null && array19[0] != 0 && array19[1] != 0)
						{
							Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Tim thay toa do tu MapNavigationData: " + array19[0] + ", " + array19[1]);
						}
						else
						{
							array19 = new uint[2]
							{
								uint_0[0],
								uint_0[1]
							};
							Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Dung toa do co dinh: " + array19[0] + ", " + array19[1]);
						}
						long num31 = Class61.smethod_18(array18, array19);
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Player pos: " + array18[0] + ", " + array18[1] + " | Distance: " + num31);
						if (num31 < 11250L)
						{
							Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Da gan NPC, chuyen sang state 5");
							dictionary_0[int_] = 5;
							return;
						}
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Chua gan NPC, bat dau di chuyen...");
						uint[] array20 = new uint[2]
						{
							array18[0],
							array18[1]
						};
						int num32 = 0;
						int num33 = 0;
						while (true)
						{
							if (num33 < 20)
							{
								if (num33 % 5 == 0)
								{
									Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Di chuyen attempt " + (num33 + 1) + "/20");
								}
								uint[] array21 = new uint[2]
								{
									Class22.smethod_30(num30 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
									Class22.smethod_30(num30 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
								};
								num31 = Class61.smethod_18(array21, array19);
								if (num31 < 11250L)
								{
									break;
								}
								long num34 = Class61.smethod_18(array21, array20);
								if (num34 < 1000L && num33 > 3)
								{
									num32++;
									if (num32 >= 3)
									{
										Class61.smethod_12(characterAccountConfig_0);
										Thread.Sleep(300);
										num32 = 0;
									}
								}
								else
								{
									num32 = 0;
								}
								array20[0] = array21[0];
								array20[1] = array21[1];
								Class71.smethod_61(characterAccountConfig_0, array19);
								Thread.Sleep(500);
								num33++;
								continue;
							}
							uint[] array22 = new uint[2]
							{
								Class22.smethod_30(num30 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
								Class22.smethod_30(num30 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
							};
							num31 = Class61.smethod_18(array22, array19);
							Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Sau khi di chuyen, distance: " + num31);
							if (num31 >= 11250L)
							{
								Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Van chua den, thu dung pathfinding...");
								uint[,] array23 = Class41.smethod_1(540, array22, array19);
								if (array23 != null && array23.GetLength(0) > 0)
								{
									Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Tim thay path, di chuyen theo path...");
									Class61.smethod_22(characterAccountConfig_0, array23, array22, array19, 540, bool_0: false, 16000);
									Thread.Sleep(500);
								}
								else
								{
									Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Khong tim thay path!");
								}
							}
							else
							{
								Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Da den gan NPC, chuyen sang state 5");
								dictionary_0[int_] = 5;
							}
							return;
						}
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 4: Da den gan NPC sau " + (num33 + 1) + " lan thu, chuyen sang state 5");
						dictionary_0[int_] = 5;
						return;
					}
				}
			}
		}
		if (num == 5)
		{
			Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 5: Bat dau cat do vao ruong...");
			uint[] array24 = new uint[2];
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref int_2);
			if (int_2 == 4)
			{
				uint num35 = BitConverter.ToUInt32(array, 0);
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num35 + Class53.memorySignatureScanConfig_13.uint_0, array, 4, ref int_2);
				uint num36 = BitConverter.ToUInt32(array, 0);
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_14.uint_0, array, 4, ref int_2);
				if (int_2 == 4)
				{
					uint num37 = BitConverter.ToUInt32(array, 0);
					uint num38 = num37 + num36 * Class53.memorySignatureScanConfig_15.uint_0;
					array24[0] = Class22.smethod_30(num38 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140);
					array24[1] = Class22.smethod_30(num38 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140);
					uint[] array25 = Class42.smethod_11(array24, 540, "R\u00ad¬ng chøa ®å", bool_0: false);
					if (array25 == null || array25[0] == 0 || array25[1] == 0)
					{
						array25 = new uint[2]
						{
							uint_0[0],
							uint_0[1]
						};
					}
					long num39 = Class61.smethod_18(array24, array25);
					Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 5: Player pos: " + array24[0] + ", " + array24[1] + " | StorageBox pos: " + array25[0] + ", " + array25[1] + " | Distance: " + num39);
					if (num39 >= 11250L)
					{
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 5: Chua gan NPC, di chuyen den truoc...");
						Class71.smethod_61(characterAccountConfig_0, array25);
						Thread.Sleep(1000);
						array24[0] = Class22.smethod_30(num38 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140);
						array24[1] = Class22.smethod_30(num38 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140);
						num39 = Class61.smethod_18(array24, array25);
						if (num39 >= 11250L)
						{
							Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 5: Van chua gan NPC, cho lan sau...");
							return;
						}
					}
					Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 5: Da gan NPC, mo dialog voi StorageBoxManager...");
					int num40 = Class93.smethod_0(characterAccountConfig_0, bool_0: false, array25);
					Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 5: StorageBoxManager result = " + num40);
					if (!Class44.smethod_8(characterAccountConfig_0))
					{
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 5: Dialog chua mo, cho lan sau...");
						return;
					}
					Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 5: Dialog da mo, bat dau cat do...");
					int int_3 = 0;
					byte[] array26 = new byte[80];
					byte[] array27 = new byte[4];
					uint num41 = Class22.smethod_30(Class53.memorySignatureScanConfig_11.uint_0, characterAccountConfig_0.int_140) + Class53.memorySignatureScanConfig_97.uint_0;
					uint num42 = Class22.smethod_30(Class53.memorySignatureScanConfig_105.uint_0, characterAccountConfig_0.int_140);
					int num43 = Class83.smethod_4(characterAccountConfig_0);
					int num44 = 0;
					int num45 = 0;
					for (uint num46 = 1u; num46 < Class53.int_1; num46++)
					{
						if (num43 <= num44)
						{
							break;
						}
						if (Class10.bool_0)
						{
							break;
						}
						uint num47 = num42 + num46 * Class53.memorySignatureScanConfig_106.uint_0;
						Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num47 + Class53.memorySignatureScanConfig_106.uint_0 - 4, array27, 4, ref int_2);
						if (BitConverter.ToInt32(array27, 0) != 0)
						{
							continue;
						}
						uint uint_ = num47 + Class53.memorySignatureScanConfig_107.uint_0;
						Class22.ReadProcessMemory(characterAccountConfig_0.int_140, uint_, array27, 1, ref int_2);
						if (array27[0] == 0)
						{
							continue;
						}
						uint num48 = Class83.smethod_1(characterAccountConfig_0, num46);
						if ((int)num48 <= 0)
						{
							continue;
						}
						num44++;
						uint num49 = num41 + num48 * 20;
						uint num50 = Class22.smethod_30(num49 + Class53.memorySignatureScanConfig_100.uint_0 - 8, characterAccountConfig_0.int_140);
						if (num50 != 3)
						{
							continue;
						}
						Class22.ReadProcessMemory(characterAccountConfig_0.int_140, uint_, array26, array26.Length, ref int_3);
						string text = Class0.smethod_3(array26).Trim();
						if (string.IsNullOrEmpty(text) || smethod_0(characterAccountConfig_0, text))
						{
							continue;
						}
						uint uint_2 = Class22.smethod_30(num47 + Class53.memorySignatureScanConfig_111.uint_0, characterAccountConfig_0.int_140);
						uint uint_3 = Class22.smethod_30(num47 + Class53.memorySignatureScanConfig_112.uint_0, characterAccountConfig_0.int_140);
						uint uint_4 = Class22.smethod_30(num49 + Class53.memorySignatureScanConfig_100.uint_0 - 4, characterAccountConfig_0.int_140);
						uint uint_5 = Class22.smethod_30(num49 + Class53.memorySignatureScanConfig_100.uint_0, characterAccountConfig_0.int_140);
						uint[] array28 = Class83.smethod_26(characterAccountConfig_0, 4u, uint_2, uint_3);
						if (array28 != null)
						{
							Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 5: Cat do: " + text + " vao storage box...");
							Class71.smethod_46(characterAccountConfig_0, uint_4, uint_5, num50, array28[0], array28[1], 4u);
							int k;
							for (k = 0; k < 30; k++)
							{
								uint num51 = Class22.smethod_30(num49 + Class53.memorySignatureScanConfig_100.uint_0 - 8, characterAccountConfig_0.int_140);
								if (num51 == num50)
								{
									Thread.Sleep(10);
									continue;
								}
								num45++;
								Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 5: Da cat do thanh cong: " + text);
								Thread.Sleep(200);
								break;
							}
							if (k >= 30)
							{
								Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 5: Cat do that bai sau 30 lan thu: " + text);
							}
							continue;
						}
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 5: Khong tim thay slot trong trong storage box, dung cat do");
						break;
					}
					if (Class44.smethod_8(characterAccountConfig_0))
					{
						Class44.smethod_11(characterAccountConfig_0);
						Thread.Sleep(300);
					}
					Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 5: Hoan thanh cat do. So luong do da cat: " + num45);
					dictionary_0[int_] = 6;
				}
			}
		}
		if (num == 6)
		{
			Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Kiem tra so luong thuoc mau...");
			if (num4 != 540)
			{
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Khong o map 540, reset state 0");
				dictionary_0[int_] = 0;
				return;
			}
			bool flag2 = false;
			if (characterAccountConfig_0.int_78 <= 0)
			{
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: checkBoxMuaMauFree dang tat, tu dong bat len...");
				characterAccountConfig_0.int_78 = 1;
				flag2 = true;
			}
			if (characterAccountConfig_0.int_71[0] <= 0)
			{
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: checkBoxMua1 dang tat, tu dong bat len...");
				characterAccountConfig_0.int_71[0] = 1;
				flag2 = true;
			}
			if (flag2)
			{
				Class53.smethod_13(characterAccountConfig_0);
				Class71.smethod_2(characterAccountConfig_0, Class71.uint_23, 1, 4);
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Da luu cau hinh va cap nhat");
				Thread.Sleep(500);
			}
			bool flag3 = false;
			int num52 = 0;
			int num53 = 0;
			if (characterAccountConfig_0.int_71[0] <= 0 || characterAccountConfig_0.int_71[2] <= 0 || characterAccountConfig_0.string_11 == null || !(characterAccountConfig_0.string_11 != string.Empty))
			{
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Chua cau hinh mua thuoc mau, reset state 0");
				dictionary_0[int_] = 0;
				return;
			}
			num53 = characterAccountConfig_0.int_71[2];
			num52 = Class83.smethod_31(characterAccountConfig_0, characterAccountConfig_0.string_11);
			int num54 = num53 - num52;
			Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Thuoc mau hien tai: " + num52 + " / " + num53);
			if (num54 > 0)
			{
				flag3 = true;
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Can mua them " + num54 + " binh thuoc mau");
			}
			else
			{
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Du thuoc mau, khong can mua");
			}
			if (!flag3)
			{
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Du thuoc, chuyen sang state 7");
				dictionary_0[int_] = 7;
				return;
			}
			Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Di chuyen den NPC hieu thuoc...");
			uint[] array29 = new uint[2];
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref int_2);
			if (int_2 == 4)
			{
				uint num55 = BitConverter.ToUInt32(array, 0);
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num55 + Class53.memorySignatureScanConfig_13.uint_0, array, 4, ref int_2);
				uint num56 = BitConverter.ToUInt32(array, 0);
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_14.uint_0, array, 4, ref int_2);
				if (int_2 == 4)
				{
					uint num57 = BitConverter.ToUInt32(array, 0);
					uint num58 = num57 + num56 * Class53.memorySignatureScanConfig_15.uint_0;
					array29[0] = Class22.smethod_30(num58 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140);
					array29[1] = Class22.smethod_30(num58 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140);
					uint[] array30 = Class42.smethod_11(array29, 540, "HIEUTHUOC|¤ng chñ d\u00adîc ®iÕm|Chñ d\u00adîc ®iÕm", bool_0: false);
					if (array30 != null && array30[0] != 0 && array30[1] != 0)
					{
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Tim thay toa do NPC hieu thuoc: " + array30[0] + ", " + array30[1]);
					}
					else
					{
						array30 = new uint[2]
						{
							uint_1[0],
							uint_1[1]
						};
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Dung toa do co dinh NPC hieu thuoc: " + array30[0] + ", " + array30[1]);
					}
					long num59 = Class61.smethod_18(array29, array30);
					Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Player pos: " + array29[0] + ", " + array29[1] + " | Distance: " + num59);
					if (num59 >= 11250L)
					{
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Chua gan NPC, di chuyen den...");
						Class71.smethod_61(characterAccountConfig_0, array30);
						Thread.Sleep(500);
						for (int l = 0; l < 20; l++)
						{
							array29[0] = Class22.smethod_30(num58 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140);
							array29[1] = Class22.smethod_30(num58 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140);
							num59 = Class61.smethod_18(array29, array30);
							if (num59 < 11250L)
							{
								break;
							}
							Class71.smethod_61(characterAccountConfig_0, array30);
							Thread.Sleep(300);
						}
						array29[0] = Class22.smethod_30(num58 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140);
						array29[1] = Class22.smethod_30(num58 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140);
						num59 = Class61.smethod_18(array29, array30);
						if (num59 >= 11250L)
						{
							Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Van chua gan NPC, cho lan sau...");
							return;
						}
					}
					Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Da gan NPC, tim NPC trong memory...");
					uint[] array31 = null;
					int num60 = Class2.smethod_15(characterAccountConfig_0, "HIEUTHUOC|¤ng chñ d\u00adîc ®iÕm|Chñ d\u00adîc ®iÕm", ref array31, 3, bool_0: false);
					if (num60 > 0 && array31 != null)
					{
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Tim thay NPC hieu thuoc (ID: " + num60 + "), mo dialog...");
						if (Class90.smethod_0(characterAccountConfig_0) < 0)
						{
							Class90.smethod_8(characterAccountConfig_0);
							Thread.Sleep(100);
							Class35.smethod_10(characterAccountConfig_0, (uint)num60);
							Thread.Sleep(600);
						}
						if (Class90.smethod_0(characterAccountConfig_0) >= 0)
						{
							Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Dialog da mo, chon menu mua thuoc...");
							string text2 = "Mua|Giao|Trao ®æi|Shop|ua d\u00adîc p";
							int num61 = Class90.smethod_6(characterAccountConfig_0, text2);
							Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Chon menu ket qua: " + num61);
							if (num61 > 0)
							{
								Thread.Sleep(1000);
								try
								{
									int num62 = Class33.smethod_3(characterAccountConfig_0, bool_0: false);
									Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Ket qua mua thuoc: " + num62);
								}
								catch (Exception ex)
								{
									Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Loi khi mua thuoc: " + ex.Message);
									Class71.smethod_2(characterAccountConfig_0, Class71.uint_32, 0, 4);
								}
								Thread.Sleep(1000);
								Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Hoan thanh mua thuoc, chuyen sang state 7");
								dictionary_0[int_] = 7;
							}
							else
							{
								Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Khong tim thay menu mua thuoc, thu lai sau...");
							}
						}
						else
						{
							Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Khong mo duoc dialog, thu lai sau...");
						}
					}
					else
					{
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 6: Khong tim thay NPC hieu thuoc trong memory, thu lai sau...");
					}
					return;
				}
			}
		}
		if (num != 7)
		{
			return;
		}
		if (!dictionary_3.ContainsKey(int_))
		{
			dictionary_3[int_] = 0;
		}
		if (!dictionary_4.ContainsKey(int_))
		{
			dictionary_4[int_] = 0L;
		}
		Class10.smethod_27();
		if (dictionary_4[int_] > 0L)
		{
			long num63 = Class10.smethod_28(dictionary_4[int_]) / 60000L;
			if (num63 >= 60L)
			{
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Da qua 1 tieng, ket thuc chuc nang");
				dictionary_3[int_] = 0;
				dictionary_4[int_] = 0L;
				dictionary_2[int_] = 0L;
				dictionary_0[int_] = 0;
				return;
			}
		}
		if (dictionary_3[int_] >= 4)
		{
			Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Da chay du 4 lan trong 1 tieng, ket thuc chuc nang");
			dictionary_3[int_] = 0;
			dictionary_4[int_] = 0L;
			dictionary_2[int_] = 0L;
			dictionary_0[int_] = 0;
			return;
		}
		DateTime now = DateTime.Now;
		int hour = now.Hour;
		int minute = now.Minute;
		int num64 = characterAccountConfig_0.int_80;
		if (num64 <= 0)
		{
			num64 = 18;
		}
		int num65 = characterAccountConfig_0.int_81;
		if (num65 == 0)
		{
			num65 = 1;
		}
		int num66 = num65;
		if (num66 < 0)
		{
			num66 = 60 + num66;
			num64--;
			if (num64 < 0)
			{
				num64 = 23;
			}
		}
		else if (num66 >= 60)
		{
			num64 += num66 / 60;
			num66 %= 60;
			if (num64 >= 24)
			{
				num64 %= 24;
			}
		}
		Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Thoi gian may tinh hien tai: " + hour + ":" + minute.ToString("00"));
		Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Thoi gian muc tieu: " + num64 + ":" + num66.ToString("00") + " (offset: " + characterAccountConfig_0.int_81 + " phut)");
		if (hour == num64 && minute == num66)
		{
			Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Di chuyen den NPC Quan vien hoi truong...");
			if (num4 != 540)
			{
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Khong o map 540, reset state 0");
				dictionary_0[int_] = 0;
				return;
			}
			uint[] array32 = new uint[2];
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref int_2);
			if (int_2 != 4)
			{
				return;
			}
			uint num67 = BitConverter.ToUInt32(array, 0);
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num67 + Class53.memorySignatureScanConfig_13.uint_0, array, 4, ref int_2);
			uint num68 = BitConverter.ToUInt32(array, 0);
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_14.uint_0, array, 4, ref int_2);
			if (int_2 != 4)
			{
				return;
			}
			uint num69 = BitConverter.ToUInt32(array, 0);
			uint num70 = num69 + num68 * Class53.memorySignatureScanConfig_15.uint_0;
			array32[0] = Class22.smethod_30(num70 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140);
			array32[1] = Class22.smethod_30(num70 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140);
			uint[] array33 = Class42.smethod_11(array32, 540, "Quan viªn héi tr\u00adêng", bool_0: false);
			if (array33 != null && array33[0] != 0 && array33[1] != 0)
			{
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Tim thay toa do NPC Quan vien: " + array33[0] + ", " + array33[1]);
			}
			else
			{
				array33 = new uint[2]
				{
					Class77.uint_2[0],
					Class77.uint_2[1]
				};
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Dung toa do co dinh NPC Quan vien: " + array33[0] + ", " + array33[1]);
			}
			long num71 = Class61.smethod_18(array32, array33);
			Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Player pos: " + array32[0] + ", " + array32[1] + " | Distance: " + num71);
			if (num71 >= 11250L)
			{
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Chua gan NPC, di chuyen den...");
				Class71.smethod_61(characterAccountConfig_0, array33);
				Thread.Sleep(500);
				for (int m = 0; m < 20; m++)
				{
					array32[0] = Class22.smethod_30(num70 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140);
					array32[1] = Class22.smethod_30(num70 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140);
					num71 = Class61.smethod_18(array32, array33);
					if (num71 < 11250L)
					{
						break;
					}
					Class71.smethod_61(characterAccountConfig_0, array33);
					Thread.Sleep(300);
				}
				array32[0] = Class22.smethod_30(num70 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140);
				array32[1] = Class22.smethod_30(num70 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140);
				num71 = Class61.smethod_18(array32, array33);
				if (num71 >= 11250L)
				{
					Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Van chua gan NPC, cho lan sau...");
					return;
				}
			}
			Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Da gan NPC, tim NPC trong memory...");
			uint[] array34 = null;
			int num72 = Class2.smethod_15(characterAccountConfig_0, "Quan viªn héi tr\u00adêng", ref array34, 3, bool_0: false);
			if (num72 > 0 && array34 != null)
			{
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Tim thay NPC Quan vien (ID: " + num72 + "), mo dialog...");
				if (Class90.smethod_0(characterAccountConfig_0) < 0)
				{
					Class90.smethod_8(characterAccountConfig_0);
					Thread.Sleep(100);
					Class35.smethod_10(characterAccountConfig_0, (uint)num72);
					Thread.Sleep(600);
				}
				if (Class90.smethod_0(characterAccountConfig_0) >= 0)
				{
					Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Dialog da mo, click dong 1 lan 1...");
					Class90.smethod_5(characterAccountConfig_0, 0);
					Thread.Sleep(500);
					if (Class90.smethod_0(characterAccountConfig_0) >= 0)
					{
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Click dong 1 lan 2...");
						Class90.smethod_5(characterAccountConfig_0, 0);
						Thread.Sleep(500);
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Hoan thanh click 2 lan dong 1");
						dictionary_3[int_]++;
						if (dictionary_4[int_] == 0L)
						{
							dictionary_4[int_] = Class10.smethod_27();
						}
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Da chay lan " + dictionary_3[int_] + "/4 trong chu ky 1 tieng");
						dictionary_2[int_] = Class10.smethod_27();
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Luu thoi gian ket thuc, se cho 15 phut truoc khi chay lai");
						dictionary_0[int_] = 0;
					}
					else
					{
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Dialog da dong sau lan click 1, hoan thanh");
						dictionary_3[int_]++;
						if (dictionary_4[int_] == 0L)
						{
							dictionary_4[int_] = Class10.smethod_27();
						}
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Da chay lan " + dictionary_3[int_] + "/4 trong chu ky 1 tieng");
						dictionary_2[int_] = Class10.smethod_27();
						Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Luu thoi gian ket thuc, se cho 15 phut truoc khi chay lai");
						dictionary_0[int_] = 0;
					}
				}
				else
				{
					Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Khong mo duoc dialog, thu lai sau...");
				}
			}
			else
			{
				Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Khong tim thay NPC Quan vien trong memory, thu lai sau...");
			}
		}
		else
		{
			Class71.smethod_52(characterAccountConfig_0, "<bclr=red><color=white>[TBTkeoxe]: State 7: Khong phai thoi gian " + num64 + ":" + num66.ToString("00") + ", cho doi...");
		}
	}
}
