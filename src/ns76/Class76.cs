using System;
using System.Threading;
using ns0;
using ns10;
using ns109;
using ns113;
using ns13;
using ns131;
using ns134;
using ns14;
using ns157;
using ns22;
using ns26;
using ns27;
using ns30;
using ns35;
using ns36;
using ns4;
using ns43;
using ns48;
using ns51;
using ns53;
using ns54;
using ns56;
using ns57;
using ns59;
using ns60;
using ns61;
using ns62;
using ns64;
using ns66;
using ns67;
using ns68;
using ns7;
using ns71;
using ns72;
using ns77;
using ns81;
using ns83;
using ns84;
using ns85;
using ns87;
using ns89;
using ns90;
using ns92;
using ns95;
using ns97;

namespace ns76;

internal class Class76
{
	public static int int_0 = 0;

	public static int[] int_1 = null;

	private static int int_2 = 0;

	private static int int_3 = 0;

	private static int int_4 = 0;

	public static void smethod_0()
	{
		while (true)
		{
			Thread.Sleep(300);
			if (Class10.bool_0)
			{
				break;
			}
			if (Form1.bool_16 && !Form1.bool_14 && Form1.int_8 <= Form1.int_7 && Class10.int_1 > 0 && Class10.uint_1 != 0 && int_1 != null && int_2 <= 0 && int_3 <= 0 && Class95.int_0 <= 0 && Class51.int_0 <= 0 && Class60.int_0 <= 0 && Class59.int_1 <= 0 && Class7.int_0 <= 0 && Class7.int_1 <= 0 && Class30.int_2 <= 0 && Class30.int_0 <= 0 && Class30.int_1 <= 0 && Class30.int_3 <= 0 && Class92.int_2 <= 0)
			{
				try
				{
					int num = int_1[0];
					Class10.smethod_39(ref int_1, num);
					int_2 = num;
					int_3 = num;
					Class60.int_0 = num;
					Class59.int_1 = num;
					Class7.int_0 = num;
					Class7.int_1 = num;
					Class95.int_0 = num;
					Class30.int_1 = num;
					Class30.int_0 = num;
					Class30.int_2 = num;
					Class30.int_3 = num;
					Class51.int_0 = num;
					Class92.int_2 = num;
					new Thread(smethod_2).Start();
					new Thread(smethod_1).Start();
					new Thread(Class95.smethod_0).Start();
					new Thread(Class51.smethod_0).Start();
					new Thread(Class60.smethod_0).Start();
					new Thread(Class59.smethod_1).Start();
					new Thread(Class7.smethod_0).Start();
					new Thread(Class7.smethod_2).Start();
					new Thread(Class30.smethod_17).Start();
					new Thread(Class30.smethod_3).Start();
					new Thread(Class30.smethod_1).Start();
					new Thread(Class30.smethod_19).Start();
					new Thread(Class92.smethod_2).Start();
				}
				catch
				{
				}
			}
		}
	}

	private static void smethod_1()
	{
		int num = int_3;
		int_3 = 0;
		int num2 = 0;
		CharacterAccountConfig characterAccountConfig = default(CharacterAccountConfig);
		bool flag = false;
		int num3 = 0;
		while (true)
		{
			try
			{
				num2 = Class85.smethod_3(Form1.characterAccountConfig_1, num);
				if (Class10.bool_0 || num2 < 0 || !Form1.characterAccountConfig_1[num2].bool_25)
				{
					if (0 <= num2)
					{
						Form1.characterAccountConfig_1[num2].bool_28 = false;
					}
					break;
				}
				if (num3 > 0)
				{
					Class53.smethod_13(Form1.characterAccountConfig_1[num2]);
					num3 = 0;
				}
				if (!flag)
				{
					if (Form1.characterAccountConfig_1[num2].bool_28)
					{
						break;
					}
					Form1.characterAccountConfig_1[num2].bool_28 = true;
					flag = true;
				}
				Form1.characterAccountConfig_1[num2].autoItemCollectionConfig_0.int_0 = 0;
				characterAccountConfig = Form1.characterAccountConfig_1[num2];
				if (characterAccountConfig.bool_2)
				{
					Thread.Sleep(100);
				}
				else
				{
					if (Form1.int_72 == 0)
					{
						Class71.smethod_52(characterAccountConfig, "-------------------------------------------");
						Class71.smethod_52(characterAccountConfig, "<color=yellow>" + Form1.string_48.ToUpper() + " FOR PRIVATE GAME");
					}
					if (characterAccountConfig.int_20[0] > 0 && Form1.int_72 == 0)
					{
						if (characterAccountConfig.int_20[1] <= 0)
						{
							Class71.smethod_52(characterAccountConfig, "<bclr=blue><color=green>CHAY TIN SU THIEN BAO KHO");
							Class66.smethod_7(num);
						}
						else
						{
							Class71.smethod_52(characterAccountConfig, "<bclr=blue><color=green>CHAY TIN SU PHONG KY");
							Class66.smethod_0(num);
						}
						num3 = 1;
						Thread.Sleep(1000);
					}
					else if (characterAccountConfig.int_136[0] <= 0)
					{
						if (characterAccountConfig.bool_54)
						{
							if (Form1.int_72 == 0)
							{
								Class71.smethod_52(characterAccountConfig, "<bclr=blue><color=green>VAN SU THONG");
							}
							Class72.smethod_0(num);
						}
						else if (!characterAccountConfig.bool_55)
						{
							if (characterAccountConfig.int_25 <= 0)
							{
								if (Form1.int_25 == 0)
								{
									if (Form1.int_72 == 0)
									{
										Class71.smethod_52(characterAccountConfig, "<bclr=blue><color=green>WAR (PK -SAN BOSS)");
									}
									Class54.smethod_0(num);
								}
								else if (Form1.int_25 != 1)
								{
									if (Form1.int_25 == 2)
									{
										if (Form1.int_72 == 0)
										{
											Class71.smethod_52(characterAccountConfig, "<bclr=blue><color=green>CHIEN TRUONG CONG THANH CHIEN");
										}
										Class84.smethod_0(num);
									}
									if (Form1.int_25 == 3)
									{
										if (Form1.int_72 == 0)
										{
											Class71.smethod_52(characterAccountConfig, "<bclr=blue><color=green>CHE DO DON DAU");
											Class71.smethod_52(characterAccountConfig, "<bclr=blue><color=green>ChÕ ®é nµy chØ ®\u00b8nh vµ b¬m m\u00b8u");
										}
										Class64.smethod_0(num);
									}
								}
								else
								{
									if (Form1.int_72 == 0)
									{
										Class71.smethod_52(characterAccountConfig, "<bclr=blue><color=green>TONG KIM - PHONG HOA LIEN THANH");
									}
									Class62.smethod_0(num);
								}
							}
							else
							{
								Class71.smethod_52(characterAccountConfig, "<bclr=blue><color=green>T-R-A-I-N-(" + Class36.smethod_1(characterAccountConfig.int_32) + ")");
								Class57.smethod_0(num);
							}
						}
						else
						{
							if (Form1.int_72 == 0)
							{
								Class71.smethod_52(characterAccountConfig, "<bclr=blue><color=green>LEN VI SON DAO");
							}
							Class89.smethod_0(num);
						}
					}
					else
					{
						if (Form1.int_72 == 0)
						{
							Class71.smethod_52(characterAccountConfig, "<bclr=blue><color=green>SAN BOSS SAT THU");
						}
						Class4.smethod_0(num);
						num3 = 1;
					}
				}
			}
			catch
			{
			}
			Thread.Sleep(300);
		}
	}

	private static void smethod_2()
	{
		int int_ = int_2;
		int_2 = 0;
		bool flag = false;
		while (true)
		{
			try
			{
				int num = Class85.smethod_3(Form1.characterAccountConfig_1, int_);
				if (Class10.bool_0 || num < 0 || !Form1.characterAccountConfig_1[num].bool_25)
				{
					if (0 <= num)
					{
						Form1.characterAccountConfig_1[num].bool_27 = false;
						CharacterAccountConfig characterAccountConfig_ = Form1.characterAccountConfig_1[num];
						Class71.smethod_52(characterAccountConfig_, "-------------------------------------------");
						Class71.smethod_52(characterAccountConfig_, "<color=yellow>" + Form1.string_48.ToUpper() + " FOR PRIVATE GAME");
						Class71.smethod_52(characterAccountConfig_, "<color=green>§\u00adîc viÕt bëi: AnDzai");

						Class71.smethod_52(characterAccountConfig_, "-------------------------------------------");
						Class71.smethod_52(characterAccountConfig_, "KET THUC AUTO.");
					}
					break;
				}
				if (!flag)
				{
					if (Form1.characterAccountConfig_1[num].bool_27)
					{
						break;
					}
					flag = true;
					Form1.characterAccountConfig_1[num].bool_27 = true;
					Class10.smethod_29(ref Class10.string_17, "[" + Class0.smethod_1(Form1.characterAccountConfig_1[num].string_22, 1) + "] đang chạy.");
				}
				smethod_3(int_);
			}
			catch
			{
			}
			Thread.Sleep(300);
		}
	}

	private static void smethod_3(int int_5)
	{
		CharacterAccountConfig characterAccountConfig_ = default(CharacterAccountConfig);
		int int_6 = 0;
		byte[] byte_ = new byte[4];
		byte[] array = new byte[4];
		byte[] array2 = new byte[1];
		long num = -1L;
		long long_ = 0L;
		long num2 = 0L;
		long long_2 = Class10.smethod_27();
		long long_3 = 0L;
		long long_4 = 0L;
		long long_5 = 0L;
		long long_6 = 0L;
		long long_7 = 0L;
		long long_8 = 0L;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		int num3 = 0;
		int num4 = 0;
		int num5 = -1;
		int num6 = -1;
		int num7 = 0;
		int num8 = -1;
		int num9 = -1;
		int num10 = 0;
		int num11 = 0;
		long[] array3 = new long[3];
		long[] array4 = array3;
		long long_9 = 0L;
		bool flag6 = false;
		int num12 = 0;
		int num13 = 0;
		int[] array5 = new int[10];
		for (int i = 0; i < array5.Length; i++)
		{
			array5[i] = 4;
		}
		Random random = new Random();
		int num14 = 0;
		int num15 = random.Next(100, 600);
		int num16 = random.Next(3000, 9000);
		long long_10 = Class10.smethod_27();
		while (true)
		{
			Thread.Sleep(200);
			int num17 = Class85.smethod_3(Form1.characterAccountConfig_1, int_5);
			if (Class10.bool_0 || num17 < 0 || !Form1.characterAccountConfig_1[num17].bool_25)
			{
				break;
			}
			if (flag2)
			{
				Form1.characterAccountConfig_1[num17].assaultOrKillerInfo_0 = characterAccountConfig_.assaultOrKillerInfo_0;
				flag2 = false;
			}
			characterAccountConfig_ = Form1.characterAccountConfig_1[num17];
			Class22.ReadProcessMemory(characterAccountConfig_.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref array5[0]);
			uint num18 = BitConverter.ToUInt32(array, 0);
			Class22.ReadProcessMemory(characterAccountConfig_.int_140, num18 + Class53.memorySignatureScanConfig_13.uint_0, array, 4, ref array5[1]);
			uint num19 = BitConverter.ToUInt32(array, 0);
			Class22.ReadProcessMemory(characterAccountConfig_.int_140, Class53.memorySignatureScanConfig_14.uint_0, array, 4, ref array5[2]);
			uint num20 = BitConverter.ToUInt32(array, 0);
			uint num21 = num20 + num19 * Class53.memorySignatureScanConfig_15.uint_0;
			Class22.ReadProcessMemory(characterAccountConfig_.int_140, num21 + Class53.memorySignatureScanConfig_55.uint_0, array, 4, ref array5[3]);
			int num22 = BitConverter.ToInt32(array, 0);
			Class22.ReadProcessMemory(characterAccountConfig_.int_140, num21 + Class53.memorySignatureScanConfig_50.uint_0, array, 4, ref array5[4]);
			int num23 = BitConverter.ToInt32(array, 0);
			if (num23 > 0 && num22 > 0 && Class10.smethod_28(long_2) > num3)
			{
				if (GClass9.string_4 == null || GClass9.string_4 == string.Empty || (!flag && (Form1.bool_14 || Form1.int_8 > Form1.int_7)))
				{
					num17 = Class85.smethod_3(Form1.characterAccountConfig_1, int_5);
					if (0 <= num17)
					{
						Form1.characterAccountConfig_1[num17].bool_25 = false;
					}
					Class71.smethod_52(characterAccountConfig_, Class0.smethod_2(Class10.smethod_0(Class10.char_35)));
					break;
				}
				int num24 = GClass9.smethod_6(characterAccountConfig_);
				if (num24 > 0)
				{
					if (!flag)
					{
						if (Form1.int_72 != 0)
						{
							Class71.smethod_52(characterAccountConfig_, ">>");
						}
						else
						{
							Class71.smethod_52(characterAccountConfig_, Class10.string_16);
						}
						if (Form1.int_22 > 0 || Form1.int_11 > 0 || Form1.int_12 > 0)
						{
							Class71.smethod_14(characterAccountConfig_, Form1.int_23 > 0);
						}
					}
					num3 = 10800000;
					long_2 = Class10.smethod_27();
					flag = true;
					if (num24 > 1 && GClass9.serverLicenseInfo_0.AllowedRemoteIpHashes != null)
					{
						TcpConnectionEntry[] array6 = Class48.smethod_0(new int[1] { characterAccountConfig_.int_139 });
						if (array6 == null)
						{
							num3 = 3000;
							long_2 = Class10.smethod_27();
						}
						else
						{
							int num25 = 0;
							string text = string.Empty;
							int num26 = 0;
							while (true)
							{
								if (num26 < array6.Length)
								{
									string string_ = array6[num26].string_2;
									if (string_ != null && !(string_ == string.Empty))
									{
										uint num27 = Class10.smethod_6(string_.Replace(" ", string.Empty));
										if (num27 != 0)
										{
											for (int j = 0; j < GClass9.serverLicenseInfo_0.AllowedRemoteIpHashes.Length; j++)
											{
												if (num27 == GClass9.serverLicenseInfo_0.AllowedRemoteIpHashes[j])
												{
													goto end_IL_044a;
												}
											}
											if (text != string.Empty && text != null)
											{
												text += ",";
											}
											text += string_;
											num25++;
										}
									}
									num26++;
									continue;
								}
								if (num25 <= 0)
								{
									break;
								}
								num17 = Class85.smethod_3(Form1.characterAccountConfig_1, int_5);
								if (0 <= num17)
								{
									Form1.characterAccountConfig_1[num17].bool_25 = false;
								}
								Class71.smethod_52(characterAccountConfig_, Class10.smethod_0(Class10.char_38).Replace("me kh", "me (" + text + ") kh").Replace("héi,", "(" + Form1.string_14 + "),"));
								return;
								continue;
								end_IL_044a:
								break;
							}
						}
					}
					num4 = 0;
					flag = true;
				}
				else
				{
					if ((!flag && num4 > 1) || num4 > 3)
					{
						num17 = Class85.smethod_3(Form1.characterAccountConfig_1, int_5);
						if (0 <= num17)
						{
							Form1.characterAccountConfig_1[num17].bool_25 = false;
						}
						if (num24 == -10)
						{
							Class71.smethod_52(characterAccountConfig_, "Ngµy giê cña m\u00b8y tÝnh bÞ sai, h·y ®iÒu chØnh l¹i míi sö dông ®\u00adîc auto.");
						}
						else if (num24 < 0)
						{
							Class71.smethod_52(characterAccountConfig_, "<color=white>Ch\u00ada ®\u00a8ng ký: <color=yellow>LIC ®\u00a8ng ký cã m· x\u00b8c thùc kh«ng ®óng,Vui lßng kiÓm tra l¹i Bang héi , Server.");
						}
						else
						{
							Class71.smethod_52(characterAccountConfig_, "<color=white>Ch\u00ada ®\u00a8ng ký: <color=yellow>Ch\u00ada ®\u00a8ng ký sö dông nªn kh«ng thÓ dïng ®\u00adîc,Vui lßng kiÓm tra l¹i Bang héi , Server.");
						}
						break;
					}
					num4++;
					num3 = 3000;
					long_2 = Class10.smethod_27();
				}
			}
			if (AuxiliaryMachineManager.string_2 != null && AuxiliaryMachineManager.string_2 != string.Empty && Class10.smethod_28(long_10) > num16)
			{
				int num28 = 0;
				if (0 <= AuxiliaryMachineManager.string_2.IndexOf("="))
				{
					string[] array7 = AuxiliaryMachineManager.string_2.Split('=');
					AuxiliaryMachineManager.string_2 = array7[0];
					num28 = Class10.smethod_11(array7[1]);
				}
				if (0 <= AuxiliaryMachineManager.string_2.IndexOf(",?"))
				{
					string string_2 = Class22.smethod_28(num21 + Class53.memorySignatureScanConfig_16.uint_0, characterAccountConfig_.int_140);
					uint num29 = Class10.smethod_6(string_2);
					AuxiliaryMachineManager.string_2 = AuxiliaryMachineManager.string_2.Replace(",?", "," + num29);
				}
				Class71.smethod_57(characterAccountConfig_, AuxiliaryMachineManager.string_2);
				long_10 = Class10.smethod_27();
				num16 = ((num28 <= 0) ? random.Next(15000, 30000) : num28);
			}
			int num30 = Class87.smethod_39(characterAccountConfig_);
			if (num23 != 0 && num22 != 0 && num22 != 10 && num22 != 21 && num30 > 1)
			{
				num7 = 0;
				num2 = 0L;
				if (flag4)
				{
					flag4 = false;
					Thread.Sleep(1000);
					Class90.smethod_8(characterAccountConfig_);
					continue;
				}
				Class22.ReadProcessMemory(characterAccountConfig_.int_140, Class53.memorySignatureScanConfig_27.uint_0, array, 4, ref array5[5]);
				int num31 = BitConverter.ToInt32(array, 0);
				Class22.ReadProcessMemory(characterAccountConfig_.int_140, num21 + Class53.memorySignatureScanConfig_43.uint_0, array, 4, ref array5[6]);
				int num32 = BitConverter.ToInt32(array, 0);
				num13 = 6;
				int num33 = 0;
				while (true)
				{
					if (num33 <= num13)
					{
						if (array5[num33] == 0)
						{
							break;
						}
						num33++;
						continue;
					}
					if (num6 != num32)
					{
						for (num33 = 0; num33 < array4.Length; num33++)
						{
							array4[num33] = 0L;
						}
						if (Class61.smethod_9(num31) == null)
						{
							flag3 = true;
							long_6 = Class10.smethod_27();
						}
						num6 = num32;
						num = -1L;
						Class71.smethod_2(characterAccountConfig_, Class71.uint_31, 0, 4);
					}
					if (num5 != num31)
					{
						for (num33 = 0; num33 < array4.Length; num33++)
						{
							array4[num33] = 0L;
						}
						flag3 = true;
						long_6 = Class10.smethod_27();
						num5 = num31;
						num = -1L;
						long_8 = Class10.smethod_27();
					}
					if (Class10.smethod_28(long_8) > num15)
					{
						num15 = 3000;
						long_8 = DateTime.Now.AddSeconds(30.0).Ticks;
						uint[,] array8 = Class83.smethod_41(characterAccountConfig_);
						Class71.smethod_2(characterAccountConfig_, Class71.uint_20, (int)array8[0, 0], 4);
						Class71.smethod_2(characterAccountConfig_, Class71.uint_20 + 1, (int)array8[0, 1], 4);
						Class71.smethod_2(characterAccountConfig_, Class71.uint_19, (int)array8[1, 0], 4);
						Class71.smethod_2(characterAccountConfig_, Class71.uint_19 + 1, (int)array8[1, 1], 4);
					}
					Class22.ReadProcessMemory(characterAccountConfig_.int_140, characterAccountConfig_.uint_7 + Class53.memorySignatureScanConfig_147.uint_0, array, 4, ref int_6);
					uint num34 = BitConverter.ToUInt32(array, 0);
					if (Class67.int_0 > 0 && num34 == 0)
					{
						Class22.ReadProcessMemory(characterAccountConfig_.int_140, characterAccountConfig_.uint_7 + Class90.uint_0, array, 1, ref int_6);
						int num35 = array[0];
						uint uint_ = characterAccountConfig_.uint_7 + Class53.memorySignatureScanConfig_179.uint_0 + Class53.memorySignatureScanConfig_180.uint_0 + Class53.memorySignatureScanConfig_181.uint_0;
						Class22.ReadProcessMemory(characterAccountConfig_.int_140, uint_, array, 1, ref int_6);
						int num36 = array[0];
						int num37 = 0;
						if (num35 > 0 && num36 > 0)
						{
							if (num36 > 1)
							{
								array[0] = 1;
								Class22.WriteProcessMemory(characterAccountConfig_.int_140, uint_, array, 1, ref int_6);
								num37 = 1;
							}
						}
						else if (num35 > 0 || num36 > 0)
						{
							array[0] = 0;
							Class22.WriteProcessMemory(characterAccountConfig_.int_140, uint_, array, 1, ref int_6);
							Class87.smethod_40(characterAccountConfig_);
							num37 = 1;
						}
						if (num37 > 0)
						{
							Class22.ReadProcessMemory(characterAccountConfig_.int_140, characterAccountConfig_.uint_21, array, 4, ref int_6);
							num37 = BitConverter.ToInt32(array, 0) + 1;
							byte[] bytes = BitConverter.GetBytes(num37);
							Class22.WriteProcessMemory(characterAccountConfig_.int_140, characterAccountConfig_.uint_21, bytes, 4, ref int_6);
						}
					}
					if (characterAccountConfig_.int_67[0] > 0)
					{
						num14--;
						if (num14 <= 0)
						{
							Class22.ReadProcessMemory(characterAccountConfig_.int_140, num21 + Class53.memorySignatureScanConfig_88.uint_0, array, 4, ref int_6);
							if (BitConverter.ToUInt32(array, 0) != 0)
							{
								uint num38 = num18 + Class53.memorySignatureScanConfig_12.uint_0 + Class53.memorySignatureScanConfig_75.uint_0;
								Class22.ReadProcessMemory(characterAccountConfig_.int_140, num38 + Class53.memorySignatureScanConfig_73.uint_0, array, 4, ref int_6);
								int num39 = BitConverter.ToInt32(array, 0);
								int num40 = 10000;
								if (num39 > characterAccountConfig_.int_67[1] * 10000)
								{
									int num41 = num39 - characterAccountConfig_.int_67[1] * num40;
									if (num41 > 10 * num40)
									{
										num41 = 10 * num40;
									}
									Class71.smethod_73(characterAccountConfig_, num41);
								}
							}
							num14 = 5;
						}
					}
					int num42 = Class81.smethod_13(characterAccountConfig_);
					if (num9 != num42)
					{
						int num43 = Class81.smethod_16(characterAccountConfig_, num42);
						int num44 = Class81.smethod_21(characterAccountConfig_, num42);
						int num45 = Class81.smethod_20(characterAccountConfig_, num42, num43) - 12;
						if (num45 <= 0)
						{
							num45 = characterAccountConfig_.int_99;
						}
						Class71.smethod_2(characterAccountConfig_, Class71.uint_43, num45, 4);
						Class71.smethod_2(characterAccountConfig_, Class71.uint_46, num44, 4);
						num9 = num42;
					}
					if (characterAccountConfig_.int_126 > 0 && !characterAccountConfig_.bool_36 && FormNhiepTT.int_0 <= 0)
					{
						FormNhiepTT.int_0 = int_5;
						new Thread(FormNhiepTT.smethod_0).Start();
						Thread.Sleep(100);
					}
					if (characterAccountConfig_.int_12[0] > 0 && !characterAccountConfig_.bool_3 && FormBanEvent.int_0 <= 0)
					{
						FormBanEvent.int_0 = int_5;
						new Thread(FormBanEvent.smethod_2).Start();
						Thread.Sleep(100);
					}
					if (!characterAccountConfig_.bool_39 && characterAccountConfig_.autoItemUseConfig_0[0].int_0 > 0 && characterAccountConfig_.autoItemUseConfig_0[1].int_0 > 0 && Class14.int_0 <= 0)
					{
						Class14.int_0 = int_5;
						new Thread(Class14.smethod_0).Start();
						Thread.Sleep(100);
					}
					if ((Form1.int_11 > 0 || Form1.int_12 > 0) && (Form1.int_59 <= 0 || Class43.characterSyncSnapshot_0.int_0 <= 0))
					{
						if (Form1.int_11 <= 0 && Form1.int_12 > 0)
						{
							AuxiliaryMachineManager.smethod_5(characterAccountConfig_);
						}
						if (Class43.characterSyncSnapshot_1.int_9 > 0)
						{
							Class43.smethod_8(Class43.characterSyncSnapshot_1.int_9);
							Class43.characterSyncSnapshot_1.int_9 = 0;
						}
						if (Class10.smethod_28(long_3) > 30000L)
						{
							Class87.smethod_32(characterAccountConfig_, 0u);
							long_3 = Class10.smethod_27();
						}
					}
					int num46 = Class83.smethod_4(characterAccountConfig_);
					if (characterAccountConfig_.int_75 != null && characterAccountConfig_.int_75[0] > 0 && Class10.smethod_28(long_4) > 1000L)
					{
						if (num8 < num46)
						{
							Class30.smethod_13(characterAccountConfig_);
							long_4 = Class10.smethod_27();
						}
						num8 = num46;
					}
					if (characterAccountConfig_.int_79 > 0)
					{
						Class77.smethod_2(characterAccountConfig_);
					}
					if (Class10.smethod_28(long_) > 90000L)
					{
						long_ = Class10.smethod_27();
						num17 = Class85.smethod_3(Form1.characterAccountConfig_1, int_5);
						if (num17 < 0)
						{
							return;
						}
						characterAccountConfig_ = Form1.characterAccountConfig_1[num17];
						Class71.smethod_2(characterAccountConfig_, 0u, 0, 4);
						Class71.smethod_2(characterAccountConfig_, Class71.uint_5, 0, 4);
						Class71.smethod_2(characterAccountConfig_, Class71.uint_6, 0, 4);
						Class71.smethod_2(characterAccountConfig_, Class71.uint_31, 0, 4);
						Form1.characterAccountConfig_1[num17].string_20 = Class26.smethod_10(characterAccountConfig_);
						string text2 = Class81.smethod_18(characterAccountConfig_);
						Form1.characterAccountConfig_1[num17].string_23 = text2;
						if (text2 == "NGAMY")
						{
							int num47 = 0;
							int num48 = 0;
							if (characterAccountConfig_.int_104[6] > 0)
							{
								num47 = 1114 * Convert.ToByte(Class81.smethod_16(characterAccountConfig_, 1114) > 0);
								num48 = 470;
							}
							if (num47 == 0)
							{
								num47 = 93 * Convert.ToByte(Class81.smethod_16(characterAccountConfig_, 93) > 0);
								num48 = 400;
							}
							Form1.characterAccountConfig_1[num17].int_104[1] = num47;
							Form1.characterAccountConfig_1[num17].int_104[5] = num48;
						}
						if (!characterAccountConfig_.bool_57 && text2 == "VODANG")
						{
							int num49 = Class81.smethod_16(characterAccountConfig_, 716);
							Form1.characterAccountConfig_1[num17].bool_57 = num49 > 0;
							if (num49 < 1)
							{
								num49 = 1;
							}
							else if (Class53.int_3.Length < num49)
							{
								num49 = Class53.int_3.Length;
							}
							Form1.characterAccountConfig_1[num17].long_9 = Class53.int_3[num49 - 1];
						}
						if (!characterAccountConfig_.bool_58 && text2 == "THIENNHAN")
						{
							int num50 = Class81.smethod_16(characterAccountConfig_, 715);
							Form1.characterAccountConfig_1[num17].bool_58 = num50 > 0;
							if (num50 >= 1)
							{
								if (Class53.int_4.Length < num50)
								{
									num50 = Class53.int_4.Length;
								}
							}
							else
							{
								num50 = 1;
							}
							Form1.characterAccountConfig_1[num17].long_9 = Class53.int_4[num50 - 1];
						}
						switch (text2)
						{
						default:
							if (characterAccountConfig_.int_122 > 0)
							{
								Form1.characterAccountConfig_1[num17].int_122 = 0;
							}
							break;
						case "THIENNHAN":
						case "NGUDOC":
						case "CONLON":
							break;
						}
						if (characterAccountConfig_.int_3 != null)
						{
							for (num33 = 0; num33 < characterAccountConfig_.int_3.GetLength(0); num33++)
							{
								int num51 = Class81.smethod_16(characterAccountConfig_, characterAccountConfig_.int_3[num33, 0]);
								Form1.characterAccountConfig_1[num17].int_3[num33, 1] = num51;
								if (num51 <= 0)
								{
									Form1.characterAccountConfig_1[num17].int_3[num33, 0] = 0;
								}
							}
							Form1.characterAccountConfig_1[num17].int_4 = Class53.smethod_17(text2);
						}
						if ((characterAccountConfig_.int_87[0] > 0 || characterAccountConfig_.int_87[1] > 0) && text2 == "CONLON" && !characterAccountConfig_.bool_18 && Class97.int_0 <= 0)
						{
							Class97.int_0 = characterAccountConfig_.int_139;
							new Thread(Class97.smethod_0).Start();
							Thread.Sleep(300);
						}
					}
					if (Form1.int_25 == 0)
					{
						Class22.ReadProcessMemory(characterAccountConfig_.int_140, num21 + Class53.memorySignatureScanConfig_56.uint_0, array, 4, ref int_6);
						int num52 = BitConverter.ToInt32(array, 0);
						int num54;
						if (num32 > 0 && !characterAccountConfig_.bool_22)
						{
							int num53 = Class71.smethod_3(characterAccountConfig_, Class71.uint_30, 4);
							if (num53 <= 0)
							{
								if (Form1.int_26 > 0 && Form1.int_90 > 0)
								{
									uint[] uint_2 = new uint[2]
									{
										Class22.smethod_30(num21 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_.int_140),
										Class22.smethod_30(num21 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_.int_140)
									};
									num54 = -1;
									bool flag7 = (Form1.int_11 > 0 || Form1.int_12 > 0) && Class43.characterSyncSnapshot_1.int_4 == num31 && Class10.smethod_63(Class43.characterSyncSnapshot_1.uint_4) && Class61.smethod_18(uint_2, Class43.characterSyncSnapshot_1.uint_4) < 1000000L;
									bool flag8 = Form1.int_11 <= 0 && Form1.int_12 <= 0 && Class43.characterSyncSnapshot_0.int_4 == num31 && Class43.characterSyncSnapshot_0.int_0 > 0 && Class43.characterSyncSnapshot_0.int_0 != characterAccountConfig_.int_139 && Class10.smethod_63(Class43.characterSyncSnapshot_0.uint_4) && Class61.smethod_18(uint_2, Class43.characterSyncSnapshot_0.uint_4) < 1000000L;
									if (flag7 && num52 != Class43.characterSyncSnapshot_1.int_2)
									{
										num54 = Class43.characterSyncSnapshot_1.int_2;
									}
									else if (flag8 && num52 != Class43.characterSyncSnapshot_0.int_2)
									{
										num54 = Class43.characterSyncSnapshot_0.int_2;
									}
									else if (!flag7 && !flag8 && num52 > 0 && Class43.characterSyncSnapshot_0.int_0 > 0 && Class43.characterSyncSnapshot_0.int_0 != characterAccountConfig_.int_139)
									{
										num54 = num52 - 1;
									}
									if (num54 > 0 || (num54 == 0 && Class10.smethod_28(long_5) > 3000L))
									{
										if (num54 < num52)
										{
											num54 = num52 - 1;
										}
										Class71.smethod_57(characterAccountConfig_, "Switch([[pk]]," + num54 + ")");
										if (num52 == 1)
										{
											long_5 = Class10.smethod_27();
										}
									}
								}
							}
							else
							{
								Class71.smethod_2(characterAccountConfig_, Class71.uint_30, 0, 4);
								if (Class43.characterSyncSnapshot_0.int_0 == characterAccountConfig_.int_139 || Class43.characterSyncSnapshot_0.int_0 == 0 || Form1.int_26 == 0 || Form1.int_90 <= 0)
								{
									num52 = ((num52 == 2) ? 1 : 2);
									Class71.smethod_57(characterAccountConfig_, "Switch([[pk]]," + num52 + ")");
									long_5 = Class10.smethod_27();
								}
							}
						}
						else if (num52 > 0 && Class10.smethod_28(long_5) > 5000L)
						{
							Class71.smethod_57(characterAccountConfig_, "Switch([[pk]]," + (num52 - 1) + ")");
							long_5 = Class10.smethod_27();
						}
						num54 = -1;
					}
					if (flag3 && Class10.smethod_28(long_6) > 3000L)
					{
						if (characterAccountConfig_.int_141[0] > 0 && characterAccountConfig_.int_141[1] > 0)
						{
							int num55 = Class81.smethod_13(characterAccountConfig_);
							if (num55 != characterAccountConfig_.int_141[1])
							{
								Class81.smethod_15(characterAccountConfig_, (uint)characterAccountConfig_.int_141[1]);
								Class71.smethod_31(characterAccountConfig_, (uint)characterAccountConfig_.int_141[1]);
								Thread.Sleep(300);
							}
						}
						if (characterAccountConfig_.int_142[0] > 0 && characterAccountConfig_.int_142[1] > 0)
						{
							int num56 = Class81.smethod_14(characterAccountConfig_);
							if (num56 != characterAccountConfig_.int_142[1])
							{
								Class81.smethod_15(characterAccountConfig_, (uint)characterAccountConfig_.int_142[1], bool_0: true);
								Class71.smethod_32(characterAccountConfig_, (uint)characterAccountConfig_.int_142[1]);
								Thread.Sleep(300);
							}
						}
						if (characterAccountConfig_.int_143[0] > 0 && characterAccountConfig_.int_143[1] > 0)
						{
							int num57 = Class81.smethod_16(characterAccountConfig_, characterAccountConfig_.int_143[1]);
							Class71.smethod_2(characterAccountConfig_, Class71.uint_7, num57, 4);
						}
						if (characterAccountConfig_.int_144[0] > 0 && characterAccountConfig_.int_144[1] > 0)
						{
							int num58 = Class81.smethod_16(characterAccountConfig_, characterAccountConfig_.int_144[1]);
							Class71.smethod_2(characterAccountConfig_, Class71.uint_8, num58, 4);
						}
						if (characterAccountConfig_.int_145[0] > 0 && characterAccountConfig_.int_145[1] > 0)
						{
							int num59 = Class81.smethod_16(characterAccountConfig_, characterAccountConfig_.int_145[1]);
							Class71.smethod_2(characterAccountConfig_, Class71.uint_9, num59, 4);
						}
						flag3 = false;
					}
					if (Form1.int_62 > 0 && (Form1.int_66 > 0 || num32 > 0))
					{
						long ticks = new TimeSpan(0, 0, 0, Form1.int_89, 0).Ticks;
						if (num <= 0L)
						{
							num = DateTime.Now.Ticks - ticks + new TimeSpan(0, 0, 0, 10, 0).Ticks;
						}
						if (DateTime.Now.Ticks >= num + ticks)
						{
							int num60 = Class71.smethod_3(characterAccountConfig_, Class71.uint_5, 4);
							if (num60 <= 0)
							{
								RepairEquipmentResultEntry[] array9 = Class83.smethod_40(characterAccountConfig_, Form1.int_67[0], Form1.int_67[1]);
								num = DateTime.Now.Ticks;
								if (array9 != null)
								{
									if (!(array9[0].string_0 == "CHANGE"))
									{
										int num61 = -1;
										for (int k = 0; k < array9.Length; k++)
										{
											if (array9[k].int_0 <= Form1.int_87)
											{
												num61 = k;
												break;
											}
										}
										if (num61 >= 0)
										{
											bool flag9 = false;
											if (Form1.int_88 > 0)
											{
												Class27.smethod_7(characterAccountConfig_, "Ph\u00adîng T\u00adêng", "t©m");
												Class61.smethod_14(characterAccountConfig_);
												int num62 = 0;
												int num63 = 0;
												while (true)
												{
													num62++;
													Thread.Sleep(100);
													if (num62 > 15)
													{
														break;
													}
													Class22.ReadProcessMemory(characterAccountConfig_.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref int_6);
													num18 = BitConverter.ToUInt32(array, 0);
													Class22.ReadProcessMemory(characterAccountConfig_.int_140, num18 + Class53.memorySignatureScanConfig_13.uint_0, array, 4, ref int_6);
													num19 = BitConverter.ToUInt32(array, 0);
													Class22.ReadProcessMemory(characterAccountConfig_.int_140, Class53.memorySignatureScanConfig_14.uint_0, array, 4, ref int_6);
													num20 = BitConverter.ToUInt32(array, 0);
													num21 = num20 + num19 * Class53.memorySignatureScanConfig_15.uint_0;
													Class22.ReadProcessMemory(characterAccountConfig_.int_140, num21 + Class53.memorySignatureScanConfig_50.uint_0, array, 4, ref int_6);
													num23 = BitConverter.ToInt32(array, 0);
													Class22.ReadProcessMemory(characterAccountConfig_.int_140, num21 + Class53.memorySignatureScanConfig_43.uint_0, array, 4, ref int_6);
													num32 = BitConverter.ToInt32(array, 0);
													Class22.ReadProcessMemory(characterAccountConfig_.int_140, Class53.memorySignatureScanConfig_27.uint_0, array, 4, ref int_6);
													num31 = BitConverter.ToInt32(array, 0);
													if (num23 > 0 && num31 > 0 && num32 <= 0)
													{
														if (num63 >= 6)
														{
															flag9 = true;
															num17 = Class85.smethod_3(Form1.characterAccountConfig_1, int_5);
															if (0 <= num17)
															{
																Form1.characterAccountConfig_1[num17].bool_25 = false;
															}
															break;
														}
														num63++;
													}
													else
													{
														num63 = 0;
													}
												}
												Class71.smethod_52(characterAccountConfig_, "<color=yellow>[ Trang bi do ben thap can sua chua ]");
												Class35.smethod_50(characterAccountConfig_, "[ Trang bi do ben thap can sua chua ]");
											}
											if (!flag9 && Form1.int_86 > 0)
											{
												if (array9 != null && num61 < array9.Length && 0 <= num61)
												{
													string string_3 = "Nhân vật [" + Class0.smethod_1(characterAccountConfig_.string_22, 1) + "] đã thoát do có trang bị " + Class0.smethod_1(array9[num61].string_0, 1) + " độ bền <= " + Form1.int_87 + ", hãy nhanh chóng sửa chữa.";
													Class53.smethod_25("TrangbiDobenThap.txt", string_3, bool_2: true, "Tahoma", 12, 600, 400, 200, 280);
												}
												Class22.smethod_53(characterAccountConfig_.process_0);
											}
										}
									}
									else
									{
										num = -1L;
									}
								}
							}
						}
					}
					if (num32 <= 0)
					{
						flag2 = characterAccountConfig_.assaultOrKillerInfo_0.uint_0 != 0 || characterAccountConfig_.assaultOrKillerInfo_0.int_0 > 0;
						characterAccountConfig_.assaultOrKillerInfo_0.uint_0 = 0u;
						characterAccountConfig_.assaultOrKillerInfo_0.int_0 = 0;
						for (num33 = 0; num33 < array4.Length; num33++)
						{
							array4[num33] = 0L;
						}
						Thread.Sleep(100);
						break;
					}
					if (characterAccountConfig_.int_64[0] > 0 && Class10.smethod_28(long_9) > (1 + characterAccountConfig_.int_64[2]) * 1000)
					{
						if (!flag6)
						{
							flag6 = num12 != Class83.smethod_4(characterAccountConfig_);
						}
						if (flag6)
						{
							uint num64 = Class22.smethod_30(num21 + Class53.uint_7, characterAccountConfig_.int_140);
							uint num65 = Class22.smethod_30(num21 + Class53.uint_8, characterAccountConfig_.int_140);
							if (num64 < num65 && num65 < num64 * 3)
							{
								num64 = num65;
							}
							if (num64 <= characterAccountConfig_.int_64[1])
							{
								flag6 = ((Form1.int_25 == 1 || Class56.smethod_0(num31) != null) ? Class61.smethod_16(characterAccountConfig_, characterAccountConfig_.string_7) : Class61.smethod_16(characterAccountConfig_, characterAccountConfig_.string_8));
							}
						}
						num12 = Class83.smethod_4(characterAccountConfig_);
						long_9 = Class10.smethod_27();
					}
					if (!Form1.bool_22 && Class10.smethod_28(long_7) >= 800L)
					{
						Class22.ReadProcessMemory(characterAccountConfig_.int_140, characterAccountConfig_.uint_16 + Class71.uint_41 * 4, array2, 1, ref int_6);
						if (array2[0] > 0)
						{
							for (num33 = 0; num33 < array4.Length; num33++)
							{
								array4[num33] = 0L;
							}
							array2[0] = 0;
							Class22.WriteProcessMemory(characterAccountConfig_.int_140, characterAccountConfig_.uint_16 + Class71.uint_41 * 4, array2, 1, ref int_6);
						}
						num10++;
						num11 = 0;
						switch (num10)
						{
						default:
							if (characterAccountConfig_.int_143[0] > 0 && characterAccountConfig_.int_143[1] > 0 && Class10.smethod_28(array4[0]) > characterAccountConfig_.int_143[2] && Class71.smethod_3(characterAccountConfig_, Class71.uint_7, 4) > 0)
							{
								num11 = characterAccountConfig_.int_143[1];
								array4[0] = Class10.smethod_27();
							}
							num10 = 1;
							break;
						case 3:
							if (num10 == 3 && characterAccountConfig_.int_145[0] > 0 && characterAccountConfig_.int_145[1] > 0 && Class10.smethod_28(array4[2]) > characterAccountConfig_.int_145[2] && Class71.smethod_3(characterAccountConfig_, Class71.uint_9, 4) > 0)
							{
								num11 = characterAccountConfig_.int_145[1];
								array4[2] = Class10.smethod_27();
							}
							break;
						case 2:
							if (characterAccountConfig_.int_144[0] > 0 && characterAccountConfig_.int_144[1] > 0 && Class10.smethod_28(array4[1]) > characterAccountConfig_.int_144[2] && Class71.smethod_3(characterAccountConfig_, Class71.uint_8, 4) > 0)
							{
								num11 = characterAccountConfig_.int_144[1];
								array4[1] = Class10.smethod_27();
							}
							break;
						}
						if (num11 > 0)
						{
							int num66 = 0;
							int num67 = 0;
							byte[] array10 = new byte[4];
							byte[] byte_2 = new byte[4];
							byte[] byte_3 = new byte[4];
							Class71.smethod_2(characterAccountConfig_, Class71.uint_6, 1, 4);
							Class22.ReadProcessMemory(characterAccountConfig_.int_140, num21 + Class53.memorySignatureScanConfig_31.uint_0, byte_2, 4, ref int_6);
							Class22.ReadProcessMemory(characterAccountConfig_.int_140, num18 + Class53.memorySignatureScanConfig_12.uint_0 + Class53.memorySignatureScanConfig_68.uint_0, byte_3, 4, ref int_6);
							Thread.Sleep(100);
							int num68 = 0;
							while (true)
							{
								if (num66 >= 200 || num67 >= 10)
								{
									Class35.smethod_11(characterAccountConfig_, num11);
									num66 = 0;
									while (num66 < 8 && num11 > 0)
									{
										num66++;
										Thread.Sleep(100);
										for (uint num69 = 0u; num69 < 6; num69++)
										{
											uint num70 = Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_2.uint_0 + Class53.memorySignatureScanConfig_3.uint_0 * num69;
											Class22.ReadProcessMemory(characterAccountConfig_.int_140, num21 + num70, array10, 4, ref int_6);
											int num71 = BitConverter.ToInt32(array10, 0);
											if (num71 > 0 && Class81.smethod_3(num71) == num11)
											{
												num11 = 0;
												break;
											}
										}
									}
									if (num11 <= 0 || num68 != 0)
									{
										break;
									}
									num68 = 1;
								}
								else
								{
									num66++;
									Class22.WriteProcessMemory(characterAccountConfig_.int_140, num21 + Class53.memorySignatureScanConfig_72.uint_0, byte_, 4, ref int_6);
									Thread.Sleep(1);
									Class22.ReadProcessMemory(characterAccountConfig_.int_140, num21 + Class53.memorySignatureScanConfig_55.uint_0, array10, 1, ref int_6);
									num67 = ((array10[0] <= 4) ? (num67 + 1) : 0);
								}
							}
							Class22.WriteProcessMemory(characterAccountConfig_.int_140, num21 + Class53.memorySignatureScanConfig_31.uint_0, byte_2, 4, ref int_6);
							Class22.WriteProcessMemory(characterAccountConfig_.int_140, num21 + Class53.memorySignatureScanConfig_161.uint_0 - 8, byte_3, 4, ref int_6);
							Class71.smethod_2(characterAccountConfig_, Class71.uint_6, 0, 4);
							long_7 = Class10.smethod_27();
						}
					}
					uint num72 = 0u;
					uint num73 = num18 + Class53.memorySignatureScanConfig_30.uint_0;
					uint[] uint_3;
					if (Form1.int_19 > 0 || Form1.int_21 > 0 || Form1.int_20 > 0)
					{
						if (characterAccountConfig_.assaultOrKillerInfo_0.uint_0 != 0 && characterAccountConfig_.assaultOrKillerInfo_0.int_0 > 0)
						{
							num72 = 0u;
							uint_3 = new uint[2]
							{
								Class22.smethod_30(num21 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_.int_140),
								Class22.smethod_30(num21 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_.int_140)
							};
							if (characterAccountConfig_.string_18 != null)
							{
								if (AuxiliaryMachineManager.bool_2)
								{
									int[] array11 = Class56.smethod_0(num31);
									if (array11 != null)
									{
										if (!flag5)
										{
											Class71.smethod_55(characterAccountConfig_, "<color=green>ChÕ ®é cõu s\u00b8t trong Tèng Kim ®· bÞ t¾t bëi adgame.");
											flag5 = true;
										}
										goto IL_1ef6;
									}
									flag5 = false;
								}
								int num74 = 0;
								while (num74 < characterAccountConfig_.string_18.Length)
								{
									if (characterAccountConfig_.assaultOrKillerInfo_0.string_0 != characterAccountConfig_.string_18[num74])
									{
										num74++;
										continue;
									}
									goto IL_1e07;
								}
							}
						}
						goto IL_1ef6;
					}
					goto IL_2139;
					IL_1e07:
					num72 = num20 + (uint)(characterAccountConfig_.assaultOrKillerInfo_0.int_0 * (int)Class53.memorySignatureScanConfig_15.uint_0);
					if (Class22.smethod_30(num72 + Class53.memorySignatureScanConfig_50.uint_0, characterAccountConfig_.int_140) == 0 || Class22.smethod_28(num73 + Class53.memorySignatureScanConfig_60.uint_0, characterAccountConfig_.int_140, 18) != characterAccountConfig_.assaultOrKillerInfo_0.string_0)
					{
						characterAccountConfig_.assaultOrKillerInfo_0.int_0 = Class35.smethod_8(characterAccountConfig_, characterAccountConfig_.assaultOrKillerInfo_0.uint_0);
						if (characterAccountConfig_.assaultOrKillerInfo_0.int_0 == 0)
						{
							goto IL_2139;
						}
					}
					uint[] uint_4 = new uint[2]
					{
						Class22.smethod_30(num72 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_.int_140),
						Class22.smethod_30(num72 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_.int_140)
					};
					Class61.smethod_18(uint_3, uint_4);
					goto IL_1ef6;
					IL_1ef6:
					uint num75 = Class22.smethod_30(num73 + Class53.memorySignatureScanConfig_61.uint_0, characterAccountConfig_.int_140);
					if (num75 != characterAccountConfig_.assaultOrKillerInfo_0.uint_0 || characterAccountConfig_.assaultOrKillerInfo_0.int_0 <= 0)
					{
						if (characterAccountConfig_.assaultOrKillerInfo_0.uint_0 != num75 && num75 == 0)
						{
							Class71.smethod_52(characterAccountConfig_, "<color=yellow>KÕt thóc cõu s\u00b8t");
							characterAccountConfig_.assaultOrKillerInfo_0.uint_0 = num75;
							num17 = Class85.smethod_3(Form1.characterAccountConfig_1, int_5);
							if (num17 < 0)
							{
								return;
							}
							Form1.characterAccountConfig_1[num17].assaultOrKillerInfo_0 = characterAccountConfig_.assaultOrKillerInfo_0;
						}
						else
						{
							characterAccountConfig_.assaultOrKillerInfo_0.uint_0 = num75;
							if (num75 != 0)
							{
								characterAccountConfig_.assaultOrKillerInfo_0.int_0 = Class35.smethod_8(characterAccountConfig_, num75);
								num72 = num20 + (uint)(characterAccountConfig_.assaultOrKillerInfo_0.int_0 * (int)Class53.memorySignatureScanConfig_15.uint_0);
								if (Class22.smethod_30(num72 + Class53.memorySignatureScanConfig_50.uint_0, characterAccountConfig_.int_140) != 0)
								{
									characterAccountConfig_.assaultOrKillerInfo_0.uint_2 = Class22.smethod_30(num73 + Class53.memorySignatureScanConfig_62.uint_0, characterAccountConfig_.int_140);
									characterAccountConfig_.assaultOrKillerInfo_0.string_0 = Class22.smethod_28(num73 + Class53.memorySignatureScanConfig_60.uint_0, characterAccountConfig_.int_140, 16);
									string text3 = Class35.string_1[Convert.ToByte(characterAccountConfig_.assaultOrKillerInfo_0.uint_2 == 2)];
									if (Form1.int_21 > 0)
									{
										Class71.smethod_57(characterAccountConfig_, Class35.string_2[0].Replace("XXX", characterAccountConfig_.assaultOrKillerInfo_0.string_0).Replace("YYY", text3));
										Thread.Sleep(100);
									}
									if (Form1.int_19 > 0)
									{
										Class71.smethod_52(characterAccountConfig_, "<color=green>" + characterAccountConfig_.assaultOrKillerInfo_0.string_0 + "<color=white> " + text3 + " <color=red>cõu s\u00b8t<color=white> víi b¹n.");
										Thread.Sleep(100);
									}
									if (Form1.int_20 > 0)
									{
										Class71.smethod_57(characterAccountConfig_, Class35.string_3.Replace("XXX", characterAccountConfig_.assaultOrKillerInfo_0.string_0).Replace("YYY", text3));
										Thread.Sleep(100);
									}
								}
							}
						}
					}
					flag2 = true;
					goto IL_2139;
					IL_2139:
					if (characterAccountConfig_.int_123 > 0 && int_4 <= 0 && !characterAccountConfig_.bool_24)
					{
						int_4 = int_5;
						new Thread(smethod_4).Start();
					}
					break;
				}
				continue;
			}
			Class13.smethod_2(characterAccountConfig_, bool_0: false);
			num7++;
			if (num7 < 4)
			{
				Thread.Sleep(100);
				continue;
			}
			flag4 = flag4 || num23 == 0 || num30 <= 1;
			if (num30 <= 1)
			{
				Thread.Sleep(300);
				num2 = Class10.smethod_27();
				long_8 = num2;
				continue;
			}
			long num76 = Class10.smethod_28(num2);
			if (characterAccountConfig_.int_97 <= 0 && (Form1.int_43 <= 0 || Form1.int_42 <= 0) && num76 > 10000L)
			{
				Class22.smethod_4(characterAccountConfig_.uint_4, 32u);
				Thread.Sleep(600);
				if (num2 > 0L && num76 > 15000L)
				{
					Class71.smethod_108(characterAccountConfig_);
				}
				if (0 <= Class90.smethod_0(characterAccountConfig_))
				{
					Class90.smethod_8(characterAccountConfig_);
				}
			}
			num6 = -1;
		}
	}

	private static void smethod_4()
	{
		int num = int_4;
		long long_ = 0L;
		CharacterAccountConfig characterAccountConfig_ = default(CharacterAccountConfig);
		while (true)
		{
			try
			{
				Thread.Sleep(500);
				int num2 = Class85.smethod_3(Form1.characterAccountConfig_1, num);
				if (num2 < 0)
				{
					break;
				}
				if (!Class10.bool_0 && Form1.characterAccountConfig_1[num2].bool_25 && Form1.characterAccountConfig_1[num2].int_123 > 0)
				{
					characterAccountConfig_ = Form1.characterAccountConfig_1[num2];
					if (!characterAccountConfig_.bool_24 || int_4 > 0)
					{
						Class71.smethod_52(characterAccountConfig_, "<color=yellow>Cõu s\u00b8t theo danh s\u00b8ch: <color=green>BËt");
						Form1.characterAccountConfig_1[num2].bool_24 = true;
						int_4 = 0;
					}
					if (characterAccountConfig_.string_18 == null || characterAccountConfig_.string_18.Length == 0)
					{
						continue;
					}
					uint num3 = Class22.smethod_30(Class53.memorySignatureScanConfig_11.uint_0, characterAccountConfig_.int_140);
					uint num4 = num3 + Class53.memorySignatureScanConfig_30.uint_0;
					uint num5 = Class22.smethod_30(num3 + Class53.memorySignatureScanConfig_13.uint_0, characterAccountConfig_.int_140);
					uint num6 = Class22.smethod_30(Class53.memorySignatureScanConfig_14.uint_0, characterAccountConfig_.int_140);
					uint num7 = num6 + num5 * Class53.memorySignatureScanConfig_15.uint_0;
					int num8 = (int)Class22.smethod_30(num7 + Class53.memorySignatureScanConfig_43.uint_0, characterAccountConfig_.int_140);
					int num9 = (int)Class22.smethod_30(num7 + Class53.memorySignatureScanConfig_55.uint_0, characterAccountConfig_.int_140);
					int num10 = (int)Class22.smethod_30(num7 + Class53.memorySignatureScanConfig_50.uint_0, characterAccountConfig_.int_140);
					if (num8 > 0 && num10 != 0 && num9 != 0 && num9 != 10 && num9 != 21)
					{
						if (Class10.smethod_28(long_) <= 1500L)
						{
							continue;
						}
						string text = Class68.smethod_7(characterAccountConfig_);
						if (text != null)
						{
							characterAccountConfig_.assaultOrKillerInfo_0.uint_2 = Class22.smethod_30(num4 + Class53.memorySignatureScanConfig_62.uint_0, characterAccountConfig_.int_140);
							if (characterAccountConfig_.assaultOrKillerInfo_0.uint_2 < 2)
							{
								Class71.smethod_57(characterAccountConfig_, "Revenge('" + text + "')");
								Thread.Sleep(300);
								long_ = Class10.smethod_27();
							}
						}
					}
					else
					{
						Thread.Sleep(600);
					}
					continue;
				}
				Form1.characterAccountConfig_1[num2].bool_24 = false;
				Class71.smethod_52(characterAccountConfig_, "<color=yellow>Cõu s\u00b8t theo danh s\u00b8ch: <color=green>T¾t");
				break;
			}
			catch
			{
			}
		}
	}
}
