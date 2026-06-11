using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ns0;
using ns22;
using ns53;
using ns71;
using ns83;
using ns90;

namespace ns78;

internal class Class78
{
	public static string[] smethod_0(CharacterAccountConfig characterAccountConfig_0, bool bool_0 = false)
	{
		string[] array = new string[3];
		bool flag = Class90.ModalDialogTextBox.IsDialogOpen(characterAccountConfig_0);
		int dialogCount = Class90.ModalDialogTextBox.GetDialogCount(characterAccountConfig_0);
		string text = "";
		if (flag || dialogCount > 0)
		{
			text = Class90.ModalDialogTextBox.GetDialogText(characterAccountConfig_0);
			Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Modal Dialog Text = " + (string.IsNullOrEmpty(text) ? "(empty)" : text.Substring(0, Math.Min(300, text.Length))));
		}
		bool flag2 = false;
		int num = -1;
		if (!string.IsNullOrEmpty(text) && text.IndexOf("Phần thưởng nhiệm vụ", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			flag2 = true;
			num = 2;
		}
		else if (flag || dialogCount > 0)
		{
			flag2 = true;
			num = 2;
		}
		if (!flag2)
		{
			int num2 = Class90.smethod_0(characterAccountConfig_0);
			if (num2 >= 0)
			{
				string text2 = "";
				text2 = num2 switch
				{
					0 => Class90.DialogTypeA.GetDialogText(characterAccountConfig_0, 512), 
					1 => Class90.DialogTypeB.GetDialogText(characterAccountConfig_0), 
					_ => Class90.smethod_2(characterAccountConfig_0, num2), 
				};
				if (!string.IsNullOrEmpty(text2))
				{
					int num3 = 500;
					if (text2.Length <= 500)
					{
						Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Dialog Text = " + text2);
					}
					else
					{
						for (int i = 0; i < text2.Length; i += num3)
						{
							int length = Math.Min(num3, text2.Length - i);
							text2.Substring(i, length);
						}
					}
				}
				if (!string.IsNullOrEmpty(text2) && text2.IndexOf("Phần thưởng nhiệm vụ", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Tim thay dialog reward trong Dialog Type " + num2);
					flag2 = true;
					num = num2;
				}
			}
		}
		if (!flag2)
		{
			return array;
		}
		Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Tim thay dialog reward! Type = " + num);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("=== DEBUG PHAN THUONG ===");
		stringBuilder.AppendLine("Thoi gian: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		stringBuilder.AppendLine("Dialog Type: " + num);
		stringBuilder.AppendLine();
		HashSet<uint> hashSet = new HashSet<uint>();
		Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Dang doc danh sach item tu inventory de filter...");
		stringBuilder.AppendLine("=== INVENTORY ITEMS ===");
		int int_ = 0;
		byte[] array2 = new byte[4];
		byte[] array3 = new byte[1];
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_11.uint_0, array2, 4, ref int_);
		uint num4 = BitConverter.ToUInt32(array2, 0) + Class53.memorySignatureScanConfig_97.uint_0;
		Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_105.uint_0, array2, 4, ref int_);
		uint num5 = BitConverter.ToUInt32(array2, 0);
		int num6 = Class83.smethod_4(characterAccountConfig_0);
		int num7 = 0;
		for (uint num8 = 1u; num8 < Class53.int_1; num8++)
		{
			if (num6 <= num7)
			{
				break;
			}
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num4 + (num8 * 5 + Class53.memorySignatureScanConfig_99.uint_0) * 4, array2, 4, ref int_);
			uint num9 = BitConverter.ToUInt32(array2, 0);
			if (num9 == 0)
			{
				continue;
			}
			uint num10 = num5 + num9 * Class53.memorySignatureScanConfig_106.uint_0;
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num10 + Class53.memorySignatureScanConfig_106.uint_0 - 4, array2, 4, ref int_);
			if (BitConverter.ToInt32(array2, 0) == 0)
			{
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num10 + Class53.memorySignatureScanConfig_107.uint_0, array3, 1, ref int_);
				if (array3[0] != 0)
				{
					num7++;
					hashSet.Add(num9);
					string text3 = Class83.smethod_8(characterAccountConfig_0, num9);
					stringBuilder.AppendLine("Inventory Item ID: " + num9 + ", Name: " + (string.IsNullOrEmpty(text3) ? "(unknown)" : text3));
				}
			}
		}
		Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Tim thay " + hashSet.Count + " item trong inventory, se filter ra khi doc reward");
		stringBuilder.AppendLine("Tong so item trong inventory: " + hashSet.Count);
		stringBuilder.AppendLine();
		Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Dang doc item IDs tu menu entry structures...");
		stringBuilder.AppendLine("=== DOC ITEM IDs TU MENU ENTRIES ===");
		int num11 = 0;
		if (num == 2)
		{
			num11 = Class90.smethod_1(characterAccountConfig_0, 0);
			if (num11 <= 0)
			{
				num11 = Class90.smethod_1(characterAccountConfig_0, 1);
			}
		}
		else
		{
			num11 = Class90.smethod_1(characterAccountConfig_0, num);
		}
		Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Menu Entry Count = " + num11);
		stringBuilder.AppendLine("Menu Entry Count: " + num11);
		if (num11 > 0 && num11 <= 10)
		{
			for (int j = 0; j < num11; j++)
			{
				uint uint_ = Class53.memorySignatureScanConfig_147.uint_0;
				uint uint_2 = Class53.memorySignatureScanConfig_148.uint_0;
				int num12 = num;
				if (num == 2)
				{
					num12 = 0;
				}
				if (num12 > 0)
				{
					uint_ = Class53.memorySignatureScanConfig_149.uint_0;
					uint_2 = Class53.memorySignatureScanConfig_150.uint_0;
				}
				if (characterAccountConfig_0.uint_7 == 0 || uint_ == 0 || uint_2 == 0 || Class53.memorySignatureScanConfig_146.uint_0 == 0)
				{
					continue;
				}
				int int_2 = 0;
				byte[] array4 = new byte[4];
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, characterAccountConfig_0.uint_7 + uint_, array4, 4, ref int_2);
				uint num13 = BitConverter.ToUInt32(array4, 0);
				if (num13 == 0)
				{
					continue;
				}
				uint uint_3 = num13 + uint_2 + (Class53.memorySignatureScanConfig_146.uint_0 - 4);
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, uint_3, array4, 4, ref int_2);
				uint num14 = BitConverter.ToUInt32(array4, 0);
				uint uint_4 = num14 + (uint)(j * 4);
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, uint_4, array4, 4, ref int_2);
				uint num15 = BitConverter.ToUInt32(array4, 0);
				if (num15 == 0)
				{
					continue;
				}
				stringBuilder.AppendLine($"Menu Entry {j}: BaseAddress=0x{num15:X8}");
				string text4 = Class90.smethod_3(characterAccountConfig_0, j, num12, 128);
				stringBuilder.AppendLine(string.Format("  -> Menu Entry {0} Text: {1}", j, string.IsNullOrEmpty(text4) ? "(empty)" : text4));
				for (int k = 0; k <= 200; k += 4)
				{
					uint uint_5 = num15 + (uint)k;
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, uint_5, array4, 4, ref int_2);
					uint num16 = BitConverter.ToUInt32(array4, 0);
					if (num16 == 0 || num16 >= 50000 || num16 == uint.MaxValue || num16 == 4294967294u)
					{
						continue;
					}
					bool flag3 = hashSet.Contains(num16);
					string text5 = Class83.smethod_8(characterAccountConfig_0, num16);
					bool flag4 = !string.IsNullOrEmpty(text5) && text5.Length >= 2 && text5.Length <= 100;
					stringBuilder.AppendLine(string.Format("  -> Menu Entry {0}, Offset +{1}: ItemID={2}, Name={3}, InInventory={4}, Valid={5}", j, k, num16, string.IsNullOrEmpty(text5) ? "(unknown)" : text5, flag3, flag4));
					if (!(!flag3 && flag4))
					{
						continue;
					}
					Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Tim thay REWARD item tu Menu Entry " + j + " (offset +" + k + "): ID=" + num16 + ", Name=" + text5);
					for (int l = 0; l < array.Length; l++)
					{
						if (!string.IsNullOrEmpty(array[l]))
						{
							if (array[l] == text5)
							{
								break;
							}
							continue;
						}
						array[l] = text5;
						break;
					}
				}
			}
		}
		stringBuilder.AppendLine();
		Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Thu doc item IDs tu itemInfoBaseAddress (cach doc shop)...");
		stringBuilder.AppendLine("=== DOC ITEM IDs TU itemInfoBaseAddress (CACH DOC SHOP) ===");
		try
		{
			uint num17 = characterAccountConfig_0.uint_7 + Class53.memorySignatureScanConfig_19.uint_0;
			Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: itemInfoBaseAddress = 0x" + num17.ToString("X"));
			stringBuilder.AppendLine("itemInfoBaseAddress: 0x" + num17.ToString("X"));
			int int_3 = 0;
			byte[] array5 = new byte[4];
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num17 + Class53.memorySignatureScanConfig_20.uint_0 - 4, array5, 4, ref int_3);
			uint num18 = BitConverter.ToUInt32(array5, 0);
			stringBuilder.AppendLine("itemInfoKey: 0x" + num18.ToString("X"));
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_11.uint_0, array5, 4, ref int_3);
			uint num19 = BitConverter.ToUInt32(array5, 0);
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num19 + Class53.memorySignatureScanConfig_18.uint_0, array5, 4, ref int_3);
			uint num20 = BitConverter.ToUInt32(array5, 0);
			stringBuilder.AppendLine("shopSize: " + num20);
			if (num20 == uint.MaxValue || num20 > 10000)
			{
				Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: shopSize khong hop le (" + num20 + "), thu cach khac...");
				stringBuilder.AppendLine("shopSize khong hop le, bo qua cach doc nay");
				num20 = 0u;
			}
			uint num21 = 0u;
			if (num20 != 0 && num20 <= 10000)
			{
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num18 + num20 * 4, array5, 4, ref int_3);
				num21 = BitConverter.ToUInt32(array5, 0);
				stringBuilder.AppendLine("itemInfoArrayAddress: 0x" + num21.ToString("X"));
			}
			if (num20 == uint.MaxValue || num20 > 10000)
			{
				Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: shopSize khong hop le, thu doc tu nhieu vi tri khac...");
				stringBuilder.AppendLine("shopSize khong hop le, thu doc tu nhieu vi tri khac");
				for (int m = 0; m <= 100; m += 4)
				{
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num18 + (uint)m, array5, 4, ref int_3);
					uint num22 = BitConverter.ToUInt32(array5, 0);
					if (num22 == 0 || num22 == uint.MaxValue || num22 <= 268435456 || num22 >= int.MaxValue)
					{
						continue;
					}
					stringBuilder.AppendLine("Thu doc tu itemInfoKey+offset " + m + ": testArrayAddress=0x" + num22.ToString("X"));
					for (int n = 0; n < 10; n++)
					{
						Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num22 + (uint)(n * 4), array5, 4, ref int_3);
						uint num23 = BitConverter.ToUInt32(array5, 0);
						if (num23 == 0 || num23 == uint.MaxValue)
						{
							continue;
						}
						num23 *= Class53.memorySignatureScanConfig_22.uint_0;
						Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num17 + Class53.memorySignatureScanConfig_20.uint_0, array5, 4, ref int_3);
						uint num24 = BitConverter.ToUInt32(array5, 0) + num23;
						Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num24 + 36, array5, 4, ref int_3);
						uint num25 = BitConverter.ToUInt32(array5, 0);
						byte[] byte_ = new byte[64];
						Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num24 + 48, byte_, 64, ref int_3);
						string text6 = Class0.smethod_3(byte_);
						if (num25 == 0 || num25 >= 50000 || string.IsNullOrEmpty(text6) || text6.Length < 2)
						{
							continue;
						}
						bool flag5 = hashSet.Contains(num25);
						bool flag6 = text6.Length >= 2 && text6.Length <= 100;
						if (!(!flag5 && flag6))
						{
							continue;
						}
						stringBuilder.AppendLine($"  -> Tim thay item tu itemInfoKey+{m}, index {n}: ItemID={num25}, Name={text6}");
						for (int num26 = 0; num26 < array.Length; num26++)
						{
							if (!string.IsNullOrEmpty(array[num26]))
							{
								if (array[num26] == text6)
								{
									break;
								}
								continue;
							}
							array[num26] = text6;
							Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Tim thay REWARD item tu itemInfoKey+offset " + m + ", index " + n + ": ID=" + num25 + ", Name=" + text6);
							break;
						}
					}
				}
			}
			if (num21 != 0 && num21 != uint.MaxValue)
			{
				int num27 = (int)Math.Min(num20, 500u);
				Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Doc tu 0 den " + num27 + " items...");
				stringBuilder.AppendLine("Doc tu 0 den " + num27 + " items");
				for (int num28 = 0; num28 < num27; num28++)
				{
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num21 + (uint)(num28 * 4), array5, 4, ref int_3);
					uint num29 = BitConverter.ToUInt32(array5, 0);
					if (num29 == 0)
					{
						continue;
					}
					num29 *= Class53.memorySignatureScanConfig_22.uint_0;
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num17 + Class53.memorySignatureScanConfig_20.uint_0, array5, 4, ref int_3);
					uint num30 = BitConverter.ToUInt32(array5, 0) + num29;
					uint num31 = 0u;
					int[] array6 = new int[51]
					{
						0, 4, 8, 12, 16, 20, 24, 28, 32, 36,
						40, 44, 48, 52, 56, 60, 64, 68, 72, 76,
						80, 84, 88, 92, 96, 100, 104, 108, 112, 116,
						120, 124, 128, 132, 136, 140, 144, 148, 152, 156,
						160, 164, 168, 172, 176, 180, 184, 188, 192, 196,
						200
					};
					uint[] array7 = new uint[array6.Length];
					for (int num32 = 0; num32 < array6.Length; num32++)
					{
						Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num30 + (uint)array6[num32], array5, 4, ref int_3);
						array7[num32] = BitConverter.ToUInt32(array5, 0);
						if (array6[num32] == 36)
						{
							num31 = array7[num32];
						}
						else if (num31 == 0 && array7[num32] != 0 && array7[num32] < 50000 && array7[num32] != uint.MaxValue && array7[num32] != 4294967294u)
						{
							num31 = array7[num32];
						}
					}
					byte[] byte_2 = new byte[64];
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num30 + 48, byte_2, 64, ref int_3);
					string text7 = Class0.smethod_3(byte_2);
					if (num31 != 0 || (!string.IsNullOrEmpty(text7) && text7.Length >= 2))
					{
						string text8 = $"Reward Item Index {num28}: itemInfoTextAddress=0x{num30:X8}, ";
						for (int num33 = 0; num33 < array6.Length; num33++)
						{
							if (array7[num33] != 0 && array7[num33] < 50000)
							{
								text8 += $"ItemID(+{array6[num33]})={array7[num33]}, ";
							}
						}
						text8 = text8 + "Name=" + (string.IsNullOrEmpty(text7) ? "(empty)" : text7);
						stringBuilder.AppendLine(text8);
					}
					if (num31 == 0 || num31 >= 50000 || num31 == uint.MaxValue || num31 == 4294967294u)
					{
						continue;
					}
					bool flag7 = hashSet.Contains(num31);
					bool flag8 = !string.IsNullOrEmpty(text7) && text7.Length >= 2 && text7.Length <= 100;
					if (!(!flag7 && flag8))
					{
						continue;
					}
					Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Tim thay REWARD item tu itemInfoBaseAddress (index " + num28 + "): ID=" + num31 + ", Name=" + text7);
					bool flag9 = false;
					for (int num34 = 0; num34 < array.Length; num34++)
					{
						if (array[num34] == text7)
						{
							flag9 = true;
							break;
						}
					}
					if (flag9)
					{
						continue;
					}
					for (int num35 = 0; num35 < array.Length; num35++)
					{
						if (string.IsNullOrEmpty(array[num35]))
						{
							array[num35] = text7;
							break;
						}
					}
				}
			}
			else
			{
				Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: itemInfoArrayAddress khong hop le, bo qua cach doc nay");
				stringBuilder.AppendLine("itemInfoArrayAddress khong hop le, bo qua");
			}
		}
		catch (Exception ex)
		{
			Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Loi khi doc tu itemInfoBaseAddress: " + ex.Message);
			stringBuilder.AppendLine("Loi khi doc tu itemInfoBaseAddress: " + ex.Message);
		}
		stringBuilder.AppendLine();
		string text9 = "";
		switch (num)
		{
		case 2:
			text9 = text;
			break;
		case 0:
		case 1:
			text9 = Class90.smethod_2(characterAccountConfig_0, num);
			if (!string.IsNullOrEmpty(text9))
			{
				break;
			}
			switch (num)
			{
			case 0:
			{
				uint num36 = Class22.smethod_30(characterAccountConfig_0.uint_7 + Class53.memorySignatureScanConfig_147.uint_0, characterAccountConfig_0.int_140);
				if (num36 != 0)
				{
					uint num37 = num36 + Class53.memorySignatureScanConfig_148.uint_0 + Class53.memorySignatureScanConfig_146.uint_0;
					uint num38 = num37 + 2712;
					text9 = Class22.smethod_29(num38 + 4, characterAccountConfig_0.int_140, 512);
				}
				break;
			}
			case 1:
				text9 = Class90.DialogTypeB.GetDialogText(characterAccountConfig_0);
				break;
			}
			break;
		}
		Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Full Dialog Text Length = " + ((text9 != null) ? text9.Length.ToString() : "0"));
		if (text9 != null && text9.Length > 100)
		{
			Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Full Dialog Text (first 300 chars) = " + text9.Substring(0, Math.Min(300, text9.Length)));
		}
		switch (num)
		{
		case 2:
		{
			uint num51 = Class22.smethod_30(characterAccountConfig_0.uint_7 + Class53.memorySignatureScanConfig_153.uint_0 + Class53.memorySignatureScanConfig_156.uint_0, characterAccountConfig_0.int_140);
			Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Modal dialogBaseAddress = 0x" + num51.ToString("X"));
			uint num52 = 0u;
			if (num51 != 0)
			{
				num52 = Class22.smethod_30(num51 + Class53.memorySignatureScanConfig_157.uint_0, characterAccountConfig_0.int_140);
				Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Modal dialogTextAddress = 0x" + num52.ToString("X"));
			}
			if (num51 != 0)
			{
				Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Quet memory tu dialogBaseAddress (0-200000)...");
				stringBuilder.AppendLine("=== SCAN dialogBaseAddress (0x" + num51.ToString("X") + ") ===");
				for (int num53 = 0; num53 <= 200000; num53 += 4)
				{
					uint num54 = num51 + (uint)num53;
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num54, array2, 4, ref int_);
					uint num55 = BitConverter.ToUInt32(array2, 0);
					if (num55 == 0 || num55 >= 50000 || num55 == uint.MaxValue || num55 == 4294967294u)
					{
						continue;
					}
					string text15 = Class83.smethod_8(characterAccountConfig_0, num55);
					bool flag13 = hashSet.Contains(num55);
					bool flag14 = !string.IsNullOrEmpty(text15) && text15.Length >= 2 && text15.Length <= 100;
					stringBuilder.AppendLine(string.Format("Offset {0,6}: Address=0x{1:X8}, Value={2,6}, Name={3}, InInventory={4}, Valid={5}", num53, num54, num55, string.IsNullOrEmpty(text15) ? "(unknown)" : text15, flag13, flag14));
					if (!(!flag13 && flag14))
					{
						continue;
					}
					Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Tim thay REWARD item tai dialogBaseAddress+offset " + num53 + ": ID=" + num55 + ", Name=" + text15);
					for (int num56 = -500; num56 <= 500; num56 += 4)
					{
						uint num57 = num54 + (uint)num56;
						if (num57 < num51)
						{
							continue;
						}
						byte[] array11 = new byte[256];
						Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num57, array11, 256, ref int_);
						string[] array12 = new string[5]
						{
							Class0.smethod_3(array11),
							Encoding.UTF8.GetString(array11).TrimEnd(default(char)),
							Encoding.Unicode.GetString(array11).TrimEnd(default(char)),
							Encoding.Default.GetString(array11).TrimEnd(default(char)),
							Class0.smethod_1(Class0.smethod_3(array11), 1)
						};
						string[] array13 = array12;
						foreach (string text16 in array13)
						{
							if (string.IsNullOrEmpty(text16) || text16.Length < 3 || text16.Length > 200)
							{
								continue;
							}
							string text17 = text16.Trim('\0', ' ', '\t', '\n', '\r');
							if (text17.Length < 3)
							{
								continue;
							}
							bool flag15 = false;
							string text18 = text17;
							foreach (char c2 in text18)
							{
								if (char.IsLetterOrDigit(c2) || char.IsPunctuation(c2) || char.IsSymbol(c2) || c2 > '\u007f')
								{
									flag15 = true;
									break;
								}
							}
							if (!flag15)
							{
								continue;
							}
							stringBuilder.AppendLine($"  -> Text nearby offset {num56}: Address=0x{num57:X8}, Text={text17.Substring(0, Math.Min(150, text17.Length))}");
							if (!text16.Contains("Nhận được") && !text16.Contains("NhËn ®\u00adîc") && !text16.Contains("nhan duoc"))
							{
								continue;
							}
							int num60 = -1;
							if (text16.Contains("Nhận được"))
							{
								num60 = text16.IndexOf("Nhận được");
							}
							else if (text16.Contains("NhËn ®\u00adîc"))
							{
								num60 = text16.IndexOf("NhËn ®\u00adîc");
							}
							else if (text16.Contains("nhan duoc"))
							{
								num60 = text16.IndexOf("nhan duoc");
							}
							if (num60 >= 0)
							{
								string text19 = text16.Substring(num60 + 9).Trim();
								text19 = text19.TrimEnd('\0', ' ', '.', '!', '?', '\n', '\r');
								int num61 = text19.IndexOfAny(new char[8] { '\n', '\r', '.', '!', '?', '(', '[', '{' });
								if (num61 > 0)
								{
									text19 = text19.Substring(0, num61).Trim();
								}
								if (text19.Contains("điểm kinh nghiệm") || text19.Contains("diem kinh nghiem") || text19.Contains("EXP"))
								{
									text19 = "EXP";
								}
								if (text19.Length >= 2 && text19.Length <= 100)
								{
									text15 = text19;
									Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Tim thay reward text: " + text15);
									break;
								}
							}
						}
					}
					for (int num62 = 0; num62 < array.Length; num62++)
					{
						if (!string.IsNullOrEmpty(array[num62]))
						{
							if (array[num62] == text15)
							{
								break;
							}
							continue;
						}
						array[num62] = text15;
						break;
					}
				}
				Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Thu doc text truc tiep tu memory...");
				stringBuilder.AppendLine();
				stringBuilder.AppendLine("=== SCAN TEXT từ dialogBaseAddress ===");
				for (int num63 = 0; num63 <= 200000; num63 += 4)
				{
					uint num64 = num51 + (uint)num63;
					byte[] byte_3 = new byte[256];
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num64, byte_3, 256, ref int_);
					string text20 = Class0.smethod_3(byte_3);
					if (string.IsNullOrEmpty(text20) || text20.Length < 5 || text20.Length > 200 || (!text20.Contains("Nhận được") && !text20.Contains("Tâm Tâm") && !text20.Contains("ánh phù") && !text20.Contains("điểm kinh nghiệm") && !text20.Contains("EXP") && (!text20.Contains("phù") || text20.Length >= 50)))
					{
						continue;
					}
					stringBuilder.AppendLine($"Offset {num63,6}: Address=0x{num64:X8}, Text={text20.Substring(0, Math.Min(150, text20.Length))}");
					if (!text20.Contains("Nhận được"))
					{
						continue;
					}
					string text21 = text20;
					int num65 = text20.IndexOf("Nhận được");
					if (num65 < 0)
					{
						continue;
					}
					text21 = text20.Substring(num65 + "Nhận được".Length).Trim();
					text21 = text21.TrimEnd('\0', ' ', '.', '!', '?');
					if (text21.Contains("điểm kinh nghiệm"))
					{
						text21 = "EXP";
					}
					else if (text21.Contains("Tâm Tâm"))
					{
						int num66 = text21.IndexOf('\0');
						if (num66 > 0)
						{
							text21 = text21.Substring(0, num66);
						}
					}
					if (text21.Length < 2 || text21.Length > 100)
					{
						continue;
					}
					Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Tim thay REWARD text tai offset " + num63 + ": " + text21);
					for (int num67 = 0; num67 < array.Length; num67++)
					{
						if (!string.IsNullOrEmpty(array[num67]))
						{
							if (array[num67] == text21)
							{
								break;
							}
							continue;
						}
						array[num67] = text21;
						break;
					}
				}
			}
			if (num52 == 0)
			{
				break;
			}
			Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Quet memory tu dialogTextAddress (0-200000)...");
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("=== SCAN dialogTextAddress (0x" + num52.ToString("X") + ") ===");
			for (int num68 = 0; num68 <= 200000; num68 += 4)
			{
				uint num69 = num52 + (uint)num68;
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num69, array2, 4, ref int_);
				uint num70 = BitConverter.ToUInt32(array2, 0);
				if (num70 == 0 || num70 >= 50000 || num70 == uint.MaxValue || num70 == 4294967294u)
				{
					continue;
				}
				string text22 = Class83.smethod_8(characterAccountConfig_0, num70);
				bool flag16 = hashSet.Contains(num70);
				bool flag17 = !string.IsNullOrEmpty(text22) && text22.Length >= 2 && text22.Length <= 100;
				stringBuilder.AppendLine(string.Format("Offset {0,6}: Address=0x{1:X8}, Value={2,6}, Name={3}, InInventory={4}, Valid={5}", num68, num69, num70, string.IsNullOrEmpty(text22) ? "(unknown)" : text22, flag16, flag17));
				if (!(!flag16 && flag17))
				{
					continue;
				}
				Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Tim thay REWARD item tai dialogTextAddress+offset " + num68 + ": ID=" + num70 + ", Name=" + text22);
				for (int num71 = -500; num71 <= 500; num71 += 4)
				{
					uint num72 = num69 + (uint)num71;
					if (num72 < num52)
					{
						continue;
					}
					byte[] array14 = new byte[256];
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num72, array14, 256, ref int_);
					string[] array15 = new string[5]
					{
						Class0.smethod_3(array14),
						Encoding.UTF8.GetString(array14).TrimEnd(default(char)),
						Encoding.Unicode.GetString(array14).TrimEnd(default(char)),
						Encoding.Default.GetString(array14).TrimEnd(default(char)),
						Class0.smethod_1(Class0.smethod_3(array14), 1)
					};
					string[] array16 = array15;
					foreach (string text23 in array16)
					{
						if (string.IsNullOrEmpty(text23) || text23.Length < 3 || text23.Length > 200)
						{
							continue;
						}
						string text24 = text23.Trim('\0', ' ', '\t', '\n', '\r');
						if (text24.Length < 3)
						{
							continue;
						}
						bool flag18 = false;
						string text25 = text24;
						foreach (char c3 in text25)
						{
							if (char.IsLetterOrDigit(c3) || char.IsPunctuation(c3) || char.IsSymbol(c3) || c3 > '\u007f')
							{
								flag18 = true;
								break;
							}
						}
						if (!flag18)
						{
							continue;
						}
						stringBuilder.AppendLine($"  -> Text nearby offset {num71}: Address=0x{num72:X8}, Text={text24.Substring(0, Math.Min(150, text24.Length))}");
						if (!text23.Contains("Nhận được") && !text23.Contains("NhËn ®\u00adîc") && !text23.Contains("nhan duoc"))
						{
							continue;
						}
						int num75 = -1;
						if (text23.Contains("Nhận được"))
						{
							num75 = text23.IndexOf("Nhận được");
						}
						else if (text23.Contains("NhËn ®\u00adîc"))
						{
							num75 = text23.IndexOf("NhËn ®\u00adîc");
						}
						else if (text23.Contains("nhan duoc"))
						{
							num75 = text23.IndexOf("nhan duoc");
						}
						if (num75 >= 0)
						{
							string text26 = text23.Substring(num75 + 9).Trim();
							text26 = text26.TrimEnd('\0', ' ', '.', '!', '?', '\n', '\r');
							int num76 = text26.IndexOfAny(new char[8] { '\n', '\r', '.', '!', '?', '(', '[', '{' });
							if (num76 > 0)
							{
								text26 = text26.Substring(0, num76).Trim();
							}
							if (text26.Contains("điểm kinh nghiệm") || text26.Contains("diem kinh nghiem") || text26.Contains("EXP"))
							{
								text26 = "EXP";
							}
							if (text26.Length >= 2 && text26.Length <= 100)
							{
								text22 = text26;
								Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Tim thay reward text: " + text22);
								break;
							}
						}
					}
				}
				for (int num77 = 0; num77 < array.Length; num77++)
				{
					if (!string.IsNullOrEmpty(array[num77]))
					{
						if (array[num77] == text22)
						{
							break;
						}
						continue;
					}
					array[num77] = text22;
					break;
				}
			}
			break;
		}
		case 0:
		{
			uint num78 = Class22.smethod_30(characterAccountConfig_0.uint_7 + Class53.memorySignatureScanConfig_147.uint_0, characterAccountConfig_0.int_140);
			if (num78 == 0)
			{
				break;
			}
			uint num79 = num78 + Class53.memorySignatureScanConfig_148.uint_0 + Class53.memorySignatureScanConfig_146.uint_0;
			Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: menuDataAddress = 0x" + num79.ToString("X"));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("=== SCAN menuDataAddress (0x" + num79.ToString("X") + ") ===");
			for (int num80 = 0; num80 <= 200000; num80 += 4)
			{
				uint num81 = num79 + (uint)num80;
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num81, array2, 4, ref int_);
				uint num82 = BitConverter.ToUInt32(array2, 0);
				if (num82 == 0 || num82 >= 50000 || num82 == uint.MaxValue || num82 == 4294967294u)
				{
					continue;
				}
				string text27 = Class83.smethod_8(characterAccountConfig_0, num82);
				bool flag19 = hashSet.Contains(num82);
				bool flag20 = !string.IsNullOrEmpty(text27) && text27.Length >= 2 && text27.Length <= 100;
				stringBuilder.AppendLine(string.Format("Offset {0,6}: Address=0x{1:X8}, Value={2,6}, Name={3}, InInventory={4}, Valid={5}", num80, num81, num82, string.IsNullOrEmpty(text27) ? "(unknown)" : text27, flag19, flag20));
				if (!(!flag19 && flag20))
				{
					continue;
				}
				Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Tim thay REWARD item tai offset " + num80 + ": ID=" + num82 + ", Name=" + text27);
				for (int num83 = -500; num83 <= 500; num83 += 4)
				{
					uint num84 = num81 + (uint)num83;
					if (num84 < num79)
					{
						continue;
					}
					byte[] array17 = new byte[256];
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num84, array17, 256, ref int_);
					string[] array18 = new string[5]
					{
						Class0.smethod_3(array17),
						Encoding.UTF8.GetString(array17).TrimEnd(default(char)),
						Encoding.Unicode.GetString(array17).TrimEnd(default(char)),
						Encoding.Default.GetString(array17).TrimEnd(default(char)),
						Class0.smethod_1(Class0.smethod_3(array17), 1)
					};
					string[] array19 = array18;
					foreach (string text28 in array19)
					{
						if (string.IsNullOrEmpty(text28) || text28.Length < 3 || text28.Length > 200)
						{
							continue;
						}
						string text29 = text28.Trim('\0', ' ', '\t', '\n', '\r');
						if (text29.Length < 3)
						{
							continue;
						}
						bool flag21 = false;
						string text30 = text29;
						foreach (char c4 in text30)
						{
							if (char.IsLetterOrDigit(c4) || char.IsPunctuation(c4) || char.IsSymbol(c4) || c4 > '\u007f')
							{
								flag21 = true;
								break;
							}
						}
						if (!flag21)
						{
							continue;
						}
						stringBuilder.AppendLine($"  -> Text nearby offset {num83}: Address=0x{num84:X8}, Text={text29.Substring(0, Math.Min(150, text29.Length))}");
						if (!text28.Contains("Nhận được") && !text28.Contains("NhËn ®\u00adîc") && !text28.Contains("nhan duoc"))
						{
							continue;
						}
						int num87 = -1;
						if (text28.Contains("Nhận được"))
						{
							num87 = text28.IndexOf("Nhận được");
						}
						else if (text28.Contains("NhËn ®\u00adîc"))
						{
							num87 = text28.IndexOf("NhËn ®\u00adîc");
						}
						else if (text28.Contains("nhan duoc"))
						{
							num87 = text28.IndexOf("nhan duoc");
						}
						if (num87 >= 0)
						{
							string text31 = text28.Substring(num87 + 9).Trim();
							text31 = text31.TrimEnd('\0', ' ', '.', '!', '?', '\n', '\r');
							int num88 = text31.IndexOfAny(new char[8] { '\n', '\r', '.', '!', '?', '(', '[', '{' });
							if (num88 > 0)
							{
								text31 = text31.Substring(0, num88).Trim();
							}
							if (text31.Contains("điểm kinh nghiệm") || text31.Contains("diem kinh nghiem") || text31.Contains("EXP"))
							{
								text31 = "EXP";
							}
							if (text31.Length >= 2 && text31.Length <= 100)
							{
								text27 = text31;
								Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Tim thay reward text: " + text27);
								break;
							}
						}
					}
				}
				for (int num89 = 0; num89 < array.Length; num89++)
				{
					if (!string.IsNullOrEmpty(array[num89]))
					{
						if (array[num89] == text27)
						{
							break;
						}
						continue;
					}
					array[num89] = text27;
					break;
				}
			}
			break;
		}
		case 1:
		{
			uint num39 = Class22.smethod_30(characterAccountConfig_0.uint_7 + Class53.memorySignatureScanConfig_149.uint_0, characterAccountConfig_0.int_140);
			if (num39 == 0)
			{
				break;
			}
			uint num40 = Class22.smethod_30(num39 + Class53.memorySignatureScanConfig_156.uint_0, characterAccountConfig_0.int_140);
			if (num40 == 0)
			{
				break;
			}
			Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: dialogTextAddress1 = 0x" + num40.ToString("X"));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("=== SCAN dialogTextAddress1 (0x" + num40.ToString("X") + ") ===");
			for (int num41 = 0; num41 <= 200000; num41 += 4)
			{
				uint num42 = num40 + (uint)num41;
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num42, array2, 4, ref int_);
				uint num43 = BitConverter.ToUInt32(array2, 0);
				if (num43 == 0 || num43 >= 50000 || num43 == uint.MaxValue || num43 == 4294967294u)
				{
					continue;
				}
				string text10 = Class83.smethod_8(characterAccountConfig_0, num43);
				bool flag10 = hashSet.Contains(num43);
				bool flag11 = !string.IsNullOrEmpty(text10) && text10.Length >= 2 && text10.Length <= 100 && !text10.Contains("ÿ") && !text10.Contains("Ð") && !text10.Contains("con ng") && !text10.Contains("NhËn ®\u00adîc");
				stringBuilder.AppendLine(string.Format("Offset {0,6}: Address=0x{1:X8}, Value={2,6}, Name={3}, InInventory={4}, Valid={5}", num41, num42, num43, string.IsNullOrEmpty(text10) ? "(unknown)" : text10, flag10, flag11));
				if (!(!flag10 && flag11))
				{
					continue;
				}
				Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Tim thay REWARD item tai offset " + num41 + ": ID=" + num43 + ", Name=" + text10);
				for (int num44 = -500; num44 <= 500; num44 += 4)
				{
					uint num45 = num42 + (uint)num44;
					if (num45 < num40)
					{
						continue;
					}
					byte[] array8 = new byte[256];
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num45, array8, 256, ref int_);
					string[] array9 = new string[5]
					{
						Class0.smethod_3(array8),
						Encoding.UTF8.GetString(array8).TrimEnd(default(char)),
						Encoding.Unicode.GetString(array8).TrimEnd(default(char)),
						Encoding.Default.GetString(array8).TrimEnd(default(char)),
						Class0.smethod_1(Class0.smethod_3(array8), 1)
					};
					string[] array10 = array9;
					foreach (string text11 in array10)
					{
						if (string.IsNullOrEmpty(text11) || text11.Length < 3 || text11.Length > 200)
						{
							continue;
						}
						string text12 = text11.Trim('\0', ' ', '\t', '\n', '\r');
						if (text12.Length < 3)
						{
							continue;
						}
						bool flag12 = false;
						string text13 = text12;
						foreach (char c in text13)
						{
							if (char.IsLetterOrDigit(c) || char.IsPunctuation(c) || char.IsSymbol(c) || c > '\u007f')
							{
								flag12 = true;
								break;
							}
						}
						if (!flag12)
						{
							continue;
						}
						stringBuilder.AppendLine($"  -> Text nearby offset {num44}: Address=0x{num45:X8}, Text={text12.Substring(0, Math.Min(150, text12.Length))}");
						if (!text11.Contains("Nhận được") && !text11.Contains("NhËn ®\u00adîc") && !text11.Contains("nhan duoc"))
						{
							continue;
						}
						int num48 = -1;
						if (text11.Contains("Nhận được"))
						{
							num48 = text11.IndexOf("Nhận được");
						}
						else if (text11.Contains("NhËn ®\u00adîc"))
						{
							num48 = text11.IndexOf("NhËn ®\u00adîc");
						}
						else if (text11.Contains("nhan duoc"))
						{
							num48 = text11.IndexOf("nhan duoc");
						}
						if (num48 >= 0)
						{
							string text14 = text11.Substring(num48 + 9).Trim();
							text14 = text14.TrimEnd('\0', ' ', '.', '!', '?', '\n', '\r');
							int num49 = text14.IndexOfAny(new char[8] { '\n', '\r', '.', '!', '?', '(', '[', '{' });
							if (num49 > 0)
							{
								text14 = text14.Substring(0, num49).Trim();
							}
							if (text14.Contains("điểm kinh nghiệm") || text14.Contains("diem kinh nghiem") || text14.Contains("EXP"))
							{
								text14 = "EXP";
							}
							if (text14.Length >= 2 && text14.Length <= 100)
							{
								text10 = text14;
								Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Tim thay reward text: " + text10);
								break;
							}
						}
					}
				}
				for (int num50 = 0; num50 < array.Length; num50++)
				{
					if (!string.IsNullOrEmpty(array[num50]))
					{
						if (array[num50] == text10)
						{
							break;
						}
						continue;
					}
					array[num50] = text10;
					break;
				}
			}
			break;
		}
		}
		int num90 = 0;
		for (int num91 = 0; num91 < array.Length; num91++)
		{
			if (!string.IsNullOrEmpty(array[num91]))
			{
				num90++;
				Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Phan thuong[" + num91 + "] = " + array[num91]);
			}
		}
		Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Tim thay " + num90 + " phan thuong");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("=== KET QUA CUOI CUNG ===");
		stringBuilder.AppendLine("So luong phan thuong tim thay: " + num90);
		for (int num92 = 0; num92 < array.Length; num92++)
		{
			if (!string.IsNullOrEmpty(array[num92]))
			{
				stringBuilder.AppendLine("Phan thuong[" + num92 + "]: " + array[num92]);
			}
		}
		if (bool_0)
		{
			try
			{
				string text32 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug_phanthuong.txt");
				File.WriteAllText(text32, stringBuilder.ToString(), Encoding.UTF8);
				Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Da xuat file debug: " + text32);
			}
			catch (Exception ex2)
			{
				Class71.smethod_52(characterAccountConfig_0, "<color=white>[TBTkeoxe]: GetRewardItemsFromDialog: Loi khi xuat file debug: " + ex2.Message);
			}
		}
		return array;
	}
}
