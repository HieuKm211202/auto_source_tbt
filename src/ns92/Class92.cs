using System;
using System.Threading;
using ns0;
using ns10;
using ns109;
using ns22;
using ns53;
using ns61;
using ns63;
using ns71;
using ns85;

namespace ns92;

internal class Class92
{
	private struct BossHintPoint
	{
		public uint[] pos;

		public string hintText;
	}

	private struct Struct26
	{
		public int mapId;

		public BossHintPoint[] hintPoints;
	}

	private static Struct26[] struct26_0 = null;

	public static int[] int_0 = new int[4]
	{
		Class63.smethod_4("KenhKhac", 0, "1"),
		Class63.smethod_4("PhongTan", 0, "1"),
		Class63.smethod_4("KenhBang", 0, "0"),
		Class63.smethod_4("BaoTime", 0, "6")
	};

	public static int int_1 = Class63.smethod_4("Chitiet", 0, "1");

	public static int int_2 = 0;

	private static void smethod_0()
	{
		struct26_0 = new Struct26[20]
		{
			new Struct26
			{
				mapId = 11,
				hintPoints = new BossHintPoint[5]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 104331u, 168956u },
						hintText = "h\u00adíng §«ng 3h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 95117u, 156468u },
						hintText = "h\u00adíng T©y 9h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 105984u, 156160u },
						hintText = "h\u00adíng B¾c 12h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 93185u, 167606u },
						hintText = "h\u00adíng Nam 6h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 95864u, 169290u },
						hintText = "h\u00adíng Nam 6h"
					}
				}
			},
			new Struct26
			{
				mapId = 78,
				hintPoints = new BossHintPoint[4]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 52944u, 110528u },
						hintText = "h\u00adíng §«ng 3h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 44781u, 100252u },
						hintText = "h\u00adíng T©y 9h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 44107u, 108478u },
						hintText = "h\u00adíng Nam 6h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 56183u, 99832u },
						hintText = "h\u00adíng B¾c 12h"
					}
				}
			},
			new Struct26
			{
				mapId = 1,
				hintPoints = new BossHintPoint[4]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 56614u, 107990u },
						hintText = "h\u00adíng §«ng 3h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 45682u, 97230u },
						hintText = "h\u00adíng T©y 9h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 45480u, 105060u },
						hintText = "h\u00adíng Nam 6h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 57213u, 100338u },
						hintText = "h\u00adíng B¾c 12h"
					}
				}
			},
			new Struct26
			{
				mapId = 176,
				hintPoints = new BossHintPoint[4]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 56406u, 108168u },
						hintText = "h\u00adíng §«ng 3h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 38075u, 89742u },
						hintText = "h\u00adíng T©y, th\u00b8p 9h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 40348u, 106798u },
						hintText = "h\u00adíng Nam 6h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 54400u, 89670u },
						hintText = "h\u00adíng B¾c 12h"
					}
				}
			},
			new Struct26
			{
				mapId = 37,
				hintPoints = new BossHintPoint[4]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 56790u, 108850u },
						hintText = "h\u00adíng §«ng 3h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 50946u, 90646u },
						hintText = "h\u00adíng T©y 9h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 48043u, 105904u },
						hintText = "h\u00adíng Nam 6h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 63221u, 89086u },
						hintText = "h\u00adíng B¾c 12h"
					}
				}
			},
			new Struct26
			{
				mapId = 80,
				hintPoints = new BossHintPoint[4]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 56380u, 106646u },
						hintText = "h\u00adíng §«ng 3h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 50917u, 92768u },
						hintText = "h\u00adíng T©y 9h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 48429u, 104024u },
						hintText = "h\u00adíng Nam 6h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 62131u, 93666u },
						hintText = "h\u00adíng B¾c 12h"
					}
				}
			},
			new Struct26
			{
				mapId = 162,
				hintPoints = new BossHintPoint[4]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 56839u, 107064u },
						hintText = "h\u00adíng §«ng 3h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 43559u, 100304u },
						hintText = "h\u00adíng T©y 9h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 45153u, 108673u },
						hintText = "h\u00adíng Nam 6h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 54425u, 95510u },
						hintText = "h\u00adíng B¾c 12h"
					}
				}
			},
			new Struct26
			{
				mapId = 202,
				hintPoints = new BossHintPoint[3]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 54716u, 94681u },
						hintText = "cöa vµo rÏ tr\u00b8i ch¹y h\u00adíng nam"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 48950u, 88552u },
						hintText = "cöa vµo rÏ ph¶i ch¹y h\u00adíng b¾c 12h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 48896u, 97056u },
						hintText = "ch¹y h\u00adíng 9h xuèng cuèi ®éng"
					}
				}
			},
			new Struct26
			{
				mapId = 204,
				hintPoints = new BossHintPoint[3]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 57958u, 110566u },
						hintText = "cæng vµo rÏ tr\u00b8i ch¹y h\u00adíng nam"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 48160u, 112371u },
						hintText = "ë trung t©m ®éng"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 45066u, 109081u },
						hintText = "ë cuèi ®éng"
					}
				}
			},
			new Struct26
			{
				mapId = 198,
				hintPoints = new BossHintPoint[2]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 49547u, 90264u },
						hintText = "gÇn cæng vµo"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 52053u, 98092u },
						hintText = "cæng vµo rÏ ph¶i ®Õn trung t©m"
					}
				}
			},
			new Struct26
			{
				mapId = 199,
				hintPoints = new BossHintPoint[4]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 57289u, 95424u },
						hintText = "h\u00adíng ®«ng"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 46190u, 93965u },
						hintText = "h\u00adíng 12h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 51624u, 103140u },
						hintText = "h\u00adíng 6h ë cuèi ®éng"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 54092u, 97144u },
						hintText = "trung t©m"
					}
				}
			},
			new Struct26
			{
				mapId = 181,
				hintPoints = new BossHintPoint[3]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 51331u, 94268u },
						hintText = "gÇn cæng vµo ch¹y lªn h\u00adíng 12h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 48624u, 98846u },
						hintText = "ë trung t©m ®éng"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 45286u, 96712u },
						hintText = "cuèi ®éng gÇn cæng Vò Di s¬n"
					}
				}
			},
			new Struct26
			{
				mapId = 205,
				hintPoints = new BossHintPoint[4]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 53649u, 108120u },
						hintText = "gÇn cæng vµo"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 50342u, 102822u },
						hintText = "ë gÇn t©m ®éng"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 47928u, 99394u },
						hintText = "ë kháang gi÷a t©m vµ cuèi ®éng"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 41450u, 98906u },
						hintText = "cuèi ®éng"
					}
				}
			},
			new Struct26
			{
				mapId = 224,
				hintPoints = new BossHintPoint[5]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 55232u, 90952u },
						hintText = "ch¹y lªn h\u00adíng 12h ®iÓm trªn cïng"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 58192u, 97258u },
						hintText = "cöa KHL lªn cÇu 2 rÏ ph¶i h\u00adíng 3h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 46911u, 96784u },
						hintText = "cöa KHL lªn cÇu 1 rÏ tr\u00b8i h\u00adíng 9h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 51892u, 95128u },
						hintText = "cöa KHL lªn cÇu ®Õn gÇn trung t©m"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 53794u, 103654u },
						hintText = "cöa KHL lªn cÇu 2 rÏ ph¶i"
					}
				}
			},
			new Struct26
			{
				mapId = 336,
				hintPoints = new BossHintPoint[3]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 38781u, 100227u },
						hintText = "gÇn bÕn 1"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 44935u, 97010u },
						hintText = "gÇn bÕn 2"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 49826u, 93790u },
						hintText = "gÇn bÕn 3"
					}
				}
			},
			new Struct26
			{
				mapId = 225,
				hintPoints = new BossHintPoint[6]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 49972u, 105038u },
						hintText = "gÇn Cam ChÝnh C«, cöa gi÷a ch¹y h\u00adíng 3h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 45906u, 107350u },
						hintText = "gÇn D\u00ad¬ng Phong DËt, cöa gi÷a rÏ tr\u00b8i"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 45520u, 111178u },
						hintText = "cöa gi÷a rÏ tr\u00b8i ch¹y ®Õn cuèi ®\u00adêng rÏ tr\u00b8i 6h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 40840u, 104004u },
						hintText = "gÇn Vò NhÊt ThÕ, cöa gi÷a rÏ tr\u00b8i ch¹y 12h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 45642u, 100100u },
						hintText = "gÇn Hµ Sinh Vong, cöa gi÷a rÏ ph¶i ch¹y 12h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 51283u, 103064u },
						hintText = "gÇn cöa ®éng ngßai biªn cïng h\u00adíng 3h"
					}
				}
			},
			new Struct26
			{
				mapId = 226,
				hintPoints = new BossHintPoint[3]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 51034u, 101218u },
						hintText = "gÇn trªn cïng h\u00adíng 12h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 55614u, 103074u },
						hintText = "gÇn trung t©m"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 60145u, 102942u },
						hintText = "gÇn gãc d\u00adíi h\u00adíng 3h"
					}
				}
			},
			new Struct26
			{
				mapId = 227,
				hintPoints = new BossHintPoint[3]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 43388u, 101212u },
						hintText = "gÇn trªn cïng h\u00adíng 12h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 50872u, 103450u },
						hintText = "gÇn trung t©m"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 53596u, 97876u },
						hintText = "ngßai biªn h\u00adíng 3h cña trung t©m"
					}
				}
			},
			new Struct26
			{
				mapId = 321,
				hintPoints = new BossHintPoint[3]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 40558u, 74636u },
						hintText = "thuéc cæng trªn h\u00adíng 12h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 40558u, 87112u },
						hintText = "khu vùc gÇn trung t©m"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 40558u, 99588u },
						hintText = "thuéc cæng d\u00adíi h\u00adíng 6h"
					}
				}
			},
			new Struct26
			{
				mapId = 321,
				hintPoints = new BossHintPoint[3]
				{
					new BossHintPoint
					{
						pos = new uint[2] { 57741u, 100794u },
						hintText = "thuéc cæng trªn h\u00adíng 12h"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 57741u, 116013u },
						hintText = "khu vùc gÇn trung t©m"
					},
					new BossHintPoint
					{
						pos = new uint[2] { 57741u, 131232u },
						hintText = "thuéc cæng d\u00adíi h\u00adíng 6h"
					}
				}
			}
		};
	}

	public static string smethod_1(int int_3, uint[] uint_0)
	{
		if (struct26_0 == null)
		{
			smethod_0();
		}
		int num = 0;
		int num2;
		while (true)
		{
			if (num < struct26_0.Length)
			{
				if (int_3 != struct26_0[num].mapId)
				{
					num++;
					continue;
				}
				num2 = -1;
				long num3 = 0L;
				for (int i = 0; i < struct26_0[num].hintPoints.Length; i++)
				{
					long num4 = Class61.smethod_18(uint_0, struct26_0[num].hintPoints[i].pos);
					if (num2 < 0 || num4 < num3)
					{
						num2 = i;
						num3 = num4;
					}
				}
				if (0 <= num2)
				{
					break;
				}
			}
			return string.Empty;
		}
		return " " + struct26_0[num].hintPoints[num2].hintText;
	}

	public static void smethod_2()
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
						Form1.characterAccountConfig_1[num].bool_46 = false;
					}
					break;
				}
				if (!flag)
				{
					if (Form1.characterAccountConfig_1[num].bool_46)
					{
						break;
					}
					Form1.characterAccountConfig_1[num].bool_46 = true;
					flag = true;
				}
				smethod_3(int_);
			}
			catch
			{
			}
			Thread.Sleep(300);
		}
	}

	private static void smethod_3(int int_3)
	{
		int int_4 = 0;
		byte[] array = new byte[4];
		byte[] array2 = new byte[40];
		CharacterAccountConfig characterAccountConfig = default(CharacterAccountConfig);
		uint num = 0u;
		int num2 = 0;
		string[] array3 = new string[5] { " (Kim) ", " (Méc) ", " (Thñy) ", " (Háa) ", " (Thæ) " };
		long long_ = 0L;
		int num3 = 0;
		uint[] array4 = null;
		string text = string.Empty;
		while (true)
		{
			Thread.Sleep(800);
			int num4 = Class85.smethod_3(Form1.characterAccountConfig_1, int_3);
			if (Class10.bool_0 || num4 < 0 || !Form1.characterAccountConfig_1[num4].bool_25)
			{
				break;
			}
			characterAccountConfig = Form1.characterAccountConfig_1[num4];
			if (characterAccountConfig.int_1 > 0 && characterAccountConfig.int_20[0] <= 0)
			{
				Class22.ReadProcessMemory(characterAccountConfig.int_140, Class53.memorySignatureScanConfig_27.uint_0, array, 4, ref int_4);
				int num5 = BitConverter.ToInt32(array, 0);
				if (num2 == num5)
				{
					uint uint_ = characterAccountConfig.uint_7 + Class53.memorySignatureScanConfig_9.uint_0 + Class53.memorySignatureScanConfig_10.uint_0 + 4;
					Class22.ReadProcessMemory(characterAccountConfig.int_140, uint_, array, 4, ref int_4);
					int num6 = BitConverter.ToInt32(array, 0);
					if (num6 > 1)
					{
						uint num7 = Class22.smethod_30(Class53.memorySignatureScanConfig_11.uint_0, characterAccountConfig.int_140);
						uint num8 = Class22.smethod_30(num7 + Class53.memorySignatureScanConfig_13.uint_0, characterAccountConfig.int_140) * Class53.memorySignatureScanConfig_15.uint_0;
						uint num9 = Class22.smethod_30(Class53.memorySignatureScanConfig_14.uint_0, characterAccountConfig.int_140);
						uint num10 = num9 + num8;
						Class22.ReadProcessMemory(characterAccountConfig.int_140, num10 + Class53.memorySignatureScanConfig_43.uint_0, array, 4, ref int_4);
						int num11 = BitConverter.ToInt32(array, 0);
						if (num11 > 0)
						{
							if (Class10.smethod_28(long_) < int_0[3] * 1000)
							{
								continue;
							}
							uint[] array5 = new uint[2]
							{
								Class22.smethod_30(num10 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig.int_140),
								Class22.smethod_30(num10 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig.int_140)
							};
							uint[] array6 = new uint[2];
							int num12 = 0;
							for (uint num13 = 1u; num13 < 256; num13++)
							{
								if (num13 % 50 == 0)
								{
									Thread.Sleep(100);
								}
								if (num != 0)
								{
									num13 = num;
								}
								if (num6 <= num12)
								{
									break;
								}
								uint num14 = num9 + num13 * Class53.memorySignatureScanConfig_15.uint_0;
								Class22.ReadProcessMemory(characterAccountConfig.int_140, num14 + Class53.memorySignatureScanConfig_16.uint_0, array, 4, ref int_4);
								if (array[0] != 0)
								{
									num12++;
									Class22.ReadProcessMemory(characterAccountConfig.int_140, num14 + Class53.memorySignatureScanConfig_50.uint_0, array, 4, ref int_4);
									if (BitConverter.ToInt32(array, 0) > 0)
									{
										Class22.ReadProcessMemory(characterAccountConfig.int_140, num14 + Class53.memorySignatureScanConfig_52.uint_0, array, 4, ref int_4);
										if (BitConverter.ToInt32(array, 0) == 0)
										{
											Class22.ReadProcessMemory(characterAccountConfig.int_140, num14 + Class53.memorySignatureScanConfig_55.uint_0, array, 4, ref int_4);
											int num15 = BitConverter.ToInt32(array, 0);
											if (num15 != 10 && num15 != 21)
											{
												Class22.ReadProcessMemory(characterAccountConfig.int_140, num14, array, 4, ref int_4);
												int num16 = BitConverter.ToInt32(array, 0);
												if (num16 > 0)
												{
													Class22.ReadProcessMemory(characterAccountConfig.int_140, num14 + Class53.memorySignatureScanConfig_26.uint_0 + 8, array, 4, ref int_4);
													int num17 = BitConverter.ToInt32(array, 0);
													if (num17 > 0)
													{
														Class22.ReadProcessMemory(characterAccountConfig.int_140, num14 + Class53.memorySignatureScanConfig_26.uint_0 + 12, array, 4, ref int_4);
														int num18 = BitConverter.ToInt32(array, 0);
														if (num18 >= 16)
														{
															Class22.ReadProcessMemory(characterAccountConfig.int_140, num14 + Class53.memorySignatureScanConfig_51.uint_0, array, 4, ref int_4);
															int num19 = BitConverter.ToInt32(array, 0);
															if (num19 > 0)
															{
																Class22.ReadProcessMemory(characterAccountConfig.int_140, num14 + Class53.memorySignatureScanConfig_53.uint_0, array, 4, ref int_4);
																int num20 = BitConverter.ToInt32(array, 0);
																if (num20 >= 0 && num20 <= 4)
																{
																	Class22.ReadProcessMemory(characterAccountConfig.int_140, num14 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, array, 4, ref int_4);
																	array6[0] = BitConverter.ToUInt32(array, 0);
																	Class22.ReadProcessMemory(characterAccountConfig.int_140, num14 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, array, 4, ref int_4);
																	array6[1] = BitConverter.ToUInt32(array, 0);
																	Class22.ReadProcessMemory(characterAccountConfig.int_140, num14 + Class53.memorySignatureScanConfig_45.uint_0, array, 4, ref int_4);
																	long num21 = BitConverter.ToInt32(array, 0);
																	Class22.ReadProcessMemory(characterAccountConfig.int_140, num14 + Class53.memorySignatureScanConfig_47.uint_0, array, 4, ref int_4);
																	long num22 = BitConverter.ToInt32(array, 0);
																	Class22.ReadProcessMemory(characterAccountConfig.int_140, num14 + Class53.memorySignatureScanConfig_16.uint_0, array2, array2.Length, ref int_4);
																	string text2 = Class0.smethod_3(array2);
																	Class22.ReadProcessMemory(characterAccountConfig.int_140, characterAccountConfig.uint_7 + Class53.memorySignatureScanConfig_28.uint_0 + Class53.memorySignatureScanConfig_29.uint_0, array2, array2.Length, ref int_4);
																	string text3 = Class0.smethod_3(array2);
																	Class61.smethod_18(array5, array6);
																	num = num13;
																	double num23 = 0.0;
																	if ((ulong)num22 > 0uL)
																	{
																		num23 = 100L * num21 / num22;
																	}
																	string text4 = text2 + array3[num20] + num23 + "% (" + num21 + " )" + text3 + " (" + array6[0] / 256 + "," + array6[1] / 512 + ")";
																	if (int_1 > 0)
																	{
																		if (num3 != num16 || array4 == null || Class61.smethod_18(array4, array5) > 1500000L)
																		{
																			num3 = num16;
																			array4 = new uint[2]
																			{
																				array5[0],
																				array5[1]
																			};
																			text = smethod_1(num5, array6);
																		}
																		if (text != null)
																		{
																			text4 += text;
																		}
																	}
																	if (int_0[0] > 0)
																	{
																		Class71.smethod_52(characterAccountConfig, "* " + text4);
																		Thread.Sleep(300);
																	}
																	if (int_0[1] > 0)
																	{
																		Class71.smethod_57(characterAccountConfig, "Chat('CH_CHATROOM', '(lvd)" + text4 + "')");
																		Thread.Sleep(300);
																	}
																	if (int_0[2] > 0)
																	{
																		Class71.smethod_57(characterAccountConfig, "Chat('CH_TONG', '(lvd)" + text4 + "')");
																		Thread.Sleep(300);
																	}
																	long_ = Class10.smethod_27();
																	break;
																}
															}
														}
													}
												}
											}
										}
									}
								}
								if (num != 0)
								{
									num = 0u;
									num13 = 0u;
									num12 = 0;
								}
							}
						}
						else
						{
							num = 0u;
							long_ = 0L;
						}
					}
					else
					{
						num = 0u;
						long_ = 0L;
					}
				}
				else
				{
					num2 = num5;
					num = 0u;
					long_ = 0L;
				}
			}
			else
			{
				num = 0u;
				long_ = 0L;
			}
		}
	}
}
