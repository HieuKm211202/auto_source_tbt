using System;
using System.Threading;
using ns0;
using ns10;
using ns109;
using ns13;
using ns2;
using ns22;
using ns27;
using ns33;
using ns35;
using ns42;
using ns43;
using ns50;
using ns53;
using ns55;
using ns61;
using ns63;
using ns68;
using ns71;
using ns79;
using ns81;
using ns85;
using ns86;
using ns87;
using ns9;
using ns90;

namespace ns66;

internal class Class66
{
	public struct PhongKyWaypointGroup
	{
		public uint[,] Waypoints;
	}

	public struct PhongKyLocation
	{
		public uint[,] MainRoute;

		public PhongKyWaypointGroup[] SubRoutes;
	}

	public static uint[,] uint_0;

	private static uint[,] uint_1;

	public static uint[,] uint_2;

	public static uint[,] uint_3;

	public static uint[,] uint_4;

	public static uint[,] uint_5;

	public static uint[,] uint_6;

	public static uint[,] uint_7;

	public static uint[,] uint_8;

	public static uint[,] uint_9;

	public static uint[,] uint_10;

	public static uint[,] uint_11;

	public static uint[,] uint_12;

	public static uint[,] uint_13;

	public static uint[,] uint_14;

	public static uint[,] uint_15;

	public static uint[,] uint_16;

	public static uint[,] uint_17;

	public static uint[,] uint_18;

	private static PhongKyLocation[] phongKyLocation_0;

	private static uint[,] uint_19;

	private static uint[,] uint_20;

	public static int int_0;

	private static uint[] uint_21;

	private static int int_1;

	private static uint[,] uint_22;

	public static int[] int_2;

	private static int[] int_3;

	private static bool bool_0;

	static Class66()
	{
		uint[,] array_ = new uint[75, 2];
		Class9.smethod_4(array_, 303055);
		uint_0 = array_;
		uint_1 = new uint[1, 2] { { 47466u, 101100u } };
		uint_2 = new uint[1, 2] { { 46174u, 101042u } };
		uint_3 = new uint[1, 2] { { 44960u, 100568u } };
		uint_4 = new uint[1, 2] { { 43137u, 98444u } };
		uint[,] array_2 = new uint[4, 2];
		Class9.smethod_4(array_2, 303793);
		uint_5 = array_2;
		uint[,] array_3 = new uint[7, 2];
		Class9.smethod_4(array_3, 303834);
		uint_6 = array_3;
		uint_7 = new uint[1, 2] { { 41631u, 97034u } };
		uint[,] array_4 = new uint[2, 2];
		Class9.smethod_4(array_4, 303931);
		uint_8 = array_4;
		uint[,] array_5 = new uint[6, 2];
		Class9.smethod_4(array_5, 303956);
		uint_9 = array_5;
		uint[,] array_6 = new uint[46, 2];
		Class9.smethod_4(array_6, 304013);
		uint_10 = array_6;
		uint[,] array_7 = new uint[3, 2];
		Class9.smethod_4(array_7, 304391);
		uint_11 = array_7;
		uint_12 = new uint[1, 2] { { 46647u, 97022u } };
		uint[,] array_8 = new uint[2, 2];
		Class9.smethod_4(array_8, 304456);
		uint_13 = array_8;
		uint_14 = new uint[1, 2] { { 45124u, 94694u } };
		uint[,] array_9 = new uint[2, 2];
		Class9.smethod_4(array_9, 304513);
		uint_15 = array_9;
		uint[,] array_10 = new uint[3, 2];
		Class9.smethod_4(array_10, 304538);
		uint_16 = array_10;
		uint_17 = new uint[1, 2] { { 44045u, 90830u } };
		uint_18 = new uint[1, 2] { { 43062u, 89548u } };
		phongKyLocation_0 = new PhongKyLocation[2]
		{
			new PhongKyLocation
			{
				MainRoute = uint_0,
				SubRoutes = new PhongKyWaypointGroup[9]
				{
					new PhongKyWaypointGroup
					{
						Waypoints = uint_1
					},
					new PhongKyWaypointGroup
					{
						Waypoints = uint_2
					},
					new PhongKyWaypointGroup
					{
						Waypoints = uint_3
					},
					new PhongKyWaypointGroup
					{
						Waypoints = uint_4
					},
					new PhongKyWaypointGroup
					{
						Waypoints = uint_5
					},
					new PhongKyWaypointGroup
					{
						Waypoints = uint_6
					},
					new PhongKyWaypointGroup
					{
						Waypoints = uint_7
					},
					new PhongKyWaypointGroup
					{
						Waypoints = uint_8
					},
					new PhongKyWaypointGroup
					{
						Waypoints = uint_9
					}
				}
			},
			new PhongKyLocation
			{
				MainRoute = uint_10,
				SubRoutes = new PhongKyWaypointGroup[8]
				{
					new PhongKyWaypointGroup
					{
						Waypoints = uint_11
					},
					new PhongKyWaypointGroup
					{
						Waypoints = uint_12
					},
					new PhongKyWaypointGroup
					{
						Waypoints = uint_13
					},
					new PhongKyWaypointGroup
					{
						Waypoints = uint_14
					},
					new PhongKyWaypointGroup
					{
						Waypoints = uint_15
					},
					new PhongKyWaypointGroup
					{
						Waypoints = uint_16
					},
					new PhongKyWaypointGroup
					{
						Waypoints = uint_17
					},
					new PhongKyWaypointGroup
					{
						Waypoints = uint_18
					}
				}
			}
		};
		uint[,] array_11 = new uint[23, 2];
		Class9.smethod_4(array_11, 304723);
		uint_19 = array_11;
		uint[,] array_12 = new uint[107, 2];
		Class9.smethod_4(array_12, 304917);
		uint_20 = array_12;
		int_0 = 0;
		uint_21 = new uint[2] { 41792u, 82048u };
		int_1 = 0;
		uint[,] array_13 = new uint[55, 2];
		Class9.smethod_4(array_13, 305811);
		uint_22 = array_13;
		int_2 = new int[2]
		{
			Class63.smethod_4("flagChodoiPT1", 0, "1"),
			Class63.smethod_4("flagChodoiPT2", 0, "150")
		};
		int_3 = new int[3] { 393, 394, 395 };
		bool_0 = false;
	}

	public static void smethod_0(int int_4)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool bool_ = false;
		long long_ = 0L;
		int num = 0;
		int int_5 = 0;
		byte[] array = null;
		int num2 = -1;
		int num3 = -1;
		int num4 = -1;
		int int_6 = 0;
		int num5 = 1;
		int num6 = 1;
		int num7 = -1;
		int num8 = -1;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int[] array2 = null;
		uint[] array3 = null;
		uint[,] uint_ = null;
		uint[,] array4 = null;
		uint[,] uint_2 = null;
		CharacterAccountConfig characterAccountConfig_ = default(CharacterAccountConfig);
		new Random();
		int int_7 = -1;
		bool bool_2 = false;
		bool flag4 = false;
		bool flag5 = false;
		while (true)
		{
			Thread.Sleep(200);
			int num13 = Class85.smethod_3(Form1.characterAccountConfig_1, int_4);
			if (Class10.bool_0 || num13 < 0)
			{
				break;
			}
			characterAccountConfig_ = Form1.characterAccountConfig_1[num13];
			if (!characterAccountConfig_.bool_25 || characterAccountConfig_.int_20[0] <= 0 || characterAccountConfig_.int_20[1] <= 0)
			{
				break;
			}
			uint num14 = Class22.smethod_30(Class53.memorySignatureScanConfig_11.uint_0, characterAccountConfig_.int_140);
			uint num15 = Class22.smethod_30(num14 + Class53.memorySignatureScanConfig_13.uint_0, characterAccountConfig_.int_140);
			uint num16 = Class22.smethod_30(Class53.memorySignatureScanConfig_14.uint_0, characterAccountConfig_.int_140);
			uint num17 = num16 + num15 * Class53.memorySignatureScanConfig_15.uint_0;
			int num18 = (int)Class22.smethod_30(num17 + Class53.memorySignatureScanConfig_55.uint_0, characterAccountConfig_.int_140);
			int num19 = (int)Class22.smethod_30(num17 + Class53.memorySignatureScanConfig_50.uint_0, characterAccountConfig_.int_140);
			int num20 = (int)Class22.smethod_30(Class53.memorySignatureScanConfig_27.uint_0, characterAccountConfig_.int_140);
			int num21 = Class87.smethod_39(characterAccountConfig_);
			uint[] array5;
			if (num19 != 0 && num18 != 0 && num20 != 0 && num21 > 1)
			{
				if (Class87.smethod_12(characterAccountConfig_) > 0)
				{
					if (Form1.int_128 > 0)
					{
						Class22.WriteProcessMemory(characterAccountConfig_.int_140, num17 + Class53.memorySignatureScanConfig_251.uint_0, Class53.byte_0, Class53.byte_0.Length, ref int_5);
					}
				}
				else if (num18 != 10 && num18 != 21)
				{
					Class61.smethod_29(characterAccountConfig_, bool_0: false);
					int num22 = (int)Class22.smethod_30(num17 + Class53.memorySignatureScanConfig_43.uint_0, characterAccountConfig_.int_140);
					array5 = new uint[2]
					{
						Class22.smethod_30(num17 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_.int_140),
						Class22.smethod_30(num17 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_.int_140)
					};
					if (array5[0] == 0 || array5[1] == 0)
					{
						continue;
					}
					if (387 <= num20 && num20 <= 389)
					{
						num = 0;
						flag = false;
						flag2 = false;
						if (num22 <= 0)
						{
							Class61.smethod_3(characterAccountConfig_, ref flag5);
							num = 0;
							num3 = -1;
							num4 = -1;
							array3 = null;
							uint_ = null;
							array4 = null;
							array2 = null;
							flag3 = false;
							if (characterAccountConfig_.bool_4)
							{
								num9 = 0;
							}
							bool_ = true;
							smethod_2(characterAccountConfig_);
							continue;
						}
						int num29;
						while (true)
						{
							if (array3 != null)
							{
								int num23 = num3;
								if (flag3)
								{
									num23 = num4;
								}
								array = Class10.smethod_47("#" + num9 + " #" + num10 + " #" + num23 + "(" + array3[0] + "," + array3[1] + ")");
								Class22.WriteProcessMemory(characterAccountConfig_.int_140, num17 + Class53.memorySignatureScanConfig_89.uint_0, array, array.Length, ref int_5);
							}
							array5 = new uint[2]
							{
								Class22.smethod_30(num17 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_.int_140),
								Class22.smethod_30(num17 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_.int_140)
							};
							if (flag4 != characterAccountConfig_.bool_4)
							{
								uint_ = null;
								flag4 = characterAccountConfig_.bool_4;
							}
							if (characterAccountConfig_.bool_4)
							{
								if (uint_ == null || num3 < 0 || uint_.GetLength(0) <= num3)
								{
									num2 = smethod_6(ref uint_, ref uint_2, array5, bool_, int_7);
									bool_ = false;
									num7 = uint_.GetLength(0);
									long num24 = Class61.smethod_18(array5, new uint[2]
									{
										uint_[num7 - 1, 0],
										uint_[num7 - 1, 1]
									});
									long num25 = Class61.smethod_18(array5, new uint[2]
									{
										uint_[0, 0],
										uint_[0, 1]
									});
									num5 = ((num24 >= num25 || num9 >= characterAccountConfig_.int_21) ? 1 : (-1));
									num3 = Class61.smethod_20(uint_, array5);
									array2 = null;
									flag3 = false;
								}
								if (characterAccountConfig_.bool_4 && characterAccountConfig_.int_21 <= num9 && uint_ != null && uint_.GetLength(0) - 1 <= num3)
								{
									break;
								}
								if (flag3)
								{
									if (array4 == null || num4 < 0 || array4.GetLength(0) <= num4)
									{
										uint_ = null;
										continue;
									}
									goto IL_07d1;
								}
								if (uint_ == null || uint_.GetLength(0) <= num3 || num3 < 0)
								{
									uint_ = null;
									continue;
								}
								goto IL_07f5;
							}
							if (int_0 == characterAccountConfig_.int_139 || uint_ == null)
							{
								num13 = Class85.smethod_3(Form1.characterAccountConfig_1, int_4);
								if (num13 < 0)
								{
									goto end_IL_0c79;
								}
								characterAccountConfig_ = Form1.characterAccountConfig_1[num13];
								num2 = 0;
								int_0 = 0;
								if (characterAccountConfig_.int_34 > 0 && characterAccountConfig_.uint_3 != null && characterAccountConfig_.uint_3.GetLength(0) > 0)
								{
									uint_ = characterAccountConfig_.uint_2;
									array4 = characterAccountConfig_.uint_3;
									if (uint_ == null || uint_.GetLength(0) == 0)
									{
										uint_ = new uint[1, 2] { { 49523u, 99244u } };
									}
								}
								else
								{
									uint_ = uint_19;
									array4 = uint_20;
								}
								num7 = uint_.GetLength(0);
								num8 = array4.GetLength(0);
								num3 = Class61.smethod_20(uint_, array5);
								num4 = Class61.smethod_20(array4, array5);
								array2 = null;
								long num26 = Class61.smethod_21(uint_, array5);
								long num27 = Class61.smethod_21(array4, array5);
								flag3 = num26 > num27;
							}
							array3 = (flag3 ? new uint[2]
							{
								array4[num4, 0],
								array4[num4, 1]
							} : new uint[2]
							{
								uint_[num3, 0],
								uint_[num3, 1]
							});
							long num28 = Class61.smethod_18(array5, array3);
							if (num28 <= 1000000L)
							{
								if (num11 == 0)
								{
									Class13.smethod_2(characterAccountConfig_, bool_0: false);
									num11 = 1;
								}
								if (num28 <= 22500L)
								{
									num11 = 0;
									if (flag3)
									{
										num4++;
										if (num8 <= num4)
										{
											num4 = 0;
										}
										uint[] uint_3 = new uint[2]
										{
											array4[num4, 0],
											array4[num4, 1]
										};
										num29 = smethod_4(characterAccountConfig_, ref int_6, uint_3, 280, bool_2);
										num9 += num29;
										if (num29 <= 0)
										{
											if (num29 < 0)
											{
												Class71.smethod_52(characterAccountConfig_, Class0.smethod_2("<color=yellow>Hết thời gian làm nhiệm vụ tín sứ."));
												goto end_IL_0c79;
											}
											if (int_6 > 0)
											{
												Class87.smethod_31(characterAccountConfig_, "_bad_" + num9, bool_0: false);
											}
										}
										else
										{
											Class87.smethod_31(characterAccountConfig_, "_good_" + num9, bool_0: false);
										}
									}
									else
									{
										num3++;
										if (num7 <= num3)
										{
											flag3 = true;
											num4 = 0;
										}
									}
									num12++;
									if (num12 < 5)
									{
										continue;
									}
									goto IL_0a7f;
								}
								goto IL_0a87;
							}
							goto IL_0ab6;
						}
						num29 = smethod_3(characterAccountConfig_);
						if (num29 < 0)
						{
							Class71.smethod_52(characterAccountConfig_, Class0.smethod_2("<color=yellow>Hết thời gian làm nhiệm vụ tín sứ."));
							break;
						}
						continue;
					}
					if (num22 > 0)
					{
						if (Class71.smethod_3(characterAccountConfig_, Class71.uint_19, 4) > 0 && num < 3)
						{
							num++;
							Class27.smethod_7(characterAccountConfig_, 80, "t©m");
						}
						else
						{
							Class61.smethod_14(characterAccountConfig_);
						}
						continue;
					}
					if (num20 != 80 && num20 != 37)
					{
						if (Class71.smethod_3(characterAccountConfig_, Class71.uint_19, 4) > 0 && num < 5)
						{
							num++;
							Class27.smethod_7(characterAccountConfig_, 80, "t©y");
						}
						else
						{
							Class50.smethod_5(characterAccountConfig_, 80);
						}
						continue;
					}
					if (characterAccountConfig_.bool_5 && !flag2)
					{
						flag2 = Class33.smethod_3(characterAccountConfig_, Form1.int_106 <= 0) > 0;
						continue;
					}
					uint[] array6 = Class42.smethod_11(array5, num20, "DÞch quan", bool_0: false);
					if (flag)
					{
						Class50.smethod_2(characterAccountConfig_, "tÝn sø|Muèn");
						Thread.Sleep(600);
						num12 = 0;
					}
					else
					{
						if (Class55.smethod_0(characterAccountConfig_, array6) <= 0)
						{
							continue;
						}
						num12++;
						uint[] uint_4 = null;
						int num30 = Class2.smethod_15(characterAccountConfig_, "Þch quan", ref uint_4, 3, bool_0: false);
						if (num30 <= 0)
						{
							if (num12 > 5)
							{
								Class61.smethod_12(characterAccountConfig_);
								num12 = 0;
							}
						}
						else
						{
							flag = smethod_1(characterAccountConfig_, num30, uint_4) > 0;
						}
					}
				}
				else
				{
					flag = false;
					flag5 = false;
					num10++;
					Thread.Sleep(150);
				}
			}
			else if (num21 <= 1)
			{
				flag5 = false;
			}
			continue;
			IL_0ab6:
			if (!Class13.smethod_3(characterAccountConfig_) || Class10.smethod_28(long_) > 6000L)
			{
				Class13.smethod_1(characterAccountConfig_, array3);
				long_ = Class10.smethod_27();
			}
			num11 = 0;
			continue;
			IL_07d1:
			array3 = new uint[2]
			{
				array4[num4, 0],
				array4[num4, 1]
			};
			goto IL_0817;
			IL_0a7f:
			num12 = 0;
			continue;
			IL_07f5:
			array3 = new uint[2]
			{
				uint_[num3, 0],
				uint_[num3, 1]
			};
			goto IL_0817;
			IL_0a87:
			num11++;
			if (num11 > 20)
			{
				Class61.smethod_12(characterAccountConfig_, bool_0: false);
				num11 = 0;
			}
			Class71.smethod_61(characterAccountConfig_, array3);
			Thread.Sleep(100);
			continue;
			IL_0817:
			long num31 = Class61.smethod_18(array5, array3);
			if (num31 <= 1000000L)
			{
				if (num11 == 0)
				{
					Class13.smethod_2(characterAccountConfig_, bool_0: false);
					num11 = 1;
				}
				if (num31 <= 22500L)
				{
					num11 = 0;
					if (flag3)
					{
						int num32 = 0;
						if (num9 < characterAccountConfig_.int_21)
						{
							num32 = smethod_4(characterAccountConfig_, ref int_6, null, 280, bool_2);
						}
						num9 += num32;
						if (num32 <= 0)
						{
							if (num32 < 0)
							{
								Class71.smethod_52(characterAccountConfig_, Class0.smethod_2("<color=yellow>Hết thời gian làm nhiệm vụ tín sứ."));
								break;
							}
							if (int_6 > 0)
							{
								Class87.smethod_31(characterAccountConfig_, "_bad_" + num9, bool_0: false);
							}
						}
						else
						{
							Class87.smethod_31(characterAccountConfig_, "_good_" + num9, bool_0: false);
						}
						if (characterAccountConfig_.int_21 <= num9)
						{
							num6 = -1;
						}
						num4 += num6;
						int length = array4.GetLength(0);
						if (num4 >= 0 && length > 1)
						{
							if (length <= num4)
							{
								num4 = length - 2;
								num6 = -1;
							}
						}
						else
						{
							flag3 = false;
						}
					}
					else
					{
						if (uint_2 == null)
						{
							continue;
						}
						int num33 = -1;
						if (num9 < characterAccountConfig_.int_21)
						{
							for (int i = 0; i < uint_2.GetLength(0); i++)
							{
								if (uint_2[i, 0] != array3[0] || uint_2[i, 1] != array3[1])
								{
									continue;
								}
								bool flag6 = false;
								if (array2 != null)
								{
									for (int j = 0; j < array2.Length; j++)
									{
										if (array2[j] == i)
										{
											flag6 = true;
											break;
										}
									}
								}
								if (!flag6)
								{
									num33 = i;
								}
								break;
							}
						}
						if (0 > num33)
						{
							num3 += num5;
							continue;
						}
						array4 = phongKyLocation_0[num2].SubRoutes[num33].Waypoints;
						Class10.smethod_38(ref array2, num33);
						flag3 = true;
						num4 = Class61.smethod_20(array4, array5);
						num6 = 1;
					}
				}
				else
				{
					num11++;
					if (num11 > 15)
					{
						Class61.smethod_12(characterAccountConfig_, bool_0: false);
						num11 = 0;
					}
					Class71.smethod_61(characterAccountConfig_, array3);
					Thread.Sleep(100);
				}
			}
			else
			{
				if (!Class13.smethod_3(characterAccountConfig_) || Class10.smethod_28(long_) > 6000L)
				{
					Class13.smethod_1(characterAccountConfig_, array3);
					long_ = Class10.smethod_27();
				}
				num11 = 0;
			}
			continue;
			end_IL_0c79:
			break;
		}
		Class71.smethod_52(characterAccountConfig_, Class0.smethod_2("<color=yellow>Kết thúc chạy Phong kỳ."));
	}

	private static int smethod_1(CharacterAccountConfig characterAccountConfig_0, int int_4, uint[] uint_23 = null)
	{
		int int_5 = 0;
		byte[] array = null;
		uint num = Class22.smethod_30(Class53.memorySignatureScanConfig_11.uint_0, characterAccountConfig_0.int_140);
		uint num2 = Class22.smethod_30(num + Class53.memorySignatureScanConfig_13.uint_0, characterAccountConfig_0.int_140);
		uint num3 = Class22.smethod_30(Class53.memorySignatureScanConfig_14.uint_0, characterAccountConfig_0.int_140);
		uint num4 = num3 + num2 * Class53.memorySignatureScanConfig_15.uint_0;
		int num5 = 0;
		int num6 = 0;
		string[] array2 = new string[3] { "giao", "xãa|xo\u00b8|hñy|huû", "b»ng|®ång|nhËn" };
		while (true)
		{
			int num7 = Class85.smethod_3(Form1.characterAccountConfig_1, characterAccountConfig_0.int_139);
			if (Class10.bool_0 || num7 < 0)
			{
				break;
			}
			characterAccountConfig_0 = Form1.characterAccountConfig_1[num7];
			if (characterAccountConfig_0.bool_25 && characterAccountConfig_0.int_20[0] > 0 && characterAccountConfig_0.int_20[1] > 0)
			{
				Class90.smethod_8(characterAccountConfig_0);
				int num8 = 0;
				while (uint_23 != null && num8 < 10)
				{
					uint[] array3 = new uint[2]
					{
						Class22.smethod_30(num4 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
						Class22.smethod_30(num4 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
					};
					if (Class61.smethod_18(array3, uint_23) < 22500L)
					{
						break;
					}
					Class71.smethod_61(characterAccountConfig_0, uint_23);
					Thread.Sleep(300);
					num8++;
				}
				array = BitConverter.GetBytes(int_4);
				Class22.WriteProcessMemory(characterAccountConfig_0.int_140, num4 + Class53.memorySignatureScanConfig_72.uint_0, array, array.Length, ref int_5);
				Thread.Sleep(300);
				num8 = 0;
				while (true)
				{
					if (Class90.smethod_0(characterAccountConfig_0) < 0)
					{
						Thread.Sleep(150);
						num8++;
						if (num8 > 10)
						{
							num5++;
							if (num5 <= 3)
							{
								break;
							}
							Class61.smethod_12(characterAccountConfig_0);
							return -1;
						}
						continue;
					}
					Thread.Sleep(300);
					Class90.smethod_5(characterAccountConfig_0, 0);
					Thread.Sleep(300);
					num8 = 0;
					while (Class90.smethod_0(characterAccountConfig_0) < 0 && num8 < 10)
					{
						Thread.Sleep(100 + Class90.int_0);
						num8++;
					}
					Thread.Sleep(300);
					if (array2.Length <= num6)
					{
						num6 = array2.Length - 1;
					}
					string[] array4 = array2[num6].ToLower().Split('|');
					int num9 = Class90.smethod_0(characterAccountConfig_0);
					num8 = Class90.smethod_1(characterAccountConfig_0, num9);
					int num10 = -1;
					for (int i = 0; i < num8; i++)
					{
						string string_ = Class90.smethod_3(characterAccountConfig_0, i, num9, 128);
						for (int j = 0; j < array4.Length; j++)
						{
							if (Class10.smethod_2(string_, array4[j]))
							{
								num6++;
								num10 = i;
								break;
							}
						}
						if (0 <= num10)
						{
							break;
						}
					}
					if (num10 < 0)
					{
						num10 = num6 switch
						{
							1 => 2, 
							0 => 1, 
							_ => 0, 
						};
					}
					Class90.smethod_5(characterAccountConfig_0, num10);
					Thread.Sleep(600);
					Class90.smethod_5(characterAccountConfig_0, 0);
					Thread.Sleep(600);
					if (num6 < 3)
					{
						break;
					}
					Class90.smethod_8(characterAccountConfig_0);
					return 1;
				}
				continue;
			}
			return 0;
		}
		return 0;
	}

	private static int smethod_2(CharacterAccountConfig characterAccountConfig_0)
	{
		int int_ = 0;
		byte[] array = null;
		uint[] uint_ = new uint[2] { 50338u, 100212u };
		long long_ = 0L;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		while (true)
		{
			Thread.Sleep(200);
			int num4 = Class85.smethod_3(Form1.characterAccountConfig_1, characterAccountConfig_0.int_139);
			if (Class10.bool_0 || num4 < 0)
			{
				break;
			}
			characterAccountConfig_0 = Form1.characterAccountConfig_1[num4];
			if (characterAccountConfig_0.bool_25 && characterAccountConfig_0.int_20[0] > 0 && characterAccountConfig_0.int_20[1] > 0)
			{
				uint num5 = Class22.smethod_30(Class53.memorySignatureScanConfig_11.uint_0, characterAccountConfig_0.int_140);
				uint num6 = Class22.smethod_30(num5 + Class53.memorySignatureScanConfig_13.uint_0, characterAccountConfig_0.int_140);
				uint num7 = Class22.smethod_30(Class53.memorySignatureScanConfig_14.uint_0, characterAccountConfig_0.int_140);
				uint num8 = num7 + num6 * Class53.memorySignatureScanConfig_15.uint_0;
				int num9 = (int)Class22.smethod_30(Class53.memorySignatureScanConfig_27.uint_0, characterAccountConfig_0.int_140);
				int num10 = (int)Class22.smethod_30(num8 + Class53.memorySignatureScanConfig_43.uint_0, characterAccountConfig_0.int_140);
				if (num10 <= 0 && num9 >= 387 && num9 <= 389)
				{
					int num11 = 0;
					while (true)
					{
						Class90.smethod_8(characterAccountConfig_0);
						uint[] array2 = new uint[2]
						{
							Class22.smethod_30(num8 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
							Class22.smethod_30(num8 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
						};
						long num12 = Class61.smethod_18(array2, uint_);
						if (num12 <= 1000000L)
						{
							Class13.smethod_2(characterAccountConfig_0, bool_0: false);
							if (num12 <= 22500L)
							{
								uint[] array3 = null;
								int num13 = Class2.smethod_15(characterAccountConfig_0, "DÞch quan", ref array3, 3, bool_0: false, 300);
								if (num13 > 0)
								{
									Class90.smethod_8(characterAccountConfig_0);
									array = BitConverter.GetBytes(num13);
									Class22.WriteProcessMemory(characterAccountConfig_0.int_140, num8 + Class53.memorySignatureScanConfig_72.uint_0, array, array.Length, ref int_);
									num = 0;
									while (Class90.smethod_0(characterAccountConfig_0) < 0)
									{
										Thread.Sleep(150);
										num++;
										if (num <= 10)
										{
											continue;
										}
										goto IL_01cb;
									}
									Thread.Sleep(300);
									bool flag = false;
									int num14 = Class90.smethod_0(characterAccountConfig_0);
									num = Class90.smethod_1(characterAccountConfig_0, num14);
									string string_ = "nhiÖm v";
									if (num2 > 0 || num3 > 1)
									{
										string_ = "khu ";
									}
									for (int i = 0; i < num; i++)
									{
										string string_2 = Class90.smethod_3(characterAccountConfig_0, i, num14, 128);
										if (Class10.smethod_2(string_2, string_))
										{
											Class90.smethod_5(characterAccountConfig_0, i);
											Thread.Sleep(300 + Class90.int_0);
											flag = true;
											num2++;
											break;
										}
									}
									if (!flag)
									{
										Class90.smethod_5(characterAccountConfig_0, 0);
										Thread.Sleep(300 + Class90.int_0);
										num3++;
									}
									Class90.smethod_8(characterAccountConfig_0);
									if (num2 < 2)
									{
										break;
									}
									return 1;
								}
								Class61.smethod_12(characterAccountConfig_0);
								break;
							}
							Class71.smethod_61(characterAccountConfig_0, uint_);
							Thread.Sleep(100);
							break;
						}
						if (!Class13.smethod_3(characterAccountConfig_0) || Class10.smethod_28(long_) > 6000L)
						{
							Class13.smethod_1(characterAccountConfig_0, uint_);
							long_ = Class10.smethod_27();
						}
						break;
						IL_01cb:
						num11++;
						if (num11 > 3)
						{
							Class61.smethod_12(characterAccountConfig_0);
							break;
						}
					}
					continue;
				}
				return 1;
			}
			return 0;
		}
		return 0;
	}

	private static int smethod_3(CharacterAccountConfig characterAccountConfig_0)
	{
		int num = 0;
		int int_ = 0;
		int num2 = 0;
		int num3 = 0;
		long long_ = 0L;
		byte[] array = null;
		while (true)
		{
			Thread.Sleep(200);
			int num4 = Class85.smethod_3(Form1.characterAccountConfig_1, characterAccountConfig_0.int_139);
			if (Class10.bool_0 || num4 < 0)
			{
				break;
			}
			characterAccountConfig_0 = Form1.characterAccountConfig_1[num4];
			if (characterAccountConfig_0.bool_25 && characterAccountConfig_0.int_20[0] > 0 && characterAccountConfig_0.int_20[1] > 0)
			{
				string[] array2 = Class87.smethod_26(characterAccountConfig_0, 6u);
				if (array2 != null)
				{
					for (int i = 0; i < array2.Length; i++)
					{
						if (array2[i] != null && 0 <= Class10.smethod_1(array2[i], "hÕt thêi gian"))
						{
							for (int j = 0; j < 6; j++)
							{
								Class87.smethod_31(characterAccountConfig_0, "_bad", bool_0: false);
							}
							Class90.smethod_8(characterAccountConfig_0);
							return -1;
						}
					}
				}
				uint num5 = Class22.smethod_30(Class53.memorySignatureScanConfig_11.uint_0, characterAccountConfig_0.int_140);
				uint num6 = Class22.smethod_30(num5 + Class53.memorySignatureScanConfig_13.uint_0, characterAccountConfig_0.int_140);
				uint num7 = Class22.smethod_30(Class53.memorySignatureScanConfig_14.uint_0, characterAccountConfig_0.int_140);
				uint num8 = num7 + num6 * Class53.memorySignatureScanConfig_15.uint_0;
				uint[] array3 = new uint[2]
				{
					Class22.smethod_30(num8 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
					Class22.smethod_30(num8 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
				};
				long num9 = Class61.smethod_18(array3, uint_21);
				if (num9 > 1000000L)
				{
					if (num3 <= 0)
					{
						if (!Class13.smethod_3(characterAccountConfig_0) || Class10.smethod_28(long_) > 6000L)
						{
							Class13.smethod_1(characterAccountConfig_0, uint_21);
							long_ = Class10.smethod_27();
						}
						continue;
					}
					return 0;
				}
				Class13.smethod_2(characterAccountConfig_0, bool_0: false);
				if (num9 > 22500L)
				{
					Class71.smethod_61(characterAccountConfig_0, uint_21);
					Thread.Sleep(100);
					continue;
				}
				num = 0;
				int num10 = 0;
				uint[] array4 = null;
				int num11 = Class2.smethod_15(characterAccountConfig_0, "C\u00b8nh tr|B", ref array4, 3, bool_0: false);
				if (num11 <= 0)
				{
					array = new byte[80];
					long num12 = 0L;
					long num13 = 0L;
					uint num14 = 0u;
					byte[] array5 = new byte[4];
					uint num15 = characterAccountConfig_0.uint_7 + Class53.memorySignatureScanConfig_9.uint_0 + Class53.memorySignatureScanConfig_10.uint_0 + 4;
					Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num15, array5, 4, ref int_);
					int num16 = BitConverter.ToInt32(array5, 0);
					int num17 = (int)Class22.smethod_30(num5 + Class53.memorySignatureScanConfig_13.uint_0, characterAccountConfig_0.int_140);
					int num18 = 0;
					for (uint num19 = 1u; num19 < 256; num19++)
					{
						if (num16 <= num18)
						{
							break;
						}
						if (num19 == num17)
						{
							num18++;
							continue;
						}
						uint num20 = num7 + num19 * Class53.memorySignatureScanConfig_15.uint_0;
						Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num20 + Class53.memorySignatureScanConfig_16.uint_0, array5, 4, ref int_);
						if (array5[0] == 0)
						{
							continue;
						}
						num18++;
						Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num20 + Class53.memorySignatureScanConfig_50.uint_0, array5, 4, ref int_);
						if (BitConverter.ToInt32(array5, 0) > 0 && Class22.smethod_30(num20 + Class53.memorySignatureScanConfig_52.uint_0, characterAccountConfig_0.int_140) == 3)
						{
							uint[] array6 = new uint[2]
							{
								Class22.smethod_30(num20 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
								Class22.smethod_30(num20 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
							};
							num13 = Class61.smethod_18(array3, array6);
							if (num13 < 90000L && (num14 == 0 || num13 < num12))
							{
								num14 = num19;
								num12 = num13;
								array4 = new uint[2]
								{
									array6[0],
									array6[1]
								};
							}
						}
					}
					if (num14 == 0)
					{
						if (num3 <= 0)
						{
							num3++;
							continue;
						}
						Class61.smethod_12(characterAccountConfig_0);
						return 0;
					}
					num11 = (int)num14;
				}
				do
				{
					IL_04b2:
					Class90.smethod_8(characterAccountConfig_0);
					if (Class2.smethod_17(characterAccountConfig_0, num11))
					{
						array = BitConverter.GetBytes(num11);
						Class22.WriteProcessMemory(characterAccountConfig_0.int_140, num8 + Class53.memorySignatureScanConfig_72.uint_0, array, array.Length, ref int_);
						num2 = 0;
						while (Class90.smethod_0(characterAccountConfig_0) < 0)
						{
							Thread.Sleep(150);
							num2++;
							if (num2 <= 10)
							{
								continue;
							}
							goto IL_04a5;
						}
						Thread.Sleep(300);
						num2 = Class90.smethod_1(characterAccountConfig_0);
						num = 0;
						num10++;
						if (num10 <= 1 || num2 <= 1)
						{
							Class90.smethod_5(characterAccountConfig_0, 0);
							if (num10 <= 1)
							{
								goto IL_04b2;
							}
						}
						Class90.smethod_5(characterAccountConfig_0, 1);
						Thread.Sleep(600);
						Class90.smethod_5(characterAccountConfig_0, 0);
						return 1;
					}
					return 0;
					IL_04a5:
					num++;
				}
				while (num <= 3);
				Class61.smethod_12(characterAccountConfig_0);
				continue;
			}
			return 0;
		}
		return 0;
	}

	private static int smethod_4(CharacterAccountConfig characterAccountConfig_0, ref int int_4, uint[] uint_23 = null, int int_5 = 280, bool bool_1 = false)
	{
		string string_ = "trinh";
		int[] array = null;
		if (int_4 > 0)
		{
			array = new int[1] { int_4 };
		}
		uint[] array2 = null;
		uint num = Class22.smethod_30(Class53.memorySignatureScanConfig_11.uint_0, characterAccountConfig_0.int_140);
		uint num2 = Class22.smethod_30(num + Class53.memorySignatureScanConfig_13.uint_0, characterAccountConfig_0.int_140);
		uint num3 = Class22.smethod_30(Class53.memorySignatureScanConfig_14.uint_0, characterAccountConfig_0.int_140);
		uint num4 = num3 + num2 * Class53.memorySignatureScanConfig_15.uint_0;
		int num5 = 0;
		int int_6 = 0;
		uint[] array3 = new uint[2]
		{
			Class22.smethod_30(num4 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
			Class22.smethod_30(num4 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
		};
		if (uint_23 != null)
		{
			int_5 = (int)Math.Sqrt(Class61.smethod_18(array3, uint_23));
			if (int_5 < 150)
			{
				int_5 = 150;
			}
		}
		int_4 = Class2.smethod_15(characterAccountConfig_0, string_, ref array2, 3, bool_0: false, int_5, array);
		if (int_4 > 0)
		{
			Class90.ModalDialogTextBox.SetDialogText(characterAccountConfig_0);
			byte[] bytes = BitConverter.GetBytes(int_4);
			long num6 = Class35.smethod_25(characterAccountConfig_0);
			long num7 = Class35.smethod_26(characterAccountConfig_0);
			uint[] array4 = null;
			uint[] uint_24 = Class61.smethod_5(array3, array2, 400);
			array4 = ((uint_23 == null || int_5 <= 200) ? Class61.smethod_5(array2, array3, -400) : uint_23);
			string empty = string.Empty;
			long num8 = 0L;
			long long_ = 0L;
			while (!Class10.bool_0)
			{
				Thread.Sleep(10);
				int num9 = (int)Class22.smethod_30(num4 + Class53.memorySignatureScanConfig_55.uint_0, characterAccountConfig_0.int_140);
				if (num9 != 0 && num9 != 10 && num9 != 21)
				{
					if (Class10.smethod_28(long_) > 300L)
					{
						uint[] array5 = new uint[2]
						{
							Class22.smethod_30(num4 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
							Class22.smethod_30(num4 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
						};
						long num10 = Class61.smethod_18(array5, uint_24);
						if (num10 > 11500L)
						{
							Class71.smethod_61(characterAccountConfig_0, uint_24);
						}
						else
						{
							Class71.smethod_61(characterAccountConfig_0, array4);
							num8 = Class10.smethod_27();
						}
						long_ = Class10.smethod_27();
						Thread.Sleep(100);
					}
					if (!bool_1)
					{
						Class22.WriteProcessMemory(characterAccountConfig_0.int_140, num4 + Class53.memorySignatureScanConfig_72.uint_0, bytes, bytes.Length, ref int_6);
					}
					empty = Class90.ModalDialogTextBox.GetDialogText(characterAccountConfig_0).ToLower();
					long num11 = Class35.smethod_25(characterAccountConfig_0);
					long num12 = Class35.smethod_26(characterAccountConfig_0);
					if (bool_1)
					{
						num6 = num11 + 1L;
					}
					if (num6 == num11 && num7 == num12)
					{
						if (!(empty != string.Empty) && !Class90.ModalDialogTextBox.IsDialogOpen(characterAccountConfig_0) && Class2.smethod_17(characterAccountConfig_0, int_4))
						{
							if (num8 > 0L && Class10.smethod_28(num8) > 1700L)
							{
								Class22.smethod_4(characterAccountConfig_0.uint_4, 32u);
								break;
							}
							continue;
						}
						num5 = Convert.ToByte(0 <= Class10.smethod_1(empty, "®· ®".ToLower()));
						break;
					}
					num5 = 1;
					break;
				}
				return 0;
			}
			Class71.smethod_61(characterAccountConfig_0, array4);
			Thread.Sleep(100);
			if (num5 <= 0)
			{
				string text = Class87.smethod_22(characterAccountConfig_0);
				if (text != null && 0 <= Class10.smethod_1(text, "hÕt thêi"))
				{
					Class87.smethod_23(characterAccountConfig_0, "0K..");
					num5 = -1;
				}
			}
			int_1 = characterAccountConfig_0.int_139;
			new Thread(smethod_5).Start();
			return num5;
		}
		return 0;
	}

	private static void smethod_5()
	{
		int num = Class85.smethod_3(Form1.characterAccountConfig_1, int_1);
		int_1 = 0;
		if (num < 0)
		{
			return;
		}
		CharacterAccountConfig account = Form1.characterAccountConfig_1[num];
		while (true)
		{
			for (int i = 0; i < 20; i++)
			{
				if (!Class90.ModalDialogTextBox.IsDialogOpen(account))
				{
					break;
				}
				Class22.smethod_4(account.uint_4, 32u);
				Thread.Sleep(500);
			}
			Class22.smethod_4(account.uint_4, 32u);
			Thread.Sleep(500);
			if (Class90.ModalDialogTextBox.IsDialogOpen(account))
			{
				Class22.smethod_4(account.uint_4, 27u);
				Thread.Sleep(500);
				continue;
			}
			break;
		}
	}

	private static int smethod_6(ref uint[,] uint_23, ref uint[,] uint_24, uint[] uint_25, bool bool_1, int int_4 = -1)
	{
		int num = phongKyLocation_0.Length;
		int num2 = -1;
		uint_23 = null;
		uint_24 = null;
		Random random = new Random();
		if (!bool_1 && 0 > int_4)
		{
			long num3 = -1L;
			for (int i = 0; i < num; i++)
			{
				long num4 = Class61.smethod_21(phongKyLocation_0[i].MainRoute, uint_25);
				if (num2 < 0 || num4 < num3)
				{
					num2 = i;
					num3 = num4;
				}
			}
		}
		else
		{
			while (num2 < 0 || num <= num2)
			{
				num2 = random.Next(-1, num);
			}
			if (0 <= int_4)
			{
				num2 = int_4;
			}
		}
		uint_23 = phongKyLocation_0[num2].MainRoute;
		if (phongKyLocation_0[num2].SubRoutes != null && phongKyLocation_0[num2].SubRoutes.GetLength(0) > 0)
		{
			uint_24 = new uint[phongKyLocation_0[num2].SubRoutes.GetLength(0), 2];
			for (int j = 0; j < uint_24.GetLength(0); j++)
			{
				uint[,] waypoints = phongKyLocation_0[num2].SubRoutes[j].Waypoints;
				uint[] array = new uint[2]
				{
					waypoints[0, 0],
					waypoints[0, 1]
				};
				int num5 = Class61.smethod_20(uint_23, array);
				uint_24[j, 0] = uint_23[num5, 0];
				uint_24[j, 1] = uint_23[num5, 1];
			}
		}
		return num2;
	}

	public static void smethod_7(int int_4)
	{
		try
		{
			smethod_9(int_4);
		}
		catch
		{
		}
	}

	private static int smethod_8(int int_4)
	{
		int num = 0;
		while (true)
		{
			if (num < int_3.Length)
			{
				if (int_4 == int_3[num])
				{
					break;
				}
				num++;
				continue;
			}
			return -1;
		}
		return num;
	}

	private static void smethod_9(int int_4)
	{
		int num = 11;
		string object_ = "Thµnh §«";
		string string_ = "nam";
		uint[] array = new uint[2] { 96638u, 162816u };
		uint[] array2 = new uint[2] { 96559u, 162841u };
		int num2 = 0;
		uint[] uint_ = null;
		string string_2 = "DÞch quan";
		uint num3 = 0u;
		bool flag = false;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		string text = "B¶o r\u00ad¬ng ";
		string text2 = "B¶o Khè Thñ Hé Gi¶ ";
		int num8 = 0;
		int num9 = 0;
		int num10 = -1;
		int[] array3 = null;
		uint[,] array4 = new uint[9, 2];
		Class9.smethod_4(array4, 299506);
		uint[,] array5 = array4;
		long long_ = 0L;
		long long_2 = 0L;
		long long_3 = 0L;
		int num11 = 0;
		long long_4 = 0L;
		long num12 = 0L;
		long num13 = 0L;
		long num14 = 0L;
		uint[] array6 = null;
		uint[] array7 = null;
		int num15 = 0;
		int num16 = -1;
		int num17 = -1;
		int int_5 = 0;
		byte[] byte_ = new byte[4];
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		uint[] array8 = null;
		uint[] array9 = null;
		int num18 = -1;
		int num19 = -1;
		int num20 = 0;
		int num21 = 0;
		byte[] array10 = new byte[2];
		CharacterAccountConfig characterAccountConfig = default(CharacterAccountConfig);
		while (true)
		{
			IL_2109:
			Thread.Sleep(200);
			int num22 = Class85.smethod_3(Form1.characterAccountConfig_1, int_4);
			if (Class10.bool_0 || num22 < 0)
			{
				break;
			}
			characterAccountConfig = Form1.characterAccountConfig_1[num22];
			uint num25;
			int num28;
			string object_2;
			uint[] array11;
			int num30;
			int num41;
			if (!flag4)
			{
				if (!characterAccountConfig.bool_25 || characterAccountConfig.int_20[0] <= 0 || characterAccountConfig.int_20[1] > 0)
				{
					break;
				}
				uint num23 = Class22.smethod_30(Class53.memorySignatureScanConfig_11.uint_0, characterAccountConfig.int_140);
				uint num24 = Class22.smethod_30(num23 + Class53.memorySignatureScanConfig_13.uint_0, characterAccountConfig.int_140) * Class53.memorySignatureScanConfig_15.uint_0;
				num25 = Class22.smethod_30(Class53.memorySignatureScanConfig_14.uint_0, characterAccountConfig.int_140);
				num3 = num25 + num24;
				int num26 = (int)Class22.smethod_30(num3 + Class53.memorySignatureScanConfig_55.uint_0, characterAccountConfig.int_140);
				int num27 = (int)Class22.smethod_30(num3 + Class53.memorySignatureScanConfig_50.uint_0, characterAccountConfig.int_140);
				num28 = (int)Class22.smethod_30(Class53.memorySignatureScanConfig_27.uint_0, characterAccountConfig.int_140);
				int num29 = Class87.smethod_39(characterAccountConfig);
				if (num27 == 0 || num26 == 0 || num28 == 0 || num26 == 10 || num26 == 21 || num29 <= 1)
				{
					continue;
				}
				num30 = (int)Class22.smethod_30(num3 + Class53.memorySignatureScanConfig_43.uint_0, characterAccountConfig.int_140);
				int num31 = Class87.smethod_12(characterAccountConfig);
				if ((characterAccountConfig.int_139 != Class79.characterAccountConfig_0.int_139 && characterAccountConfig.int_139 != Class43.characterSyncSnapshot_0.int_0) || (num31 != 1 && num31 != 2))
				{
					object_2 = Class22.smethod_28(characterAccountConfig.uint_7 + Class53.memorySignatureScanConfig_28.uint_0 + Class53.memorySignatureScanConfig_29.uint_0, characterAccountConfig.int_140, 60);
					array11 = new uint[2]
					{
						Class22.smethod_30(num3 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig.int_140),
						Class22.smethod_30(num3 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig.int_140)
					};
					if (num16 != num28 || num17 != num30)
					{
						num16 = num28;
						num17 = num30;
						flag2 = false;
						num20 = 0;
					}
					Class22.ReadProcessMemory(Class10.int_1, Class10.uint_1 + Class53.uint_1 * 4, array10, 2, ref int_5);
					num15 = 0;
					if (smethod_8(num28) < 0)
					{
						flag3 = false;
						goto IL_0dcf;
					}
					flag = false;
					if (num30 != 0)
					{
						if (array3 == null)
						{
							string dialogText = Class90.ModalDialogTextBox.GetDialogText(characterAccountConfig);
							if (Class10.smethod_1(dialogText, "t×m Tiªu Tr") > 0)
							{
								flag3 = true;
							}
							string[] array12 = Class87.smethod_26(characterAccountConfig, 16u);
							if (array12 != null)
							{
								int num32 = 0;
								int[] array13 = new int[5];
								for (int i = 0; i < array12.Length; i++)
								{
									if (array12[i] == null)
									{
										continue;
									}
									string text3 = array12[i];
									int num33 = text3.IndexOf("thø tù");
									if (num33 <= 0)
									{
										continue;
									}
									num32 = 0;
									for (int j = num33; j < text3.Length; j++)
									{
										if (num32 < array13.Length && '0' < text3[j] && text3[j] <= '9')
										{
											array13[num32] = (byte)text3[j] - 48;
											num32++;
										}
									}
									break;
								}
								if (num32 == array13.Length)
								{
									string text4 = null;
									array3 = new int[array13.Length];
									for (int k = 0; k < array13.Length; k++)
									{
										text4 = text4 + array13[k] + " ";
										array3[k] = array13[k];
									}
									Class35.smethod_50(characterAccountConfig, text4);
									num9 = 0;
								}
								if (!flag3)
								{
									int num34 = Class2.smethod_13(characterAccountConfig, "Tiªu TrÊn", 3);
									if (num34 <= 0)
									{
										continue;
									}
									flag3 = true;
								}
							}
							else if (!flag3)
							{
								continue;
							}
						}
						while (!flag3 && (array3 == null || array3.Length > num9))
						{
							if (0 <= num18)
							{
								Form1.int_62 = num18;
								num18 = -1;
							}
							string[] array15;
							if (array3 == null)
							{
								string text5 = Class35.smethod_12(characterAccountConfig);
								if (text5 != string.Empty)
								{
									string[] array14 = Class35.smethod_12(characterAccountConfig).Split(' ');
									if (array14.Length > 4)
									{
										string object_3 = array14[4] + " thµnh c«ng";
										array15 = Class87.smethod_26(characterAccountConfig, 32u);
										if (array15 != null)
										{
											int num35 = 0;
											while (num35 < array15.Length)
											{
												if (Class10.smethod_1(array15[num35], object_3) <= 0)
												{
													num35++;
													continue;
												}
												goto IL_05e2;
											}
										}
									}
								}
								goto IL_2109;
							}
							goto IL_0620;
							IL_05e2:
							array3 = new int[5];
							for (int l = 0; l < array3.Length; l++)
							{
								array3[l] = Class10.smethod_11(array15[l]);
							}
							num9 = 6;
							flag3 = true;
						}
						if (num18 < 0)
						{
							num18 = Form1.int_62;
							Form1.int_62 = 0;
						}
						if (Class10.smethod_28(long_2) > 15000L)
						{
							Class71.smethod_52(characterAccountConfig, "<color=yellow>§èi thäai Tiªu trÊn tr¶ nhiÖm vô !");
							long_2 = Class10.smethod_27();
						}
						array7 = new uint[2] { 44352u, 78144u };
						long num36 = Class61.smethod_18(array11, array7);
						if (num36 <= 60000L)
						{
							if (num36 <= 22500L)
							{
								int num37 = Class2.smethod_13(characterAccountConfig, "Tiªu TrÊn", 3);
								if (num37 <= 0)
								{
									num4++;
									if (num4 > 10)
									{
										num4 = 0;
										Class61.smethod_12(characterAccountConfig);
									}
									Thread.Sleep(300);
									continue;
								}
								Class90.smethod_8(characterAccountConfig);
								Class90.ModalDialogTextBox.SetDialogText(characterAccountConfig);
								if (array10[0] > 0 && array10[1] > 0)
								{
									byte[] bytes = BitConverter.GetBytes(num37);
									Class22.WriteProcessMemory(characterAccountConfig.int_140, num3 + Class53.memorySignatureScanConfig_72.uint_0, bytes, 4, ref int_5);
									Thread.Sleep(600);
								}
								int num38 = 0;
								while (true)
								{
									if (!Class10.bool_0)
									{
										if (!Class90.ModalDialogTextBox.IsDialogOpen(characterAccountConfig))
										{
											if (0 > Class90.smethod_0(characterAccountConfig))
											{
												if (num38 <= 10)
												{
													num38++;
													Thread.Sleep(100);
													continue;
												}
												Class61.smethod_12(characterAccountConfig);
												break;
											}
										}
										else
										{
											Class90.ModalDialogTextBox.CloseDialog(characterAccountConfig);
										}
									}
									if (num6 > 200)
									{
										if (num6 == 201)
										{
											string string_3 = "i ra|KÕt thóc";
											Class90.smethod_6(characterAccountConfig, string_3);
										}
									}
									else
									{
										string string_4 = "trao th|KÕt thóc";
										int num39 = Class90.smethod_6(characterAccountConfig, string_4);
										num6 = 201 * Convert.ToByte(num39 > 0);
									}
									Thread.Sleep(300);
									Class90.ModalDialogTextBox.CloseDialog(characterAccountConfig);
									if (Class2.smethod_11(characterAccountConfig, num37) <= 0)
									{
										if (0 <= num18)
										{
											Form1.int_62 = num18;
											num18 = -1;
										}
										flag3 = false;
										num5 = 0;
									}
									break;
								}
								continue;
							}
							goto IL_0e5d;
						}
						goto IL_195d;
					}
					array3 = null;
					if (!flag2 && characterAccountConfig.int_65 > 0)
					{
						int num40 = (int)Class35.smethod_41(characterAccountConfig);
						if (characterAccountConfig.int_66 <= num40)
						{
							if (num40 > characterAccountConfig.int_66)
							{
								Class71.smethod_38(characterAccountConfig, (uint)(num40 - characterAccountConfig.int_66));
							}
						}
						else
						{
							Class71.smethod_37(characterAccountConfig, (uint)(characterAccountConfig.int_66 - num40));
						}
						flag2 = true;
					}
					if (num6 < 201)
					{
						num41 = 0;
						int num42 = 0;
						PartyInfoSnapshot partyInfoSnapshot = Class86.smethod_5(characterAccountConfig);
						if (int_2[0] > 0 && characterAccountConfig.int_124[0] > 0 && characterAccountConfig.int_124[2] > 0 && characterAccountConfig.string_19 != null && characterAccountConfig.string_19.Length != 0)
						{
							if (characterAccountConfig.int_124[1] > 0)
							{
								num12 = 0L;
								array8 = null;
								bool_0 = false;
								num41 = smethod_11(characterAccountConfig);
								if (num41 >= 100)
								{
									num42 = smethod_12(characterAccountConfig);
									if (num42 >= 100)
									{
										goto IL_1e3a;
									}
								}
								if (!(partyInfoSnapshot.string_0 != characterAccountConfig.string_22))
								{
									if (partyInfoSnapshot.int_0 <= 0)
									{
										Class86.smethod_1(characterAccountConfig);
									}
								}
								else
								{
									Class86.smethod_2(characterAccountConfig);
								}
								int num43 = int_2[1] - num11 + 1;
								if (Class10.smethod_28(long_4) > 1000L)
								{
									num11++;
									long_4 = Class10.smethod_27();
									Class71.smethod_52(characterAccountConfig, ">Cßn " + num43 + " gi©y chê PT ®Çy ®ñ c\u00b8c thµnh viªn.");
								}
								if (num43 > 0)
								{
									Thread.Sleep(300);
									continue;
								}
							}
							else
							{
								if (partyInfoSnapshot.string_0 == characterAccountConfig.string_22)
								{
									Class86.smethod_2(characterAccountConfig);
								}
								if (partyInfoSnapshot.int_0 > 1)
								{
									if (Class10.smethod_28(long_4) > 6000L)
									{
										num11++;
										long_4 = Class10.smethod_27();
										Class71.smethod_52(characterAccountConfig, ">§ang chê ®éi tr\u00adëng b\u00b8o danh.");
									}
									Thread.Sleep(300);
									continue;
								}
								int num44 = int_2[1] - num11 + 1;
								if (Class10.smethod_28(long_4) > 1000L)
								{
									num11++;
									long_4 = Class10.smethod_27();
									Class71.smethod_52(characterAccountConfig, ">Cßn " + num44 + " chê ®éi tr\u00adëng b\u00b8o danh.");
								}
								if (num44 > 0)
								{
									Thread.Sleep(300);
									continue;
								}
							}
						}
						else if (partyInfoSnapshot.int_0 != 1)
						{
							if (partyInfoSnapshot.int_0 > 1)
							{
								if (partyInfoSnapshot.string_0 != characterAccountConfig.string_22)
								{
									if (Class10.smethod_28(long_2) > 8000L)
									{
										Class71.smethod_52(characterAccountConfig, "§ang ®îi ®éi tr\u00adëng b\u00b8o danh...");
										long_2 = Class10.smethod_27();
									}
									Thread.Sleep(300);
									continue;
								}
								num12 = 0L;
								array8 = null;
								bool_0 = false;
								bool flag5 = false;
								if (Class10.smethod_28(long_2) > 6000L && !(flag5 = smethod_13(characterAccountConfig)))
								{
									Class71.smethod_52(characterAccountConfig, "§ang ®îi ®Çy ®ñ c\u00b8c thµnh viªn trong tæ ®éi.");
									long_2 = Class10.smethod_27();
								}
								if (!flag5)
								{
									Thread.Sleep(300);
									continue;
								}
							}
						}
						else
						{
							if (partyInfoSnapshot.string_0 != characterAccountConfig.string_22)
							{
								Class86.smethod_2(characterAccountConfig);
							}
							num12 = 0L;
							array8 = null;
							bool_0 = true;
						}
						goto IL_1e3a;
					}
					goto IL_1e3d;
				}
				if (num15 > 0)
				{
					Class22.WriteProcessMemory(characterAccountConfig.int_140, num3 + Class53.memorySignatureScanConfig_72.uint_0, byte_, 4, ref int_5);
				}
				if (Form1.int_128 > 0)
				{
					Class22.WriteProcessMemory(characterAccountConfig.int_140, num3 + Class53.memorySignatureScanConfig_251.uint_0, Class53.byte_0, Class53.byte_0.Length, ref int_5);
				}
				num15 = 0;
				continue;
			}
			Form1.characterAccountConfig_1[num22].int_20[0] = 0;
			Class71.smethod_52(characterAccountConfig, "<bclr=blue><color=green>KET THUC NHIEM VU THIEN BAO KHO.");
			break;
			IL_152f:
			int int_6 = 0;
			byte[] array16 = new byte[4];
			Class22.ReadProcessMemory(characterAccountConfig.int_140, characterAccountConfig.uint_16 + Class71.uint_43 * 4, array16, 4, ref int_6);
			int num45 = BitConverter.ToInt32(array16, 0);
			int num46 = num45;
			if (characterAccountConfig.int_98 > 0 && characterAccountConfig.int_99 > 0)
			{
				num46 = characterAccountConfig.int_99;
			}
			if (num46 <= 0)
			{
				num46 = 400;
			}
			Class22.ReadProcessMemory(characterAccountConfig.int_140, characterAccountConfig.uint_16 + Class71.uint_44 * 4, array16, 1, ref int_6);
			int num47 = array16[0];
			if (num47 > 0 && num46 > num45 && num45 > 0)
			{
				num46 = num45;
			}
			if (characterAccountConfig.int_122 > 0 && characterAccountConfig.int_3 != null)
			{
				int num48 = -1;
				while (true)
				{
					IL_1757:
					if (Class87.smethod_12(characterAccountConfig) != 1 && !Class43.smethod_7(characterAccountConfig, ref num19))
					{
						if (Class2.smethod_11(characterAccountConfig, num8) <= 0)
						{
							break;
						}
						int num49 = 0;
						int value = 400;
						while (true)
						{
							if (num49 <= 0)
							{
								num48++;
								if (characterAccountConfig.int_3 == null || characterAccountConfig.int_3.GetLength(0) <= num48 || characterAccountConfig.int_4 == null)
								{
									break;
								}
								num49 = characterAccountConfig.int_3[num48, 0];
								if (num49 <= 0)
								{
									continue;
								}
								value = Class81.smethod_20(characterAccountConfig, num49, characterAccountConfig.int_3[num48, 1]);
							}
							if (Class2.smethod_31(characterAccountConfig, num8, num49) == 0)
							{
								Class61.smethod_30(characterAccountConfig);
								if (Class71.smethod_3(characterAccountConfig, Class71.uint_6, 4) <= 0 && array10[0] > 0 && array10[1] > 0)
								{
									Class22.WriteProcessMemory(characterAccountConfig.int_140, num3 + Class53.memorySignatureScanConfig_161.uint_0 - 8, BitConverter.GetBytes(num49), 4, ref int_5);
									Class22.WriteProcessMemory(characterAccountConfig.int_140, num3 + Class53.memorySignatureScanConfig_31.uint_0, BitConverter.GetBytes(value), 4, ref int_5);
									Class22.WriteProcessMemory(characterAccountConfig.int_140, num3 + Class53.memorySignatureScanConfig_72.uint_0, BitConverter.GetBytes(num8), 4, ref int_5);
									Thread.Sleep(30);
								}
								num15 = 1;
							}
							goto IL_1757;
						}
						goto IL_179b;
					}
					if (num15 > 0)
					{
						Class22.WriteProcessMemory(characterAccountConfig.int_140, num3 + Class53.memorySignatureScanConfig_72.uint_0, byte_, 4, ref int_5);
					}
					Thread.Sleep(100);
					num15 = 0;
					break;
				}
				continue;
			}
			goto IL_179b;
			IL_195d:
			if (num15 > 0)
			{
				Class22.WriteProcessMemory(characterAccountConfig.int_140, num3 + Class53.memorySignatureScanConfig_72.uint_0, byte_, 4, ref int_5);
			}
			num15 = 0;
			Class61.smethod_29(characterAccountConfig, bool_0: false);
			array11 = new uint[2]
			{
				Class22.smethod_30(num3 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig.int_140),
				Class22.smethod_30(num3 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig.int_140)
			};
			num30 = (int)Class22.smethod_30(num3 + Class53.memorySignatureScanConfig_43.uint_0, characterAccountConfig.int_140);
			if (num28 == 395 && num30 > 0 && num20 < 12)
			{
				num20++;
				if (Class61.smethod_22(characterAccountConfig, uint_22, array11, array7, num28, bool_0: false, 6000) > 0)
				{
					continue;
				}
			}
			if (Class10.smethod_28(long_) > 4000L)
			{
				if (array6 != null)
				{
					if (Class13.smethod_3(characterAccountConfig) && Class61.smethod_18(array11, array6) < 40000L)
					{
						Class61.smethod_12(characterAccountConfig);
					}
					else
					{
						array6 = array11;
					}
				}
				else
				{
					array6 = array11;
				}
				if (Class13.smethod_1(characterAccountConfig, array7) <= 0)
				{
					Class61.smethod_12(characterAccountConfig);
				}
				long_ = Class10.smethod_27();
			}
			Thread.Sleep(300);
			continue;
			IL_0e5d:
			int num50 = 0;
			while (!Class10.bool_0)
			{
				array11 = new uint[2]
				{
					Class22.smethod_30(num3 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig.int_140),
					Class22.smethod_30(num3 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig.int_140)
				};
				if (Class61.smethod_18(array11, array7) < 12500L)
				{
					break;
				}
				Class71.smethod_61(characterAccountConfig, array7);
				Thread.Sleep(300);
				num50++;
				if (num50 > 30)
				{
					Class61.smethod_12(characterAccountConfig);
					break;
				}
			}
			if (num7 != 1)
			{
				if (num7 == 2)
				{
					num22 = Class85.smethod_3(Form1.characterAccountConfig_1, characterAccountConfig.int_139);
					if (Class10.bool_0 || num22 < 0)
					{
						break;
					}
					characterAccountConfig = Form1.characterAccountConfig_1[num22];
					if (!characterAccountConfig.bool_25 || characterAccountConfig.int_20[0] <= 0 || characterAccountConfig.int_20[1] > 0)
					{
						break;
					}
					long_4 = 0L;
					num11 = 0;
					num2 = Class2.smethod_13(characterAccountConfig, string_2, 3);
					if (num2 > 0)
					{
						flag = false;
						Class90.smethod_8(characterAccountConfig);
						Class90.ModalDialogTextBox.SetDialogText(characterAccountConfig);
						if (array10[0] > 0 && array10[1] > 0)
						{
							Class22.WriteProcessMemory(characterAccountConfig.int_140, num3 + Class53.memorySignatureScanConfig_72.uint_0, BitConverter.GetBytes(num2), 4, ref int_5);
							Thread.Sleep(600);
						}
						int num51 = 0;
						while (!Class10.bool_0)
						{
							if (!Class90.ModalDialogTextBox.IsDialogOpen(characterAccountConfig))
							{
								if (0 <= Class90.smethod_0(characterAccountConfig))
								{
									break;
								}
								if (num51 <= 10)
								{
									num51++;
									Thread.Sleep(100);
									continue;
								}
								goto IL_0e65;
							}
							Class90.ModalDialogTextBox.CloseDialog(characterAccountConfig);
							break;
						}
						Thread.Sleep(600);
						int num52 = Class90.smethod_0(characterAccountConfig);
						int num53 = Class90.smethod_1(characterAccountConfig, num52);
						if (num53 > 0)
						{
							if (num6 > 200)
							{
								string string_5 = "Thñ Khè|n v× triÒu|giao nhiÖm|phÇn th|KÕt thóc";
								int num54 = Class90.smethod_6(characterAccountConfig, string_5);
								if (num54 > 0)
								{
									num6 = 0;
								}
							}
							else if (num6 <= 181)
							{
								string string_6 = "Thñ Khè|muèn v× tri|xãa b|hñy nhiÖm|óng vËy|KÕt thóc";
								int num55 = Class90.smethod_6(characterAccountConfig, string_6);
								num6 = 182 * Convert.ToByte(num55 > 0);
							}
							else
							{
								Class90.ModalDialogTextBox.SetDialogText(characterAccountConfig);
								string string_7 = "Thñ Khè|muèn v× triÒu|b»ng lßng|ång ý";
								Class90.smethod_6(characterAccountConfig, string_7);
								Thread.Sleep(300);
								string string_8 = Class90.smethod_2(characterAccountConfig).ToLower();
								string text6 = Class90.ModalDialogTextBox.GetDialogText(characterAccountConfig).ToLower();
								Class90.smethod_8(characterAccountConfig);
								if (Class10.smethod_1(string_8, "mÖt mái r".ToLower()) > 0 || Class10.smethod_1(text6, "mÖt mái r".ToLower()) > 0 || Class10.smethod_1(string_8, "y mai h".ToLower()) > 0)
								{
									flag4 = true;
									continue;
								}
								bool value2 = text6.IndexOf("TÝn sø".ToLower()) > 0 || text6.IndexOf("n sø ®æc biöt".ToLower()) > 0 || text6.IndexOf("cung tèng".ToLower()) > 0 || text6.IndexOf("cung tiÔn".ToLower()) > 0;
								num6 = 183 * Convert.ToByte(value2);
							}
							Thread.Sleep(300);
							Class90.ModalDialogTextBox.CloseDialog(characterAccountConfig);
							if (num6 < 183)
							{
								goto IL_0dcf;
							}
							flag = true;
							goto IL_0e28;
						}
						Class61.smethod_12(characterAccountConfig);
						continue;
					}
					num4++;
					if (num4 > 10)
					{
						num4 = 0;
						Class61.smethod_12(characterAccountConfig);
					}
					Thread.Sleep(300);
					continue;
				}
				if (num7 != 3)
				{
					continue;
				}
				num2 = Class2.smethod_13(characterAccountConfig, "Xa phu", 3, bool_0: true);
				if (num2 <= 0)
				{
					num4++;
					if (num4 > 10)
					{
						num4 = 0;
						Class61.smethod_12(characterAccountConfig);
					}
					Thread.Sleep(300);
					continue;
				}
				Class90.smethod_8(characterAccountConfig);
				Class90.ModalDialogTextBox.SetDialogText(characterAccountConfig);
				if (array10[0] > 0 && array10[1] > 0)
				{
					Class22.WriteProcessMemory(characterAccountConfig.int_140, num3 + Class53.memorySignatureScanConfig_72.uint_0, BitConverter.GetBytes(num2), 4, ref int_5);
					Thread.Sleep(600);
				}
				int num56 = 0;
				while (true)
				{
					if (!Class10.bool_0)
					{
						if (!Class90.ModalDialogTextBox.IsDialogOpen(characterAccountConfig))
						{
							if (0 > Class90.smethod_0(characterAccountConfig))
							{
								num56++;
								if (num56 <= 10)
								{
									Thread.Sleep(100);
									continue;
								}
								Class61.smethod_12(characterAccountConfig);
								break;
							}
						}
						else
						{
							Class90.ModalDialogTextBox.CloseDialog(characterAccountConfig);
						}
					}
					Class90.smethod_6(characterAccountConfig, "TÝn Sø|Mu");
					Thread.Sleep(1000);
					break;
				}
				continue;
			}
			goto IL_1085;
			IL_0775:
			num9++;
			num8 = 0;
			num21 = 0;
			num20 = 0;
			continue;
			IL_1085:
			int num57 = Class2.smethod_13(characterAccountConfig, text + array3[num9], 3);
			if (num57 > 0)
			{
				for (int m = 0; m < 2; m++)
				{
					Class71.smethod_61(characterAccountConfig, array7);
					Thread.Sleep(300);
					byte[] bytes2 = BitConverter.GetBytes(num57);
					Class22.WriteProcessMemory(characterAccountConfig.int_140, num3 + Class53.memorySignatureScanConfig_72.uint_0, bytes2, 4, ref int_5);
					Thread.Sleep(800);
					string[] array17 = Class87.smethod_26(characterAccountConfig, 4u);
					if (array17 == null)
					{
						continue;
					}
					string value3 = ("sè " + array3[num9] + " thµnh c«ng").ToUpper();
					int num58 = 0;
					while (num58 < array17.Length)
					{
						if (array17[num58].ToUpper().IndexOf(value3) <= 0)
						{
							num58++;
							continue;
						}
						goto IL_193b;
					}
				}
				Thread.Sleep(300);
				goto IL_1199;
			}
			Class61.smethod_12(characterAccountConfig);
			continue;
			IL_0e65:
			Class61.smethod_12(characterAccountConfig);
			continue;
			IL_1e3a:
			num41 = 0;
			goto IL_1e3d;
			IL_1524:
			long num59 = 0L;
			goto IL_152f;
			IL_179b:
			if (characterAccountConfig.int_96 == 1)
			{
				Class61.smethod_30(characterAccountConfig);
			}
			uint num60 = num25 + (uint)(num8 * (int)Class53.memorySignatureScanConfig_15.uint_0);
			long num61 = Class22.smethod_30(num60 + Class53.memorySignatureScanConfig_45.uint_0, characterAccountConfig.int_140);
			if (num21 != num8 || num61 != num14 || num14 <= 0L)
			{
				if (num21 != num8 || num61 < num14 || num14 <= 0L)
				{
					num13 = Class10.smethod_27();
				}
				num21 = num8;
				num14 = num61;
			}
			if (num13 > 0L && Class10.smethod_28(num13) > 20000L)
			{
				num21 = 0;
				num14 = 0L;
				Class61.smethod_12(characterAccountConfig);
			}
			Class61.smethod_30(characterAccountConfig);
			if (Class71.smethod_3(characterAccountConfig, Class71.uint_6, 4) <= 0 && array10[0] > 0 && array10[1] > 0)
			{
				Class22.WriteProcessMemory(characterAccountConfig.int_140, num3 + Class53.memorySignatureScanConfig_161.uint_0 - 8, BitConverter.GetBytes(Class81.smethod_13(characterAccountConfig)), 4, ref int_5);
				Class22.WriteProcessMemory(characterAccountConfig.int_140, num3 + Class53.memorySignatureScanConfig_31.uint_0, BitConverter.GetBytes(num46), 4, ref int_5);
				Class22.WriteProcessMemory(characterAccountConfig.int_140, num3 + Class53.memorySignatureScanConfig_72.uint_0, BitConverter.GetBytes(num8), 4, ref int_5);
			}
			num15 = 1;
			continue;
			IL_0e28:
			array7 = new uint[2]
			{
				array2[0],
				array2[1]
			};
			if (Class61.smethod_18(array11, array7) <= 90000L)
			{
				num7 = 3;
				goto IL_0e5d;
			}
			goto IL_195d;
			IL_1199:
			if (characterAccountConfig.int_104[0] > 0 && characterAccountConfig.int_104[1] > 0 && characterAccountConfig.string_23 == "NGAMY")
			{
				long num62 = Class10.smethod_28(long_3);
				if (num62 < 300L)
				{
					continue;
				}
				if (num62 > characterAccountConfig.int_104[4] && Class68.smethod_3(characterAccountConfig))
				{
					Thread.Sleep(80);
					long_3 = Class10.smethod_27();
					continue;
				}
			}
			if (Class71.smethod_3(characterAccountConfig, Class71.uint_6, 4) > 0 || array10[0] <= 0 || array10[1] <= 0)
			{
				continue;
			}
			num8 = Class2.smethod_13(characterAccountConfig, text2 + array3[num9], 0);
			if (num8 <= 0)
			{
				continue;
			}
			if (Class87.smethod_12(characterAccountConfig) != 1 && !Class43.smethod_7(characterAccountConfig, ref num19))
			{
				if (int_2[0] > 0)
				{
					num59 = Class10.smethod_28(num12);
					if (!bool_0 && (num12 <= 0L || num59 <= int_2[1] * 1000))
					{
						PartyInfoSnapshot partyInfoSnapshot_ = Class86.smethod_5(characterAccountConfig);
						if (partyInfoSnapshot_.int_0 > 1)
						{
							if (partyInfoSnapshot_.string_0 == characterAccountConfig.string_22)
							{
								if (num12 == 0L)
								{
									num12 = Class10.smethod_27();
									array8 = null;
								}
								if (smethod_10(characterAccountConfig, partyInfoSnapshot_) > 0)
								{
									bool_0 = true;
									goto IL_1524;
								}
							}
							else
							{
								bool flag6 = false;
								string string_9 = partyInfoSnapshot_.string_0;
								if (Form1.characterAccountConfig_1 != null && partyInfoSnapshot_.partyMemberInfo_0 != null)
								{
									for (int n = 0; n < Form1.characterAccountConfig_1.Length; n++)
									{
										if (string_9 == Form1.characterAccountConfig_1[n].string_22)
										{
											flag6 = Form1.characterAccountConfig_1[n].bool_25 && Form1.characterAccountConfig_1[n].int_20[0] > 0 && Form1.characterAccountConfig_1[n].int_20[1] == 0;
											break;
										}
									}
								}
								if (!flag6)
								{
									if (num12 == 0L)
									{
										num12 = Class10.smethod_27();
										array8 = null;
									}
									if (smethod_10(characterAccountConfig, partyInfoSnapshot_) > 0)
									{
										bool_0 = true;
										goto IL_1524;
									}
								}
							}
							if (array8 == null)
							{
								int num63 = array3[num9] - 1;
								array8 = new uint[2]
								{
									array5[num63, 0],
									array5[num63, 1]
								};
								int num64 = Class61.smethod_20(uint_22, array8);
								if (num64 > 0)
								{
									num64--;
								}
								array9 = new uint[2]
								{
									uint_22[num64, 0],
									uint_22[num64, 1]
								};
								Class2.smethod_19(characterAccountConfig, num8);
							}
							Class71.smethod_61(characterAccountConfig, array8);
							uint num65 = array8[0];
							uint num66 = array8[1];
							array8[0] = array9[0];
							array8[1] = array9[1];
							array9[0] = num65;
							array9[1] = num66;
							Thread.Sleep(200);
							if (Class10.smethod_28(long_2) > 3000L)
							{
								if (num12 > 0L)
								{
									Class71.smethod_52(characterAccountConfig, "§ang chê ®ång ®éi: " + (int_2[1] - (int)(num59 / 1000L)));
								}
								else
								{
									Class71.smethod_52(characterAccountConfig, "§ang chê ®ång ®éi...");
								}
								long_2 = Class10.smethod_27();
							}
							continue;
						}
					}
					goto IL_1524;
				}
				goto IL_152f;
			}
			if (num15 > 0)
			{
				Class22.WriteProcessMemory(characterAccountConfig.int_140, num3 + Class53.memorySignatureScanConfig_72.uint_0, byte_, 4, ref int_5);
			}
			Thread.Sleep(100);
			num15 = 0;
			continue;
			IL_1e3d:
			num2 = Class2.smethod_15(characterAccountConfig, string_2, ref uint_, 3, bool_0: false);
			if (num2 > 0)
			{
				if (Class61.smethod_18(array11, uint_) > 22500L)
				{
					Class71.smethod_61(characterAccountConfig, uint_);
					Thread.Sleep(150);
				}
				Class90.smethod_8(characterAccountConfig);
				Class90.ModalDialogTextBox.SetDialogText(characterAccountConfig);
				if (array10[0] > 0 && array10[1] > 0)
				{
					Class22.WriteProcessMemory(characterAccountConfig.int_140, num3 + Class53.memorySignatureScanConfig_72.uint_0, BitConverter.GetBytes(num2), 4, ref int_5);
					Thread.Sleep(600);
				}
				int num67 = 0;
				int num68 = 0;
				string empty = string.Empty;
				while (true)
				{
					if (!Class10.bool_0)
					{
						empty = Class90.ModalDialogTextBox.GetDialogText(characterAccountConfig);
						if (!Class90.ModalDialogTextBox.IsDialogOpen(characterAccountConfig) && (empty == null || !(empty != string.Empty)))
						{
							num67 = Class90.smethod_1(characterAccountConfig);
							if (num67 <= 0 && 0 > Class90.smethod_0(characterAccountConfig))
							{
								if (num68 <= 10)
								{
									num68++;
									Thread.Sleep(100);
									continue;
								}
								Class61.smethod_12(characterAccountConfig);
								break;
							}
						}
						else
						{
							Class90.ModalDialogTextBox.CloseDialog(characterAccountConfig);
						}
					}
					int num69 = 0;
					int num70 = -1;
					string text7 = null;
					string value4 = "¾t ®Çu".ToLower();
					int num71 = Class90.smethod_0(characterAccountConfig);
					num67 = Class90.smethod_1(characterAccountConfig, num71);
					num69 = -1;
					if (num6 > 200)
					{
						value4 = "êi khái".ToLower();
						text7 = "Rêi ".ToLower();
					}
					if (num67 > 0)
					{
						for (int num72 = 0; num72 < num67; num72++)
						{
							string text8 = Class90.smethod_3(characterAccountConfig, num72, num71, 128).ToLower();
							if (text8.IndexOf(value4) <= 0)
							{
								if (text7 != null && 0 <= text8.IndexOf(text7))
								{
									num70 = num72;
								}
								continue;
							}
							num69 = num72;
							break;
						}
					}
					if (num69 < 0)
					{
						num69 = ((0 <= num70) ? num70 : ((num67 > 0) ? (num67 - 1) : 0));
					}
					Class90.smethod_5(characterAccountConfig, num69);
					Thread.Sleep(1000);
					Class90.smethod_8(characterAccountConfig);
					break;
				}
			}
			else
			{
				Class61.smethod_12(characterAccountConfig);
			}
			continue;
			IL_0dcf:
			int[] array18 = Class61.smethod_9(object_2);
			if (array18 != null)
			{
				if (num28 == num)
				{
					if (flag)
					{
						goto IL_0e28;
					}
					array7 = new uint[2]
					{
						array[0],
						array[1]
					};
					if (Class61.smethod_18(array11, array7) <= 90000L)
					{
						num7 = 2;
						goto IL_0e5d;
					}
					goto IL_195d;
				}
				if (num5 != 111 && Class27.smethod_7(characterAccountConfig, object_, string_))
				{
					num5 = 111;
					for (int num73 = 0; num73 < 10; num73++)
					{
						if (num28 != (int)Class22.smethod_30(Class53.memorySignatureScanConfig_27.uint_0, characterAccountConfig.int_140))
						{
							break;
						}
						Thread.Sleep(800);
					}
				}
				else
				{
					Class50.smethod_5(characterAccountConfig, num);
				}
				continue;
			}
			Class71.smethod_52(characterAccountConfig, "<color=yellow>Ch¹y tÝn sø: h·y vÒ thµnh thÞ råi míi b¾t ®Çu.");
			for (int num74 = 0; num74 < 14; num74++)
			{
				if (Class10.bool_0)
				{
					break;
				}
				Thread.Sleep(600);
			}
			continue;
			IL_193b:
			num9++;
			num8 = 0;
			num21 = 0;
			num20 = 0;
			continue;
			IL_0620:
			if (num10 != num9)
			{
				Class71.smethod_52(characterAccountConfig, "<bclr=blue><color=green>Më r\u00ad¬ng: " + array3[num9]);
				num10 = num9;
				num12 = 0L;
				bool_0 = false;
				array8 = null;
			}
			int num75 = array3[num9] - 1;
			array7 = new uint[2]
			{
				array5[num75, 0],
				array5[num75, 1]
			};
			if (Class61.smethod_18(array11, array7) <= 60000L)
			{
				num20 = 0;
				string[] array19 = Class87.smethod_26(characterAccountConfig, 6u);
				if (array19 != null)
				{
					string value5 = ("sè " + array3[num9] + " thµnh c«ng").ToUpper();
					int num76 = 0;
					while (num76 < array19.Length)
					{
						if (array19[num76].ToUpper().IndexOf(value5) <= 0)
						{
							num76++;
							continue;
						}
						goto IL_0775;
					}
					string value6 = "cã thÓ më B¶o R\u00ad¬ng".ToUpper();
					string value7 = (array3[num9] + " sè").ToUpper();
					num76 = 0;
					while (num76 < array19.Length)
					{
						string text9 = array19[num76].ToUpper();
						if (text9.IndexOf(value6) <= 0 || text9.IndexOf(value7) <= 0)
						{
							num76++;
							continue;
						}
						goto IL_1085;
					}
				}
				if (num8 > 0 && Class2.smethod_11(characterAccountConfig, num8) > 0)
				{
					string string_10 = Class2.smethod_22(characterAccountConfig, num8).ToLower();
					string object_4 = (text2 + array3[num9]).ToLower();
					if (Class10.smethod_1(string_10, object_4) == 0)
					{
						goto IL_1199;
					}
				}
				num8 = 0;
				num7 = 1;
				goto IL_0e5d;
			}
			num21 = 0;
			num14 = 0L;
			goto IL_195d;
		}
	}

	private static int smethod_10(CharacterAccountConfig characterAccountConfig_0, PartyInfoSnapshot partyInfoSnapshot_0)
	{
		if (partyInfoSnapshot_0.int_0 > 1 && partyInfoSnapshot_0.partyMemberInfo_0 != null && partyInfoSnapshot_0.partyMemberInfo_0.Length > 1)
		{
			uint num = Class22.smethod_30(Class53.memorySignatureScanConfig_11.uint_0, characterAccountConfig_0.int_140);
			uint num2 = Class22.smethod_30(num + Class53.memorySignatureScanConfig_13.uint_0, characterAccountConfig_0.int_140) * Class53.memorySignatureScanConfig_15.uint_0;
			uint num3 = Class22.smethod_30(Class53.memorySignatureScanConfig_14.uint_0, characterAccountConfig_0.int_140);
			uint num4 = num3 + num2;
			int int_ = 0;
			byte[] array = new byte[4];
			byte[] array2 = new byte[32];
			uint[] array3 = new uint[2]
			{
				Class22.smethod_30(num4 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
				Class22.smethod_30(num4 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
			};
			uint num5 = characterAccountConfig_0.uint_7 + Class53.memorySignatureScanConfig_9.uint_0 + Class53.memorySignatureScanConfig_10.uint_0 + 4;
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num5, array, 4, ref int_);
			int num6 = BitConverter.ToInt32(array, 0);
			int num7 = 0;
			int num8 = 800;
			int num9 = partyInfoSnapshot_0.int_0;
			for (uint num10 = 1u; num10 < 256; num10++)
			{
				if (num6 <= num7)
				{
					break;
				}
				if (num9 <= 0)
				{
					break;
				}
				uint num11 = num3 + num10 * Class53.memorySignatureScanConfig_15.uint_0;
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num11 + Class53.memorySignatureScanConfig_16.uint_0, array, 4, ref int_);
				if (array[0] == 0)
				{
					continue;
				}
				num7++;
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num11 + Class53.memorySignatureScanConfig_50.uint_0, array, 4, ref int_);
				if (BitConverter.ToInt32(array, 0) <= 0)
				{
					continue;
				}
				int num12 = (int)Class22.smethod_30(num11 + Class53.memorySignatureScanConfig_52.uint_0, characterAccountConfig_0.int_140);
				if (num12 != 1)
				{
					continue;
				}
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num11 + Class53.memorySignatureScanConfig_16.uint_0, array2, array2.Length, ref int_);
				string text = Class0.smethod_3(array2);
				if (!(text == characterAccountConfig_0.string_22))
				{
					uint[] array4 = new uint[2]
					{
						Class22.smethod_30(num11 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig_0.int_140),
						Class22.smethod_30(num11 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig_0.int_140)
					};
					long num13 = Class61.smethod_18(array3, array4);
					if (num13 > num8 * num8)
					{
						continue;
					}
					for (int i = 0; i < partyInfoSnapshot_0.partyMemberInfo_0.Length; i++)
					{
						if (text == partyInfoSnapshot_0.partyMemberInfo_0[i].string_0)
						{
							num9--;
							break;
						}
					}
				}
				else
				{
					num9--;
				}
			}
			return Convert.ToByte(num9 <= 0);
		}
		return 1;
	}

	private static int smethod_11(CharacterAccountConfig characterAccountConfig_0)
	{
		if (characterAccountConfig_0.string_19 != null && characterAccountConfig_0.string_19.Length != 0)
		{
			uint num = Class22.smethod_30(Class53.memorySignatureScanConfig_11.uint_0, characterAccountConfig_0.int_140);
			Class22.smethod_30(num + Class53.memorySignatureScanConfig_13.uint_0, characterAccountConfig_0.int_140);
			uint num2 = Class22.smethod_30(Class53.memorySignatureScanConfig_14.uint_0, characterAccountConfig_0.int_140);
			int int_ = 0;
			byte[] array = new byte[4];
			byte[] array2 = new byte[32];
			uint num3 = characterAccountConfig_0.uint_7 + Class53.memorySignatureScanConfig_9.uint_0 + Class53.memorySignatureScanConfig_10.uint_0 + 4;
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num3, array, 4, ref int_);
			int num4 = BitConverter.ToInt32(array, 0);
			int num5 = 0;
			int num6 = 0;
			for (uint num7 = 1u; num7 < 256; num7++)
			{
				if (num4 <= num5)
				{
					break;
				}
				uint num8 = num2 + num7 * Class53.memorySignatureScanConfig_15.uint_0;
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num8 + Class53.memorySignatureScanConfig_16.uint_0, array, 4, ref int_);
				if (array[0] == 0)
				{
					continue;
				}
				num5++;
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num8 + Class53.memorySignatureScanConfig_50.uint_0, array, 4, ref int_);
				if (BitConverter.ToInt32(array, 0) <= 0)
				{
					continue;
				}
				int num9 = (int)Class22.smethod_30(num8 + Class53.memorySignatureScanConfig_52.uint_0, characterAccountConfig_0.int_140);
				if (num9 != 1)
				{
					continue;
				}
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num8 + Class53.memorySignatureScanConfig_16.uint_0, array2, array2.Length, ref int_);
				string text = Class0.smethod_3(array2);
				for (int i = 0; i < characterAccountConfig_0.string_19.Length; i++)
				{
					if (text == characterAccountConfig_0.string_19[i])
					{
						num6++;
						break;
					}
				}
				if (characterAccountConfig_0.string_19.Length <= num6)
				{
					num6 = 100;
					break;
				}
			}
			return num6;
		}
		return 101;
	}

	private static int smethod_12(CharacterAccountConfig characterAccountConfig_0)
	{
		if (characterAccountConfig_0.string_19 != null && characterAccountConfig_0.string_19.Length != 0)
		{
			PartyInfoSnapshot partyInfoSnapshot = Class86.smethod_5(characterAccountConfig_0);
			if (partyInfoSnapshot.int_0 > 0 && partyInfoSnapshot.partyMemberInfo_0 != null && partyInfoSnapshot.partyMemberInfo_0.Length >= characterAccountConfig_0.string_19.Length)
			{
				int num = 0;
				for (int i = 0; i < characterAccountConfig_0.string_19.Length; i++)
				{
					string text = characterAccountConfig_0.string_19[i];
					for (int j = 0; j < partyInfoSnapshot.partyMemberInfo_0.Length; j++)
					{
						if (text == partyInfoSnapshot.partyMemberInfo_0[j].string_0)
						{
							num++;
							break;
						}
					}
				}
				if (num >= characterAccountConfig_0.string_19.Length)
				{
					num = 100;
				}
				return num;
			}
			return -1;
		}
		return 101;
	}

	private static bool smethod_13(CharacterAccountConfig characterAccountConfig_0)
	{
		PartyInfoSnapshot partyInfoSnapshot = Class86.smethod_5(characterAccountConfig_0);
		if (partyInfoSnapshot.int_0 > 1 && partyInfoSnapshot.partyMemberInfo_0 != null && partyInfoSnapshot.partyMemberInfo_0.Length != 1)
		{
			uint num = Class22.smethod_30(Class53.memorySignatureScanConfig_11.uint_0, characterAccountConfig_0.int_140);
			Class22.smethod_30(num + Class53.memorySignatureScanConfig_13.uint_0, characterAccountConfig_0.int_140);
			uint num2 = Class22.smethod_30(Class53.memorySignatureScanConfig_14.uint_0, characterAccountConfig_0.int_140);
			int int_ = 0;
			byte[] array = new byte[4];
			byte[] array2 = new byte[32];
			uint num3 = characterAccountConfig_0.uint_7 + Class53.memorySignatureScanConfig_9.uint_0 + Class53.memorySignatureScanConfig_10.uint_0 + 4;
			Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num3, array, 4, ref int_);
			int num4 = BitConverter.ToInt32(array, 0);
			if (num4 <= 1)
			{
				return false;
			}
			int num5 = 0;
			int num6 = 0;
			for (uint num7 = 1u; num7 < 256; num7++)
			{
				if (num4 <= num6)
				{
					break;
				}
				uint num8 = num2 + num7 * Class53.memorySignatureScanConfig_15.uint_0;
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num8 + Class53.memorySignatureScanConfig_16.uint_0, array, 4, ref int_);
				if (array[0] == 0)
				{
					continue;
				}
				num6++;
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num8 + Class53.memorySignatureScanConfig_50.uint_0, array, 4, ref int_);
				if (BitConverter.ToInt32(array, 0) <= 0)
				{
					continue;
				}
				int num9 = (int)Class22.smethod_30(num8 + Class53.memorySignatureScanConfig_52.uint_0, characterAccountConfig_0.int_140);
				if (num9 != 1)
				{
					continue;
				}
				Class22.ReadProcessMemory(characterAccountConfig_0.int_140, num8 + Class53.memorySignatureScanConfig_16.uint_0, array2, array2.Length, ref int_);
				string text = Class0.smethod_3(array2);
				for (int i = 0; i < partyInfoSnapshot.partyMemberInfo_0.Length; i++)
				{
					if (text == partyInfoSnapshot.partyMemberInfo_0[i].string_0)
					{
						num5++;
						break;
					}
				}
				if (num5 >= partyInfoSnapshot.int_0)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}
}
