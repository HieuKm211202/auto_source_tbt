using System;
using System.Threading;
using ns10;
using ns109;
using ns13;
using ns2;
using ns22;
using ns27;
using ns35;
using ns42;
using ns43;
using ns50;
using ns53;
using ns61;
using ns71;
using ns85;
using ns87;
using ns9;
using ns90;

namespace ns38;

internal class Class38
{
	public static int int_0;

	private static uint[,] uint_0;

	static Class38()
	{
		int_0 = 878;
		uint[,] array_ = new uint[6, 2];
		Class9.smethod_4(array_, 177087);
		uint_0 = array_;
	}

	public static int smethod_0(CharacterAccountConfig characterAccountConfig_0)
	{
		int int_ = 0;
		byte[] array = new byte[4];
		string text = "truyÒn tèng";
		long long_ = 0L;
		uint[] array2 = null;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		while (true)
		{
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_27.uint_0, array, 4, ref int_);
			int num5 = BitConverter.ToInt32(array, 0);
			if (num5 != int_0)
			{
				break;
			}
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref int_);
			uint num6 = BitConverter.ToUInt32(array, 0);
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num6 + Class53.memorySignatureScanConfig_13.uint_0, array, 4, ref int_);
			uint num7 = BitConverter.ToUInt32(array, 0);
			uint num8 = num7 * Class53.memorySignatureScanConfig_15.uint_0;
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_14.uint_0, array, 4, ref int_);
			uint num9 = BitConverter.ToUInt32(array, 0);
			uint num10 = num9 + num8;
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num10 + Class53.memorySignatureScanConfig_43.uint_0, array, 4, ref int_);
			BitConverter.ToInt32(array, 0);
			uint[] array3 = new uint[2]
			{
				Class22.smethod_30(num10 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
				Class22.smethod_30(num10 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
			};
			int num11 = Class61.smethod_20(uint_0, array3);
			uint[] array4 = new uint[2]
			{
				uint_0[num11, 0],
				uint_0[num11, 1]
			};
			long num12 = Class61.smethod_18(array3, array4);
			int num13 = Class85.smethod_3(Form1.characterAccountConfig_1, characterAccountConfig_0.int_139);
			int i;
			if (!Class10.bool_0 && num13 >= 0)
			{
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num10 + Class53.memorySignatureScanConfig_55.uint_0, array, 4, ref int_);
				int num14 = BitConverter.ToInt32(array, 0);
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num10 + Class53.memorySignatureScanConfig_50.uint_0, array, 4, ref int_);
				int num15 = BitConverter.ToInt32(array, 0);
				int num16 = Class87.smethod_39(characterAccountConfig_0);
				if (num15 != 0 && num14 != 0 && num5 != 0 && num16 > 1 && num14 != 10 && num14 != 21)
				{
					Thread.Sleep(300);
					if (array2 == null)
					{
						array2 = new uint[2]
						{
							array3[0],
							array3[1]
						};
						num = 0;
					}
					if (num > 6)
					{
						long num17 = Class61.smethod_18(array2, array3);
						array2 = null;
						if (num17 < 180000L)
						{
							Class13.smethod_2(characterAccountConfig_0, bool_0: false);
							Class61.smethod_2(characterAccountConfig_0, array3, Class43.characterSyncSnapshot_0.uint_4, 600);
							continue;
						}
						num = 0;
					}
					if (num12 >= 22500L)
					{
						Class61.smethod_29(characterAccountConfig_0, bool_0: false);
						if (num12 < 1000000L)
						{
							Class13.smethod_2(characterAccountConfig_0, bool_0: false);
							Class71.smethod_61(characterAccountConfig_0, array4);
							num++;
							Thread.Sleep(200);
						}
						else if (Class10.smethod_28(long_) > 4000L)
						{
							Class13.smethod_1(characterAccountConfig_0, array4);
							long_ = Class10.smethod_27();
							num += 2;
						}
						continue;
					}
					for (i = 0; i < 10; i++)
					{
						Class71.smethod_61(characterAccountConfig_0, array4);
						Thread.Sleep(300);
						array3 = new uint[2]
						{
							Class22.smethod_30(num10 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
							Class22.smethod_30(num10 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
						};
						long num18 = Class61.smethod_18(array3, array4);
						if (num18 < 11250L)
						{
							break;
						}
					}
					i = 0;
					if (num2 > 0)
					{
						string text2 = Class2.smethod_16(characterAccountConfig_0, num2, ref array4, 32);
						if (text2 != null && 0 <= Class10.smethod_1(text2.ToUpper(), text.ToUpper()))
						{
							goto IL_0428;
						}
					}
					num2 = Class2.smethod_15(characterAccountConfig_0, text, ref array4, 3, bool_0: false);
					if (num2 <= 0)
					{
						if (num3 <= 0)
						{
							Class61.smethod_29(characterAccountConfig_0, bool_0: true);
							Thread.Sleep(300);
							Class71.smethod_57(characterAccountConfig_0, "Switch([[sit]])");
							Thread.Sleep(300);
							continue;
						}
						return 1;
					}
					goto IL_0428;
				}
				return 1;
			}
			return 1;
			IL_0428:
			Class90.smethod_8(characterAccountConfig_0);
			Thread.Sleep(100);
			Class35.smethod_10(characterAccountConfig_0, (uint)num2);
			Thread.Sleep(200);
			i = 0;
			do
			{
				if (Class90.smethod_0(characterAccountConfig_0) < 0)
				{
					i++;
					Thread.Sleep(100);
					continue;
				}
				Class90.smethod_6(characterAccountConfig_0, "khái khu");
				return 1;
			}
			while (i <= 15);
			if (num4 <= 2)
			{
				num4++;
				Class61.smethod_12(characterAccountConfig_0);
				Thread.Sleep(300);
				continue;
			}
			return 1;
		}
		return 1;
	}

	public static int smethod_1(CharacterAccountConfig characterAccountConfig_0)
	{
		int int_ = 0;
		byte[] array = new byte[4];
		long long_ = 0L;
		uint[] array2 = null;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		string text = "truyÒn tèng";
		string[] array3 = new string[4] { "12h", "6h", "9h", "3h" };
		uint[,] array4 = new uint[4, 2];
		Class9.smethod_4(array4, 176194);
		uint[,] array5 = array4;
		int num5 = 0;
		int[] array6 = new int[10];
		for (int i = 0; i < array6.Length; i++)
		{
			array6[i] = 4;
		}
		while (true)
		{
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_27.uint_0, array, 4, ref int_);
			int num6 = BitConverter.ToInt32(array, 0);
			if (num6 == int_0)
			{
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref array6[0]);
				uint num7 = BitConverter.ToUInt32(array, 0);
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num7 + Class53.memorySignatureScanConfig_13.uint_0, array, 4, ref array6[1]);
				uint num8 = BitConverter.ToUInt32(array, 0);
				uint num9 = num8 * Class53.memorySignatureScanConfig_15.uint_0;
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_14.uint_0, array, 4, ref array6[2]);
				uint num10 = BitConverter.ToUInt32(array, 0);
				uint num11 = num10 + num9;
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num11 + Class53.memorySignatureScanConfig_43.uint_0, array, 4, ref array6[3]);
				BitConverter.ToInt32(array, 0);
				uint[] array7 = new uint[2]
				{
					Class22.smethod_30(num11 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
					Class22.smethod_30(num11 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
				};
				uint[] array8 = new uint[2];
				if ((Form1.int_11 > 0 || Form1.int_12 > 0) && Class43.characterSyncSnapshot_1.int_4 == int_0 && Class43.characterSyncSnapshot_1.uint_4 != null)
				{
					array8[0] = Class43.characterSyncSnapshot_1.uint_4[0];
					array8[1] = Class43.characterSyncSnapshot_1.uint_4[1];
				}
				else if (Class43.characterSyncSnapshot_0.uint_4 != null)
				{
					array8[0] = Class43.characterSyncSnapshot_0.uint_4[0];
					array8[1] = Class43.characterSyncSnapshot_0.uint_4[1];
				}
				long num12 = Class61.smethod_18(array7, array8);
				int num13 = Class61.smethod_20(uint_0, array7);
				uint[] array9 = new uint[2]
				{
					uint_0[num13, 0],
					uint_0[num13, 1]
				};
				long num14 = Class61.smethod_18(array7, array9);
				int num15 = Class61.smethod_20(array5, array8);
				uint[] uint_ = new uint[2]
				{
					array5[num15, 0],
					array5[num15, 1]
				};
				long num16 = Class61.smethod_18(array8, uint_);
				if (num12 < num14 + num16 || num15 == num13)
				{
					break;
				}
				int num17 = Class85.smethod_3(Form1.characterAccountConfig_1, characterAccountConfig_0.int_139);
				if (!Class10.bool_0 && num17 >= 0)
				{
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num11 + Class53.memorySignatureScanConfig_55.uint_0, array, 4, ref array6[4]);
					int num18 = BitConverter.ToInt32(array, 0);
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num11 + Class53.memorySignatureScanConfig_50.uint_0, array, 4, ref array6[5]);
					int num19 = BitConverter.ToInt32(array, 0);
					int num20 = Class87.smethod_39(characterAccountConfig_0);
					if (num19 != 0 && num18 != 0 && num6 != 0 && num20 > 1 && num18 != 10 && num18 != 21)
					{
						num5 = 5;
						int num21 = 0;
						while (true)
						{
							if (num21 <= num5)
							{
								if (array6[num21] == 0)
								{
									break;
								}
								num21++;
								continue;
							}
							Thread.Sleep(300);
							if (array2 == null)
							{
								array2 = new uint[2]
								{
									array7[0],
									array7[1]
								};
								num = 0;
							}
							if (num > 6)
							{
								long num22 = Class61.smethod_18(array2, array7);
								array2 = null;
								if (num22 < 180000L)
								{
									Class13.smethod_2(characterAccountConfig_0, bool_0: false);
									Class61.smethod_2(characterAccountConfig_0, array7, Class43.characterSyncSnapshot_0.uint_4, 600);
									break;
								}
								num = 0;
							}
							if (num14 >= 22500L)
							{
								Class61.smethod_29(characterAccountConfig_0, bool_0: false);
								if (num14 < 1000000L)
								{
									Class13.smethod_2(characterAccountConfig_0, bool_0: false);
									Class71.smethod_61(characterAccountConfig_0, array9);
									num++;
									Thread.Sleep(200);
								}
								else if (Class10.smethod_28(long_) > 4000L)
								{
									Class13.smethod_1(characterAccountConfig_0, array9);
									long_ = Class10.smethod_27();
									num += 2;
								}
								break;
							}
							int j;
							for (j = 0; j < 10; j++)
							{
								Class71.smethod_61(characterAccountConfig_0, array9);
								Thread.Sleep(300);
								array7 = new uint[2]
								{
									Class22.smethod_30(num11 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
									Class22.smethod_30(num11 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
								};
								long num23 = Class61.smethod_18(array7, array9);
								if (num23 < 11250L)
								{
									break;
								}
							}
							j = 0;
							if (num2 > 0)
							{
								string text2 = Class2.smethod_16(characterAccountConfig_0, num2, ref array9, 32);
								if (text2 != null && 0 <= Class10.smethod_1(text2.ToUpper(), text.ToUpper()))
								{
									goto IL_05c1;
								}
							}
							num2 = Class2.smethod_15(characterAccountConfig_0, text, ref array9, 3, bool_0: false);
							if (num2 <= 0)
							{
								if (num3 <= 0)
								{
									Class61.smethod_29(characterAccountConfig_0, bool_0: true);
									Thread.Sleep(300);
									Class71.smethod_57(characterAccountConfig_0, "Switch([[sit]])");
									Thread.Sleep(300);
									break;
								}
								return 1;
							}
							goto IL_05c1;
							IL_05c1:
							Class90.smethod_8(characterAccountConfig_0);
							Thread.Sleep(100);
							Class35.smethod_10(characterAccountConfig_0, (uint)num2);
							Thread.Sleep(200);
							j = 0;
							do
							{
								if (Class90.smethod_0(characterAccountConfig_0) < 0)
								{
									j++;
									Thread.Sleep(100);
									if (Class90.ModalDialogTextBox.IsDialogOpen(characterAccountConfig_0))
									{
										Class90.ModalDialogTextBox.CloseDialog(characterAccountConfig_0);
									}
									continue;
								}
								Class90.smethod_6(characterAccountConfig_0, array3[num15]);
								return 1;
							}
							while (j <= 15);
							if (num4 <= 2)
							{
								num4++;
								Class61.smethod_12(characterAccountConfig_0);
								Thread.Sleep(300);
								break;
							}
							return 1;
						}
						continue;
					}
					return 1;
				}
				return 1;
			}
			return 1;
		}
		return 0;
	}

	public static int smethod_2(CharacterAccountConfig characterAccountConfig_0)
	{
		int int_ = 0;
		byte[] array = new byte[4];
		uint[] array2 = null;
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		long long_ = 0L;
		while (true)
		{
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_27.uint_0, array, 4, ref int_);
			int num2 = BitConverter.ToInt32(array, 0);
			if (num2 != int_0)
			{
				Thread.Sleep(300);
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref int_);
				uint num3 = BitConverter.ToUInt32(array, 0);
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num3 + Class53.memorySignatureScanConfig_13.uint_0, array, 4, ref int_);
				uint num4 = BitConverter.ToUInt32(array, 0);
				uint num5 = num4 * Class53.memorySignatureScanConfig_15.uint_0;
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, Class53.memorySignatureScanConfig_14.uint_0, array, 4, ref int_);
				uint num6 = BitConverter.ToUInt32(array, 0);
				uint num7 = num6 + num5;
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num7 + Class53.memorySignatureScanConfig_43.uint_0, array, 4, ref int_);
				int num8 = BitConverter.ToInt32(array, 0);
				uint[] uint_ = new uint[2]
				{
					Class22.smethod_30(num7 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
					Class22.smethod_30(num7 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
				};
				if (num8 > 0)
				{
					if (!flag && Class71.smethod_3(characterAccountConfig_0, Class71.uint_19, 4) > 0)
					{
						flag = true;
						if (Class27.smethod_7(characterAccountConfig_0, 78, "b¾c"))
						{
							Class61.smethod_11(characterAccountConfig_0);
							Thread.Sleep(100);
							continue;
						}
					}
					if (!flag2)
					{
						flag2 = true;
						if (Class61.smethod_14(characterAccountConfig_0))
						{
							Class61.smethod_11(characterAccountConfig_0);
							Thread.Sleep(100);
							continue;
						}
					}
				}
				int[] array3 = Class61.smethod_9(num2);
				if (array3 == null)
				{
					break;
				}
				if (array3[1] != 0)
				{
					int num9 = Class61.int_0[array3[0], 0];
					if (!flag && Class71.smethod_3(characterAccountConfig_0, Class71.uint_19, 4) > 0)
					{
						flag = true;
						if (Class27.smethod_7(characterAccountConfig_0, num9))
						{
							Class61.smethod_11(characterAccountConfig_0);
							Thread.Sleep(100);
							continue;
						}
					}
					if (num8 > 0)
					{
						array2 = Class42.smethod_11(uint_, num9, "Xa phu");
						if (array2 != null && num <= 5)
						{
							if (Class10.smethod_28(long_) > 4000L)
							{
								Class13.smethod_1(characterAccountConfig_0, array2);
								long_ = Class10.smethod_27();
							}
							continue;
						}
						return -2;
					}
					Class13.smethod_2(characterAccountConfig_0, bool_0: false);
					Class50.smethod_5(characterAccountConfig_0, num9);
					return -2;
				}
				array2 = Class42.smethod_11(uint_, num2, "Xa phu");
				if (array2 == null)
				{
					return -3;
				}
				Class50.smethod_2(characterAccountConfig_0, "ChiÕn Long Th", array2);
				return 2;
			}
			return 1;
		}
		return -1;
	}
}
