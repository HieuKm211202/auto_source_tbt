using System;
using ns0;
using ns10;
using ns22;
using ns53;
using ns63;

namespace ns17;

internal class Class17
{
	public static string[] string_0 = new string[3]
	{
		Class10.smethod_15(Class63.smethod_7("KTCTabName0", 0)),
		Class10.smethod_15(Class63.smethod_7("KTCTabName1", 0)),
		Class10.smethod_15(Class63.smethod_7("KTCTabName2", 0))
	};

	public static TreasureShopItemEntry smethod_0(CharacterAccountConfig characterAccountConfig_0, int int_0)
	{
		int int_1 = 0;
		byte[] array = new byte[4];
		uint num = characterAccountConfig_0.uint_7 + Class53.memorySignatureScanConfig_19.uint_0;
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num + Class53.memorySignatureScanConfig_20.uint_0 - 4, array, 4, ref int_1);
		uint num2 = BitConverter.ToUInt32(array, 0);
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref int_1);
		uint num3 = BitConverter.ToUInt32(array, 0);
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num3 + Class53.memorySignatureScanConfig_18.uint_0, array, 4, ref int_1);
		uint num4 = BitConverter.ToUInt32(array, 0);
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num2 + num4 * 4, array, 4, ref int_1);
		uint num5 = BitConverter.ToUInt32(array, 0);
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num5 + (uint)(int_0 * 4), array, 4, ref int_1);
		uint num6 = BitConverter.ToUInt32(array, 0) * Class53.memorySignatureScanConfig_22.uint_0;
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num + Class53.memorySignatureScanConfig_20.uint_0, array, 4, ref int_1);
		uint num7 = BitConverter.ToUInt32(array, 0) + num6;
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num7 + 12, array, 4, ref int_1);
		int int_2 = BitConverter.ToInt32(array, 0);
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num7 + 36, array, 4, ref int_1);
		uint uint_ = BitConverter.ToUInt32(array, 0);
		array = new byte[64];
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num7 + 48, array, array.Length, ref int_1);
		string text = Class0.smethod_3(array);
		return new TreasureShopItemEntry
		{
			string_0 = text,
			int_0 = int_0,
			int_1 = int_2,
			uint_0 = uint_
		};
	}

	public static TreasureShopItemEntry[] smethod_1(CharacterAccountConfig characterAccountConfig_0)
	{
		TreasureShopItemEntry[] array = null;
		int num = 0;
		int num2 = 0;
		string text = null;
		for (int i = 0; i < 400; i++)
		{
			TreasureShopItemEntry treasureShopItemEntry = smethod_0(characterAccountConfig_0, i);
			if (treasureShopItemEntry.string_0 == string.Empty)
			{
				continue;
			}
			if (!(text == treasureShopItemEntry.string_0))
			{
				num2 = 0;
			}
			else
			{
				num2++;
				if (num2 > 10)
				{
					break;
				}
			}
			text = treasureShopItemEntry.string_0;
			num++;
			Array.Resize(ref array, num);
			array[num - 1] = treasureShopItemEntry;
		}
		return array;
	}
}
