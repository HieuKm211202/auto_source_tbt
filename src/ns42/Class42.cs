using System;
using ns10;
using ns27;
using ns34;
using ns36;
using ns41;
using ns61;
using ns9;

namespace ns42;

internal class Class42
{
	public static uint[,] uint_0;

	public static int[] int_0;

	public static MapTeleportRoute[] mapTeleportRoute_0;

	public static MapWaypointData[] mapWaypointData_0;

	static Class42()
	{
		uint[,] array_ = new uint[9, 2];
		Class9.smethod_4(array_, 189655);
		uint_0 = array_;
		int_0 = new int[16]
		{
			74, 75, 76, 77, 103, 131, 136, 140, 224, 225,
			226, 227, 319, 320, 321, 322
		};
		MapTeleportRoute[] array = new MapTeleportRoute[127];
		ref MapTeleportRoute reference = ref array[0];
		MapTeleportRoute mapTeleportRoute = new MapTeleportRoute
		{
			int_0 = 1,
			string_0 = "Ph\u00adîng T\u00adêng"
		};
		uint[,] array_2 = new uint[1, 3];
		Class9.smethod_4(array_2, 189817);
		mapTeleportRoute.uint_0 = array_2;
		mapTeleportRoute.int_1 = 7;
		mapTeleportRoute.string_1 = "TÇn L\u00a8ng";
		reference = mapTeleportRoute;
		ref MapTeleportRoute reference2 = ref array[1];
		MapTeleportRoute mapTeleportRoute2 = new MapTeleportRoute
		{
			int_0 = 7,
			string_0 = "TÇn L\u00a8ng"
		};
		uint[,] array_3 = new uint[1, 3];
		Class9.smethod_4(array_3, 189850);
		mapTeleportRoute2.uint_0 = array_3;
		mapTeleportRoute2.int_1 = 1;
		mapTeleportRoute2.string_1 = "Ph\u00adîng T\u00adêng";
		reference2 = mapTeleportRoute2;
		ref MapTeleportRoute reference3 = ref array[2];
		MapTeleportRoute mapTeleportRoute3 = new MapTeleportRoute
		{
			int_0 = 174,
			string_0 = "Long TuyÒn th«n"
		};
		uint[,] array_4 = new uint[1, 3];
		Class9.smethod_4(array_4, 189883);
		mapTeleportRoute3.uint_0 = array_4;
		mapTeleportRoute3.int_1 = 195;
		mapTeleportRoute3.string_1 = "Nh¹n §·ng s¬n";
		reference3 = mapTeleportRoute3;
		ref MapTeleportRoute reference4 = ref array[3];
		MapTeleportRoute mapTeleportRoute4 = new MapTeleportRoute
		{
			int_0 = 195,
			string_0 = "Nh¹n §·ng s¬n"
		};
		uint[,] array_5 = new uint[1, 3];
		Class9.smethod_4(array_5, 189916);
		mapTeleportRoute4.uint_0 = array_5;
		mapTeleportRoute4.int_1 = 174;
		mapTeleportRoute4.string_1 = "Long TuyÒn th«n";
		reference4 = mapTeleportRoute4;
		ref MapTeleportRoute reference5 = ref array[4];
		MapTeleportRoute mapTeleportRoute5 = new MapTeleportRoute
		{
			int_0 = 54,
			string_0 = "Nam Nh¹c trÊn"
		};
		uint[,] array_6 = new uint[1, 3];
		Class9.smethod_4(array_6, 189949);
		mapTeleportRoute5.uint_0 = array_6;
		mapTeleportRoute5.int_1 = 875;
		mapTeleportRoute5.string_1 = "H¾c Sa ®éng";
		reference5 = mapTeleportRoute5;
		ref MapTeleportRoute reference6 = ref array[5];
		MapTeleportRoute mapTeleportRoute6 = new MapTeleportRoute
		{
			int_0 = 875,
			string_0 = "H¾c Sa ®éng"
		};
		uint[,] array_7 = new uint[1, 3];
		Class9.smethod_4(array_7, 189982);
		mapTeleportRoute6.uint_0 = array_7;
		mapTeleportRoute6.int_1 = 54;
		mapTeleportRoute6.string_1 = "Nam Nh¹c trÊn";
		reference6 = mapTeleportRoute6;
		ref MapTeleportRoute reference7 = ref array[6];
		MapTeleportRoute mapTeleportRoute7 = new MapTeleportRoute
		{
			int_0 = 103,
			string_0 = "ThiÕu L©m ph\u00b8i"
		};
		uint[,] array_8 = new uint[1, 3];
		Class9.smethod_4(array_8, 190015);
		mapTeleportRoute7.uint_0 = array_8;
		mapTeleportRoute7.int_1 = 110;
		mapTeleportRoute7.string_1 = "La H\u00b8n §\u00adêng";
		reference7 = mapTeleportRoute7;
		ref MapTeleportRoute reference8 = ref array[7];
		MapTeleportRoute mapTeleportRoute8 = new MapTeleportRoute
		{
			int_0 = 110,
			string_0 = "La H\u00b8n §\u00adêng"
		};
		uint[,] array_9 = new uint[1, 3];
		Class9.smethod_4(array_9, 190048);
		mapTeleportRoute8.uint_0 = array_9;
		mapTeleportRoute8.int_1 = 103;
		mapTeleportRoute8.string_1 = "ThiÕu L©m ph\u00b8i";
		reference8 = mapTeleportRoute8;
		ref MapTeleportRoute reference9 = ref array[8];
		MapTeleportRoute mapTeleportRoute9 = new MapTeleportRoute
		{
			int_0 = 110,
			string_0 = "La H\u00b8n §\u00adêng"
		};
		uint[,] array_10 = new uint[1, 3];
		Class9.smethod_4(array_10, 190081);
		mapTeleportRoute9.uint_0 = array_10;
		mapTeleportRoute9.int_1 = 114;
		mapTeleportRoute9.string_1 = "108 La H\u00b8n trËn";
		reference9 = mapTeleportRoute9;
		ref MapTeleportRoute reference10 = ref array[9];
		MapTeleportRoute mapTeleportRoute10 = new MapTeleportRoute
		{
			int_0 = 114,
			string_0 = "108 La H\u00b8n trËn"
		};
		uint[,] array_11 = new uint[1, 3];
		Class9.smethod_4(array_11, 190114);
		mapTeleportRoute10.uint_0 = array_11;
		mapTeleportRoute10.int_1 = 110;
		mapTeleportRoute10.string_1 = "La H\u00b8n §\u00adêng";
		reference10 = mapTeleportRoute10;
		ref MapTeleportRoute reference11 = ref array[10];
		MapTeleportRoute mapTeleportRoute11 = new MapTeleportRoute
		{
			int_0 = 1,
			string_0 = "Ph\u00adîng T\u00adêng"
		};
		uint[,] array_12 = new uint[1, 3];
		Class9.smethod_4(array_12, 190147);
		mapTeleportRoute11.uint_0 = array_12;
		mapTeleportRoute11.int_1 = 3;
		mapTeleportRoute11.string_1 = "KiÕm C\u00b8c T©y B¾";
		reference11 = mapTeleportRoute11;
		ref MapTeleportRoute reference12 = ref array[11];
		MapTeleportRoute mapTeleportRoute12 = new MapTeleportRoute
		{
			int_0 = 3,
			string_0 = "KiÕm C\u00b8c T©y B¾"
		};
		uint[,] array_13 = new uint[1, 3];
		Class9.smethod_4(array_13, 190180);
		mapTeleportRoute12.uint_0 = array_13;
		mapTeleportRoute12.int_1 = 1;
		mapTeleportRoute12.string_1 = "Ph\u00adîng T\u00adêng";
		reference12 = mapTeleportRoute12;
		ref MapTeleportRoute reference13 = ref array[12];
		MapTeleportRoute mapTeleportRoute13 = new MapTeleportRoute
		{
			int_0 = 53,
			string_0 = "Ba L\u00a8ng huyÖn"
		};
		uint[,] array_14 = new uint[1, 3];
		Class9.smethod_4(array_14, 190213);
		mapTeleportRoute13.uint_0 = array_14;
		mapTeleportRoute13.int_1 = 70;
		mapTeleportRoute13.string_1 = "Vò L\u00a8ng s¬n";
		reference13 = mapTeleportRoute13;
		ref MapTeleportRoute reference14 = ref array[13];
		MapTeleportRoute mapTeleportRoute14 = new MapTeleportRoute
		{
			int_0 = 70,
			string_0 = "Vò L\u00a8ng s¬n"
		};
		uint[,] array_15 = new uint[1, 3];
		Class9.smethod_4(array_15, 190246);
		mapTeleportRoute14.uint_0 = array_15;
		mapTeleportRoute14.int_1 = 53;
		mapTeleportRoute14.string_1 = "Ba L\u00a8ng huyÖn";
		reference14 = mapTeleportRoute14;
		ref MapTeleportRoute reference15 = ref array[14];
		MapTeleportRoute mapTeleportRoute15 = new MapTeleportRoute
		{
			int_0 = 53,
			string_0 = "Ba L\u00a8ng huyÖn"
		};
		uint[,] array_16 = new uint[1, 3];
		Class9.smethod_4(array_16, 190279);
		mapTeleportRoute15.uint_0 = array_16;
		mapTeleportRoute15.int_1 = 74;
		mapTeleportRoute15.string_1 = "Miªu LÜnh";
		reference15 = mapTeleportRoute15;
		ref MapTeleportRoute reference16 = ref array[15];
		MapTeleportRoute mapTeleportRoute16 = new MapTeleportRoute
		{
			int_0 = 74,
			string_0 = "Miªu LÜnh"
		};
		uint[,] array_17 = new uint[1, 3];
		Class9.smethod_4(array_17, 190312);
		mapTeleportRoute16.uint_0 = array_17;
		mapTeleportRoute16.int_1 = 53;
		mapTeleportRoute16.string_1 = "Ba L\u00a8ng huyÖn";
		reference16 = mapTeleportRoute16;
		ref MapTeleportRoute reference17 = ref array[16];
		MapTeleportRoute mapTeleportRoute17 = new MapTeleportRoute
		{
			int_0 = 174,
			string_0 = "Long TuyÒn th«n"
		};
		uint[,] array_18 = new uint[1, 3];
		Class9.smethod_4(array_18, 190345);
		mapTeleportRoute17.uint_0 = array_18;
		mapTeleportRoute17.int_1 = 193;
		mapTeleportRoute17.string_1 = "Vò Di s¬n";
		reference17 = mapTeleportRoute17;
		ref MapTeleportRoute reference18 = ref array[17];
		MapTeleportRoute mapTeleportRoute18 = new MapTeleportRoute
		{
			int_0 = 193,
			string_0 = "Vò Di s¬n"
		};
		uint[,] array_19 = new uint[1, 3];
		Class9.smethod_4(array_19, 190378);
		mapTeleportRoute18.uint_0 = array_19;
		mapTeleportRoute18.int_1 = 174;
		mapTeleportRoute18.string_1 = "Long TuyÒn th«n";
		reference18 = mapTeleportRoute18;
		ref MapTeleportRoute reference19 = ref array[18];
		MapTeleportRoute mapTeleportRoute19 = new MapTeleportRoute
		{
			int_0 = 80,
			string_0 = "D\u00ad¬ng Ch©u"
		};
		uint[,] array_20 = new uint[1, 3];
		Class9.smethod_4(array_20, 190411);
		mapTeleportRoute19.uint_0 = array_20;
		mapTeleportRoute19.int_1 = 92;
		mapTeleportRoute19.string_1 = "Thôc C\u00ad¬ng s¬n";
		reference19 = mapTeleportRoute19;
		ref MapTeleportRoute reference20 = ref array[19];
		MapTeleportRoute mapTeleportRoute20 = new MapTeleportRoute
		{
			int_0 = 92,
			string_0 = "Thôc C\u00ad¬ng s¬n"
		};
		uint[,] array_21 = new uint[1, 3];
		Class9.smethod_4(array_21, 190444);
		mapTeleportRoute20.uint_0 = array_21;
		mapTeleportRoute20.int_1 = 80;
		mapTeleportRoute20.string_1 = "D\u00ad¬ng Ch©u";
		reference20 = mapTeleportRoute20;
		ref MapTeleportRoute reference21 = ref array[20];
		MapTeleportRoute mapTeleportRoute21 = new MapTeleportRoute
		{
			int_0 = 92,
			string_0 = "Thôc C\u00ad¬ng s¬n"
		};
		uint[,] array_22 = new uint[1, 3];
		Class9.smethod_4(array_22, 190477);
		mapTeleportRoute21.uint_0 = array_22;
		mapTeleportRoute21.int_1 = 93;
		mapTeleportRoute21.string_1 = "TiÕn Cóc ®éng";
		reference21 = mapTeleportRoute21;
		ref MapTeleportRoute reference22 = ref array[21];
		MapTeleportRoute mapTeleportRoute22 = new MapTeleportRoute
		{
			int_1 = 93,
			string_1 = "TiÕn Cóc ®éng"
		};
		uint[,] array_23 = new uint[1, 3];
		Class9.smethod_4(array_23, 190510);
		mapTeleportRoute22.uint_0 = array_23;
		mapTeleportRoute22.int_0 = 92;
		mapTeleportRoute22.string_0 = "Thôc C\u00ad¬ng s¬n";
		reference22 = mapTeleportRoute22;
		ref MapTeleportRoute reference23 = ref array[22];
		MapTeleportRoute mapTeleportRoute23 = new MapTeleportRoute
		{
			int_0 = 78,
			string_0 = "T\u00ad¬ng D\u00ad¬ng"
		};
		uint[,] array_24 = new uint[1, 3];
		Class9.smethod_4(array_24, 190543);
		mapTeleportRoute23.uint_0 = array_24;
		mapTeleportRoute23.int_1 = 90;
		mapTeleportRoute23.string_1 = "Phôc Ng\u00adu S¬n §";
		reference23 = mapTeleportRoute23;
		ref MapTeleportRoute reference24 = ref array[23];
		MapTeleportRoute mapTeleportRoute24 = new MapTeleportRoute
		{
			int_0 = 90,
			string_0 = "Phôc Ng\u00adu S¬n §"
		};
		uint[,] array_25 = new uint[1, 3];
		Class9.smethod_4(array_25, 190576);
		mapTeleportRoute24.uint_0 = array_25;
		mapTeleportRoute24.int_1 = 78;
		mapTeleportRoute24.string_1 = "T\u00ad¬ng D\u00ad¬ng";
		reference24 = mapTeleportRoute24;
		ref MapTeleportRoute reference25 = ref array[24];
		MapTeleportRoute mapTeleportRoute25 = new MapTeleportRoute
		{
			int_0 = 42,
			string_0 = "Thiªn T©m ®éng"
		};
		uint[,] array_26 = new uint[1, 3];
		Class9.smethod_4(array_26, 190609);
		mapTeleportRoute25.uint_0 = array_26;
		mapTeleportRoute25.int_1 = 43;
		mapTeleportRoute25.string_1 = "KiÕm C\u00b8c Trung ";
		reference25 = mapTeleportRoute25;
		ref MapTeleportRoute reference26 = ref array[25];
		MapTeleportRoute mapTeleportRoute26 = new MapTeleportRoute
		{
			int_0 = 43,
			string_0 = "KiÕm C\u00b8c Trung "
		};
		uint[,] array_27 = new uint[1, 3];
		Class9.smethod_4(array_27, 190642);
		mapTeleportRoute26.uint_0 = array_27;
		mapTeleportRoute26.int_1 = 42;
		mapTeleportRoute26.string_1 = "Thiªn T©m ®éng";
		reference26 = mapTeleportRoute26;
		ref MapTeleportRoute reference27 = ref array[26];
		MapTeleportRoute mapTeleportRoute27 = new MapTeleportRoute
		{
			int_0 = 41,
			string_0 = "Phôc Ng\u00adu S¬n T"
		};
		uint[,] array_28 = new uint[3, 3];
		Class9.smethod_4(array_28, 190675);
		mapTeleportRoute27.uint_0 = array_28;
		mapTeleportRoute27.int_1 = 42;
		mapTeleportRoute27.string_1 = "Thiªn T©m ®éng";
		reference27 = mapTeleportRoute27;
		ref MapTeleportRoute reference28 = ref array[27];
		MapTeleportRoute mapTeleportRoute28 = new MapTeleportRoute
		{
			int_0 = 42,
			string_0 = "Thiªn T©m ®éng"
		};
		uint[,] array_29 = new uint[3, 3];
		Class9.smethod_4(array_29, 190732);
		mapTeleportRoute28.uint_0 = array_29;
		mapTeleportRoute28.int_1 = 41;
		mapTeleportRoute28.string_1 = "Phôc Ng\u00adu S¬n T";
		reference28 = mapTeleportRoute28;
		ref MapTeleportRoute reference29 = ref array[28];
		MapTeleportRoute mapTeleportRoute29 = new MapTeleportRoute
		{
			int_0 = 37,
			string_0 = "BiÖn Kinh"
		};
		uint[,] array_30 = new uint[1, 3];
		Class9.smethod_4(array_30, 190789);
		mapTeleportRoute29.uint_0 = array_30;
		mapTeleportRoute29.int_1 = 41;
		mapTeleportRoute29.string_1 = "Phôc Ng\u00adu S¬n T";
		reference29 = mapTeleportRoute29;
		ref MapTeleportRoute reference30 = ref array[29];
		MapTeleportRoute mapTeleportRoute30 = new MapTeleportRoute
		{
			int_0 = 41,
			string_0 = "Phôc Ng\u00adu S¬n T"
		};
		uint[,] array_31 = new uint[1, 3];
		Class9.smethod_4(array_31, 190822);
		mapTeleportRoute30.uint_0 = array_31;
		mapTeleportRoute30.int_1 = 37;
		mapTeleportRoute30.string_1 = "BiÖn Kinh";
		reference30 = mapTeleportRoute30;
		ref MapTeleportRoute reference31 = ref array[30];
		MapTeleportRoute mapTeleportRoute31 = new MapTeleportRoute
		{
			int_0 = 11,
			string_0 = "Thµnh §«"
		};
		uint[,] array_32 = new uint[1, 3];
		Class9.smethod_4(array_32, 190855);
		mapTeleportRoute31.uint_0 = array_32;
		mapTeleportRoute31.int_1 = 21;
		mapTeleportRoute31.string_1 = "Thanh Thµnh s¬n";
		reference31 = mapTeleportRoute31;
		ref MapTeleportRoute reference32 = ref array[31];
		MapTeleportRoute mapTeleportRoute32 = new MapTeleportRoute
		{
			int_0 = 21,
			string_0 = "Thanh Thµnh s¬n"
		};
		uint[,] array_33 = new uint[1, 3];
		Class9.smethod_4(array_33, 190888);
		mapTeleportRoute32.uint_0 = array_33;
		mapTeleportRoute32.int_1 = 11;
		mapTeleportRoute32.string_1 = "Thµnh §«";
		reference32 = mapTeleportRoute32;
		ref MapTeleportRoute reference33 = ref array[32];
		MapTeleportRoute mapTeleportRoute33 = new MapTeleportRoute
		{
			int_0 = 162,
			string_0 = "§¹i Lý"
		};
		uint[,] array_34 = new uint[1, 3];
		Class9.smethod_4(array_34, 190921);
		mapTeleportRoute33.uint_0 = array_34;
		mapTeleportRoute33.int_1 = 167;
		mapTeleportRoute33.string_1 = "§iÓm Th\u00ad¬ng s¬n";
		reference33 = mapTeleportRoute33;
		ref MapTeleportRoute reference34 = ref array[33];
		MapTeleportRoute mapTeleportRoute34 = new MapTeleportRoute
		{
			int_0 = 167,
			string_0 = "§iÓm Th\u00ad¬ng s¬n"
		};
		uint[,] array_35 = new uint[1, 3];
		Class9.smethod_4(array_35, 190954);
		mapTeleportRoute34.uint_0 = array_35;
		mapTeleportRoute34.int_1 = 162;
		mapTeleportRoute34.string_1 = "§¹i Lý";
		reference34 = mapTeleportRoute34;
		ref MapTeleportRoute reference35 = ref array[34];
		MapTeleportRoute mapTeleportRoute35 = new MapTeleportRoute
		{
			int_0 = 175,
			string_0 = "T©y S¬n Th«n"
		};
		uint[,] array_36 = new uint[1, 3];
		Class9.smethod_4(array_36, 190987);
		mapTeleportRoute35.uint_0 = array_36;
		mapTeleportRoute35.int_1 = 195;
		mapTeleportRoute35.string_1 = "Nh¹n §·ng S¬n";
		reference35 = mapTeleportRoute35;
		ref MapTeleportRoute reference36 = ref array[35];
		MapTeleportRoute mapTeleportRoute36 = new MapTeleportRoute
		{
			int_0 = 195,
			string_0 = "Nh¹n §·ng S¬n"
		};
		uint[,] array_37 = new uint[1, 3];
		Class9.smethod_4(array_37, 191020);
		mapTeleportRoute36.uint_0 = array_37;
		mapTeleportRoute36.int_1 = 175;
		mapTeleportRoute36.string_1 = "T©y S¬n Th«n";
		reference36 = mapTeleportRoute36;
		ref MapTeleportRoute reference37 = ref array[36];
		MapTeleportRoute mapTeleportRoute37 = new MapTeleportRoute
		{
			int_0 = 53,
			string_0 = "Ba L\u00a8ng huyÖn"
		};
		uint[,] array_38 = new uint[1, 3];
		Class9.smethod_4(array_38, 191053);
		mapTeleportRoute37.uint_0 = array_38;
		mapTeleportRoute37.int_1 = 199;
		mapTeleportRoute37.string_1 = "Vò L\u00a8ng ®éng";
		reference37 = mapTeleportRoute37;
		ref MapTeleportRoute reference38 = ref array[37];
		MapTeleportRoute mapTeleportRoute38 = new MapTeleportRoute
		{
			int_0 = 199,
			string_0 = "Vò L\u00a8ng ®éng"
		};
		uint[,] array_39 = new uint[1, 3];
		Class9.smethod_4(array_39, 191086);
		mapTeleportRoute38.uint_0 = array_39;
		mapTeleportRoute38.int_1 = 53;
		mapTeleportRoute38.string_1 = "Ba L\u00a8ng huyÖn";
		reference38 = mapTeleportRoute38;
		ref MapTeleportRoute reference39 = ref array[38];
		MapTeleportRoute mapTeleportRoute39 = new MapTeleportRoute
		{
			int_0 = 53,
			string_0 = "Ba L\u00a8ng huyÖn"
		};
		uint[,] array_40 = new uint[1, 3];
		Class9.smethod_4(array_40, 191119);
		mapTeleportRoute39.uint_0 = array_40;
		mapTeleportRoute39.int_1 = 74;
		mapTeleportRoute39.string_1 = "Miªu LÜnh";
		reference39 = mapTeleportRoute39;
		ref MapTeleportRoute reference40 = ref array[39];
		MapTeleportRoute mapTeleportRoute40 = new MapTeleportRoute
		{
			int_0 = 74,
			string_0 = "Miªu LÜnh"
		};
		uint[,] array_41 = new uint[1, 3];
		Class9.smethod_4(array_41, 191152);
		mapTeleportRoute40.uint_0 = array_41;
		mapTeleportRoute40.int_1 = 53;
		mapTeleportRoute40.string_1 = "Ba L\u00a8ng huyÖn";
		reference40 = mapTeleportRoute40;
		ref MapTeleportRoute reference41 = ref array[40];
		MapTeleportRoute mapTeleportRoute41 = new MapTeleportRoute
		{
			int_0 = 74,
			string_0 = "Miªu LÜnh"
		};
		uint[,] array_42 = new uint[5, 3];
		Class9.smethod_4(array_42, 191185);
		mapTeleportRoute41.uint_0 = array_42;
		mapTeleportRoute41.int_1 = 76;
		mapTeleportRoute41.string_1 = "S¬n B¶o ®éng";
		reference41 = mapTeleportRoute41;
		ref MapTeleportRoute reference42 = ref array[41];
		MapTeleportRoute mapTeleportRoute42 = new MapTeleportRoute
		{
			int_0 = 76,
			string_0 = "S¬n B¶o ®éng"
		};
		uint[,] array_43 = new uint[5, 3];
		Class9.smethod_4(array_43, 191266);
		mapTeleportRoute42.uint_0 = array_43;
		mapTeleportRoute42.int_1 = 74;
		mapTeleportRoute42.string_1 = "Miªu LÜnh";
		reference42 = mapTeleportRoute42;
		ref MapTeleportRoute reference43 = ref array[42];
		MapTeleportRoute mapTeleportRoute43 = new MapTeleportRoute
		{
			int_0 = 76,
			string_0 = "S¬n B¶o ®éng"
		};
		uint[,] array_44 = new uint[2, 3];
		Class9.smethod_4(array_44, 191347);
		mapTeleportRoute43.uint_0 = array_44;
		mapTeleportRoute43.int_1 = 75;
		mapTeleportRoute43.string_1 = "Kho¶ Lang ®éng";
		reference43 = mapTeleportRoute43;
		ref MapTeleportRoute reference44 = ref array[43];
		MapTeleportRoute mapTeleportRoute44 = new MapTeleportRoute
		{
			int_0 = 75,
			string_0 = "Kho¶ Lang ®éng"
		};
		uint[,] array_45 = new uint[2, 3];
		Class9.smethod_4(array_45, 191392);
		mapTeleportRoute44.uint_0 = array_45;
		mapTeleportRoute44.int_1 = 76;
		mapTeleportRoute44.string_1 = "S¬n B¶o ®éng";
		reference44 = mapTeleportRoute44;
		ref MapTeleportRoute reference45 = ref array[44];
		MapTeleportRoute mapTeleportRoute45 = new MapTeleportRoute
		{
			int_0 = 75,
			string_0 = "Kho¶ Lang ®éng"
		};
		uint[,] array_46 = new uint[2, 3];
		Class9.smethod_4(array_46, 191437);
		mapTeleportRoute45.uint_0 = array_46;
		mapTeleportRoute45.int_1 = 77;
		mapTeleportRoute45.string_1 = "YÕn Tö ®éng";
		reference45 = mapTeleportRoute45;
		ref MapTeleportRoute reference46 = ref array[45];
		MapTeleportRoute mapTeleportRoute46 = new MapTeleportRoute
		{
			int_0 = 77,
			string_0 = "YÕn Tö ®éng"
		};
		uint[,] array_47 = new uint[2, 3];
		Class9.smethod_4(array_47, 191482);
		mapTeleportRoute46.uint_0 = array_47;
		mapTeleportRoute46.int_1 = 75;
		mapTeleportRoute46.string_1 = "Kho¶ Lang ®éng";
		reference46 = mapTeleportRoute46;
		ref MapTeleportRoute reference47 = ref array[46];
		MapTeleportRoute mapTeleportRoute47 = new MapTeleportRoute
		{
			int_0 = 20,
			string_0 = "Giang T©n Th«n"
		};
		uint[,] array_48 = new uint[1, 3];
		Class9.smethod_4(array_48, 191527);
		mapTeleportRoute47.uint_0 = array_48;
		mapTeleportRoute47.int_1 = 202;
		mapTeleportRoute47.string_1 = "Phï Dung ®éng";
		reference47 = mapTeleportRoute47;
		ref MapTeleportRoute reference48 = ref array[47];
		MapTeleportRoute mapTeleportRoute48 = new MapTeleportRoute
		{
			int_0 = 202,
			string_0 = "Phï Dung ®éng"
		};
		uint[,] array_49 = new uint[1, 3];
		Class9.smethod_4(array_49, 191560);
		mapTeleportRoute48.uint_0 = array_49;
		mapTeleportRoute48.int_1 = 20;
		mapTeleportRoute48.string_1 = "Giang T©n Th«n";
		reference48 = mapTeleportRoute48;
		ref MapTeleportRoute reference49 = ref array[48];
		MapTeleportRoute mapTeleportRoute49 = new MapTeleportRoute
		{
			int_0 = 99,
			string_0 = "VÜnh L¹c trÊn"
		};
		uint[,] array_50 = new uint[1, 3];
		Class9.smethod_4(array_50, 191593);
		mapTeleportRoute49.uint_0 = array_50;
		mapTeleportRoute49.int_1 = 2;
		mapTeleportRoute49.string_1 = "Hoa S¬n";
		reference49 = mapTeleportRoute49;
		ref MapTeleportRoute reference50 = ref array[49];
		MapTeleportRoute mapTeleportRoute50 = new MapTeleportRoute
		{
			int_0 = 2,
			string_0 = "Hoa S¬n"
		};
		uint[,] array_51 = new uint[1, 3];
		Class9.smethod_4(array_51, 191626);
		mapTeleportRoute50.uint_0 = array_51;
		mapTeleportRoute50.int_1 = 99;
		mapTeleportRoute50.string_1 = "VÜnh L¹c trÊn";
		reference50 = mapTeleportRoute50;
		ref MapTeleportRoute reference51 = ref array[50];
		MapTeleportRoute mapTeleportRoute51 = new MapTeleportRoute
		{
			int_0 = 2,
			string_0 = "Hoa S¬n"
		};
		uint[,] array_52 = new uint[1, 3];
		Class9.smethod_4(array_52, 191659);
		mapTeleportRoute51.uint_0 = array_52;
		mapTeleportRoute51.int_1 = 333;
		mapTeleportRoute51.string_1 = "Hoa S¬n ph\u00b8i";
		reference51 = mapTeleportRoute51;
		ref MapTeleportRoute reference52 = ref array[51];
		MapTeleportRoute mapTeleportRoute52 = new MapTeleportRoute
		{
			int_0 = 333,
			string_0 = "Hoa S¬n ph\u00b8i"
		};
		uint[,] array_53 = new uint[1, 3];
		Class9.smethod_4(array_53, 191692);
		mapTeleportRoute52.uint_0 = array_53;
		mapTeleportRoute52.int_1 = 2;
		mapTeleportRoute52.string_1 = "Hoa S¬n";
		reference52 = mapTeleportRoute52;
		ref MapTeleportRoute reference53 = ref array[52];
		MapTeleportRoute mapTeleportRoute53 = new MapTeleportRoute
		{
			int_0 = 100,
			string_0 = "Chu Tiªn trÊn"
		};
		uint[,] array_54 = new uint[1, 3];
		Class9.smethod_4(array_54, 191725);
		mapTeleportRoute53.uint_0 = array_54;
		mapTeleportRoute53.int_1 = 204;
		mapTeleportRoute53.string_1 = "Phi Thiªn ®éng";
		reference53 = mapTeleportRoute53;
		ref MapTeleportRoute reference54 = ref array[53];
		MapTeleportRoute mapTeleportRoute54 = new MapTeleportRoute
		{
			int_0 = 204,
			string_0 = "Phi Thiªn ®éng"
		};
		uint[,] array_55 = new uint[1, 3];
		Class9.smethod_4(array_55, 191758);
		mapTeleportRoute54.uint_0 = array_55;
		mapTeleportRoute54.int_1 = 100;
		mapTeleportRoute54.string_1 = "Chu Tiªn trÊn";
		reference54 = mapTeleportRoute54;
		ref MapTeleportRoute reference55 = ref array[54];
		MapTeleportRoute mapTeleportRoute55 = new MapTeleportRoute
		{
			int_0 = 101,
			string_0 = "§¹o H\u00ad¬ng th«n"
		};
		uint[,] array_56 = new uint[1, 3];
		Class9.smethod_4(array_56, 191791);
		mapTeleportRoute55.uint_0 = array_56;
		mapTeleportRoute55.int_1 = 205;
		mapTeleportRoute55.string_1 = "D\u00ad¬ng Trung ®én";
		reference55 = mapTeleportRoute55;
		ref MapTeleportRoute reference56 = ref array[55];
		MapTeleportRoute mapTeleportRoute56 = new MapTeleportRoute
		{
			int_0 = 205,
			string_0 = "D\u00ad¬ng Trung ®én"
		};
		uint[,] array_57 = new uint[1, 3];
		Class9.smethod_4(array_57, 191824);
		mapTeleportRoute56.uint_0 = array_57;
		mapTeleportRoute56.int_1 = 101;
		mapTeleportRoute56.string_1 = "§¹o H\u00ad¬ng th«n";
		reference56 = mapTeleportRoute56;
		ref MapTeleportRoute reference57 = ref array[56];
		MapTeleportRoute mapTeleportRoute57 = new MapTeleportRoute
		{
			int_0 = 121,
			string_0 = "Long M«n trÊn"
		};
		uint[,] array_58 = new uint[1, 3];
		Class9.smethod_4(array_58, 191857);
		mapTeleportRoute57.uint_0 = array_58;
		mapTeleportRoute57.int_1 = 340;
		mapTeleportRoute57.string_1 = "M¹c Cao QuËt";
		reference57 = mapTeleportRoute57;
		ref MapTeleportRoute reference58 = ref array[57];
		MapTeleportRoute mapTeleportRoute58 = new MapTeleportRoute
		{
			int_0 = 340,
			string_0 = "M¹c Cao QuËt"
		};
		uint[,] array_59 = new uint[1, 3];
		Class9.smethod_4(array_59, 191890);
		mapTeleportRoute58.uint_0 = array_59;
		mapTeleportRoute58.int_1 = 121;
		mapTeleportRoute58.string_1 = "Long M«n trÊn";
		reference58 = mapTeleportRoute58;
		ref MapTeleportRoute reference59 = ref array[58];
		MapTeleportRoute mapTeleportRoute59 = new MapTeleportRoute
		{
			int_0 = 131,
			string_0 = "C«n L«n ph\u00b8i"
		};
		uint[,] array_60 = new uint[1, 3];
		Class9.smethod_4(array_60, 191923);
		mapTeleportRoute59.uint_0 = array_60;
		mapTeleportRoute59.int_1 = 136;
		mapTeleportRoute59.string_1 = "Kho\u00b8i Ho¹t L©m";
		reference59 = mapTeleportRoute59;
		ref MapTeleportRoute reference60 = ref array[59];
		MapTeleportRoute mapTeleportRoute60 = new MapTeleportRoute
		{
			int_0 = 136,
			string_0 = "Kho\u00b8i Ho¹t L©m"
		};
		uint[,] array_61 = new uint[1, 3];
		Class9.smethod_4(array_61, 191956);
		mapTeleportRoute60.uint_0 = array_61;
		mapTeleportRoute60.int_1 = 131;
		mapTeleportRoute60.string_1 = "C«n L«n ph\u00b8i";
		reference60 = mapTeleportRoute60;
		ref MapTeleportRoute reference61 = ref array[60];
		MapTeleportRoute mapTeleportRoute61 = new MapTeleportRoute
		{
			int_0 = 136,
			string_0 = "Kho\u00b8i Ho¹t L©m"
		};
		uint[,] array_62 = new uint[1, 3];
		Class9.smethod_4(array_62, 191989);
		mapTeleportRoute61.uint_0 = array_62;
		mapTeleportRoute61.int_1 = 224;
		mapTeleportRoute61.string_1 = "Sa m¹c ®Þa biÓu";
		reference61 = mapTeleportRoute61;
		ref MapTeleportRoute reference62 = ref array[61];
		MapTeleportRoute mapTeleportRoute62 = new MapTeleportRoute
		{
			int_0 = 121,
			string_0 = "Long M«n trÊn"
		};
		uint[,] array_63 = new uint[1, 3];
		Class9.smethod_4(array_63, 192022);
		mapTeleportRoute62.uint_0 = array_63;
		mapTeleportRoute62.int_1 = 131;
		mapTeleportRoute62.string_1 = "C«n L«n ph\u00b8i";
		reference62 = mapTeleportRoute62;
		ref MapTeleportRoute reference63 = ref array[62];
		MapTeleportRoute mapTeleportRoute63 = new MapTeleportRoute
		{
			int_0 = 131,
			string_0 = "C«n L«n ph\u00b8i"
		};
		uint[,] array_64 = new uint[1, 3];
		Class9.smethod_4(array_64, 192055);
		mapTeleportRoute63.uint_0 = array_64;
		mapTeleportRoute63.int_1 = 121;
		mapTeleportRoute63.string_1 = "Long M«n trÊn";
		reference63 = mapTeleportRoute63;
		ref MapTeleportRoute reference64 = ref array[63];
		MapTeleportRoute mapTeleportRoute64 = new MapTeleportRoute
		{
			int_0 = 121,
			string_0 = "Long M«n trÊn"
		};
		uint[,] array_65 = new uint[1, 3];
		Class9.smethod_4(array_65, 192088);
		mapTeleportRoute64.uint_0 = array_65;
		mapTeleportRoute64.int_1 = 336;
		mapTeleportRoute64.string_1 = "Phong L\u00a8ng ®é";
		reference64 = mapTeleportRoute64;
		ref MapTeleportRoute reference65 = ref array[64];
		MapTeleportRoute mapTeleportRoute65 = new MapTeleportRoute
		{
			int_0 = 336,
			string_0 = "Phong L\u00a8ng ®é"
		};
		uint[,] array_66 = new uint[1, 3];
		Class9.smethod_4(array_66, 192121);
		mapTeleportRoute65.uint_0 = array_66;
		mapTeleportRoute65.int_1 = 121;
		mapTeleportRoute65.string_1 = "Long M«n trÊn";
		reference65 = mapTeleportRoute65;
		ref MapTeleportRoute reference66 = ref array[65];
		MapTeleportRoute mapTeleportRoute66 = new MapTeleportRoute
		{
			int_0 = 336,
			string_0 = "Phong L\u00a8ng ®é"
		};
		uint[,] array_67 = new uint[1, 3];
		Class9.smethod_4(array_67, 192154);
		mapTeleportRoute66.uint_0 = array_67;
		mapTeleportRoute66.int_1 = 341;
		mapTeleportRoute66.string_1 = "M¹c B¾c Th¶o Ng";
		reference66 = mapTeleportRoute66;
		ref MapTeleportRoute reference67 = ref array[66];
		MapTeleportRoute mapTeleportRoute67 = new MapTeleportRoute
		{
			int_0 = 341,
			string_0 = "M¹c B¾c Th¶o Ng"
		};
		uint[,] array_68 = new uint[1, 3];
		Class9.smethod_4(array_68, 192187);
		mapTeleportRoute67.uint_0 = array_68;
		mapTeleportRoute67.int_1 = 336;
		mapTeleportRoute67.string_1 = "Phong L\u00a8ng ®é";
		reference67 = mapTeleportRoute67;
		ref MapTeleportRoute reference68 = ref array[67];
		MapTeleportRoute mapTeleportRoute68 = new MapTeleportRoute
		{
			int_0 = 121,
			string_0 = "Long M«n trÊn"
		};
		uint[,] array_69 = new uint[1, 3];
		Class9.smethod_4(array_69, 192220);
		mapTeleportRoute68.uint_0 = array_69;
		mapTeleportRoute68.int_1 = 140;
		mapTeleportRoute68.string_1 = "D\u00adîc V\u00ad¬ng Cèc";
		reference68 = mapTeleportRoute68;
		ref MapTeleportRoute reference69 = ref array[68];
		MapTeleportRoute mapTeleportRoute69 = new MapTeleportRoute
		{
			int_0 = 121,
			string_0 = "Long M«n trÊn"
		};
		uint[,] array_70 = new uint[1, 3];
		Class9.smethod_4(array_70, 192253);
		mapTeleportRoute69.uint_0 = array_70;
		mapTeleportRoute69.int_1 = 200;
		mapTeleportRoute69.string_1 = "Cöu D\u00ad¬ng §éng";
		reference69 = mapTeleportRoute69;
		ref MapTeleportRoute reference70 = ref array[69];
		MapTeleportRoute mapTeleportRoute70 = new MapTeleportRoute
		{
			int_0 = 200,
			string_0 = "Cöu D\u00ad¬ng §éng"
		};
		uint[,] array_71 = new uint[1, 3];
		Class9.smethod_4(array_71, 192286);
		mapTeleportRoute70.uint_0 = array_71;
		mapTeleportRoute70.int_1 = 121;
		mapTeleportRoute70.string_1 = "Long M«n trÊn";
		reference70 = mapTeleportRoute70;
		ref MapTeleportRoute reference71 = ref array[70];
		MapTeleportRoute mapTeleportRoute71 = new MapTeleportRoute
		{
			int_0 = 140,
			string_0 = "D\u00adîc V\u00ad¬ng Cèc"
		};
		uint[,] array_72 = new uint[1, 3];
		Class9.smethod_4(array_72, 192319);
		mapTeleportRoute71.uint_0 = array_72;
		mapTeleportRoute71.int_1 = 121;
		mapTeleportRoute71.string_1 = "Long M«n trÊn";
		reference71 = mapTeleportRoute71;
		ref MapTeleportRoute reference72 = ref array[71];
		MapTeleportRoute mapTeleportRoute72 = new MapTeleportRoute
		{
			int_0 = 153,
			string_0 = "Th¹ch Cæ trÊn"
		};
		uint[,] array_73 = new uint[1, 3];
		Class9.smethod_4(array_73, 192352);
		mapTeleportRoute72.uint_0 = array_73;
		mapTeleportRoute72.int_1 = 203;
		mapTeleportRoute72.string_1 = "V« Danh ®éng";
		reference72 = mapTeleportRoute72;
		ref MapTeleportRoute reference73 = ref array[72];
		MapTeleportRoute mapTeleportRoute73 = new MapTeleportRoute
		{
			int_0 = 203,
			string_0 = "V« Danh ®éng"
		};
		uint[,] array_74 = new uint[1, 3];
		Class9.smethod_4(array_74, 192385);
		mapTeleportRoute73.uint_0 = array_74;
		mapTeleportRoute73.int_1 = 153;
		mapTeleportRoute73.string_1 = "Th¹ch Cæ trÊn";
		reference73 = mapTeleportRoute73;
		ref MapTeleportRoute reference74 = ref array[73];
		MapTeleportRoute mapTeleportRoute74 = new MapTeleportRoute
		{
			int_0 = 174,
			string_0 = "Long TuyÒn th«n"
		};
		uint[,] array_75 = new uint[1, 5];
		Class9.smethod_4(array_75, 192418);
		mapTeleportRoute74.uint_0 = array_75;
		mapTeleportRoute74.int_1 = 198;
		mapTeleportRoute74.string_1 = "Thanh khª ®éng";
		reference74 = mapTeleportRoute74;
		ref MapTeleportRoute reference75 = ref array[74];
		MapTeleportRoute mapTeleportRoute75 = new MapTeleportRoute
		{
			int_0 = 198,
			string_0 = "Thanh khª ®éng"
		};
		uint[,] array_76 = new uint[1, 3];
		Class9.smethod_4(array_76, 192459);
		mapTeleportRoute75.uint_0 = array_76;
		mapTeleportRoute75.int_1 = 174;
		mapTeleportRoute75.string_1 = "Long TuyÒn th«n";
		reference75 = mapTeleportRoute75;
		ref MapTeleportRoute reference76 = ref array[75];
		MapTeleportRoute mapTeleportRoute76 = new MapTeleportRoute
		{
			int_0 = 174,
			string_0 = "Long TuyÒn th«n"
		};
		uint[,] array_77 = new uint[1, 3];
		Class9.smethod_4(array_77, 192492);
		mapTeleportRoute76.uint_0 = array_77;
		mapTeleportRoute76.int_1 = 179;
		mapTeleportRoute76.string_1 = "La Tiªu s¬n";
		reference76 = mapTeleportRoute76;
		ref MapTeleportRoute reference77 = ref array[76];
		MapTeleportRoute mapTeleportRoute77 = new MapTeleportRoute
		{
			int_0 = 179,
			string_0 = "La Tiªu s¬n"
		};
		uint[,] array_78 = new uint[1, 3];
		Class9.smethod_4(array_78, 192525);
		mapTeleportRoute77.uint_0 = array_78;
		mapTeleportRoute77.int_1 = 174;
		mapTeleportRoute77.string_1 = "Long TuyÒn th«n";
		reference77 = mapTeleportRoute77;
		ref MapTeleportRoute reference78 = ref array[77];
		MapTeleportRoute mapTeleportRoute78 = new MapTeleportRoute
		{
			int_0 = 179,
			string_0 = "La Tiªu s¬n"
		};
		uint[,] array_79 = new uint[1, 3];
		Class9.smethod_4(array_79, 192558);
		mapTeleportRoute78.uint_0 = array_79;
		mapTeleportRoute78.int_1 = 181;
		mapTeleportRoute78.string_1 = "L\u00adìng Thñy ®éng";
		reference78 = mapTeleportRoute78;
		ref MapTeleportRoute reference79 = ref array[78];
		MapTeleportRoute mapTeleportRoute79 = new MapTeleportRoute
		{
			int_0 = 181,
			string_0 = "L\u00adìng Thñy ®éng"
		};
		uint[,] array_80 = new uint[1, 3];
		Class9.smethod_4(array_80, 192591);
		mapTeleportRoute79.uint_0 = array_80;
		mapTeleportRoute79.int_1 = 179;
		mapTeleportRoute79.string_1 = "La Tiªu s¬n";
		reference79 = mapTeleportRoute79;
		ref MapTeleportRoute reference80 = ref array[79];
		MapTeleportRoute mapTeleportRoute80 = new MapTeleportRoute
		{
			int_0 = 179,
			string_0 = "La Tiªu s¬n"
		};
		uint[,] array_81 = new uint[2, 3];
		Class9.smethod_4(array_81, 192624);
		mapTeleportRoute80.uint_0 = array_81;
		mapTeleportRoute80.int_1 = 182;
		mapTeleportRoute80.string_1 = "NghiÖt Long ®én";
		reference80 = mapTeleportRoute80;
		ref MapTeleportRoute reference81 = ref array[80];
		MapTeleportRoute mapTeleportRoute81 = new MapTeleportRoute
		{
			int_0 = 182,
			string_0 = "NghiÖt Long ®én"
		};
		uint[,] array_82 = new uint[2, 3];
		Class9.smethod_4(array_82, 192669);
		mapTeleportRoute81.uint_0 = array_82;
		mapTeleportRoute81.int_1 = 179;
		mapTeleportRoute81.string_1 = "La Tiªu s¬n";
		reference81 = mapTeleportRoute81;
		ref MapTeleportRoute reference82 = ref array[81];
		MapTeleportRoute mapTeleportRoute82 = new MapTeleportRoute
		{
			int_0 = 175,
			string_0 = "T©y S¬n th«n"
		};
		uint[,] array_83 = new uint[1, 3];
		Class9.smethod_4(array_83, 192714);
		mapTeleportRoute82.uint_0 = array_83;
		mapTeleportRoute82.int_1 = 195;
		mapTeleportRoute82.string_1 = "Nh¹n §·ng s¬n";
		reference82 = mapTeleportRoute82;
		ref MapTeleportRoute reference83 = ref array[82];
		MapTeleportRoute mapTeleportRoute83 = new MapTeleportRoute
		{
			int_0 = 195,
			string_0 = "Nh¹n §·ng s¬n"
		};
		uint[,] array_84 = new uint[1, 3];
		Class9.smethod_4(array_84, 192747);
		mapTeleportRoute83.uint_0 = array_84;
		mapTeleportRoute83.int_1 = 175;
		mapTeleportRoute83.string_1 = "T©y S¬n th«n";
		reference83 = mapTeleportRoute83;
		ref MapTeleportRoute reference84 = ref array[83];
		MapTeleportRoute mapTeleportRoute84 = new MapTeleportRoute
		{
			int_0 = 136,
			string_0 = "Kho\u00b8i Ho¹t L©m"
		};
		uint[,] array_85 = new uint[1, 3];
		Class9.smethod_4(array_85, 192780);
		mapTeleportRoute84.uint_0 = array_85;
		mapTeleportRoute84.int_1 = 224;
		mapTeleportRoute84.string_1 = "Sa m¹c ®Þa biÓu";
		reference84 = mapTeleportRoute84;
		ref MapTeleportRoute reference85 = ref array[84];
		MapTeleportRoute mapTeleportRoute85 = new MapTeleportRoute
		{
			int_0 = 224,
			string_0 = "Sa m¹c ®Þa biÓu"
		};
		uint[,] array_86 = new uint[1, 3];
		Class9.smethod_4(array_86, 192813);
		mapTeleportRoute85.uint_0 = array_86;
		mapTeleportRoute85.int_1 = 136;
		mapTeleportRoute85.string_1 = "Kho\u00b8i Ho¹t L©m";
		reference85 = mapTeleportRoute85;
		ref MapTeleportRoute reference86 = ref array[85];
		MapTeleportRoute mapTeleportRoute86 = new MapTeleportRoute
		{
			int_0 = 224,
			string_0 = "Sa m¹c ®Þa biÓu"
		};
		uint[,] array_87 = new uint[6, 3];
		Class9.smethod_4(array_87, 192846);
		mapTeleportRoute86.uint_0 = array_87;
		mapTeleportRoute86.int_1 = 225;
		mapTeleportRoute86.string_1 = "Sa M¹c 1";
		reference86 = mapTeleportRoute86;
		ref MapTeleportRoute reference87 = ref array[86];
		MapTeleportRoute mapTeleportRoute87 = new MapTeleportRoute
		{
			int_0 = 224,
			string_0 = "Sa m¹c ®Þa biÓu"
		};
		uint[,] array_88 = new uint[6, 3];
		Class9.smethod_4(array_88, 192939);
		mapTeleportRoute87.uint_0 = array_88;
		mapTeleportRoute87.int_1 = 226;
		mapTeleportRoute87.string_1 = "Sa M¹c 2";
		reference87 = mapTeleportRoute87;
		ref MapTeleportRoute reference88 = ref array[87];
		MapTeleportRoute mapTeleportRoute88 = new MapTeleportRoute
		{
			int_0 = 224,
			string_0 = "Sa m¹c ®Þa biÓu"
		};
		uint[,] array_89 = new uint[6, 3];
		Class9.smethod_4(array_89, 193032);
		mapTeleportRoute88.uint_0 = array_89;
		mapTeleportRoute88.int_1 = 227;
		mapTeleportRoute88.string_1 = "Sa M¹c 3";
		reference88 = mapTeleportRoute88;
		ref MapTeleportRoute reference89 = ref array[88];
		MapTeleportRoute mapTeleportRoute89 = new MapTeleportRoute
		{
			int_0 = 227,
			string_0 = "Sa M¹c 3"
		};
		uint[,] array_90 = new uint[2, 3];
		Class9.smethod_4(array_90, 193125);
		mapTeleportRoute89.uint_0 = array_90;
		mapTeleportRoute89.int_1 = 224;
		mapTeleportRoute89.string_1 = "Sa m¹c ®Þa biÓu";
		reference89 = mapTeleportRoute89;
		ref MapTeleportRoute reference90 = ref array[89];
		MapTeleportRoute mapTeleportRoute90 = new MapTeleportRoute
		{
			int_0 = 227,
			string_0 = "Sa M¹c 3"
		};
		uint[,] array_91 = new uint[2, 3];
		Class9.smethod_4(array_91, 193170);
		mapTeleportRoute90.uint_0 = array_91;
		mapTeleportRoute90.int_1 = 225;
		mapTeleportRoute90.string_1 = "Sa M¹c 1";
		reference90 = mapTeleportRoute90;
		ref MapTeleportRoute reference91 = ref array[90];
		MapTeleportRoute mapTeleportRoute91 = new MapTeleportRoute
		{
			int_0 = 227,
			string_0 = "Sa M¹c 3"
		};
		uint[,] array_92 = new uint[2, 3];
		Class9.smethod_4(array_92, 193215);
		mapTeleportRoute91.uint_0 = array_92;
		mapTeleportRoute91.int_1 = 226;
		mapTeleportRoute91.string_1 = "Sa M¹c 2";
		reference91 = mapTeleportRoute91;
		ref MapTeleportRoute reference92 = ref array[91];
		MapTeleportRoute mapTeleportRoute92 = new MapTeleportRoute
		{
			int_0 = 226,
			string_0 = "Sa M¹c 2"
		};
		uint[,] array_93 = new uint[4, 3];
		Class9.smethod_4(array_93, 193260);
		mapTeleportRoute92.uint_0 = array_93;
		mapTeleportRoute92.int_1 = 227;
		mapTeleportRoute92.string_1 = "Sa M¹c 3";
		reference92 = mapTeleportRoute92;
		ref MapTeleportRoute reference93 = ref array[92];
		MapTeleportRoute mapTeleportRoute93 = new MapTeleportRoute
		{
			int_0 = 226,
			string_0 = "Sa M¹c 2"
		};
		uint[,] array_94 = new uint[4, 3];
		Class9.smethod_4(array_94, 193329);
		mapTeleportRoute93.uint_0 = array_94;
		mapTeleportRoute93.int_1 = 225;
		mapTeleportRoute93.string_1 = "Sa M¹c 1";
		reference93 = mapTeleportRoute93;
		ref MapTeleportRoute reference94 = ref array[93];
		MapTeleportRoute mapTeleportRoute94 = new MapTeleportRoute
		{
			int_0 = 226,
			string_0 = "Sa M¹c 2"
		};
		uint[,] array_95 = new uint[4, 3];
		Class9.smethod_4(array_95, 193398);
		mapTeleportRoute94.uint_0 = array_95;
		mapTeleportRoute94.int_1 = 224;
		mapTeleportRoute94.string_1 = "Sa m¹c ®Þa biÓu";
		reference94 = mapTeleportRoute94;
		ref MapTeleportRoute reference95 = ref array[94];
		MapTeleportRoute mapTeleportRoute95 = new MapTeleportRoute
		{
			int_0 = 225,
			string_0 = "Sa M¹c 1"
		};
		uint[,] array_96 = new uint[2, 3];
		Class9.smethod_4(array_96, 193467);
		mapTeleportRoute95.uint_0 = array_96;
		mapTeleportRoute95.int_1 = 224;
		mapTeleportRoute95.string_1 = "Sa m¹c ®Þa biÓu";
		reference95 = mapTeleportRoute95;
		ref MapTeleportRoute reference96 = ref array[95];
		MapTeleportRoute mapTeleportRoute96 = new MapTeleportRoute
		{
			int_0 = 225,
			string_0 = "Sa M¹c 1"
		};
		uint[,] array_97 = new uint[2, 3];
		Class9.smethod_4(array_97, 193512);
		mapTeleportRoute96.uint_0 = array_97;
		mapTeleportRoute96.int_1 = 226;
		mapTeleportRoute96.string_1 = "Sa M¹c 2";
		reference96 = mapTeleportRoute96;
		ref MapTeleportRoute reference97 = ref array[96];
		MapTeleportRoute mapTeleportRoute97 = new MapTeleportRoute
		{
			int_0 = 225,
			string_0 = "Sa M¹c 1"
		};
		uint[,] array_98 = new uint[2, 3];
		Class9.smethod_4(array_98, 193557);
		mapTeleportRoute97.uint_0 = array_98;
		mapTeleportRoute97.int_1 = 227;
		mapTeleportRoute97.string_1 = "Sa M¹c 3";
		reference97 = mapTeleportRoute97;
		ref MapTeleportRoute reference98 = ref array[97];
		MapTeleportRoute mapTeleportRoute98 = new MapTeleportRoute
		{
			int_0 = 321,
			string_0 = "Tr\u00adêng B¹ch s¬n N"
		};
		uint[,] array_99 = new uint[2, 3];
		Class9.smethod_4(array_99, 193602);
		mapTeleportRoute98.uint_0 = array_99;
		mapTeleportRoute98.int_1 = 320;
		mapTeleportRoute98.string_1 = "Ch©n nói Tr\u00adêng";
		reference98 = mapTeleportRoute98;
		ref MapTeleportRoute reference99 = ref array[98];
		MapTeleportRoute mapTeleportRoute99 = new MapTeleportRoute
		{
			int_0 = 320,
			string_0 = "Ch©n nói Tr\u00adêng"
		};
		uint[,] array_100 = new uint[2, 3];
		Class9.smethod_4(array_100, 193647);
		mapTeleportRoute99.uint_0 = array_100;
		mapTeleportRoute99.int_1 = 321;
		mapTeleportRoute99.string_1 = "Tr\u00adêng B¹ch s¬n N";
		reference99 = mapTeleportRoute99;
		ref MapTeleportRoute reference100 = ref array[99];
		MapTeleportRoute mapTeleportRoute100 = new MapTeleportRoute
		{
			int_0 = 320,
			string_0 = "Ch©n nói Tr\u00adêng"
		};
		uint[,] array_101 = new uint[2, 3];
		Class9.smethod_4(array_101, 193692);
		mapTeleportRoute100.uint_0 = array_101;
		mapTeleportRoute100.int_1 = 322;
		mapTeleportRoute100.string_1 = "Tr\u00adêng B¹ch s¬n B";
		reference100 = mapTeleportRoute100;
		ref MapTeleportRoute reference101 = ref array[100];
		MapTeleportRoute mapTeleportRoute101 = new MapTeleportRoute
		{
			int_0 = 322,
			string_0 = "Tr\u00adêng B¹ch s¬n B"
		};
		uint[,] array_102 = new uint[2, 3];
		Class9.smethod_4(array_102, 193737);
		mapTeleportRoute101.uint_0 = array_102;
		mapTeleportRoute101.int_1 = 320;
		mapTeleportRoute101.string_1 = "Ch©n nói Tr\u00adêng";
		reference101 = mapTeleportRoute101;
		ref MapTeleportRoute reference102 = ref array[101];
		MapTeleportRoute mapTeleportRoute102 = new MapTeleportRoute
		{
			int_0 = 320,
			string_0 = "Ch©n nói Tr\u00adêng"
		};
		uint[,] array_103 = new uint[1, 3];
		Class9.smethod_4(array_103, 193782);
		mapTeleportRoute102.uint_0 = array_103;
		mapTeleportRoute102.int_1 = 319;
		mapTeleportRoute102.string_1 = "L©m Du Quan";
		reference102 = mapTeleportRoute102;
		ref MapTeleportRoute reference103 = ref array[102];
		MapTeleportRoute mapTeleportRoute103 = new MapTeleportRoute
		{
			int_0 = 319,
			string_0 = "L©m Du Quan"
		};
		uint[,] array_104 = new uint[1, 3];
		Class9.smethod_4(array_104, 193815);
		mapTeleportRoute103.uint_0 = array_104;
		mapTeleportRoute103.int_1 = 320;
		mapTeleportRoute103.string_1 = "Ch©n nói Tr\u00adêng";
		reference103 = mapTeleportRoute103;
		ref MapTeleportRoute reference104 = ref array[103];
		MapTeleportRoute mapTeleportRoute104 = new MapTeleportRoute
		{
			int_0 = 319,
			string_0 = "L©m Du Quan"
		};
		uint[,] array_105 = new uint[1, 3];
		Class9.smethod_4(array_105, 193848);
		mapTeleportRoute104.uint_0 = array_105;
		mapTeleportRoute104.int_1 = 37;
		mapTeleportRoute104.string_1 = "BiÖn Kinh";
		reference104 = mapTeleportRoute104;
		ref MapTeleportRoute reference105 = ref array[104];
		MapTeleportRoute mapTeleportRoute105 = new MapTeleportRoute
		{
			int_0 = 37,
			string_0 = "BiÖn Kinh"
		};
		uint[,] array_106 = new uint[1, 3];
		Class9.smethod_4(array_106, 193881);
		mapTeleportRoute105.uint_0 = array_106;
		mapTeleportRoute105.int_1 = 319;
		mapTeleportRoute105.string_1 = "L©m Du Quan";
		reference105 = mapTeleportRoute105;
		ref MapTeleportRoute reference106 = ref array[105];
		MapTeleportRoute mapTeleportRoute106 = new MapTeleportRoute
		{
			int_0 = 103,
			string_0 = "ThiÕu L©m ph\u00b8i"
		};
		uint[,] array_107 = new uint[1, 3];
		Class9.smethod_4(array_107, 193914);
		mapTeleportRoute106.uint_0 = array_107;
		mapTeleportRoute106.int_1 = 37;
		mapTeleportRoute106.string_1 = "BiÖn Kinh";
		reference106 = mapTeleportRoute106;
		ref MapTeleportRoute reference107 = ref array[106];
		MapTeleportRoute mapTeleportRoute107 = new MapTeleportRoute
		{
			int_0 = 37,
			string_0 = "BiÖn Kinh"
		};
		uint[,] array_108 = new uint[1, 3];
		Class9.smethod_4(array_108, 193947);
		mapTeleportRoute107.uint_0 = array_108;
		mapTeleportRoute107.int_1 = 103;
		mapTeleportRoute107.string_1 = "ThiÕu L©m ph\u00b8i";
		reference107 = mapTeleportRoute107;
		ref MapTeleportRoute reference108 = ref array[107];
		MapTeleportRoute mapTeleportRoute108 = new MapTeleportRoute
		{
			int_0 = 11,
			string_0 = "Thµnh §«"
		};
		uint[,] array_109 = new uint[1, 3];
		Class9.smethod_4(array_109, 193980);
		mapTeleportRoute108.uint_0 = array_109;
		mapTeleportRoute108.int_1 = 9;
		mapTeleportRoute108.string_1 = "Tr\u00adêng Giang Ng";
		reference108 = mapTeleportRoute108;
		ref MapTeleportRoute reference109 = ref array[108];
		MapTeleportRoute mapTeleportRoute109 = new MapTeleportRoute
		{
			int_0 = 9,
			string_0 = "Tr\u00adêng Giang Ng"
		};
		uint[,] array_110 = new uint[1, 3];
		Class9.smethod_4(array_110, 194013);
		mapTeleportRoute109.uint_0 = array_110;
		mapTeleportRoute109.int_1 = 11;
		mapTeleportRoute109.string_1 = "Thµnh §«";
		reference109 = mapTeleportRoute109;
		ref MapTeleportRoute reference110 = ref array[109];
		MapTeleportRoute mapTeleportRoute110 = new MapTeleportRoute
		{
			int_0 = 9,
			string_0 = "Tr\u00adêng Giang Ng"
		};
		uint[,] array_111 = new uint[1, 3];
		Class9.smethod_4(array_111, 194046);
		mapTeleportRoute110.uint_0 = array_111;
		mapTeleportRoute110.int_1 = 10;
		mapTeleportRoute110.string_1 = "Nh¹n Th¹ch ®éng";
		reference110 = mapTeleportRoute110;
		ref MapTeleportRoute reference111 = ref array[110];
		MapTeleportRoute mapTeleportRoute111 = new MapTeleportRoute
		{
			int_0 = 10,
			string_0 = "Nh¹n Th¹ch ®éng"
		};
		uint[,] array_112 = new uint[1, 3];
		Class9.smethod_4(array_112, 194079);
		mapTeleportRoute111.uint_0 = array_112;
		mapTeleportRoute111.int_1 = 9;
		mapTeleportRoute111.string_1 = "Tr\u00adêng Giang Ng";
		reference111 = mapTeleportRoute111;
		ref MapTeleportRoute reference112 = ref array[111];
		MapTeleportRoute mapTeleportRoute112 = new MapTeleportRoute
		{
			int_0 = 37,
			string_0 = "BiÖn Kinh"
		};
		uint[,] array_113 = new uint[1, 3];
		Class9.smethod_4(array_113, 194112);
		mapTeleportRoute112.uint_0 = array_113;
		mapTeleportRoute112.int_1 = 45;
		mapTeleportRoute112.string_1 = "Thiªn NhÉn gi\u00b8o";
		reference112 = mapTeleportRoute112;
		ref MapTeleportRoute reference113 = ref array[112];
		MapTeleportRoute mapTeleportRoute113 = new MapTeleportRoute
		{
			int_0 = 45,
			string_0 = "Thiªn NhÉn gi\u00b8o"
		};
		uint[,] array_114 = new uint[1, 3];
		Class9.smethod_4(array_114, 194145);
		mapTeleportRoute113.uint_0 = array_114;
		mapTeleportRoute113.int_1 = 37;
		mapTeleportRoute113.string_1 = "BiÖn Kinh";
		reference113 = mapTeleportRoute113;
		ref MapTeleportRoute reference114 = ref array[113];
		MapTeleportRoute mapTeleportRoute114 = new MapTeleportRoute
		{
			int_0 = 11,
			string_0 = "Thµnh §«"
		};
		uint[,] array_115 = new uint[1, 3];
		Class9.smethod_4(array_115, 194178);
		mapTeleportRoute114.uint_0 = array_115;
		mapTeleportRoute114.int_1 = 13;
		mapTeleportRoute114.string_1 = "Nga My ph\u00b8i";
		reference114 = mapTeleportRoute114;
		ref MapTeleportRoute reference115 = ref array[114];
		MapTeleportRoute mapTeleportRoute115 = new MapTeleportRoute
		{
			int_0 = 13,
			string_0 = "Nga My ph\u00b8i"
		};
		uint[,] array_116 = new uint[1, 3];
		Class9.smethod_4(array_116, 194211);
		mapTeleportRoute115.uint_0 = array_116;
		mapTeleportRoute115.int_1 = 11;
		mapTeleportRoute115.string_1 = "Thµnh §«";
		reference115 = mapTeleportRoute115;
		ref MapTeleportRoute reference116 = ref array[115];
		MapTeleportRoute mapTeleportRoute116 = new MapTeleportRoute
		{
			int_0 = 11,
			string_0 = "Thµnh §«"
		};
		uint[,] array_117 = new uint[1, 3];
		Class9.smethod_4(array_117, 194244);
		mapTeleportRoute116.uint_0 = array_117;
		mapTeleportRoute116.int_1 = 25;
		mapTeleportRoute116.string_1 = "§\u00adêng M«n";
		reference116 = mapTeleportRoute116;
		ref MapTeleportRoute reference117 = ref array[116];
		MapTeleportRoute mapTeleportRoute117 = new MapTeleportRoute
		{
			int_0 = 25,
			string_0 = "§\u00adêng M«n"
		};
		uint[,] array_118 = new uint[1, 3];
		Class9.smethod_4(array_118, 194277);
		mapTeleportRoute117.uint_0 = array_118;
		mapTeleportRoute117.int_1 = 11;
		mapTeleportRoute117.string_1 = "Thµnh §«";
		reference117 = mapTeleportRoute117;
		ref MapTeleportRoute reference118 = ref array[117];
		MapTeleportRoute mapTeleportRoute118 = new MapTeleportRoute
		{
			int_0 = 78,
			string_0 = "T\u00ad¬ng D\u00ad¬ng"
		};
		uint[,] array_119 = new uint[1, 3];
		Class9.smethod_4(array_119, 194310);
		mapTeleportRoute118.uint_0 = array_119;
		mapTeleportRoute118.int_1 = 81;
		mapTeleportRoute118.string_1 = "Vâ §ang ph\u00b8i";
		reference118 = mapTeleportRoute118;
		ref MapTeleportRoute reference119 = ref array[118];
		MapTeleportRoute mapTeleportRoute119 = new MapTeleportRoute
		{
			int_0 = 81,
			string_0 = "Vâ §ang ph\u00b8i"
		};
		uint[,] array_120 = new uint[1, 3];
		Class9.smethod_4(array_120, 194343);
		mapTeleportRoute119.uint_0 = array_120;
		mapTeleportRoute119.int_1 = 78;
		mapTeleportRoute119.string_1 = "T\u00ad¬ng D\u00ad¬ng";
		reference119 = mapTeleportRoute119;
		ref MapTeleportRoute reference120 = ref array[119];
		MapTeleportRoute mapTeleportRoute120 = new MapTeleportRoute
		{
			int_0 = 162,
			string_0 = "§¹i Lý phñ"
		};
		uint[,] array_121 = new uint[1, 3];
		Class9.smethod_4(array_121, 194376);
		mapTeleportRoute120.uint_0 = array_121;
		mapTeleportRoute120.int_1 = 154;
		mapTeleportRoute120.string_1 = "Thóy Yªn m«n";
		reference120 = mapTeleportRoute120;
		ref MapTeleportRoute reference121 = ref array[120];
		MapTeleportRoute mapTeleportRoute121 = new MapTeleportRoute
		{
			int_0 = 154,
			string_0 = "Thóy Yªn m«n"
		};
		uint[,] array_122 = new uint[1, 3];
		Class9.smethod_4(array_122, 194409);
		mapTeleportRoute121.uint_0 = array_122;
		mapTeleportRoute121.int_1 = 162;
		mapTeleportRoute121.string_1 = "§¹i Lý phñ";
		reference121 = mapTeleportRoute121;
		ref MapTeleportRoute reference122 = ref array[121];
		MapTeleportRoute mapTeleportRoute122 = new MapTeleportRoute
		{
			int_0 = 80,
			string_0 = "D\u00ad¬ng Ch©u"
		};
		uint[,] array_123 = new uint[1, 3];
		Class9.smethod_4(array_123, 194442);
		mapTeleportRoute122.uint_0 = array_123;
		mapTeleportRoute122.int_1 = 115;
		mapTeleportRoute122.string_1 = "C\u00b8i Bang";
		reference122 = mapTeleportRoute122;
		ref MapTeleportRoute reference123 = ref array[122];
		MapTeleportRoute mapTeleportRoute123 = new MapTeleportRoute
		{
			int_0 = 115,
			string_0 = "C\u00b8i Bang"
		};
		uint[,] array_124 = new uint[1, 3];
		Class9.smethod_4(array_124, 194475);
		mapTeleportRoute123.uint_0 = array_124;
		mapTeleportRoute123.int_1 = 80;
		mapTeleportRoute123.string_1 = "D\u00ad¬ng Ch©u";
		reference123 = mapTeleportRoute123;
		ref MapTeleportRoute reference124 = ref array[123];
		MapTeleportRoute mapTeleportRoute124 = new MapTeleportRoute
		{
			int_0 = 80,
			string_0 = "D\u00ad¬ng Ch©u"
		};
		uint[,] array_125 = new uint[1, 3];
		Class9.smethod_4(array_125, 194508);
		mapTeleportRoute124.uint_0 = array_125;
		mapTeleportRoute124.int_1 = 92;
		mapTeleportRoute124.string_1 = "Thôc C\u00ad¬ng s¬n";
		reference124 = mapTeleportRoute124;
		ref MapTeleportRoute reference125 = ref array[124];
		MapTeleportRoute mapTeleportRoute125 = new MapTeleportRoute
		{
			int_0 = 92,
			string_0 = "Thôc C\u00ad¬ng s¬n"
		};
		uint[,] array_126 = new uint[1, 3];
		Class9.smethod_4(array_126, 194541);
		mapTeleportRoute125.uint_0 = array_126;
		mapTeleportRoute125.int_1 = 80;
		mapTeleportRoute125.string_1 = "D\u00ad¬ng Ch©u";
		reference125 = mapTeleportRoute125;
		ref MapTeleportRoute reference126 = ref array[125];
		MapTeleportRoute mapTeleportRoute126 = new MapTeleportRoute
		{
			int_0 = 174,
			string_0 = "Long TuyÒn th«n"
		};
		uint[,] array_127 = new uint[1, 3];
		Class9.smethod_4(array_127, 194574);
		mapTeleportRoute126.uint_0 = array_127;
		mapTeleportRoute126.int_1 = 183;
		mapTeleportRoute126.string_1 = "Ngò §éc Gi\u00b8o";
		reference126 = mapTeleportRoute126;
		ref MapTeleportRoute reference127 = ref array[126];
		MapTeleportRoute mapTeleportRoute127 = new MapTeleportRoute
		{
			int_0 = 183,
			string_0 = "Ngò §éc Gi\u00b8o"
		};
		uint[,] array_128 = new uint[1, 3];
		Class9.smethod_4(array_128, 194607);
		mapTeleportRoute127.uint_0 = array_128;
		mapTeleportRoute127.int_1 = 174;
		mapTeleportRoute127.string_1 = "Long TuyÒn th«n";
		reference127 = mapTeleportRoute127;
		mapTeleportRoute_0 = array;
		MapWaypointData[] array2 = new MapWaypointData[29];
		ref MapWaypointData reference128 = ref array2[0];
		MapWaypointData mapWaypointData = new MapWaypointData
		{
			string_0 = "BiÖn Kinh",
			int_0 = 37
		};
		NamedWaypoint[] array3 = new NamedWaypoint[17];
		ref NamedWaypoint reference129 = ref array3[0];
		NamedWaypoint namedWaypoint = new NamedWaypoint
		{
			string_0 = "NgoaiThanh"
		};
		uint[,] array_129 = new uint[4, 2];
		Class9.smethod_4(array_129, 194652);
		namedWaypoint.uint_0 = array_129;
		reference129 = namedWaypoint;
		ref NamedWaypoint reference130 = ref array3[1];
		reference130 = new NamedWaypoint
		{
			string_0 = "Sø gi¶ m«n ph\u00b8i",
			uint_0 = new uint[1, 2] { { 55808u, 98304u } }
		};
		ref NamedWaypoint reference131 = ref array3[2];
		reference131 = new NamedWaypoint
		{
			string_0 = "Xa phu c«ng thµnh",
			uint_0 = new uint[1, 2] { { 54144u, 102784u } }
		};
		ref NamedWaypoint reference132 = ref array3[3];
		NamedWaypoint namedWaypoint2 = new NamedWaypoint
		{
			string_0 = "Xa phu"
		};
		uint[,] array_130 = new uint[4, 2];
		Class9.smethod_4(array_130, 194769);
		namedWaypoint2.uint_0 = array_130;
		reference132 = namedWaypoint2;
		ref NamedWaypoint reference133 = ref array3[4];
		NamedWaypoint namedWaypoint3 = new NamedWaypoint
		{
			string_0 = "R\u00ad¬ng chøa ®å"
		};
		uint[,] array_131 = new uint[4, 2];
		Class9.smethod_4(array_131, 194814);
		namedWaypoint3.uint_0 = array_131;
		reference133 = namedWaypoint3;
		ref NamedWaypoint reference134 = ref array3[5];
		reference134 = new NamedWaypoint
		{
			string_0 = "Chñ TiÒn trang",
			uint_0 = new uint[1, 2] { { 53267u, 102674u } }
		};
		ref NamedWaypoint reference135 = ref array3[6];
		reference135 = new NamedWaypoint
		{
			string_0 = "V\u00ad¬ng ThiÕt T\u00adîng",
			uint_0 = new uint[1, 2] { { 54877u, 99328u } }
		};
		ref NamedWaypoint reference136 = ref array3[7];
		reference136 = new NamedWaypoint
		{
			string_0 = "Khóc ThiÕt T\u00adîng",
			uint_0 = new uint[1, 2] { { 55903u, 97604u } }
		};
		ref NamedWaypoint reference137 = ref array3[8];
		reference137 = new NamedWaypoint
		{
			string_0 = "Thî rÌn",
			uint_0 = new uint[1, 2] { { 55903u, 97604u } }
		};
		ref NamedWaypoint reference138 = ref array3[9];
		reference138 = new NamedWaypoint
		{
			string_0 = "D· TÈu",
			uint_0 = new uint[1, 2] { { 55537u, 99223u } }
		};
		ref NamedWaypoint reference139 = ref array3[10];
		reference139 = new NamedWaypoint
		{
			string_0 = "Chñ tiÖm t¹p hãa",
			uint_0 = new uint[1, 2] { { 57176u, 99283u } }
		};
		ref NamedWaypoint reference140 = ref array3[11];
		reference140 = new NamedWaypoint
		{
			string_0 = "¤ng chñ d\u00adîc ®iÕm",
			uint_0 = new uint[1, 2] { { 56809u, 98897u } }
		};
		ref NamedWaypoint reference141 = ref array3[12];
		reference141 = new NamedWaypoint
		{
			string_0 = "HIEUTHUOC",
			uint_0 = new uint[1, 2] { { 56809u, 98897u } }
		};
		ref NamedWaypoint reference142 = ref array3[13];
		reference142 = new NamedWaypoint
		{
			string_0 = "B\u00b8n ngùa",
			uint_0 = new uint[1, 2] { { 54815u, 96940u } }
		};
		ref NamedWaypoint reference143 = ref array3[14];
		reference143 = new NamedWaypoint
		{
			string_0 = "NhiÕp ThÝ TrÇn",
			uint_0 = new uint[1, 2] { { 52704u, 97600u } }
		};
		ref NamedWaypoint reference144 = ref array3[15];
		reference144 = new NamedWaypoint
		{
			string_0 = "DÞch quan",
			uint_0 = new uint[1, 2] { { 51279u, 96030u } }
		};
		ref NamedWaypoint reference145 = ref array3[16];
		reference145 = new NamedWaypoint
		{
			string_0 = "VÖ binh thµnh m«n",
			uint_0 = new uint[1, 2] { { 51279u, 96030u } }
		};
		mapWaypointData.namedWaypoint_0 = array3;
		reference128 = mapWaypointData;
		ref MapWaypointData reference146 = ref array2[1];
		MapWaypointData mapWaypointData2 = new MapWaypointData
		{
			string_0 = "Ph\u00adîng T\u00adêng",
			int_0 = 1
		};
		array3 = new NamedWaypoint[16];
		ref NamedWaypoint reference147 = ref array3[0];
		NamedWaypoint namedWaypoint4 = new NamedWaypoint
		{
			string_0 = "NgoaiThanh"
		};
		uint[,] array_132 = new uint[4, 2];
		Class9.smethod_4(array_132, 195303);
		namedWaypoint4.uint_0 = array_132;
		reference147 = namedWaypoint4;
		ref NamedWaypoint reference148 = ref array3[1];
		reference148 = new NamedWaypoint
		{
			string_0 = "Sø gi¶ m«n ph\u00b8i",
			uint_0 = new uint[1, 2] { { 51424u, 102240u } }
		};
		ref NamedWaypoint reference149 = ref array3[2];
		reference149 = new NamedWaypoint
		{
			string_0 = "Xa phu c«ng thµnh",
			uint_0 = new uint[1, 2] { { 52544u, 104640u } }
		};
		ref NamedWaypoint reference150 = ref array3[3];
		NamedWaypoint namedWaypoint5 = new NamedWaypoint
		{
			string_0 = "Xa phu"
		};
		uint[,] array_133 = new uint[4, 2];
		Class9.smethod_4(array_133, 195420);
		namedWaypoint5.uint_0 = array_133;
		reference150 = namedWaypoint5;
		ref NamedWaypoint reference151 = ref array3[4];
		NamedWaypoint namedWaypoint6 = new NamedWaypoint
		{
			string_0 = "R\u00ad¬ng chøa ®å"
		};
		uint[,] array_134 = new uint[5, 2];
		Class9.smethod_4(array_134, 195465);
		namedWaypoint6.uint_0 = array_134;
		reference151 = namedWaypoint6;
		ref NamedWaypoint reference152 = ref array3[5];
		reference152 = new NamedWaypoint
		{
			string_0 = "Chñ TiÒn trang",
			uint_0 = new uint[1, 2] { { 49667u, 103796u } }
		};
		ref NamedWaypoint reference153 = ref array3[6];
		reference153 = new NamedWaypoint
		{
			string_0 = "Thî rÌn",
			uint_0 = new uint[1, 2] { { 51766u, 102214u } }
		};
		ref NamedWaypoint reference154 = ref array3[7];
		reference154 = new NamedWaypoint
		{
			string_0 = "D· TÈu",
			uint_0 = new uint[1, 2] { { 51741u, 98828u } }
		};
		ref NamedWaypoint reference155 = ref array3[8];
		reference155 = new NamedWaypoint
		{
			string_0 = "LÔ Quan",
			uint_0 = new uint[1, 2] { { 51704u, 100900u } }
		};
		ref NamedWaypoint reference156 = ref array3[9];
		reference156 = new NamedWaypoint
		{
			string_0 = "Vâ L©m truyÒn nh©n",
			uint_0 = new uint[1, 2] { { 52012u, 102561u } }
		};
		ref NamedWaypoint reference157 = ref array3[10];
		reference157 = new NamedWaypoint
		{
			string_0 = "Chñ tiÖm t¹p hãa",
			uint_0 = new uint[1, 2] { { 49901u, 102638u } }
		};
		ref NamedWaypoint reference158 = ref array3[11];
		reference158 = new NamedWaypoint
		{
			string_0 = "¤ng chñ d\u00adîc ®iÕm",
			uint_0 = new uint[1, 2] { { 51287u, 102080u } }
		};
		ref NamedWaypoint reference159 = ref array3[12];
		reference159 = new NamedWaypoint
		{
			string_0 = "HIEUTHUOC",
			uint_0 = new uint[1, 2] { { 51287u, 102080u } }
		};
		ref NamedWaypoint reference160 = ref array3[13];
		reference160 = new NamedWaypoint
		{
			string_0 = "B\u00b8n ngùa",
			uint_0 = new uint[1, 2] { { 52421u, 102157u } }
		};
		ref NamedWaypoint reference161 = ref array3[14];
		reference161 = new NamedWaypoint
		{
			string_0 = "NhiÕp ThÝ TrÇn",
			uint_0 = new uint[1, 2] { { 48257u, 102220u } }
		};
		ref NamedWaypoint reference162 = ref array3[15];
		reference162 = new NamedWaypoint
		{
			string_0 = "Sø gi¶ liªn ®Êu ",
			uint_0 = new uint[1, 2] { { 53536u, 103008u } }
		};
		mapWaypointData2.namedWaypoint_0 = array3;
		reference146 = mapWaypointData2;
		ref MapWaypointData reference163 = ref array2[2];
		MapWaypointData mapWaypointData3 = new MapWaypointData
		{
			string_0 = "Thµnh §«",
			int_0 = 11
		};
		array3 = new NamedWaypoint[16];
		ref NamedWaypoint reference164 = ref array3[0];
		NamedWaypoint namedWaypoint7 = new NamedWaypoint
		{
			string_0 = "NgoaiThanh"
		};
		uint[,] array_135 = new uint[4, 2];
		Class9.smethod_4(array_135, 195890);
		namedWaypoint7.uint_0 = array_135;
		reference164 = namedWaypoint7;
		ref NamedWaypoint reference165 = ref array3[1];
		reference165 = new NamedWaypoint
		{
			string_0 = "Sø gi¶ m«n ph\u00b8i",
			uint_0 = new uint[1, 2] { { 100800u, 162336u } }
		};
		ref NamedWaypoint reference166 = ref array3[2];
		reference166 = new NamedWaypoint
		{
			string_0 = "Xa phu c«ng thµnh",
			uint_0 = new uint[1, 2] { { 101952u, 165824u } }
		};
		ref NamedWaypoint reference167 = ref array3[3];
		NamedWaypoint namedWaypoint8 = new NamedWaypoint
		{
			string_0 = "Xa phu"
		};
		uint[,] array_136 = new uint[4, 2];
		Class9.smethod_4(array_136, 196007);
		namedWaypoint8.uint_0 = array_136;
		reference167 = namedWaypoint8;
		ref NamedWaypoint reference168 = ref array3[4];
		NamedWaypoint namedWaypoint9 = new NamedWaypoint
		{
			string_0 = "R\u00ad¬ng chøa ®å"
		};
		uint[,] array_137 = new uint[5, 2];
		Class9.smethod_4(array_137, 196052);
		namedWaypoint9.uint_0 = array_137;
		reference168 = namedWaypoint9;
		ref NamedWaypoint reference169 = ref array3[5];
		reference169 = new NamedWaypoint
		{
			string_0 = "Thî rÌn",
			uint_0 = new uint[1, 2] { { 99314u, 163834u } }
		};
		ref NamedWaypoint reference170 = ref array3[6];
		reference170 = new NamedWaypoint
		{
			string_0 = "D· TÈu",
			uint_0 = new uint[1, 2] { { 100891u, 162236u } }
		};
		ref NamedWaypoint reference171 = ref array3[7];
		reference171 = new NamedWaypoint
		{
			string_0 = "LÔ Quan",
			uint_0 = new uint[1, 2] { { 100083u, 159858u } }
		};
		ref NamedWaypoint reference172 = ref array3[8];
		reference172 = new NamedWaypoint
		{
			string_0 = "Vâ L©m truyÒn nh©n",
			uint_0 = new uint[1, 2] { { 100285u, 161562u } }
		};
		ref NamedWaypoint reference173 = ref array3[9];
		reference173 = new NamedWaypoint
		{
			string_0 = "Chñ tiÖm t¹p hãa",
			uint_0 = new uint[1, 2] { { 99001u, 164350u } }
		};
		ref NamedWaypoint reference174 = ref array3[10];
		reference174 = new NamedWaypoint
		{
			string_0 = "¤ng chñ d\u00adîc ®iÕm",
			uint_0 = new uint[1, 2] { { 100552u, 164296u } }
		};
		ref NamedWaypoint reference175 = ref array3[11];
		reference175 = new NamedWaypoint
		{
			string_0 = "HIEUTHUOC",
			uint_0 = new uint[1, 2] { { 100552u, 164296u } }
		};
		ref NamedWaypoint reference176 = ref array3[12];
		reference176 = new NamedWaypoint
		{
			string_0 = "B\u00b8n ngùa",
			uint_0 = new uint[1, 2] { { 101157u, 163040u } }
		};
		ref NamedWaypoint reference177 = ref array3[13];
		reference177 = new NamedWaypoint
		{
			string_0 = "NhiÕp ThÝ TrÇn",
			uint_0 = new uint[1, 2] { { 102675u, 159250u } }
		};
		ref NamedWaypoint reference178 = ref array3[14];
		reference178 = new NamedWaypoint
		{
			string_0 = "DÞch quan",
			uint_0 = new uint[1, 2] { { 96611u, 162858u } }
		};
		ref NamedWaypoint reference179 = ref array3[15];
		NamedWaypoint namedWaypoint10 = new NamedWaypoint
		{
			string_0 = "VÖ binh thµnh m«n"
		};
		uint[,] array_138 = new uint[4, 2];
		Class9.smethod_4(array_138, 196465);
		namedWaypoint10.uint_0 = array_138;
		reference179 = namedWaypoint10;
		mapWaypointData3.namedWaypoint_0 = array3;
		reference163 = mapWaypointData3;
		ref MapWaypointData reference180 = ref array2[3];
		MapWaypointData mapWaypointData4 = new MapWaypointData
		{
			string_0 = "§¹i Lý",
			int_0 = 162
		};
		array3 = new NamedWaypoint[14];
		ref NamedWaypoint reference181 = ref array3[0];
		NamedWaypoint namedWaypoint11 = new NamedWaypoint
		{
			string_0 = "NgoaiThanh"
		};
		uint[,] array_139 = new uint[3, 2];
		Class9.smethod_4(array_139, 196522);
		namedWaypoint11.uint_0 = array_139;
		reference181 = namedWaypoint11;
		ref NamedWaypoint reference182 = ref array3[1];
		reference182 = new NamedWaypoint
		{
			string_0 = "Sø gi¶ m«n ph\u00b8i",
			uint_0 = new uint[1, 2] { { 51968u, 102464u } }
		};
		ref NamedWaypoint reference183 = ref array3[2];
		reference183 = new NamedWaypoint
		{
			string_0 = "Xa phu c«ng thµnh",
			uint_0 = new uint[1, 2] { { 53760u, 104832u } }
		};
		ref NamedWaypoint reference184 = ref array3[3];
		NamedWaypoint namedWaypoint12 = new NamedWaypoint
		{
			string_0 = "Xa phu"
		};
		uint[,] array_140 = new uint[3, 2];
		Class9.smethod_4(array_140, 196631);
		namedWaypoint12.uint_0 = array_140;
		reference184 = namedWaypoint12;
		ref NamedWaypoint reference185 = ref array3[4];
		NamedWaypoint namedWaypoint13 = new NamedWaypoint
		{
			string_0 = "R\u00ad¬ng chøa ®å"
		};
		uint[,] array_141 = new uint[2, 2];
		Class9.smethod_4(array_141, 196668);
		namedWaypoint13.uint_0 = array_141;
		reference185 = namedWaypoint13;
		ref NamedWaypoint reference186 = ref array3[5];
		reference186 = new NamedWaypoint
		{
			string_0 = "Thî rÌn",
			uint_0 = new uint[1, 2] { { 49851u, 104390u } }
		};
		ref NamedWaypoint reference187 = ref array3[6];
		reference187 = new NamedWaypoint
		{
			string_0 = "D· TÈu",
			uint_0 = new uint[1, 2] { { 52746u, 103322u } }
		};
		ref NamedWaypoint reference188 = ref array3[7];
		reference188 = new NamedWaypoint
		{
			string_0 = "LÔ Quan",
			uint_0 = new uint[1, 2] { { 50807u, 103128u } }
		};
		ref NamedWaypoint reference189 = ref array3[8];
		reference189 = new NamedWaypoint
		{
			string_0 = "Vâ L©m truyÒn nh©n",
			uint_0 = new uint[1, 2] { { 52086u, 101930u } }
		};
		ref NamedWaypoint reference190 = ref array3[9];
		reference190 = new NamedWaypoint
		{
			string_0 = "Chñ tiÖm t¹p hãa",
			uint_0 = new uint[1, 2] { { 49138u, 102411u } }
		};
		ref NamedWaypoint reference191 = ref array3[10];
		reference191 = new NamedWaypoint
		{
			string_0 = "¤ng chñ d\u00adîc ®iÕm",
			uint_0 = new uint[1, 2] { { 47983u, 102684u } }
		};
		ref NamedWaypoint reference192 = ref array3[11];
		reference192 = new NamedWaypoint
		{
			string_0 = "HIEUTHUOC",
			uint_0 = new uint[1, 2] { { 47983u, 102684u } }
		};
		ref NamedWaypoint reference193 = ref array3[12];
		reference193 = new NamedWaypoint
		{
			string_0 = "B\u00b8n ngùa",
			uint_0 = new uint[1, 2] { { 52499u, 100822u } }
		};
		ref NamedWaypoint reference194 = ref array3[13];
		reference194 = new NamedWaypoint
		{
			string_0 = "NhiÕp ThÝ TrÇn",
			uint_0 = new uint[1, 2] { { 50399u, 103114u } }
		};
		mapWaypointData4.namedWaypoint_0 = array3;
		reference180 = mapWaypointData4;
		ref MapWaypointData reference195 = ref array2[4];
		MapWaypointData mapWaypointData5 = new MapWaypointData
		{
			string_0 = "L©m An",
			int_0 = 176
		};
		array3 = new NamedWaypoint[23];
		ref NamedWaypoint reference196 = ref array3[0];
		NamedWaypoint namedWaypoint14 = new NamedWaypoint
		{
			string_0 = "NgoaiThanh"
		};
		uint[,] array_142 = new uint[4, 2];
		Class9.smethod_4(array_142, 197033);
		namedWaypoint14.uint_0 = array_142;
		reference196 = namedWaypoint14;
		ref NamedWaypoint reference197 = ref array3[1];
		reference197 = new NamedWaypoint
		{
			string_0 = "Sø gi¶ m«n ph\u00b8i",
			uint_0 = new uint[1, 2] { { 46016u, 104928u } }
		};
		ref NamedWaypoint reference198 = ref array3[2];
		reference198 = new NamedWaypoint
		{
			string_0 = "Xa phu c«ng thµnh",
			uint_0 = new uint[1, 2] { { 54048u, 105248u } }
		};
		ref NamedWaypoint reference199 = ref array3[3];
		NamedWaypoint namedWaypoint15 = new NamedWaypoint
		{
			string_0 = "Xa phu"
		};
		uint[,] array_143 = new uint[4, 2];
		Class9.smethod_4(array_143, 197150);
		namedWaypoint15.uint_0 = array_143;
		reference199 = namedWaypoint15;
		ref NamedWaypoint reference200 = ref array3[4];
		NamedWaypoint namedWaypoint16 = new NamedWaypoint
		{
			string_0 = "R\u00ad¬ng chøa ®å"
		};
		uint[,] array_144 = new uint[3, 2];
		Class9.smethod_4(array_144, 197195);
		namedWaypoint16.uint_0 = array_144;
		reference200 = namedWaypoint16;
		ref NamedWaypoint reference201 = ref array3[5];
		reference201 = new NamedWaypoint
		{
			string_0 = "Chñ TiÒn trang",
			uint_0 = new uint[1, 2] { { 46210u, 98030u } }
		};
		ref NamedWaypoint reference202 = ref array3[6];
		NamedWaypoint namedWaypoint17 = new NamedWaypoint
		{
			string_0 = "Thî rÌn"
		};
		uint[,] array_145 = new uint[3, 2];
		Class9.smethod_4(array_145, 197268);
		namedWaypoint17.uint_0 = array_145;
		reference202 = namedWaypoint17;
		ref NamedWaypoint reference203 = ref array3[7];
		reference203 = new NamedWaypoint
		{
			string_0 = "D· TÈu",
			uint_0 = new uint[1, 2] { { 49927u, 95318u } }
		};
		ref NamedWaypoint reference204 = ref array3[8];
		reference204 = new NamedWaypoint
		{
			string_0 = "LÔ Quan",
			uint_0 = new uint[1, 2] { { 48145u, 95494u } }
		};
		ref NamedWaypoint reference205 = ref array3[9];
		reference205 = new NamedWaypoint
		{
			string_0 = "Vâ L©m truyÒn nh©n",
			uint_0 = new uint[1, 2] { { 49050u, 96262u } }
		};
		ref NamedWaypoint reference206 = ref array3[10];
		reference206 = new NamedWaypoint
		{
			string_0 = "Chñ tiÖm t¹p hãa",
			uint_0 = new uint[1, 2] { { 42929u, 101358u } }
		};
		ref NamedWaypoint reference207 = ref array3[11];
		NamedWaypoint namedWaypoint18 = new NamedWaypoint
		{
			string_0 = "¤ng chñ d\u00adîc ®iÕm"
		};
		uint[,] array_146 = new uint[4, 2];
		Class9.smethod_4(array_146, 197449);
		namedWaypoint18.uint_0 = array_146;
		reference207 = namedWaypoint18;
		ref NamedWaypoint reference208 = ref array3[12];
		NamedWaypoint namedWaypoint19 = new NamedWaypoint
		{
			string_0 = "HIEUTHUOC"
		};
		uint[,] array_147 = new uint[4, 2];
		Class9.smethod_4(array_147, 197494);
		namedWaypoint19.uint_0 = array_147;
		reference208 = namedWaypoint19;
		ref NamedWaypoint reference209 = ref array3[13];
		reference209 = new NamedWaypoint
		{
			string_0 = "B\u00b8n ngùa",
			uint_0 = new uint[1, 2] { { 47850u, 96544u } }
		};
		ref NamedWaypoint reference210 = ref array3[14];
		reference210 = new NamedWaypoint
		{
			string_0 = "NhiÕp ThÝ TrÇn",
			uint_0 = new uint[1, 2] { { 43844u, 96200u } }
		};
		ref NamedWaypoint reference211 = ref array3[15];
		reference211 = new NamedWaypoint
		{
			string_0 = "DÞch quan",
			uint_0 = new uint[1, 2] { { 50882u, 93634u } }
		};
		ref NamedWaypoint reference212 = ref array3[16];
		reference212 = new NamedWaypoint
		{
			string_0 = "T«ng TÈu",
			uint_0 = new uint[1, 2] { { 44913u, 105472u } }
		};
		ref NamedWaypoint reference213 = ref array3[17];
		reference213 = new NamedWaypoint
		{
			string_0 = "Minh Chñ H¾c §iÓu",
			uint_0 = new uint[1, 2] { { 45160u, 105860u } }
		};
		ref NamedWaypoint reference214 = ref array3[18];
		reference214 = new NamedWaypoint
		{
			string_0 = "Minh Chñ Nh\u00ad ý",
			uint_0 = new uint[1, 2] { { 45856u, 105184u } }
		};
		ref NamedWaypoint reference215 = ref array3[19];
		reference215 = new NamedWaypoint
		{
			string_0 = "Minh Chñ - CHAO",
			uint_0 = new uint[1, 2] { { 46016u, 104896u } }
		};
		ref NamedWaypoint reference216 = ref array3[20];
		reference216 = new NamedWaypoint
		{
			string_0 = "Minh Chñ - §¹iGiaMªGame",
			uint_0 = new uint[1, 2] { { 46656u, 104416u } }
		};
		ref NamedWaypoint reference217 = ref array3[21];
		reference217 = new NamedWaypoint
		{
			string_0 = "Minh Chñ - V«§ÞchThÇnN÷",
			uint_0 = new uint[1, 2] { { 46656u, 104416u } }
		};
		ref NamedWaypoint reference218 = ref array3[22];
		reference218 = new NamedWaypoint
		{
			string_0 = "ThÈm Th\u00a8ng Y",
			uint_0 = new uint[1, 2] { { 45568u, 105600u } }
		};
		mapWaypointData5.namedWaypoint_0 = array3;
		reference195 = mapWaypointData5;
		ref MapWaypointData reference219 = ref array2[5];
		MapWaypointData mapWaypointData6 = new MapWaypointData
		{
			string_0 = "D\u00ad¬ng Ch©u",
			int_0 = 80
		};
		array3 = new NamedWaypoint[17];
		ref NamedWaypoint reference220 = ref array3[0];
		NamedWaypoint namedWaypoint20 = new NamedWaypoint
		{
			string_0 = "NgoaiThanh"
		};
		uint[,] array_148 = new uint[4, 2];
		Class9.smethod_4(array_148, 197911);
		namedWaypoint20.uint_0 = array_148;
		reference220 = namedWaypoint20;
		ref NamedWaypoint reference221 = ref array3[1];
		reference221 = new NamedWaypoint
		{
			string_0 = "Sø gi¶ m«n ph\u00b8i",
			uint_0 = new uint[1, 2] { { 56736u, 96768u } }
		};
		ref NamedWaypoint reference222 = ref array3[2];
		reference222 = new NamedWaypoint
		{
			string_0 = "Xa phu c«ng thµnh",
			uint_0 = new uint[1, 2] { { 54144u, 102976u } }
		};
		ref NamedWaypoint reference223 = ref array3[3];
		NamedWaypoint namedWaypoint21 = new NamedWaypoint
		{
			string_0 = "Xa phu"
		};
		uint[,] array_149 = new uint[4, 2];
		Class9.smethod_4(array_149, 198028);
		namedWaypoint21.uint_0 = array_149;
		reference223 = namedWaypoint21;
		ref NamedWaypoint reference224 = ref array3[4];
		NamedWaypoint namedWaypoint22 = new NamedWaypoint
		{
			string_0 = "R\u00ad¬ng chøa ®å"
		};
		uint[,] array_150 = new uint[5, 2];
		Class9.smethod_4(array_150, 198073);
		namedWaypoint22.uint_0 = array_150;
		reference224 = namedWaypoint22;
		ref NamedWaypoint reference225 = ref array3[5];
		reference225 = new NamedWaypoint
		{
			string_0 = "Thî rÌn",
			uint_0 = new uint[1, 2] { { 54041u, 101416u } }
		};
		ref NamedWaypoint reference226 = ref array3[6];
		reference226 = new NamedWaypoint
		{
			string_0 = "D· TÈu",
			uint_0 = new uint[1, 2] { { 55741u, 94848u } }
		};
		ref NamedWaypoint reference227 = ref array3[7];
		reference227 = new NamedWaypoint
		{
			string_0 = "ThÇn BÝ Th\u00ad¬ng Nh©n",
			uint_0 = new uint[1, 2] { { 53089u, 98738u } }
		};
		ref NamedWaypoint reference228 = ref array3[8];
		reference228 = new NamedWaypoint
		{
			string_0 = "LÔ Quan",
			uint_0 = new uint[1, 2] { { 55780u, 95904u } }
		};
		ref NamedWaypoint reference229 = ref array3[9];
		reference229 = new NamedWaypoint
		{
			string_0 = "Vâ L©m truyÒn nh©n",
			uint_0 = new uint[1, 2] { { 57344u, 97546u } }
		};
		ref NamedWaypoint reference230 = ref array3[10];
		reference230 = new NamedWaypoint
		{
			string_0 = "T¹p Hãa",
			uint_0 = new uint[1, 2] { { 54490u, 96668u } }
		};
		ref NamedWaypoint reference231 = ref array3[11];
		reference231 = new NamedWaypoint
		{
			string_0 = "Chñ tiÖm t¹p hãa",
			uint_0 = new uint[1, 2] { { 54490u, 96668u } }
		};
		ref NamedWaypoint reference232 = ref array3[12];
		reference232 = new NamedWaypoint
		{
			string_0 = "¤ng chñ d\u00adîc ®iÕm",
			uint_0 = new uint[1, 2] { { 56801u, 98722u } }
		};
		ref NamedWaypoint reference233 = ref array3[13];
		reference233 = new NamedWaypoint
		{
			string_0 = "HIEUTHUOC",
			uint_0 = new uint[1, 2] { { 56801u, 98722u } }
		};
		ref NamedWaypoint reference234 = ref array3[14];
		reference234 = new NamedWaypoint
		{
			string_0 = "B\u00b8n ngùa",
			uint_0 = new uint[1, 2] { { 52632u, 101834u } }
		};
		ref NamedWaypoint reference235 = ref array3[15];
		reference235 = new NamedWaypoint
		{
			string_0 = "NhiÕp ThÝ TrÇn",
			uint_0 = new uint[1, 2] { { 54460u, 94738u } }
		};
		ref NamedWaypoint reference236 = ref array3[16];
		reference236 = new NamedWaypoint
		{
			string_0 = "DÞch quan",
			uint_0 = new uint[1, 2] { { 53677u, 96036u } }
		};
		mapWaypointData6.namedWaypoint_0 = array3;
		reference219 = mapWaypointData6;
		ref MapWaypointData reference237 = ref array2[6];
		MapWaypointData mapWaypointData7 = new MapWaypointData
		{
			string_0 = "T\u00ad¬ng D\u00ad¬ng",
			int_0 = 78
		};
		array3 = new NamedWaypoint[17];
		ref NamedWaypoint reference238 = ref array3[0];
		NamedWaypoint namedWaypoint23 = new NamedWaypoint
		{
			string_0 = "NgoaiThanh"
		};
		uint[,] array_151 = new uint[4, 2];
		Class9.smethod_4(array_151, 198570);
		namedWaypoint23.uint_0 = array_151;
		reference238 = namedWaypoint23;
		ref NamedWaypoint reference239 = ref array3[1];
		reference239 = new NamedWaypoint
		{
			string_0 = "Sø gi¶ m«n ph\u00b8i",
			uint_0 = new uint[1, 2] { { 51264u, 103328u } }
		};
		ref NamedWaypoint reference240 = ref array3[2];
		reference240 = new NamedWaypoint
		{
			string_0 = "Xa phu c«ng thµnh",
			uint_0 = new uint[1, 2] { { 50624u, 108160u } }
		};
		ref NamedWaypoint reference241 = ref array3[3];
		NamedWaypoint namedWaypoint24 = new NamedWaypoint
		{
			string_0 = "Xa phu"
		};
		uint[,] array_152 = new uint[4, 2];
		Class9.smethod_4(array_152, 198687);
		namedWaypoint24.uint_0 = array_152;
		reference241 = namedWaypoint24;
		ref NamedWaypoint reference242 = ref array3[4];
		NamedWaypoint namedWaypoint25 = new NamedWaypoint
		{
			string_0 = "R\u00ad¬ng chøa ®å"
		};
		uint[,] array_153 = new uint[5, 2];
		Class9.smethod_4(array_153, 198732);
		namedWaypoint25.uint_0 = array_153;
		reference242 = namedWaypoint25;
		ref NamedWaypoint reference243 = ref array3[5];
		reference243 = new NamedWaypoint
		{
			string_0 = "Chñ TiÒn trang",
			uint_0 = new uint[1, 2] { { 48938u, 103230u } }
		};
		ref NamedWaypoint reference244 = ref array3[6];
		reference244 = new NamedWaypoint
		{
			string_0 = "Thî rÌn",
			uint_0 = new uint[1, 2] { { 49678u, 102940u } }
		};
		ref NamedWaypoint reference245 = ref array3[7];
		reference245 = new NamedWaypoint
		{
			string_0 = "D· TÈu",
			uint_0 = new uint[1, 2] { { 51006u, 105324u } }
		};
		ref NamedWaypoint reference246 = ref array3[8];
		reference246 = new NamedWaypoint
		{
			string_0 = "LÔ Quan",
			uint_0 = new uint[1, 2] { { 49323u, 103880u } }
		};
		ref NamedWaypoint reference247 = ref array3[9];
		reference247 = new NamedWaypoint
		{
			string_0 = "ThÇn bÝ Th\u00ad¬ng Nh©n",
			uint_0 = new uint[1, 2] { { 49791u, 101861u } }
		};
		ref NamedWaypoint reference248 = ref array3[10];
		reference248 = new NamedWaypoint
		{
			string_0 = "Vâ L©m truyÒn nh©n",
			uint_0 = new uint[1, 2] { { 51481u, 104206u } }
		};
		ref NamedWaypoint reference249 = ref array3[11];
		reference249 = new NamedWaypoint
		{
			string_0 = "Chñ tiÖm t¹p hãa",
			uint_0 = new uint[1, 2] { { 52093u, 104410u } }
		};
		ref NamedWaypoint reference250 = ref array3[12];
		reference250 = new NamedWaypoint
		{
			string_0 = "¤ng chñ d\u00adîc ®iÕm",
			uint_0 = new uint[1, 2] { { 51560u, 103866u } }
		};
		ref NamedWaypoint reference251 = ref array3[13];
		reference251 = new NamedWaypoint
		{
			string_0 = "HIEUTHUOC",
			uint_0 = new uint[1, 2] { { 51560u, 103866u } }
		};
		ref NamedWaypoint reference252 = ref array3[14];
		reference252 = new NamedWaypoint
		{
			string_0 = "B\u00b8n ngùa",
			uint_0 = new uint[1, 2] { { 50086u, 102232u } }
		};
		ref NamedWaypoint reference253 = ref array3[15];
		reference253 = new NamedWaypoint
		{
			string_0 = "NhiÕp ThÝ TrÇn",
			uint_0 = new uint[1, 2] { { 48350u, 102630u } }
		};
		ref NamedWaypoint reference254 = ref array3[16];
		reference254 = new NamedWaypoint
		{
			string_0 = "DÞch quan",
			uint_0 = new uint[1, 2] { { 50773u, 107826u } }
		};
		mapWaypointData7.namedWaypoint_0 = array3;
		reference237 = mapWaypointData7;
		ref MapWaypointData reference255 = ref array2[7];
		reference255 = new MapWaypointData
		{
			string_0 = "Ba L\u00a8ng huyÖn",
			int_0 = 53,
			namedWaypoint_0 = new NamedWaypoint[22]
			{
				new NamedWaypoint
				{
					string_0 = "Xa phu",
					uint_0 = new uint[1, 2] { { 50553u, 103612u } }
				},
				new NamedWaypoint
				{
					string_0 = "R\u00ad¬ng chøa ®å",
					uint_0 = new uint[1, 2] { { 51679u, 101442u } }
				},
				new NamedWaypoint
				{
					string_0 = "Thî rÌn",
					uint_0 = new uint[1, 2] { { 50705u, 101006u } }
				},
				new NamedWaypoint
				{
					string_0 = "D· TÈu",
					uint_0 = new uint[1, 2] { { 51990u, 101598u } }
				},
				new NamedWaypoint
				{
					string_0 = "LÔ Quan",
					uint_0 = new uint[1, 2] { { 52083u, 102230u } }
				},
				new NamedWaypoint
				{
					string_0 = "Chñ tiÖm t¹p hãa",
					uint_0 = new uint[1, 2] { { 51208u, 101458u } }
				},
				new NamedWaypoint
				{
					string_0 = "HIEUTHUOC",
					uint_0 = new uint[1, 2] { { 51193u, 102754u } }
				},
				new NamedWaypoint
				{
					string_0 = "Ng« ThÇn Y",
					uint_0 = new uint[1, 2] { { 51193u, 102754u } }
				},
				new NamedWaypoint
				{
					string_0 = "Long Ngò",
					uint_0 = new uint[1, 2] { { 51679u, 101442u } }
				},
				new NamedWaypoint
				{
					string_0 = "Qu©n S\u00ad T©n Thñ",
					uint_0 = new uint[1, 2] { { 52096u, 101856u } }
				},
				new NamedWaypoint
				{
					string_0 = "Thiªn V\u00ad¬ng T\u00adíng LÜnh",
					uint_0 = new uint[1, 2] { { 51528u, 102294u } }
				},
				new NamedWaypoint
				{
					string_0 = "ThiÕu L©m La H\u00b8n",
					uint_0 = new uint[1, 2] { { 50936u, 100144u } }
				},
				new NamedWaypoint
				{
					string_0 = "§\u00adêng M«n ThÞ VÖ",
					uint_0 = new uint[1, 2] { { 51623u, 101582u } }
				},
				new NamedWaypoint
				{
					string_0 = "Ngò §écT\u00b8n nh©n",
					uint_0 = new uint[1, 2] { { 51891u, 102620u } }
				},
				new NamedWaypoint
				{
					string_0 = "Nga My CÈm Y Ni",
					uint_0 = new uint[1, 2] { { 52374u, 101894u } }
				},
				new NamedWaypoint
				{
					string_0 = "Thóy Yªn Hoa Sø",
					uint_0 = new uint[1, 2] { { 50608u, 102481u } }
				},
				new NamedWaypoint
				{
					string_0 = "Thiªn NhÉn Tö sÜ",
					uint_0 = new uint[1, 2] { { 51811u, 101266u } }
				},
				new NamedWaypoint
				{
					string_0 = "§Ö tö C\u00b8i Bang",
					uint_0 = new uint[1, 2] { { 51214u, 99970u } }
				},
				new NamedWaypoint
				{
					string_0 = "C«n L«n Hé Ph\u00b8p",
					uint_0 = new uint[1, 2] { { 50439u, 100656u } }
				},
				new NamedWaypoint
				{
					string_0 = "Vâ §ang §¹o Nh©n",
					uint_0 = new uint[1, 2] { { 52335u, 102036u } }
				},
				new NamedWaypoint
				{
					string_0 = "Hoa S¬n Èn SÜ",
					uint_0 = new uint[1, 2] { { 51936u, 102272u } }
				},
				new NamedWaypoint
				{
					string_0 = "TiÓu Ph\u00ad¬ng C« N\u00ad¬ng",
					uint_0 = new uint[1, 2] { { 52192u, 101664u } }
				}
			}
		};
		ref MapWaypointData reference256 = ref array2[8];
		reference256 = new MapWaypointData
		{
			string_0 = "§¹o H\u00ad¬ng th«n",
			int_0 = 101,
			namedWaypoint_0 = new NamedWaypoint[16]
			{
				new NamedWaypoint
				{
					string_0 = "Xa phu",
					uint_0 = new uint[1, 2] { { 51946u, 99340u } }
				},
				new NamedWaypoint
				{
					string_0 = "R\u00ad¬ng chøa ®å",
					uint_0 = new uint[1, 2] { { 53791u, 100422u } }
				},
				new NamedWaypoint
				{
					string_0 = "Thî rÌn",
					uint_0 = new uint[1, 2] { { 51667u, 100402u } }
				},
				new NamedWaypoint
				{
					string_0 = "D· TÈu",
					uint_0 = new uint[1, 2] { { 53791u, 100422u } }
				},
				new NamedWaypoint
				{
					string_0 = "LÔ Quan",
					uint_0 = new uint[1, 2] { { 53449u, 101594u } }
				},
				new NamedWaypoint
				{
					string_0 = "Chñ tiÖm t¹p hãa",
					uint_0 = new uint[1, 2] { { 52457u, 100610u } }
				},
				new NamedWaypoint
				{
					string_0 = "¤ng chñ t¹p hãa",
					uint_0 = new uint[1, 2] { { 52457u, 100610u } }
				},
				new NamedWaypoint
				{
					string_0 = "HIEUTHUOC",
					uint_0 = new uint[1, 2] { { 53735u, 102287u } }
				},
				new NamedWaypoint
				{
					string_0 = "¤ng chñ d\u00adîc ®iÕm",
					uint_0 = new uint[1, 2] { { 53735u, 102287u } }
				},
				new NamedWaypoint
				{
					string_0 = "Chñ d\u00adîc ®iÕm §¹o H\u00ad¬ng Th«n",
					uint_0 = new uint[1, 2] { { 53735u, 102287u } }
				},
				new NamedWaypoint
				{
					string_0 = "Long Ngò",
					uint_0 = new uint[1, 2] { { 54116u, 100510u } }
				},
				new NamedWaypoint
				{
					string_0 = "C«ng thµnh quan",
					uint_0 = new uint[1, 2] { { 52608u, 101002u } }
				},
				new NamedWaypoint
				{
					string_0 = "ThiÕu L©m La H\u00b8n",
					uint_0 = new uint[1, 2] { { 53340u, 101337u } }
				},
				new NamedWaypoint
				{
					string_0 = "Qu©n S\u00ad T©n Thñ",
					uint_0 = new uint[1, 2] { { 54304u, 100864u } }
				},
				new NamedWaypoint
				{
					string_0 = "TiÓu Ph\u00ad¬ng C« N\u00ad¬ng",
					uint_0 = new uint[1, 2] { { 54240u, 100064u } }
				},
				new NamedWaypoint
				{
					string_0 = "Thiªn NhÉn Tö sÜ",
					uint_0 = new uint[1, 2] { { 53384u, 100759u } }
				}
			}
		};
		ref MapWaypointData reference257 = ref array2[9];
		MapWaypointData mapWaypointData8 = new MapWaypointData
		{
			string_0 = "Long M«n trÊn",
			int_0 = 121
		};
		array3 = new NamedWaypoint[15];
		ref NamedWaypoint reference258 = ref array3[0];
		NamedWaypoint namedWaypoint26 = new NamedWaypoint
		{
			string_0 = "Xa phu"
		};
		uint[,] array_154 = new uint[2, 2];
		Class9.smethod_4(array_154, 200621);
		namedWaypoint26.uint_0 = array_154;
		reference258 = namedWaypoint26;
		ref NamedWaypoint reference259 = ref array3[1];
		NamedWaypoint namedWaypoint27 = new NamedWaypoint
		{
			string_0 = "R\u00ad¬ng chøa ®å"
		};
		uint[,] array_155 = new uint[2, 2];
		Class9.smethod_4(array_155, 200650);
		namedWaypoint27.uint_0 = array_155;
		reference259 = namedWaypoint27;
		ref NamedWaypoint reference260 = ref array3[2];
		reference260 = new NamedWaypoint
		{
			string_0 = "Thî rÌn",
			uint_0 = new uint[1, 2] { { 64017u, 144400u } }
		};
		ref NamedWaypoint reference261 = ref array3[3];
		reference261 = new NamedWaypoint
		{
			string_0 = "D· TÈu",
			uint_0 = new uint[1, 2] { { 62627u, 143996u } }
		};
		ref NamedWaypoint reference262 = ref array3[4];
		reference262 = new NamedWaypoint
		{
			string_0 = "LÔ Quan",
			uint_0 = new uint[1, 2] { { 62610u, 144486u } }
		};
		ref NamedWaypoint reference263 = ref array3[5];
		reference263 = new NamedWaypoint
		{
			string_0 = "Chñ tiÖm t¹p hãa",
			uint_0 = new uint[1, 2] { { 61265u, 144783u } }
		};
		ref NamedWaypoint reference264 = ref array3[6];
		reference264 = new NamedWaypoint
		{
			string_0 = "¤ng chñ d\u00adîc ®iÕm",
			uint_0 = new uint[1, 2] { { 61906u, 145644u } }
		};
		ref NamedWaypoint reference265 = ref array3[7];
		reference265 = new NamedWaypoint
		{
			string_0 = "HIEUTHUOC",
			uint_0 = new uint[1, 2] { { 61906u, 145644u } }
		};
		ref NamedWaypoint reference266 = ref array3[8];
		reference266 = new NamedWaypoint
		{
			string_0 = "Long Ngò",
			uint_0 = new uint[1, 2] { { 64202u, 143484u } }
		};
		ref NamedWaypoint reference267 = ref array3[9];
		reference267 = new NamedWaypoint
		{
			string_0 = "C«ng thµnh quan",
			uint_0 = new uint[1, 2] { { 63454u, 143925u } }
		};
		ref NamedWaypoint reference268 = ref array3[10];
		reference268 = new NamedWaypoint
		{
			string_0 = "ThiÕu L©m La H\u00b8n",
			uint_0 = new uint[1, 2] { { 62345u, 144894u } }
		};
		ref NamedWaypoint reference269 = ref array3[11];
		reference269 = new NamedWaypoint
		{
			string_0 = "Qu©n S\u00ad T©n Thñ",
			uint_0 = new uint[1, 2] { { 63168u, 144000u } }
		};
		ref NamedWaypoint reference270 = ref array3[12];
		reference270 = new NamedWaypoint
		{
			string_0 = "TiÓu Ph\u00ad¬ng C« N\u00ad¬ng",
			uint_0 = new uint[1, 2] { { 63392u, 143488u } }
		};
		ref NamedWaypoint reference271 = ref array3[13];
		reference271 = new NamedWaypoint
		{
			string_0 = "Thiªn NhÉn Tö sÜ",
			uint_0 = new uint[1, 2] { { 64199u, 142895u } }
		};
		ref NamedWaypoint reference272 = ref array3[14];
		reference272 = new NamedWaypoint
		{
			string_0 = "Thiªn NhÉn Gi\u00b8o ®å",
			uint_0 = new uint[1, 2] { { 64199u, 142895u } }
		};
		mapWaypointData8.namedWaypoint_0 = array3;
		reference257 = mapWaypointData8;
		ref MapWaypointData reference273 = ref array2[10];
		MapWaypointData mapWaypointData9 = new MapWaypointData
		{
			string_0 = "VÜnh L¹c trÊn",
			int_0 = 99
		};
		array3 = new NamedWaypoint[15];
		ref NamedWaypoint reference274 = ref array3[0];
		NamedWaypoint namedWaypoint28 = new NamedWaypoint
		{
			string_0 = "Xa phu"
		};
		uint[,] array_156 = new uint[2, 2];
		Class9.smethod_4(array_156, 201159);
		namedWaypoint28.uint_0 = array_156;
		reference274 = namedWaypoint28;
		ref NamedWaypoint reference275 = ref array3[1];
		NamedWaypoint namedWaypoint29 = new NamedWaypoint
		{
			string_0 = "R\u00ad¬ng chøa ®å"
		};
		uint[,] array_157 = new uint[2, 2];
		Class9.smethod_4(array_157, 201188);
		namedWaypoint29.uint_0 = array_157;
		reference275 = namedWaypoint29;
		ref NamedWaypoint reference276 = ref array3[2];
		reference276 = new NamedWaypoint
		{
			string_0 = "Thî rÌn",
			uint_0 = new uint[1, 2] { { 53415u, 104588u } }
		};
		ref NamedWaypoint reference277 = ref array3[3];
		reference277 = new NamedWaypoint
		{
			string_0 = "D· TÈu",
			uint_0 = new uint[1, 2] { { 52427u, 101957u } }
		};
		ref NamedWaypoint reference278 = ref array3[4];
		reference278 = new NamedWaypoint
		{
			string_0 = "LÔ Quan",
			uint_0 = new uint[1, 2] { { 52000u, 101888u } }
		};
		ref NamedWaypoint reference279 = ref array3[5];
		reference279 = new NamedWaypoint
		{
			string_0 = "Chñ tiÖm t¹p hãa",
			uint_0 = new uint[1, 2] { { 51413u, 105044u } }
		};
		ref NamedWaypoint reference280 = ref array3[6];
		reference280 = new NamedWaypoint
		{
			string_0 = "¤ng chñ t¹p hãa",
			uint_0 = new uint[1, 2] { { 51413u, 105044u } }
		};
		ref NamedWaypoint reference281 = ref array3[7];
		reference281 = new NamedWaypoint
		{
			string_0 = "HIEUTHUOC",
			uint_0 = new uint[1, 2] { { 51061u, 103279u } }
		};
		ref NamedWaypoint reference282 = ref array3[8];
		reference282 = new NamedWaypoint
		{
			string_0 = "¤ng chñ d\u00adîc ®iÕm",
			uint_0 = new uint[1, 2] { { 51061u, 103279u } }
		};
		ref NamedWaypoint reference283 = ref array3[9];
		reference283 = new NamedWaypoint
		{
			string_0 = "Long Ngò",
			uint_0 = new uint[1, 2] { { 52083u, 102047u } }
		};
		ref NamedWaypoint reference284 = ref array3[10];
		reference284 = new NamedWaypoint
		{
			string_0 = "C«ng thµnh quan",
			uint_0 = new uint[1, 2] { { 53108u, 105033u } }
		};
		ref NamedWaypoint reference285 = ref array3[11];
		reference285 = new NamedWaypoint
		{
			string_0 = "ThiÕu L©m La H\u00b8n",
			uint_0 = new uint[1, 2] { { 53326u, 102681u } }
		};
		ref NamedWaypoint reference286 = ref array3[12];
		reference286 = new NamedWaypoint
		{
			string_0 = "Qu©n S\u00ad T©n Thñ",
			uint_0 = new uint[1, 2] { { 52256u, 102304u } }
		};
		ref NamedWaypoint reference287 = ref array3[13];
		reference287 = new NamedWaypoint
		{
			string_0 = "TiÓu Ph\u00ad¬ng C« N\u00ad¬ng",
			uint_0 = new uint[1, 2] { { 52032u, 102624u } }
		};
		ref NamedWaypoint reference288 = ref array3[14];
		reference288 = new NamedWaypoint
		{
			string_0 = "Thiªn NhÉn Tö sÜ",
			uint_0 = new uint[1, 2] { { 51753u, 102320u } }
		};
		mapWaypointData9.namedWaypoint_0 = array3;
		reference273 = mapWaypointData9;
		ref MapWaypointData reference289 = ref array2[11];
		MapWaypointData mapWaypointData10 = new MapWaypointData
		{
			string_0 = "Th¹ch Cæ trÊn",
			int_0 = 153
		};
		array3 = new NamedWaypoint[15];
		ref NamedWaypoint reference290 = ref array3[0];
		NamedWaypoint namedWaypoint30 = new NamedWaypoint
		{
			string_0 = "Xa phu"
		};
		uint[,] array_158 = new uint[2, 2];
		Class9.smethod_4(array_158, 201697);
		namedWaypoint30.uint_0 = array_158;
		reference290 = namedWaypoint30;
		ref NamedWaypoint reference291 = ref array3[1];
		reference291 = new NamedWaypoint
		{
			string_0 = "R\u00ad¬ng chøa ®å",
			uint_0 = new uint[1, 2] { { 53273u, 103217u } }
		};
		ref NamedWaypoint reference292 = ref array3[2];
		reference292 = new NamedWaypoint
		{
			string_0 = "Thî rÌn",
			uint_0 = new uint[1, 2] { { 51484u, 103991u } }
		};
		ref NamedWaypoint reference293 = ref array3[3];
		reference293 = new NamedWaypoint
		{
			string_0 = "D· TÈu",
			uint_0 = new uint[1, 2] { { 52589u, 103319u } }
		};
		ref NamedWaypoint reference294 = ref array3[4];
		reference294 = new NamedWaypoint
		{
			string_0 = "LÔ Quan",
			uint_0 = new uint[1, 2] { { 51340u, 103711u } }
		};
		ref NamedWaypoint reference295 = ref array3[5];
		reference295 = new NamedWaypoint
		{
			string_0 = "Chñ tiÖm t¹p hãa",
			uint_0 = new uint[1, 2] { { 52312u, 103140u } }
		};
		ref NamedWaypoint reference296 = ref array3[6];
		reference296 = new NamedWaypoint
		{
			string_0 = "HIEUTHUOC",
			uint_0 = new uint[1, 2] { { 51224u, 102694u } }
		};
		ref NamedWaypoint reference297 = ref array3[7];
		reference297 = new NamedWaypoint
		{
			string_0 = "¤ng chñ d\u00adîc ®iÕm",
			uint_0 = new uint[1, 2] { { 51224u, 102694u } }
		};
		ref NamedWaypoint reference298 = ref array3[8];
		reference298 = new NamedWaypoint
		{
			string_0 = "Long Ngò",
			uint_0 = new uint[1, 2] { { 52192u, 104165u } }
		};
		ref NamedWaypoint reference299 = ref array3[9];
		reference299 = new NamedWaypoint
		{
			string_0 = "C«ng thµnh quan",
			uint_0 = new uint[1, 2] { { 52128u, 102438u } }
		};
		ref NamedWaypoint reference300 = ref array3[10];
		reference300 = new NamedWaypoint
		{
			string_0 = "ThiÕu L©m La H\u00b8n",
			uint_0 = new uint[1, 2] { { 51945u, 103300u } }
		};
		ref NamedWaypoint reference301 = ref array3[11];
		reference301 = new NamedWaypoint
		{
			string_0 = "Qu©n S\u00ad T©n Thñ",
			uint_0 = new uint[1, 2] { { 52448u, 102272u } }
		};
		ref NamedWaypoint reference302 = ref array3[12];
		reference302 = new NamedWaypoint
		{
			string_0 = "TiÓu Ph\u00ad¬ng C« N\u00ad¬ng",
			uint_0 = new uint[1, 2] { { 51808u, 103008u } }
		};
		ref NamedWaypoint reference303 = ref array3[13];
		reference303 = new NamedWaypoint
		{
			string_0 = "Thiªn NhÉn Tö sÜ",
			uint_0 = new uint[1, 2] { { 52465u, 102843u } }
		};
		ref NamedWaypoint reference304 = ref array3[14];
		reference304 = new NamedWaypoint
		{
			string_0 = "Thiªn NhÉn Gi\u00b8o ®å",
			uint_0 = new uint[1, 2] { { 52465u, 102843u } }
		};
		mapWaypointData10.namedWaypoint_0 = array3;
		reference289 = mapWaypointData10;
		ref MapWaypointData reference305 = ref array2[12];
		MapWaypointData mapWaypointData11 = new MapWaypointData
		{
			string_0 = "Giang T©n Th«n",
			int_0 = 20
		};
		array3 = new NamedWaypoint[14]
		{
			new NamedWaypoint
			{
				string_0 = "Xa phu",
				uint_0 = new uint[1, 2] { { 110678u, 195539u } }
			},
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint)
		};
		ref NamedWaypoint reference306 = ref array3[1];
		NamedWaypoint namedWaypoint31 = new NamedWaypoint
		{
			string_0 = "R\u00ad¬ng chøa ®å"
		};
		uint[,] array_159 = new uint[3, 2];
		Class9.smethod_4(array_159, 202278);
		namedWaypoint31.uint_0 = array_159;
		reference306 = namedWaypoint31;
		ref NamedWaypoint reference307 = ref array3[2];
		reference307 = new NamedWaypoint
		{
			string_0 = "Thî rÌn",
			uint_0 = new uint[1, 2] { { 110057u, 199063u } }
		};
		ref NamedWaypoint reference308 = ref array3[3];
		reference308 = new NamedWaypoint
		{
			string_0 = "D· TÈu",
			uint_0 = new uint[1, 2] { { 113652u, 198912u } }
		};
		ref NamedWaypoint reference309 = ref array3[4];
		reference309 = new NamedWaypoint
		{
			string_0 = "LÔ Quan",
			uint_0 = new uint[1, 2] { { 113759u, 198134u } }
		};
		ref NamedWaypoint reference310 = ref array3[5];
		reference310 = new NamedWaypoint
		{
			string_0 = "Chñ tiÖm t¹p hãa",
			uint_0 = new uint[1, 2] { { 107844u, 200180u } }
		};
		ref NamedWaypoint reference311 = ref array3[6];
		reference311 = new NamedWaypoint
		{
			string_0 = "HIEUTHUOC",
			uint_0 = new uint[1, 2] { { 111038u, 197266u } }
		};
		ref NamedWaypoint reference312 = ref array3[7];
		reference312 = new NamedWaypoint
		{
			string_0 = "¤ng chñ d\u00adîc ®iÕm",
			uint_0 = new uint[1, 2] { { 111038u, 197266u } }
		};
		ref NamedWaypoint reference313 = ref array3[8];
		reference313 = new NamedWaypoint
		{
			string_0 = "Long Ngò",
			uint_0 = new uint[1, 2] { { 113652u, 198912u } }
		};
		ref NamedWaypoint reference314 = ref array3[9];
		reference314 = new NamedWaypoint
		{
			string_0 = "C«ng thµnh quan",
			uint_0 = new uint[1, 2] { { 111594u, 196282u } }
		};
		ref NamedWaypoint reference315 = ref array3[10];
		reference315 = new NamedWaypoint
		{
			string_0 = "ThiÕu L©m La H\u00b8n",
			uint_0 = new uint[1, 2] { { 113962u, 198919u } }
		};
		ref NamedWaypoint reference316 = ref array3[11];
		reference316 = new NamedWaypoint
		{
			string_0 = "Qu©n S\u00ad T©n Thñ",
			uint_0 = new uint[1, 2] { { 114048u, 198240u } }
		};
		ref NamedWaypoint reference317 = ref array3[12];
		reference317 = new NamedWaypoint
		{
			string_0 = "TiÓu Ph\u00ad¬ng C« N\u00ad¬ng",
			uint_0 = new uint[1, 2] { { 113248u, 198528u } }
		};
		ref NamedWaypoint reference318 = ref array3[13];
		reference318 = new NamedWaypoint
		{
			string_0 = "Thiªn NhÉn Tö sÜ",
			uint_0 = new uint[1, 2] { { 114697u, 198577u } }
		};
		mapWaypointData11.namedWaypoint_0 = array3;
		reference305 = mapWaypointData11;
		ref MapWaypointData reference319 = ref array2[13];
		MapWaypointData mapWaypointData12 = new MapWaypointData
		{
			string_0 = "Long TuyÒn th«n",
			int_0 = 174
		};
		array3 = new NamedWaypoint[15]
		{
			new NamedWaypoint
			{
				string_0 = "Xa phu",
				uint_0 = new uint[1, 2] { { 52308u, 102274u } }
			},
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint),
			default(NamedWaypoint)
		};
		ref NamedWaypoint reference320 = ref array3[1];
		NamedWaypoint namedWaypoint32 = new NamedWaypoint
		{
			string_0 = "R\u00ad¬ng chøa ®å"
		};
		uint[,] array_160 = new uint[2, 2];
		Class9.smethod_4(array_160, 202795);
		namedWaypoint32.uint_0 = array_160;
		reference320 = namedWaypoint32;
		ref NamedWaypoint reference321 = ref array3[2];
		reference321 = new NamedWaypoint
		{
			string_0 = "Thî rÌn",
			uint_0 = new uint[1, 2] { { 51403u, 104040u } }
		};
		ref NamedWaypoint reference322 = ref array3[3];
		reference322 = new NamedWaypoint
		{
			string_0 = "D· TÈu",
			uint_0 = new uint[1, 2] { { 51734u, 102092u } }
		};
		ref NamedWaypoint reference323 = ref array3[4];
		reference323 = new NamedWaypoint
		{
			string_0 = "LÔ Quan",
			uint_0 = new uint[1, 2] { { 52148u, 102866u } }
		};
		ref NamedWaypoint reference324 = ref array3[5];
		reference324 = new NamedWaypoint
		{
			string_0 = "Chñ tiÖm t¹p hãa",
			uint_0 = new uint[1, 2] { { 50124u, 102456u } }
		};
		ref NamedWaypoint reference325 = ref array3[6];
		reference325 = new NamedWaypoint
		{
			string_0 = "¤ng chñ d\u00adîc ®iÕm",
			uint_0 = new uint[1, 2] { { 50321u, 104123u } }
		};
		ref NamedWaypoint reference326 = ref array3[7];
		reference326 = new NamedWaypoint
		{
			string_0 = "HIEUTHUOC",
			uint_0 = new uint[1, 2] { { 50321u, 104123u } }
		};
		ref NamedWaypoint reference327 = ref array3[8];
		reference327 = new NamedWaypoint
		{
			string_0 = "Long Ngò",
			uint_0 = new uint[1, 2] { { 52177u, 105345u } }
		};
		ref NamedWaypoint reference328 = ref array3[9];
		reference328 = new NamedWaypoint
		{
			string_0 = "C«ng thµnh quan",
			uint_0 = new uint[1, 2] { { 52869u, 102616u } }
		};
		ref NamedWaypoint reference329 = ref array3[10];
		reference329 = new NamedWaypoint
		{
			string_0 = "ThiÕu L©m La H\u00b8n",
			uint_0 = new uint[1, 2] { { 51930u, 103210u } }
		};
		ref NamedWaypoint reference330 = ref array3[11];
		reference330 = new NamedWaypoint
		{
			string_0 = "Qu©n S\u00ad T©n Thñ",
			uint_0 = new uint[1, 2] { { 51296u, 102912u } }
		};
		ref NamedWaypoint reference331 = ref array3[12];
		reference331 = new NamedWaypoint
		{
			string_0 = "TiÓu Ph\u00ad¬ng C« N\u00ad¬ng",
			uint_0 = new uint[1, 2] { { 52256u, 105024u } }
		};
		ref NamedWaypoint reference332 = ref array3[13];
		reference332 = new NamedWaypoint
		{
			string_0 = "Thiªn NhÉn Tö sÜ",
			uint_0 = new uint[1, 2] { { 53565u, 104389u } }
		};
		ref NamedWaypoint reference333 = ref array3[14];
		reference333 = new NamedWaypoint
		{
			string_0 = "Thiªn NhÉn Gi\u00b8o ®å",
			uint_0 = new uint[1, 2] { { 53565u, 104389u } }
		};
		mapWaypointData12.namedWaypoint_0 = array3;
		reference319 = mapWaypointData12;
		ref MapWaypointData reference334 = ref array2[14];
		MapWaypointData mapWaypointData13 = new MapWaypointData
		{
			string_0 = "Chu Tiªn trÊn",
			int_0 = 100
		};
		array3 = new NamedWaypoint[15];
		ref NamedWaypoint reference335 = ref array3[0];
		NamedWaypoint namedWaypoint33 = new NamedWaypoint
		{
			string_0 = "Xa phu"
		};
		uint[,] array_161 = new uint[3, 2];
		Class9.smethod_4(array_161, 203304);
		namedWaypoint33.uint_0 = array_161;
		reference335 = namedWaypoint33;
		ref NamedWaypoint reference336 = ref array3[1];
		NamedWaypoint namedWaypoint34 = new NamedWaypoint
		{
			string_0 = "R\u00ad¬ng chøa ®å"
		};
		uint[,] array_162 = new uint[2, 2];
		Class9.smethod_4(array_162, 203341);
		namedWaypoint34.uint_0 = array_162;
		reference336 = namedWaypoint34;
		ref NamedWaypoint reference337 = ref array3[2];
		reference337 = new NamedWaypoint
		{
			string_0 = "Thî rÌn",
			uint_0 = new uint[1, 2] { { 53116u, 100760u } }
		};
		ref NamedWaypoint reference338 = ref array3[3];
		reference338 = new NamedWaypoint
		{
			string_0 = "D· TÈu",
			uint_0 = new uint[1, 2] { { 51552u, 101760u } }
		};
		ref NamedWaypoint reference339 = ref array3[4];
		reference339 = new NamedWaypoint
		{
			string_0 = "LÔ Quan",
			uint_0 = new uint[1, 2] { { 51552u, 101760u } }
		};
		ref NamedWaypoint reference340 = ref array3[5];
		reference340 = new NamedWaypoint
		{
			string_0 = "Chñ tiÖm t¹p hãa",
			uint_0 = new uint[1, 2] { { 52519u, 100042u } }
		};
		ref NamedWaypoint reference341 = ref array3[6];
		reference341 = new NamedWaypoint
		{
			string_0 = "¤ng chñ t¹p hãa",
			uint_0 = new uint[1, 2] { { 52519u, 100042u } }
		};
		ref NamedWaypoint reference342 = ref array3[7];
		reference342 = new NamedWaypoint
		{
			string_0 = "HIEUTHUOC",
			uint_0 = new uint[1, 2] { { 53041u, 99967u } }
		};
		ref NamedWaypoint reference343 = ref array3[8];
		reference343 = new NamedWaypoint
		{
			string_0 = "Chñ d\u00adîc ®iÕm Chu Tiªn TrÊn",
			uint_0 = new uint[1, 2] { { 53041u, 99967u } }
		};
		ref NamedWaypoint reference344 = ref array3[9];
		reference344 = new NamedWaypoint
		{
			string_0 = "Long Ngò",
			uint_0 = new uint[1, 2] { { 51552u, 101760u } }
		};
		ref NamedWaypoint reference345 = ref array3[10];
		reference345 = new NamedWaypoint
		{
			string_0 = "C«ng thµnh quan",
			uint_0 = new uint[1, 2] { { 52117u, 102928u } }
		};
		ref NamedWaypoint reference346 = ref array3[11];
		reference346 = new NamedWaypoint
		{
			string_0 = "ThiÕu L©m La H\u00b8n",
			uint_0 = new uint[1, 2] { { 53328u, 99724u } }
		};
		ref NamedWaypoint reference347 = ref array3[12];
		reference347 = new NamedWaypoint
		{
			string_0 = "Qu©n S\u00ad T©n Thñ",
			uint_0 = new uint[1, 2] { { 51904u, 102208u } }
		};
		ref NamedWaypoint reference348 = ref array3[13];
		reference348 = new NamedWaypoint
		{
			string_0 = "TiÓu Ph\u00ad¬ng C« N\u00ad¬ng",
			uint_0 = new uint[1, 2] { { 52032u, 102400u } }
		};
		ref NamedWaypoint reference349 = ref array3[14];
		reference349 = new NamedWaypoint
		{
			string_0 = "Thiªn NhÉn Tö sÜ",
			uint_0 = new uint[1, 2] { { 51992u, 100479u } }
		};
		mapWaypointData13.namedWaypoint_0 = array3;
		reference334 = mapWaypointData13;
		ref MapWaypointData reference350 = ref array2[15];
		reference350 = new MapWaypointData
		{
			string_0 = "Nam Nh¹c trÊn",
			int_0 = 54,
			namedWaypoint_0 = new NamedWaypoint[6]
			{
				new NamedWaypoint
				{
					string_0 = "Xa phu",
					uint_0 = new uint[1, 2] { { 50913u, 98975u } }
				},
				new NamedWaypoint
				{
					string_0 = "R\u00ad¬ng chøa ®å",
					uint_0 = new uint[1, 2] { { 53247u, 100481u } }
				},
				new NamedWaypoint
				{
					string_0 = "Chñ tiÖm t¹p hãa",
					uint_0 = new uint[1, 2] { { 52721u, 99473u } }
				},
				new NamedWaypoint
				{
					string_0 = "¤ng chñ d\u00adîc ®iÕm",
					uint_0 = new uint[1, 2] { { 52427u, 100556u } }
				},
				new NamedWaypoint
				{
					string_0 = "HIEUTHUOC",
					uint_0 = new uint[1, 2] { { 52427u, 100556u } }
				},
				new NamedWaypoint
				{
					string_0 = "Thî rÌn",
					uint_0 = new uint[1, 2] { { 53607u, 101750u } }
				}
			}
		};
		ref MapWaypointData reference351 = ref array2[16];
		reference351 = new MapWaypointData
		{
			string_0 = "Minh NguyÖt trÊ",
			namedWaypoint_0 = new NamedWaypoint[2]
			{
				new NamedWaypoint
				{
					string_0 = "B¾c §Èu L·o Nh©n",
					uint_0 = new uint[1, 2] { { 50432u, 99552u } }
				},
				new NamedWaypoint
				{
					string_0 = "¤ng Giµ Noel",
					uint_0 = new uint[1, 2] { { 50656u, 99712u } }
				}
			}
		};
		ref MapWaypointData reference352 = ref array2[17];
		reference352 = new MapWaypointData
		{
			string_0 = "Vi s¬n ®¶o",
			int_0 = 342,
			namedWaypoint_0 = new NamedWaypoint[5]
			{
				new NamedWaypoint
				{
					string_0 = "R\u00ad¬ng chøa ®å",
					uint_0 = new uint[1, 2] { { 44864u, 90496u } }
				},
				new NamedWaypoint
				{
					string_0 = "HIEUTHUOC",
					uint_0 = new uint[1, 2] { { 45408u, 89504u } }
				},
				new NamedWaypoint
				{
					string_0 = "¤ng chñ d\u00adîc ®iÕm",
					uint_0 = new uint[1, 2] { { 45408u, 89504u } }
				},
				new NamedWaypoint
				{
					string_0 = "Chñ tiÖm thuèc",
					uint_0 = new uint[1, 2] { { 45408u, 89504u } }
				},
				new NamedWaypoint
				{
					string_0 = "Thî rÌn",
					uint_0 = new uint[1, 2] { { 44160u, 89728u } }
				}
			}
		};
		ref MapWaypointData reference353 = ref array2[18];
		reference353 = new MapWaypointData
		{
			string_0 = "M¹c B¾c Th¶o Ng",
			int_0 = 341,
			namedWaypoint_0 = new NamedWaypoint[4]
			{
				new NamedWaypoint
				{
					string_0 = "R\u00ad¬ng chøa ®å",
					uint_0 = new uint[1, 2] { { 40600u, 79654u } }
				},
				new NamedWaypoint
				{
					string_0 = "HIEUTHUOC",
					uint_0 = new uint[1, 2] { { 41539u, 80225u } }
				},
				new NamedWaypoint
				{
					string_0 = "B\u00b8n thuèc",
					uint_0 = new uint[1, 2] { { 41539u, 80225u } }
				},
				new NamedWaypoint
				{
					string_0 = "Thî rÌn",
					uint_0 = new uint[1, 2] { { 41238u, 81085u } }
				}
			}
		};
		ref MapWaypointData reference354 = ref array2[19];
		reference354 = new MapWaypointData
		{
			string_0 = "Hoa S¬n",
			int_0 = 2,
			namedWaypoint_0 = new NamedWaypoint[1]
			{
				new NamedWaypoint
				{
					string_0 = "DÞch tr¹m Xa phu",
					uint_0 = new uint[1, 2] { { 83745u, 114757u } }
				}
			}
		};
		ref MapWaypointData reference355 = ref array2[20];
		reference355 = new MapWaypointData
		{
			string_0 = "Hoa S¬n ph\u00b8i",
			int_0 = 333,
			namedWaypoint_0 = new NamedWaypoint[5]
			{
				new NamedWaypoint
				{
					string_0 = "HiÖu thuèc chiÕn tr\u00adêng",
					uint_0 = new uint[1, 2] { { 40544u, 103808u } }
				},
				new NamedWaypoint
				{
					string_0 = "¤ng chñ d\u00adîc ®iÕm",
					uint_0 = new uint[1, 2] { { 40544u, 103808u } }
				},
				new NamedWaypoint
				{
					string_0 = "HIEUTHUOC",
					uint_0 = new uint[1, 2] { { 40544u, 103808u } }
				},
				new NamedWaypoint
				{
					string_0 = "Thñ khè",
					uint_0 = new uint[1, 2] { { 40800u, 103456u } }
				},
				new NamedWaypoint
				{
					string_0 = "R\u00ad¬ng chøa ®å",
					uint_0 = new uint[1, 2] { { 40800u, 103456u } }
				}
			}
		};
		ref MapWaypointData reference356 = ref array2[21];
		reference356 = new MapWaypointData
		{
			string_0 = "Héi tr\u00adêng liªn",
			int_0 = 540,
			namedWaypoint_0 = new NamedWaypoint[6]
			{
				new NamedWaypoint
				{
					string_0 = "Xa phu",
					uint_0 = new uint[1, 2] { { 46752u, 96704u } }
				},
				new NamedWaypoint
				{
					string_0 = "HIEUTHUOC",
					uint_0 = new uint[1, 2] { { 49792u, 97600u } }
				},
				new NamedWaypoint
				{
					string_0 = "¤ng chñ d\u00adîc ®iÕm",
					uint_0 = new uint[1, 2] { { 49792u, 97600u } }
				},
				new NamedWaypoint
				{
					string_0 = "Chñ d\u00adîc ®iÕm",
					uint_0 = new uint[1, 2] { { 49792u, 97600u } }
				},
				new NamedWaypoint
				{
					string_0 = "R\u00ad¬ng chøa ®å",
					uint_0 = new uint[1, 2] { { 48704u, 98656u } }
				},
				new NamedWaypoint
				{
					string_0 = "Quan viªn héi tr\u00adêng",
					uint_0 = new uint[1, 2] { { 49088u, 97600u } }
				}
			}
		};
		ref MapWaypointData reference357 = ref array2[22];
		reference357 = new MapWaypointData
		{
			string_0 = "Héi tr\u00adêng liªn",
			int_0 = 541,
			namedWaypoint_0 = new NamedWaypoint[5]
			{
				new NamedWaypoint
				{
					string_0 = "Xa phu",
					uint_0 = new uint[1, 2] { { 46752u, 96704u } }
				},
				new NamedWaypoint
				{
					string_0 = "HIEUTHUOC",
					uint_0 = new uint[1, 2] { { 49792u, 97600u } }
				},
				new NamedWaypoint
				{
					string_0 = "¤ng chñ d\u00adîc ®iÕm",
					uint_0 = new uint[1, 2] { { 49792u, 97600u } }
				},
				new NamedWaypoint
				{
					string_0 = "Chñ d\u00adîc ®iÕm",
					uint_0 = new uint[1, 2] { { 49792u, 97600u } }
				},
				new NamedWaypoint
				{
					string_0 = "R\u00ad¬ng chøa ®å",
					uint_0 = new uint[1, 2] { { 48704u, 98656u } }
				}
			}
		};
		ref MapWaypointData reference358 = ref array2[23];
		reference358 = new MapWaypointData
		{
			string_0 = "Héi tr\u00adêng liªn",
			int_0 = 542,
			namedWaypoint_0 = new NamedWaypoint[5]
			{
				new NamedWaypoint
				{
					string_0 = "Xa phu",
					uint_0 = new uint[1, 2] { { 46752u, 96704u } }
				},
				new NamedWaypoint
				{
					string_0 = "HIEUTHUOC",
					uint_0 = new uint[1, 2] { { 49792u, 97600u } }
				},
				new NamedWaypoint
				{
					string_0 = "¤ng chñ d\u00adîc ®iÕm",
					uint_0 = new uint[1, 2] { { 49792u, 97600u } }
				},
				new NamedWaypoint
				{
					string_0 = "Chñ d\u00adîc ®iÕm",
					uint_0 = new uint[1, 2] { { 49792u, 97600u } }
				},
				new NamedWaypoint
				{
					string_0 = "R\u00ad¬ng chøa ®å",
					uint_0 = new uint[1, 2] { { 48704u, 98656u } }
				}
			}
		};
		ref MapWaypointData reference359 = ref array2[24];
		MapWaypointData mapWaypointData14 = new MapWaypointData
		{
			string_0 = "§Êu Tr\u00adêng Sinh",
			int_0 = 999
		};
		array3 = new NamedWaypoint[18];
		ref NamedWaypoint reference360 = ref array3[0];
		NamedWaypoint namedWaypoint35 = new NamedWaypoint
		{
			string_0 = "NgoaiThanh"
		};
		uint[,] array_163 = new uint[4, 2];
		Class9.smethod_4(array_163, 205322);
		namedWaypoint35.uint_0 = array_163;
		reference360 = namedWaypoint35;
		ref NamedWaypoint reference361 = ref array3[1];
		reference361 = new NamedWaypoint
		{
			string_0 = "Sø gi¶ m«n ph\u00b8i",
			uint_0 = new uint[1, 2] { { 55808u, 98304u } }
		};
		ref NamedWaypoint reference362 = ref array3[2];
		reference362 = new NamedWaypoint
		{
			string_0 = "Xa phu c«ng thµnh",
			uint_0 = new uint[1, 2] { { 54144u, 102784u } }
		};
		ref NamedWaypoint reference363 = ref array3[3];
		NamedWaypoint namedWaypoint36 = new NamedWaypoint
		{
			string_0 = "Xa phu"
		};
		uint[,] array_164 = new uint[4, 2];
		Class9.smethod_4(array_164, 205439);
		namedWaypoint36.uint_0 = array_164;
		reference363 = namedWaypoint36;
		ref NamedWaypoint reference364 = ref array3[4];
		NamedWaypoint namedWaypoint37 = new NamedWaypoint
		{
			string_0 = "Xa Phu Hoµng Kim"
		};
		uint[,] array_165 = new uint[4, 2];
		Class9.smethod_4(array_165, 205484);
		namedWaypoint37.uint_0 = array_165;
		reference364 = namedWaypoint37;
		ref NamedWaypoint reference365 = ref array3[5];
		NamedWaypoint namedWaypoint38 = new NamedWaypoint
		{
			string_0 = "R\u00ad¬ng chøa"
		};
		uint[,] array_166 = new uint[3, 2];
		Class9.smethod_4(array_166, 205529);
		namedWaypoint38.uint_0 = array_166;
		reference365 = namedWaypoint38;
		ref NamedWaypoint reference366 = ref array3[6];
		reference366 = new NamedWaypoint
		{
			string_0 = "Chñ TiÒn trang",
			uint_0 = new uint[1, 2] { { 53267u, 102674u } }
		};
		ref NamedWaypoint reference367 = ref array3[7];
		reference367 = new NamedWaypoint
		{
			string_0 = "V\u00ad¬ng ThiÕt T\u00adîng",
			uint_0 = new uint[1, 2] { { 54877u, 99328u } }
		};
		ref NamedWaypoint reference368 = ref array3[8];
		reference368 = new NamedWaypoint
		{
			string_0 = "Khóc ThiÕt T\u00adîng",
			uint_0 = new uint[1, 2] { { 55903u, 97604u } }
		};
		ref NamedWaypoint reference369 = ref array3[9];
		reference369 = new NamedWaypoint
		{
			string_0 = "Thî rÌn",
			uint_0 = new uint[1, 2] { { 55903u, 97604u } }
		};
		ref NamedWaypoint reference370 = ref array3[10];
		reference370 = new NamedWaypoint
		{
			string_0 = "D· TÈu",
			uint_0 = new uint[1, 2] { { 55537u, 99223u } }
		};
		ref NamedWaypoint reference371 = ref array3[11];
		reference371 = new NamedWaypoint
		{
			string_0 = "Chñ tiÖm t¹p hãa",
			uint_0 = new uint[1, 2] { { 57176u, 99283u } }
		};
		ref NamedWaypoint reference372 = ref array3[12];
		reference372 = new NamedWaypoint
		{
			string_0 = "¤ng chñ d\u00adîc ®iÕm",
			uint_0 = new uint[1, 2] { { 56809u, 98897u } }
		};
		ref NamedWaypoint reference373 = ref array3[13];
		reference373 = new NamedWaypoint
		{
			string_0 = "HIEUTHUOC",
			uint_0 = new uint[1, 2] { { 56809u, 98897u } }
		};
		ref NamedWaypoint reference374 = ref array3[14];
		reference374 = new NamedWaypoint
		{
			string_0 = "B\u00b8n ngùa",
			uint_0 = new uint[1, 2] { { 54815u, 96940u } }
		};
		ref NamedWaypoint reference375 = ref array3[15];
		reference375 = new NamedWaypoint
		{
			string_0 = "NhiÕp ThÝ TrÇn",
			uint_0 = new uint[1, 2] { { 52704u, 97600u } }
		};
		ref NamedWaypoint reference376 = ref array3[16];
		reference376 = new NamedWaypoint
		{
			string_0 = "DÞch quan",
			uint_0 = new uint[1, 2] { { 51279u, 96030u } }
		};
		ref NamedWaypoint reference377 = ref array3[17];
		reference377 = new NamedWaypoint
		{
			string_0 = "VÖ binh thµnh m«n",
			uint_0 = new uint[1, 2] { { 51279u, 96030u } }
		};
		mapWaypointData14.namedWaypoint_0 = array3;
		reference359 = mapWaypointData14;
		ref MapWaypointData reference378 = ref array2[25];
		reference378 = new MapWaypointData
		{
			string_0 = "ÊÔ½£¹È",
			int_0 = 949,
			namedWaypoint_0 = new NamedWaypoint[5]
			{
				new NamedWaypoint
				{
					string_0 = "Phu xe",
					uint_0 = new uint[1, 2] { { 51264u, 101984u } }
				},
				new NamedWaypoint
				{
					string_0 = "Xa phu",
					uint_0 = new uint[1, 2] { { 51264u, 101984u } }
				},
				new NamedWaypoint
				{
					string_0 = "HIEUTHUOC",
					uint_0 = new uint[1, 2] { { 50496u, 100608u } }
				},
				new NamedWaypoint
				{
					string_0 = "¤ng chñ d\u00adîc ®iÕm",
					uint_0 = new uint[1, 2] { { 50496u, 100608u } }
				},
				new NamedWaypoint
				{
					string_0 = "LiÔu D\u00adîc S\u00ad ",
					uint_0 = new uint[1, 2] { { 50496u, 100608u } }
				}
			}
		};
		ref MapWaypointData reference379 = ref array2[26];
		MapWaypointData mapWaypointData15 = new MapWaypointData
		{
			string_0 = "Cæ Loa Thµnh",
			int_0 = 977
		};
		array3 = new NamedWaypoint[5];
		ref NamedWaypoint reference380 = ref array3[0];
		NamedWaypoint namedWaypoint39 = new NamedWaypoint
		{
			string_0 = "HIEUTHUOC"
		};
		uint[,] array_167 = new uint[13, 2];
		Class9.smethod_4(array_167, 206202);
		namedWaypoint39.uint_0 = array_167;
		reference380 = namedWaypoint39;
		ref NamedWaypoint reference381 = ref array3[1];
		NamedWaypoint namedWaypoint40 = new NamedWaypoint
		{
			string_0 = "¤ng chñ d\u00adîc ®iÕm"
		};
		uint[,] array_168 = new uint[4, 2];
		Class9.smethod_4(array_168, 206319);
		namedWaypoint40.uint_0 = array_168;
		reference381 = namedWaypoint40;
		ref NamedWaypoint reference382 = ref array3[2];
		NamedWaypoint namedWaypoint41 = new NamedWaypoint
		{
			string_0 = "D\u00adîc §iÕm"
		};
		uint[,] array_169 = new uint[9, 2];
		Class9.smethod_4(array_169, 206364);
		namedWaypoint41.uint_0 = array_169;
		reference382 = namedWaypoint41;
		ref NamedWaypoint reference383 = ref array3[3];
		NamedWaypoint namedWaypoint42 = new NamedWaypoint
		{
			string_0 = "R\u00ad¬ng chøa ®å"
		};
		uint[,] array_170 = new uint[4, 2];
		Class9.smethod_4(array_170, 206449);
		namedWaypoint42.uint_0 = array_170;
		reference383 = namedWaypoint42;
		ref NamedWaypoint reference384 = ref array3[4];
		NamedWaypoint namedWaypoint43 = new NamedWaypoint
		{
			string_0 = "RUONGDO"
		};
		uint[,] array_171 = new uint[4, 2];
		Class9.smethod_4(array_171, 206494);
		namedWaypoint43.uint_0 = array_171;
		reference384 = namedWaypoint43;
		mapWaypointData15.namedWaypoint_0 = array3;
		reference379 = mapWaypointData15;
		ref MapWaypointData reference385 = ref array2[27];
		MapWaypointData mapWaypointData16 = new MapWaypointData
		{
			string_0 = "Ph\u00adîng Hoµng Th",
			int_0 = 989
		};
		array3 = new NamedWaypoint[15];
		ref NamedWaypoint reference386 = ref array3[0];
		NamedWaypoint namedWaypoint44 = new NamedWaypoint
		{
			string_0 = "NgoaiThanh"
		};
		uint[,] array_172 = new uint[4, 2];
		Class9.smethod_4(array_172, 206551);
		namedWaypoint44.uint_0 = array_172;
		reference386 = namedWaypoint44;
		ref NamedWaypoint reference387 = ref array3[1];
		NamedWaypoint namedWaypoint45 = new NamedWaypoint
		{
			string_0 = "Xa phu"
		};
		uint[,] array_173 = new uint[4, 2];
		Class9.smethod_4(array_173, 206596);
		namedWaypoint45.uint_0 = array_173;
		reference387 = namedWaypoint45;
		ref NamedWaypoint reference388 = ref array3[2];
		NamedWaypoint namedWaypoint46 = new NamedWaypoint
		{
			string_0 = "R\u00ad¬ng chøa ®å"
		};
		uint[,] array_174 = new uint[5, 2];
		Class9.smethod_4(array_174, 206641);
		namedWaypoint46.uint_0 = array_174;
		reference388 = namedWaypoint46;
		ref NamedWaypoint reference389 = ref array3[3];
		reference389 = new NamedWaypoint
		{
			string_0 = "Chñ TiÒn trang",
			uint_0 = new uint[1, 2] { { 48938u, 103230u } }
		};
		ref NamedWaypoint reference390 = ref array3[4];
		reference390 = new NamedWaypoint
		{
			string_0 = "Thî rÌn",
			uint_0 = new uint[1, 2] { { 49678u, 102940u } }
		};
		ref NamedWaypoint reference391 = ref array3[5];
		reference391 = new NamedWaypoint
		{
			string_0 = "D· TÈu",
			uint_0 = new uint[1, 2] { { 51006u, 105324u } }
		};
		ref NamedWaypoint reference392 = ref array3[6];
		reference392 = new NamedWaypoint
		{
			string_0 = "LÔ Quan",
			uint_0 = new uint[1, 2] { { 49323u, 103880u } }
		};
		ref NamedWaypoint reference393 = ref array3[7];
		reference393 = new NamedWaypoint
		{
			string_0 = "ThÇn bÝ Th\u00ad¬ng Nh©n",
			uint_0 = new uint[1, 2] { { 49791u, 101861u } }
		};
		ref NamedWaypoint reference394 = ref array3[8];
		reference394 = new NamedWaypoint
		{
			string_0 = "Vâ L©m truyÒn nh©n",
			uint_0 = new uint[1, 2] { { 51481u, 104206u } }
		};
		ref NamedWaypoint reference395 = ref array3[9];
		reference395 = new NamedWaypoint
		{
			string_0 = "Chñ tiÖm t¹p hãa",
			uint_0 = new uint[1, 2] { { 52144u, 104333u } }
		};
		ref NamedWaypoint reference396 = ref array3[10];
		reference396 = new NamedWaypoint
		{
			string_0 = "¤ng chñ d\u00adîc ®iÕm",
			uint_0 = new uint[1, 2] { { 51590u, 103816u } }
		};
		ref NamedWaypoint reference397 = ref array3[11];
		reference397 = new NamedWaypoint
		{
			string_0 = "HIEUTHUOC",
			uint_0 = new uint[1, 2] { { 51590u, 103816u } }
		};
		ref NamedWaypoint reference398 = ref array3[12];
		reference398 = new NamedWaypoint
		{
			string_0 = "B\u00b8n ngùa",
			uint_0 = new uint[1, 2] { { 50086u, 102232u } }
		};
		ref NamedWaypoint reference399 = ref array3[13];
		reference399 = new NamedWaypoint
		{
			string_0 = "NhiÕp ThÝ TrÇn",
			uint_0 = new uint[1, 2] { { 48350u, 102630u } }
		};
		ref NamedWaypoint reference400 = ref array3[14];
		reference400 = new NamedWaypoint
		{
			string_0 = "DÞch quan",
			uint_0 = new uint[1, 2] { { 50773u, 107826u } }
		};
		mapWaypointData16.namedWaypoint_0 = array3;
		reference385 = mapWaypointData16;
		ref MapWaypointData reference401 = ref array2[28];
		reference401 = new MapWaypointData
		{
			string_0 = "X\u00b8m Hèi §éng",
			int_0 = 901,
			namedWaypoint_0 = new NamedWaypoint[1]
			{
				new NamedWaypoint
				{
					string_0 = "Xa phu",
					uint_0 = new uint[1, 2] { { 52832u, 102112u } }
				}
			}
		};
		mapWaypointData_0 = array2;
	}

	public static int smethod_0(int int_1)
	{
		for (int i = 0; i < Class41.int_0.GetLength(0); i++)
		{
			if (int_1 == Class41.int_0[i, 1])
			{
				return Class41.int_0[i, 0];
			}
		}
		return 0;
	}

	public static bool smethod_1(int int_1)
	{
		return 586 <= int_1 && int_1 <= 604;
	}

	public static uint[] smethod_2(int int_1)
	{
		if (!smethod_1(int_1))
		{
			return null;
		}
		switch (int_1)
		{
		case 586:
			return new uint[2] { 54976u, 105728u };
		case 587:
		case 588:
			return new uint[2] { 54976u, 105888u };
		case 589:
			return new uint[2] { 55040u, 105888u };
		case 590:
			return new uint[2] { 54848u, 105792u };
		case 591:
			return new uint[2] { 54720u, 106144u };
		default:
			return new uint[2] { 54976u, 105728u };
		case 593:
			return new uint[2] { 54816u, 105696u };
		case 594:
			return new uint[2] { 54784u, 105632u };
		}
	}

	public static int smethod_3(int int_1)
	{
		for (int i = 0; i < int_0.Length; i++)
		{
			if (int_1 == int_0[i])
			{
				return i;
			}
		}
		return -1;
	}

	public static MapTeleportRoute smethod_4(int int_1, int int_2)
	{
		for (int i = 0; i < mapTeleportRoute_0.GetLength(0); i++)
		{
			if (int_1 == mapTeleportRoute_0[i].int_0 && int_2 == mapTeleportRoute_0[i].int_1)
			{
				return mapTeleportRoute_0[i];
			}
		}
		return new MapTeleportRoute
		{
			int_0 = 0,
			int_1 = 0
		};
	}

	public static MapTeleportRoute smethod_5(int int_1, int[] int_2 = null)
	{
		for (int i = 0; i < mapTeleportRoute_0.GetLength(0); i++)
		{
			if (int_1 != mapTeleportRoute_0[i].int_0)
			{
				continue;
			}
			bool flag = true;
			if (int_2 != null)
			{
				for (int j = 0; j < int_2.Length; j++)
				{
					if (int_2[j] == mapTeleportRoute_0[i].int_1)
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				return mapTeleportRoute_0[i];
			}
		}
		return new MapTeleportRoute
		{
			int_0 = 0,
			int_1 = 0
		};
	}

	public static MapTeleportRoute smethod_6(int int_1, bool bool_0)
	{
		for (int i = 0; i < mapTeleportRoute_0.GetLength(0); i++)
		{
			if ((!bool_0 && int_1 == mapTeleportRoute_0[i].int_0) || (bool_0 && int_1 == mapTeleportRoute_0[i].int_1))
			{
				return mapTeleportRoute_0[i];
			}
		}
		return new MapTeleportRoute
		{
			int_0 = 0,
			int_1 = 0
		};
	}

	public static void smethod_7(int[,] int_1, int int_2 = 0)
	{
		while (int_1 != null && int_1.GetLength(0) > int_2)
		{
			if (int_2 < 0)
			{
				int_2 = 0;
			}
			int num = int_1[int_2, 0];
			int num2 = -1;
			for (int i = 0; i < mapWaypointData_0.Length; i++)
			{
				if (mapWaypointData_0[i].int_0 == num)
				{
					num2 = i;
					break;
				}
			}
			if (num2 >= 0)
			{
				int num3 = int_1[int_2, 1];
				for (int j = 0; j < mapWaypointData_0.Length; j++)
				{
					if (mapWaypointData_0[j].int_0 == num3)
					{
						num3 = 0;
						break;
					}
				}
				if (num3 > 0)
				{
					Array.Resize(ref mapWaypointData_0, mapWaypointData_0.Length + 1);
					ref MapWaypointData reference = ref mapWaypointData_0[mapWaypointData_0.Length - 1];
					reference = mapWaypointData_0[num2];
					mapWaypointData_0[mapWaypointData_0.Length - 1].int_0 = num3;
					mapWaypointData_0[mapWaypointData_0.Length - 1].string_0 = null;
				}
			}
			int_2++;
		}
	}

	private static int[,] smethod_8(WarPvPCoordinateTable[] warPvPCoordinateTable_0, uint[] uint_1)
	{
		if (warPvPCoordinateTable_0 != null && uint_1 != null)
		{
			int length = warPvPCoordinateTable_0.GetLength(0);
			switch (length)
			{
			default:
			{
				int[,] array = new int[length, 2];
				for (int i = 0; i < warPvPCoordinateTable_0.GetLength(0); i++)
				{
					array[i, 0] = i;
					array[i, 1] = (int)Class61.smethod_21(warPvPCoordinateTable_0[i].uint_0, uint_1);
				}
				for (int j = 0; j < length; j++)
				{
					while (true)
					{
						int num = 0;
						while (num < length)
						{
							if (array[num, 1] <= array[j, 1])
							{
								num++;
								continue;
							}
							goto IL_00a3;
						}
						break;
						IL_00a3:
						int num2 = array[num, 0];
						int num3 = array[num, 1];
						array[num, 0] = array[j, 0];
						array[num, 1] = array[j, 1];
						array[j, 0] = num2;
						array[j, 1] = num3;
					}
				}
				return array;
			}
			case 1:
				return new int[1, 2] { 
				{
					0,
					(int)Class61.smethod_21(warPvPCoordinateTable_0[0].uint_0, uint_1)
				} };
			case 0:
				return null;
			}
		}
		return null;
	}

	private static uint[,] smethod_9(WarPvPCoordinateTable[] warPvPCoordinateTable_0, uint[] uint_1)
	{
		if (warPvPCoordinateTable_0 != null && uint_1 != null)
		{
			int num = -1;
			long num2 = 0L;
			for (int i = 0; i < warPvPCoordinateTable_0.GetLength(0); i++)
			{
				long num3 = Class61.smethod_21(warPvPCoordinateTable_0[i].uint_0, uint_1);
				if (num < 0 || num3 < num2)
				{
					num = i;
					num2 = num3;
				}
			}
			return warPvPCoordinateTable_0[num].uint_0;
		}
		return null;
	}

	public static uint[,] smethod_10(WarPvPCoordinateTable[] warPvPCoordinateTable_0, uint[] uint_1, uint[] uint_2, int int_1 = 60000)
	{
		int[,] array = smethod_8(warPvPCoordinateTable_0, uint_2);
		if (array == null)
		{
			return null;
		}
		if (array.GetLength(0) != 1)
		{
			int num = -1;
			long num2 = 0L;
			for (int i = 0; i < array.GetLength(0); i++)
			{
				if (num < 0)
				{
					num = array[i, 0];
					num2 = Class61.smethod_21(warPvPCoordinateTable_0[num].uint_0, uint_1);
				}
				else if (array[i, 1] <= int_1 && array[i, 1] > 0)
				{
					long num3 = Class61.smethod_21(warPvPCoordinateTable_0[array[i, 0]].uint_0, uint_1);
					if (num3 <= num2)
					{
						num = array[i, 0];
						num2 = num3;
					}
				}
			}
			return warPvPCoordinateTable_0[num].uint_0;
		}
		return warPvPCoordinateTable_0[0].uint_0;
	}

	public static uint[] smethod_11(uint[] uint_1, object object_0, string string_0, bool bool_0 = true)
	{
		int num = -1;
		string text = null;
		string text2 = null;
		int num2 = Class27.smethod_3(object_0);
		if (0 <= num2)
		{
			text = Class34.mapNavigationEntry_0[num2].string_0;
			text2 = Class34.mapNavigationEntry_0[num2].string_2;
			num = Class34.mapNavigationEntry_0[num2].int_0;
		}
		else
		{
			string[] array = typeof(string).ToString().Split('.');
			string value = array[array.Length - 1].ToUpper();
			string text3 = object_0.GetType().ToString().ToUpper();
			if (text3.IndexOf(value) <= 0)
			{
				num = Class10.smethod_11(object_0.ToString());
				text = Class36.smethod_1(num);
			}
			else
			{
				text = object_0.ToString();
			}
		}
		if (text != null && string_0 != null && uint_1 != null)
		{
			int num3 = smethod_0(num);
			if (num3 > 0)
			{
				num = num3;
			}
			for (int i = 0; i < mapWaypointData_0.Length; i++)
			{
				if ((num <= 0 || num != mapWaypointData_0[i].int_0) && !(text == mapWaypointData_0[i].string_0) && !(text2 == mapWaypointData_0[i].string_0) && (bool_0 || (0 > Class10.smethod_1(text, mapWaypointData_0[i].string_0) && 0 > Class10.smethod_1(mapWaypointData_0[i].string_0, text) && 0 > Class10.smethod_1(mapWaypointData_0[i].string_0, text2) && 0 > Class10.smethod_1(text2, mapWaypointData_0[i].string_0))))
				{
					continue;
				}
				NamedWaypoint[] namedWaypoint_ = mapWaypointData_0[i].namedWaypoint_0;
				for (int j = 0; j < namedWaypoint_.Length; j++)
				{
					string string_1 = namedWaypoint_[j].string_0;
					bool flag = string_1 == string_0;
					bool flag2 = 0 <= Class10.smethod_1(string_1, string_0);
					bool flag3 = 0 <= Class10.smethod_1(string_0, string_1);
					if (!flag && (bool_0 || (!flag2 && !flag3)))
					{
						continue;
					}
					uint[,] array2 = namedWaypoint_[j].uint_0;
					int num4 = -1;
					long num5 = 0L;
					long num6 = 0L;
					for (int k = 0; k < array2.GetLength(0); k++)
					{
						num6 = Class61.smethod_18(uint_1, new uint[2]
						{
							array2[k, 0],
							array2[k, 1]
						});
						if (num4 < 0 || num6 < num5)
						{
							num4 = k;
							num5 = num6;
						}
					}
					if (num4 < 0)
					{
						break;
					}
					return new uint[2]
					{
						array2[num4, 0],
						array2[num4, 1]
					};
				}
				break;
			}
			return null;
		}
		return null;
	}

	public static uint[] smethod_12(int int_1, string string_0, bool bool_0 = false)
	{
		for (int i = 0; i < mapWaypointData_0.Length; i++)
		{
			if (int_1 != mapWaypointData_0[i].int_0)
			{
				continue;
			}
			NamedWaypoint[] namedWaypoint_ = mapWaypointData_0[i].namedWaypoint_0;
			for (int j = 0; j < namedWaypoint_.Length; j++)
			{
				string string_1 = namedWaypoint_[j].string_0;
				bool flag = string_1 == string_0;
				bool flag2 = 0 <= Class10.smethod_1(string_1, string_0);
				bool flag3 = 0 <= Class10.smethod_1(string_0, string_1);
				if (flag || (!bool_0 && (flag2 || flag3)))
				{
					uint[,] array = namedWaypoint_[j].uint_0;
					return new uint[2]
					{
						array[0, 0],
						array[0, 1]
					};
				}
			}
			break;
		}
		return null;
	}
}
