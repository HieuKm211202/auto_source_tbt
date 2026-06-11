using ns10;
using ns53;
using ns61;
using ns63;
using ns9;

namespace ns5;

internal class Class5
{
	public struct CityTransportRoute
	{
		public int fromCityNodeId;

		public uint[,] routeEntries;

		public int toCityNodeId;
	}

	public struct CityTransportData
	{
		public string customGateName;

		public uint[] customGatePos;

		public int cityNodeId;

		public int mapId;

		public string cityNameLegacyText;

		public string cityNameDisplay;
	}

	public static CityTransportRoute[] cityTransportRoute_0;

	public static CityTransportData[] cityTransportData_0;

	static Class5()
	{
		CityTransportRoute[] array = new CityTransportRoute[20];
		ref CityTransportRoute reference = ref array[0];
		CityTransportRoute cityTransportRoute = new CityTransportRoute
		{
			fromCityNodeId = 926,
			toCityNodeId = 931
		};
		uint[,] array2 = new uint[1, 5];
		Class9.smethod_4(array2, 397660);
		cityTransportRoute.routeEntries = array2;
		reference = cityTransportRoute;
		ref CityTransportRoute reference2 = ref array[1];
		CityTransportRoute cityTransportRoute2 = new CityTransportRoute
		{
			fromCityNodeId = 926,
			toCityNodeId = 929
		};
		uint[,] array3 = new uint[1, 5];
		Class9.smethod_4(array3, 397701);
		cityTransportRoute2.routeEntries = array3;
		reference2 = cityTransportRoute2;
		ref CityTransportRoute reference3 = ref array[2];
		CityTransportRoute cityTransportRoute3 = new CityTransportRoute
		{
			fromCityNodeId = 926,
			toCityNodeId = 928
		};
		uint[,] array4 = new uint[1, 5];
		Class9.smethod_4(array4, 397742);
		cityTransportRoute3.routeEntries = array4;
		reference3 = cityTransportRoute3;
		ref CityTransportRoute reference4 = ref array[3];
		CityTransportRoute cityTransportRoute4 = new CityTransportRoute
		{
			fromCityNodeId = 931,
			toCityNodeId = 928
		};
		uint[,] array5 = new uint[1, 5];
		Class9.smethod_4(array5, 397783);
		cityTransportRoute4.routeEntries = array5;
		reference4 = cityTransportRoute4;
		ref CityTransportRoute reference5 = ref array[4];
		CityTransportRoute cityTransportRoute5 = new CityTransportRoute
		{
			fromCityNodeId = 931,
			toCityNodeId = 932
		};
		uint[,] array6 = new uint[1, 5];
		Class9.smethod_4(array6, 397824);
		cityTransportRoute5.routeEntries = array6;
		reference5 = cityTransportRoute5;
		ref CityTransportRoute reference6 = ref array[5];
		CityTransportRoute cityTransportRoute6 = new CityTransportRoute
		{
			fromCityNodeId = 931,
			toCityNodeId = 929
		};
		uint[,] array7 = new uint[1, 5];
		Class9.smethod_4(array7, 397865);
		cityTransportRoute6.routeEntries = array7;
		reference6 = cityTransportRoute6;
		ref CityTransportRoute reference7 = ref array[6];
		CityTransportRoute cityTransportRoute7 = new CityTransportRoute
		{
			fromCityNodeId = 931,
			toCityNodeId = 926
		};
		uint[,] array8 = new uint[1, 5];
		Class9.smethod_4(array8, 397906);
		cityTransportRoute7.routeEntries = array8;
		reference7 = cityTransportRoute7;
		ref CityTransportRoute reference8 = ref array[7];
		CityTransportRoute cityTransportRoute8 = new CityTransportRoute
		{
			fromCityNodeId = 929,
			toCityNodeId = 931
		};
		uint[,] array9 = new uint[1, 5];
		Class9.smethod_4(array9, 397947);
		cityTransportRoute8.routeEntries = array9;
		reference8 = cityTransportRoute8;
		ref CityTransportRoute reference9 = ref array[8];
		CityTransportRoute cityTransportRoute9 = new CityTransportRoute
		{
			fromCityNodeId = 929,
			toCityNodeId = 926
		};
		uint[,] array10 = new uint[1, 5];
		Class9.smethod_4(array10, 397988);
		cityTransportRoute9.routeEntries = array10;
		reference9 = cityTransportRoute9;
		ref CityTransportRoute reference10 = ref array[9];
		CityTransportRoute cityTransportRoute10 = new CityTransportRoute
		{
			fromCityNodeId = 929,
			toCityNodeId = 927
		};
		uint[,] array11 = new uint[2, 5];
		Class9.smethod_4(array11, 398029);
		cityTransportRoute10.routeEntries = array11;
		reference10 = cityTransportRoute10;
		ref CityTransportRoute reference11 = ref array[10];
		CityTransportRoute cityTransportRoute11 = new CityTransportRoute
		{
			fromCityNodeId = 927,
			toCityNodeId = 929
		};
		uint[,] array12 = new uint[2, 5];
		Class9.smethod_4(array12, 398090);
		cityTransportRoute11.routeEntries = array12;
		reference11 = cityTransportRoute11;
		ref CityTransportRoute reference12 = ref array[11];
		CityTransportRoute cityTransportRoute12 = new CityTransportRoute
		{
			fromCityNodeId = 927,
			toCityNodeId = 932
		};
		uint[,] array13 = new uint[2, 5];
		Class9.smethod_4(array13, 398151);
		cityTransportRoute12.routeEntries = array13;
		reference12 = cityTransportRoute12;
		ref CityTransportRoute reference13 = ref array[12];
		CityTransportRoute cityTransportRoute13 = new CityTransportRoute
		{
			fromCityNodeId = 932,
			toCityNodeId = 931
		};
		uint[,] array14 = new uint[1, 5];
		Class9.smethod_4(array14, 398212);
		cityTransportRoute13.routeEntries = array14;
		reference13 = cityTransportRoute13;
		ref CityTransportRoute reference14 = ref array[13];
		CityTransportRoute cityTransportRoute14 = new CityTransportRoute
		{
			fromCityNodeId = 932,
			toCityNodeId = 927
		};
		uint[,] array15 = new uint[2, 5];
		Class9.smethod_4(array15, 398253);
		cityTransportRoute14.routeEntries = array15;
		reference14 = cityTransportRoute14;
		ref CityTransportRoute reference15 = ref array[14];
		CityTransportRoute cityTransportRoute15 = new CityTransportRoute
		{
			fromCityNodeId = 932,
			toCityNodeId = 930
		};
		uint[,] array16 = new uint[2, 5];
		Class9.smethod_4(array16, 398314);
		cityTransportRoute15.routeEntries = array16;
		reference15 = cityTransportRoute15;
		ref CityTransportRoute reference16 = ref array[15];
		CityTransportRoute cityTransportRoute16 = new CityTransportRoute
		{
			fromCityNodeId = 930,
			toCityNodeId = 932
		};
		uint[,] array17 = new uint[2, 5];
		Class9.smethod_4(array17, 398375);
		cityTransportRoute16.routeEntries = array17;
		reference16 = cityTransportRoute16;
		ref CityTransportRoute reference17 = ref array[16];
		CityTransportRoute cityTransportRoute17 = new CityTransportRoute
		{
			fromCityNodeId = 930,
			toCityNodeId = 928
		};
		uint[,] array18 = new uint[2, 5];
		Class9.smethod_4(array18, 398436);
		cityTransportRoute17.routeEntries = array18;
		reference17 = cityTransportRoute17;
		ref CityTransportRoute reference18 = ref array[17];
		CityTransportRoute cityTransportRoute18 = new CityTransportRoute
		{
			fromCityNodeId = 928,
			toCityNodeId = 931
		};
		uint[,] array19 = new uint[1, 5];
		Class9.smethod_4(array19, 398497);
		cityTransportRoute18.routeEntries = array19;
		reference18 = cityTransportRoute18;
		ref CityTransportRoute reference19 = ref array[18];
		CityTransportRoute cityTransportRoute19 = new CityTransportRoute
		{
			fromCityNodeId = 928,
			toCityNodeId = 930
		};
		uint[,] array20 = new uint[2, 5];
		Class9.smethod_4(array20, 398538);
		cityTransportRoute19.routeEntries = array20;
		reference19 = cityTransportRoute19;
		ref CityTransportRoute reference20 = ref array[19];
		CityTransportRoute cityTransportRoute20 = new CityTransportRoute
		{
			fromCityNodeId = 928,
			toCityNodeId = 926
		};
		uint[,] array21 = new uint[1, 5];
		Class9.smethod_4(array21, 398599);
		cityTransportRoute20.routeEntries = array21;
		reference20 = cityTransportRoute20;
		cityTransportRoute_0 = array;
		cityTransportData_0 = new CityTransportData[7]
		{
			new CityTransportData
			{
				cityNodeId = 78,
				mapId = 931,
				cityNameDisplay = "Tương Dương",
				cityNameLegacyText = "T\u00ad¬ng D\u00ad¬ng"
			},
			new CityTransportData
			{
				cityNodeId = 80,
				mapId = 932,
				cityNameDisplay = "Dương Châu",
				cityNameLegacyText = "D\u00ad¬ng Ch©u"
			},
			new CityTransportData
			{
				cityNodeId = 1,
				mapId = 929,
				cityNameDisplay = "Phượng Tường",
				cityNameLegacyText = "Ph\u00adîng T\u00adêng"
			},
			new CityTransportData
			{
				cityNodeId = 162,
				mapId = 928,
				cityNameDisplay = "Đại Lý",
				cityNameLegacyText = "§¹i Lý"
			},
			new CityTransportData
			{
				cityNodeId = 11,
				mapId = 926,
				cityNameDisplay = "Thành Đô",
				cityNameLegacyText = "Thµnh §«"
			},
			new CityTransportData
			{
				cityNodeId = 176,
				mapId = 930,
				cityNameDisplay = "Lâm An",
				cityNameLegacyText = "L©m An"
			},
			new CityTransportData
			{
				cityNodeId = 37,
				mapId = 927,
				cityNameDisplay = "Biện Kinh",
				cityNameLegacyText = "BiÖn Kinh"
			}
		};
	}

	public static bool smethod_0(int int_0)
	{
		for (int i = 0; i < cityTransportRoute_0.Length; i++)
		{
			if (int_0 == cityTransportRoute_0[i].fromCityNodeId)
			{
				return true;
			}
		}
		return false;
	}

	public static uint[] smethod_1(int int_0, uint[] uint_0, int int_1, uint[] uint_1)
	{
		if (smethod_0(int_0) && smethod_0(int_1))
		{
			bool flag = false;
			int num = -1;
			int num2 = 0;
			while (true)
			{
				if (num2 < cityTransportRoute_0.Length)
				{
					if (cityTransportRoute_0[num2].fromCityNodeId != int_0 || cityTransportRoute_0[num2].toCityNodeId != int_1)
					{
						num2++;
						continue;
					}
					num = num2;
					break;
				}
				int[] int_2 = null;
				for (num2 = 0; num2 < cityTransportRoute_0.Length; num2++)
				{
					if (cityTransportRoute_0[num2].fromCityNodeId == int_1)
					{
						Class10.smethod_38(ref int_2, cityTransportRoute_0[num2].toCityNodeId);
					}
				}
				if (int_2 == null)
				{
					return null;
				}
				num = -1;
				flag = true;
				int num3 = 0;
				while (true)
				{
					if (num3 < int_2.Length)
					{
						int num4 = int_2[num3];
						num2 = 0;
						while (num2 < cityTransportRoute_0.Length)
						{
							if (cityTransportRoute_0[num2].fromCityNodeId != int_0 || cityTransportRoute_0[num2].toCityNodeId != num4)
							{
								num2++;
								continue;
							}
							goto IL_0116;
						}
						num3++;
						continue;
					}
					int_1 = ((int_0 == 927 || int_0 == 930) ? 932 : 931);
					num2 = 0;
					while (true)
					{
						if (num2 < cityTransportRoute_0.Length)
						{
							if (cityTransportRoute_0[num2].fromCityNodeId == int_0 && cityTransportRoute_0[num2].toCityNodeId == int_1)
							{
								break;
							}
							num2++;
							continue;
						}
						return null;
					}
					num = num2;
					break;
					IL_0116:
					num = num2;
					break;
				}
				break;
			}
			int length = cityTransportRoute_0[num].routeEntries.GetLength(0);
			if (length == 1)
			{
				return new uint[3]
				{
					cityTransportRoute_0[num].routeEntries[0, 0],
					cityTransportRoute_0[num].routeEntries[0, 1],
					cityTransportRoute_0[num].routeEntries[0, 2]
				};
			}
			int num5 = -1;
			long num6 = -1L;
			long num7 = -1L;
			for (num2 = 0; num2 < length; num2++)
			{
				if (!flag)
				{
					uint[] uint_2 = new uint[2]
					{
						cityTransportRoute_0[num].routeEntries[num2, 3],
						cityTransportRoute_0[num].routeEntries[num2, 4]
					};
					num7 = Class61.smethod_18(uint_2, uint_1);
				}
				else
				{
					uint[] uint_3 = new uint[2]
					{
						cityTransportRoute_0[num].routeEntries[num2, 0],
						cityTransportRoute_0[num].routeEntries[num2, 1]
					};
					num7 = Class61.smethod_18(uint_0, uint_3);
				}
				if (num5 < 0 || num7 < num6)
				{
					num6 = num7;
					num5 = num2;
				}
			}
			return new uint[3]
			{
				cityTransportRoute_0[num].routeEntries[num5, 0],
				cityTransportRoute_0[num].routeEntries[num5, 1],
				cityTransportRoute_0[num].routeEntries[num5, 2]
			};
		}
		return null;
	}

	public static int smethod_2(int int_0, int int_1 = 0)
	{
		int num = 0;
		while (true)
		{
			if (num < cityTransportData_0.Length)
			{
				if ((int_1 == 0 && int_0 == cityTransportData_0[num].cityNodeId) || int_0 == cityTransportData_0[num].mapId)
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

	public static void smethod_3()
	{
		string text = Class10.smethod_15(Class63.smethod_7("tbXpCongthanh", 0, "0"));
		if (text == null || text == string.Empty)
		{
			text = Class10.smethod_15(Class10.smethod_33(Class53.string_9 + "\\XaphuCT.txt", 1, 1, 1));
		}
		if (text == null || text == string.Empty)
		{
			return;
		}
		string[] array = text.Split('|');
		if (array.Length != 7)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(';');
			if (array2.Length != 4)
			{
				continue;
			}
			int num = Class10.smethod_11(array2[0]);
			for (int j = 0; j < cityTransportData_0.Length; j++)
			{
				if (num == cityTransportData_0[j].cityNodeId)
				{
					cityTransportData_0[j].customGateName = array2[1];
					cityTransportData_0[j].customGatePos = new uint[2]
					{
						Class10.smethod_12(array2[2]),
						Class10.smethod_12(array2[3])
					};
					break;
				}
			}
		}
	}

	public static void smethod_4()
	{
		string text = null;
		for (int i = 0; i < cityTransportData_0.Length; i++)
		{
			string text2 = string.Empty;
			string text3 = string.Empty;
			if (cityTransportData_0[i].customGateName != null)
			{
				text2 = cityTransportData_0[i].customGateName;
			}
			if (cityTransportData_0[i].customGatePos != null)
			{
				text3 = cityTransportData_0[i].customGatePos[0] + ";" + cityTransportData_0[i].customGatePos[1];
			}
			if (text != null)
			{
				text += "|";
			}
			object obj = text;
			text = string.Concat(obj, cityTransportData_0[i].cityNodeId, ";", text2, ";", text3);
		}
		string text4 = Class10.smethod_16(text);
		Class63.smethod_11(Class63.smethod_1(), "tbXpCongthanh", text4, "", 0);
		Class10.smethod_34(Class53.string_9 + "\\XaphuCT.txt", text4, 1);
	}
}
