using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using ns0;
using ns172;
using ns2;
using ns22;
using ns27;
using ns35;
using ns41;
using ns42;
using ns53;
using ns61;
using ns71;
using ns83;
using ns90;
using Tbtkeoxe.Tbtkeoxe;

namespace ns174;

public class GClass20
{
	private struct YS_Task_Header
	{
		public byte[] szVersion;

		public int[] nTaskNum;

		public string GetVersionString()
		{
			if (szVersion == null)
			{
				return "";
			}
			int num = Array.IndexOf(szVersion, (byte)0);
			if (num < 0)
			{
				num = szVersion.Length;
			}
			return Encoding.ASCII.GetString(szVersion, 0, num);
		}
	}

	private struct YS_Task01_Data
	{
		public int nMajorID;

		public int nMinorID;

		public int nItemGenre;

		public int nDetail;

		public int nParticular;

		public int nLevel;

		public int nSeries;

		public int nNpcID;

		public int nMapID;
	}

	private struct YS_Task02_Data
	{
		public int nMajorID;

		public int nMinorID;

		public int nItemGenre;

		public int nDetail;

		public int nParticular;

		public int nLevel;

		public int nSeries;

		public int nAttribute;

		public int nMinValue;

		public int nMaxValue;
	}

	private struct YS_Task03_Data
	{
		public int nMajorID;

		public int nMinorID;

		public int nAttribute;

		public int nMinValue;

		public int nMaxValue;
	}

	private struct YS_Task05_Data
	{
		public int nMajorID;

		public int nMinorID;

		public int nRqType;

		public int nRqValue;
	}

	private struct PlayerItem
	{
		public int nIdx;

		public int nPlace;

		public int nX;

		public int nY;

		public int nReserved;
	}

	private class DialogInfo
	{
		public bool IsVisible { get; set; }

		public int NumMessage { get; set; }

		public string InfoText { get; set; }

		public int InfoLen { get; set; }

		public string[] Messages { get; set; }
	}

	private class PrizeInfo
	{
		public bool IsVisible { get; set; }

		public PrizeItem[] Prizes { get; set; } = new PrizeItem[3];
	}

	private class PrizeItem
	{
		public string Icon { get; set; }

		public string Text { get; set; }

		public uint ItemId { get; set; }
	}

	private class YeSouBoxInfo
	{
		public bool IsVisible { get; set; }

		public bool HasItem { get; set; }
	}

	private class ShopInfo
	{
		public bool IsVisible { get; set; }

		public int ObjCount { get; set; }

		public ShopItem[] Items { get; set; }
	}

	private class ShopItem
	{
		public uint ItemId { get; set; }

		public string ItemName { get; set; }

		public int Price { get; set; }

		public int Genre { get; set; }

		public int Detail { get; set; }

		public int Particular { get; set; }

		public int Level { get; set; }

		public int Series { get; set; }
	}

	private GameLoginSession gameLoginSession_0;

	private CharacterAccountConfig characterAccountConfig_0;

	private GClass18 gclass18_0;

	private int int_0 = 0;

	private bool bool_0 = false;

	private PlayerItem playerItem_0;

	private PlayerItem playerItem_1;

	private bool[] bool_1 = new bool[1000];

	private DateTime dateTime_0;

	private int int_1 = 0;

	private int int_2 = 0;

	private int int_3 = 0;

	private string string_0 = "";

	private bool bool_2 = false;

	private YS_Task_Header ys_Task_Header_0;

	private YS_Task01_Data[] ys_Task01_Data_0;

	private YS_Task02_Data[] ys_Task02_Data_0;

	private YS_Task03_Data[] ys_Task03_Data_0;

	private YS_Task05_Data[] ys_Task05_Data_0;

	private YS_Task05_Data[] ys_Task05_Data_1;

	public GClass18 GClass18_0
	{
		get
		{
			return gclass18_0;
		}
		set
		{
			gclass18_0 = value;
		}
	}

	public bool Boolean_0 => gclass18_0 != null && gclass18_0.bool_0;

	public GClass20()
	{
		gclass18_0 = new GClass18();
	}

	public GClass20(GameLoginSession gameLoginSession_1, GClass18 gclass18_1)
	{
		gameLoginSession_0 = gameLoginSession_1;
		gclass18_0 = gclass18_1;
	}

	public void method_0(GClass18 gclass18_1, CharacterAccountConfig characterAccountConfig_1)
	{
		gclass18_0 = gclass18_1;
		characterAccountConfig_0 = characterAccountConfig_1;
	}

	public void method_1(CharacterAccountConfig characterAccountConfig_1)
	{
		characterAccountConfig_0 = characterAccountConfig_1;
	}

	public void method_2(bool bool_3)
	{
		if (gclass18_0 == null)
		{
			gclass18_0 = new GClass18();
		}
		gclass18_0.bool_0 = bool_3;
		string string_;
		if (bool_3)
		{
			string_ = "<color=yellow>Tự làm Nhiệm vụ Dã tẩu : <color=green>Đang Bật";
			if (!method_60())
			{
				string_ = "Lỗi đọc file Dữ liệu, xin hãy tải lại phần mềm!";
				method_61(string_);
				gclass18_0.bool_0 = false;
				return;
			}
			method_3();
		}
		else
		{
			string_ = "<color=yellow>Tự làm Nhiệm vụ Dã tẩu : <color=red>Tắt";
			gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.None;
		}
		method_61(string_);
	}

	private void method_3()
	{
		try
		{
			CharacterAccountConfig characterAccountConfig = method_39();
			if (characterAccountConfig.int_140 == 0)
			{
				method_61("<color=red>[TBTkeoxe] :Không thể lấy thông tin account!");
				return;
			}
			int num = method_40();
			if (num == 0)
			{
				method_61("<color=red>[TBTkeoxe] :Không thể đọc map ID hiện tại!");
				return;
			}
			int int_ = 0;
			byte[] array = new byte[4];
			uint[] array2 = new uint[2];
			Class22.ReadProcessMemory(characterAccountConfig.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref int_);
			if (int_ == 4)
			{
				uint num2 = BitConverter.ToUInt32(array, 0);
				Class22.ReadProcessMemory(characterAccountConfig.int_140, num2 + Class53.memorySignatureScanConfig_13.uint_0, array, 4, ref int_);
				uint num3 = BitConverter.ToUInt32(array, 0);
				Class22.ReadProcessMemory(characterAccountConfig.int_140, Class53.memorySignatureScanConfig_14.uint_0, array, 4, ref int_);
				if (int_ == 4)
				{
					uint num4 = BitConverter.ToUInt32(array, 0);
					uint num5 = num4 + num3 * Class53.memorySignatureScanConfig_15.uint_0;
					array2[0] = Class22.smethod_30(num5 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig.int_140);
					array2[1] = Class22.smethod_30(num5 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig.int_140);
					string text = Class0.smethod_2("Dã Tẩu");
					uint[] array3 = Class42.smethod_11(array2, num, text, bool_0: false);
					if (array3 == null || array3[0] == 0 || array3[1] == 0)
					{
						array3 = Class42.smethod_11(array2, num, "Dã Tẩu", bool_0: false);
					}
					if (array3 == null || array3[0] == 0 || array3[1] == 0)
					{
						uint[] uint_ = null;
						int num6 = Class2.smethod_15(characterAccountConfig, "Dã Tẩu", ref uint_, 3, bool_0: false);
						if (num6 > 0 && uint_ != null)
						{
							array3 = uint_;
						}
						else
						{
							num6 = Class2.smethod_15(characterAccountConfig, text, ref uint_, 3, bool_0: false);
							if (num6 <= 0 || uint_ == null)
							{
								method_61($"<color=yellow>[TBTkeoxe] :Không tìm thấy NPC Dã Tẩu ở map {num}!");
								return;
							}
							array3 = uint_;
						}
					}
					long num7 = Class61.smethod_18(array2, array3);
					if (num7 >= 11250L)
					{
						uint[] array4 = new uint[2]
						{
							array2[0],
							array2[1]
						};
						int num8 = 0;
						int num9 = 0;
						bool flag = false;
						for (num9 = 0; num9 < 15; num9++)
						{
							Class22.ReadProcessMemory(characterAccountConfig.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref int_);
							if (int_ != 4)
							{
								continue;
							}
							uint num10 = BitConverter.ToUInt32(array, 0);
							Class22.ReadProcessMemory(characterAccountConfig.int_140, num10 + Class53.memorySignatureScanConfig_13.uint_0, array, 4, ref int_);
							uint num11 = BitConverter.ToUInt32(array, 0);
							Class22.ReadProcessMemory(characterAccountConfig.int_140, Class53.memorySignatureScanConfig_14.uint_0, array, 4, ref int_);
							if (int_ != 4)
							{
								continue;
							}
							uint num12 = BitConverter.ToUInt32(array, 0);
							uint num13 = num12 + num11 * Class53.memorySignatureScanConfig_15.uint_0;
							uint[] array5 = new uint[2]
							{
								Class22.smethod_30(num13 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig.int_140),
								Class22.smethod_30(num13 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig.int_140)
							};
							num7 = Class61.smethod_18(array5, array3);
							if (num7 < 11250L)
							{
								break;
							}
							long num14 = Class61.smethod_18(array5, array4);
							if (num14 < 1000L && num9 > 2)
							{
								num8++;
								if (num8 >= 3 && !flag)
								{
									method_61("<color=yellow>[TBTkeoxe] :Bị kẹt lâu, đang sử dụng thần hành phù để teleport đến thành thị...");
									if (method_45())
									{
										Thread.Sleep(1000);
										int num15 = method_40();
										if (num15 != num && num15 > 0)
										{
											num = num15;
											flag = true;
											Class22.ReadProcessMemory(characterAccountConfig.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref int_);
											if (int_ == 4)
											{
												uint num16 = BitConverter.ToUInt32(array, 0);
												Class22.ReadProcessMemory(characterAccountConfig.int_140, num16 + Class53.memorySignatureScanConfig_13.uint_0, array, 4, ref int_);
												uint num17 = BitConverter.ToUInt32(array, 0);
												Class22.ReadProcessMemory(characterAccountConfig.int_140, Class53.memorySignatureScanConfig_14.uint_0, array, 4, ref int_);
												if (int_ == 4)
												{
													uint num18 = BitConverter.ToUInt32(array, 0);
													uint num19 = num18 + num17 * Class53.memorySignatureScanConfig_15.uint_0;
													uint[] array6 = new uint[2]
													{
														Class22.smethod_30(num19 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig.int_140),
														Class22.smethod_30(num19 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig.int_140)
													};
													array3 = Class42.smethod_11(array6, num15, text, bool_0: false);
													if (array3 == null || array3[0] == 0 || array3[1] == 0)
													{
														array3 = Class42.smethod_11(array6, num15, "Dã Tẩu", bool_0: false);
													}
													if (array3 == null || array3[0] == 0 || array3[1] == 0)
													{
														uint[] uint_2 = null;
														int num20 = Class2.smethod_15(characterAccountConfig, "Dã Tẩu", ref uint_2, 3, bool_0: false);
														if (num20 > 0 && uint_2 != null)
														{
															array3 = uint_2;
														}
													}
													if (array3 != null && array3[0] != 0 && array3[1] != 0)
													{
														num8 = 0;
														array4[0] = array6[0];
														array4[1] = array6[1];
														method_61($"<color=yellow>[TBTkeoxe] :Đang chạy đến NPC Dã Tẩu ở map {num15}...");
														Class71.smethod_61(characterAccountConfig, array3);
														Thread.Sleep(400);
														continue;
													}
												}
											}
										}
									}
									else
									{
										Class61.smethod_12(characterAccountConfig);
										Thread.Sleep(200);
										num8 = 0;
									}
								}
							}
							else
							{
								num8 = 0;
							}
							array4[0] = array5[0];
							array4[1] = array5[1];
							Class71.smethod_61(characterAccountConfig, array3);
							Thread.Sleep(400);
						}
						Class22.ReadProcessMemory(characterAccountConfig.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref int_);
						if (int_ == 4)
						{
							uint num21 = BitConverter.ToUInt32(array, 0);
							Class22.ReadProcessMemory(characterAccountConfig.int_140, num21 + Class53.memorySignatureScanConfig_13.uint_0, array, 4, ref int_);
							uint num22 = BitConverter.ToUInt32(array, 0);
							Class22.ReadProcessMemory(characterAccountConfig.int_140, Class53.memorySignatureScanConfig_14.uint_0, array, 4, ref int_);
							if (int_ == 4)
							{
								uint num23 = BitConverter.ToUInt32(array, 0);
								uint num24 = num23 + num22 * Class53.memorySignatureScanConfig_15.uint_0;
								uint[] array7 = new uint[2]
								{
									Class22.smethod_30(num24 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_58.uint_0, characterAccountConfig.int_140),
									Class22.smethod_30(num24 + Class53.memorySignatureScanConfig_57.uint_0 + Class53.memorySignatureScanConfig_59.uint_0, characterAccountConfig.int_140)
								};
								num7 = Class61.smethod_18(array7, array3);
								if (num7 >= 11250L)
								{
									uint[,] array8 = Class41.smethod_1(num, array7, array3);
									if (array8 != null && array8.GetLength(0) > 0)
									{
										Class61.smethod_22(characterAccountConfig, array8, array7, array3, num, bool_0: false, 16000);
										Thread.Sleep(500);
									}
									return;
								}
							}
						}
					}
					method_61("<color=green>[TBTkeoxe] :Đã di chuyển đến NPC Dã Tẩu");
					method_58(array3);
				}
				else
				{
					method_61("<color=red>[TBTkeoxe] :Không thể đọc vị trí hiện tại!");
				}
			}
			else
			{
				method_61("<color=red>[TBTkeoxe] :Không thể đọc vị trí hiện tại!");
			}
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi di chuyển đến NPC: " + ex.Message);
		}
	}

	public void method_4()
	{
		if (gclass18_0.yesouTaskDoing_0 == YesouTaskDoing.Suspending)
		{
			int_0 = 0;
			return;
		}
		gclass18_0.int_3 = method_27(1028);
		switch (gclass18_0.int_3)
		{
		default:
			method_5();
			break;
		case 1:
			if (gclass18_0.yesouTaskDoing_0 == YesouTaskDoing.None)
			{
				method_5();
			}
			else if (gclass18_0.yesouTaskDoing_0 == YesouTaskDoing.Doing)
			{
				method_6();
			}
			else if (gclass18_0.yesouTaskDoing_0 == YesouTaskDoing.Return)
			{
				method_7();
			}
			else if (gclass18_0.yesouTaskDoing_0 == YesouTaskDoing.Cancel)
			{
				method_8();
			}
			break;
		case 2:
			method_9();
			break;
		case 3:
			if (gclass18_0.yesouTaskDoing_0 != YesouTaskDoing.None || !method_24())
			{
				method_5();
			}
			break;
		}
	}

	public void method_5()
	{
		if (gclass18_0.bool_4)
		{
			int num = method_40();
			int num2 = method_49(num);
			if (num2 != num && method_41(num2))
			{
				return;
			}
		}
		method_3();
		DialogInfo dialogInfo = method_31();
		if (dialogInfo.IsVisible)
		{
			if (dialogInfo.NumMessage == 2)
			{
				if (dialogInfo.Messages == null || dialogInfo.Messages.Length == 0)
				{
					return;
				}
				string text = dialogInfo.Messages[0] ?? "";
				string text2 = Class0.smethod_2(text);
				string[] array = new string[4] { "mau cho ta biết nhiệm vụ", "mau cho ta biết nhiÖm vô", "mau cho ta biÕt nhiÖm vô", "mau cho ta biết nhiệm vô" };
				bool flag = false;
				string[] array2 = array;
				foreach (string value in array2)
				{
					string value2 = Class0.smethod_2(value);
					if (text.IndexOf(value, StringComparison.Ordinal) >= 0 || text2.IndexOf(value2, StringComparison.Ordinal) >= 0 || text.IndexOf(value2, StringComparison.Ordinal) >= 0 || text2.IndexOf(value, StringComparison.Ordinal) >= 0)
					{
						flag = true;
						break;
					}
				}
				if (!flag && (text.IndexOf("mau cho ta biết", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("mau cho ta biết", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("mau cho ta biÕt", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("mau cho ta biÕt", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					flag = true;
				}
				if (flag)
				{
					method_61("<color=yellow>[TBTkeoxe] :Tìm thấy 'mau cho ta biết nhiệm vụ' trong MsgSel2, đang click vào dòng đầu tiên...");
					DialogInfo dialogInfo2 = method_30();
					if (dialogInfo2.IsVisible)
					{
						method_20(dialogInfo2);
					}
					CharacterAccountConfig characterAccountConfig = method_39();
					if (characterAccountConfig.int_140 != 0)
					{
						Thread.Sleep(100);
						if (Class71.smethod_59(characterAccountConfig, 0, 1))
						{
							method_61("<color=green>[TBTkeoxe] :Đã click thành công với DialogType 1!");
							Thread.Sleep(200);
						}
						else if (Class90.smethod_5(characterAccountConfig, 0))
						{
							method_61("<color=green>[TBTkeoxe] :Đã click thành công với NpcDialogMenuManager!");
							Thread.Sleep(200);
						}
						else
						{
							method_61("<color=red>[TBTkeoxe] :Không thể click vào dòng đầu tiên với tất cả các cách!");
						}
					}
				}
				else
				{
					method_61("<color=white>[TBTkeoxe] :Dialog message không chứa 'mau cho ta biết nhiệm vụ'");
				}
				return;
			}
			if (dialogInfo.NumMessage == 3 || dialogInfo.NumMessage == 4 || dialogInfo.NumMessage == 5 || dialogInfo.NumMessage == 6)
			{
				string_0 = dialogInfo.InfoText;
				method_21();
				Thread.Sleep(100);
				int num3 = gclass18_0.int_0;
				if (num3 < 0)
				{
					num3 = 0;
				}
				if (num3 >= dialogInfo.NumMessage)
				{
					num3 = 0;
				}
				string string_ = $"<color=yellow>[TBTtrain] Nhận NV (MsgSel2): m_nAcceptQuestIndex={gclass18_0.int_0}, số lựa chọn={dialogInfo.NumMessage}, sẽ click dòng {num3}";
				method_59(string_);
				method_61(string_);
				gclass18_0.yesouTaskDoing_0 = method_10();
				if (gclass18_0.yesouTaskDoing_0 != YesouTaskDoing.Return && gclass18_0.yesouTaskDoing_0 != YesouTaskDoing.Cancel)
				{
					string string_2 = $"<color=green>[TBTtrain] Đã nhận nhiệm vụ dòng {num3}";
					method_59(string_2);
					method_61(string_2);
					method_33(num3, bool_3: true);
					gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.None;
				}
				else
				{
					string text3 = ((gclass18_0.yesouTaskDoing_0 == YesouTaskDoing.Return) ? "ys_return" : "ys_cancel");
					string string_3 = "<color=red>[TBTtrain] Nhận NV (MsgSel2): Không click menu vì GetRequiredCondition() trả về " + text3;
					method_59(string_3);
					method_61(string_3);
				}
				return;
			}
		}
		DialogInfo dialogInfo3 = method_30();
		if (!dialogInfo3.IsVisible || (dialogInfo3.NumMessage != 1 && dialogInfo3.NumMessage != 2 && dialogInfo3.NumMessage != 3 && dialogInfo3.NumMessage != 4 && dialogInfo3.NumMessage != 5))
		{
			return;
		}
		if (dialogInfo3.NumMessage == 1)
		{
			if (dialogInfo3.InfoText.Contains("Hôm nay ngươi đã làm đủ 40 nhiệm vụ"))
			{
				int_1 = 0;
				gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Suspending;
			}
			method_33(0);
		}
		else if (dialogInfo3.NumMessage == 2)
		{
			if (dialogInfo3.Messages == null || dialogInfo3.Messages.Length == 0)
			{
				return;
			}
			string text4 = dialogInfo3.Messages[0] ?? "";
			string text5 = Class0.smethod_2(text4);
			string[] array3 = new string[4] { "mau cho ta biết nhiệm vụ", "mau cho ta biết nhiÖm vô", "mau cho ta biÕt nhiÖm vô", "mau cho ta biết nhiệm vô" };
			bool flag2 = false;
			string[] array4 = array3;
			foreach (string value3 in array4)
			{
				string value4 = Class0.smethod_2(value3);
				if (text4.IndexOf(value3, StringComparison.Ordinal) >= 0 || text5.IndexOf(value4, StringComparison.Ordinal) >= 0 || text4.IndexOf(value4, StringComparison.Ordinal) >= 0 || text5.IndexOf(value3, StringComparison.Ordinal) >= 0)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2 && (text4.IndexOf("mau cho ta biết", StringComparison.OrdinalIgnoreCase) >= 0 || text5.IndexOf("mau cho ta biết", StringComparison.OrdinalIgnoreCase) >= 0 || text4.IndexOf("mau cho ta biÕt", StringComparison.OrdinalIgnoreCase) >= 0 || text5.IndexOf("mau cho ta biÕt", StringComparison.OrdinalIgnoreCase) >= 0))
			{
				flag2 = true;
			}
			if (flag2)
			{
				method_61("<color=yellow>[TBTkeoxe] :Tìm thấy 'mau cho ta biết nhiệm vụ', đang click vào dòng đầu tiên...");
				method_20(dialogInfo3);
				CharacterAccountConfig characterAccountConfig2 = method_39();
				if (characterAccountConfig2.int_140 != 0)
				{
					Thread.Sleep(100);
					if (Class71.smethod_59(characterAccountConfig2, 0, 0))
					{
						method_61("<color=green>[TBTkeoxe] :Đã click thành công với DialogType 0!");
						Thread.Sleep(100);
					}
					else if (Class90.smethod_5(characterAccountConfig2, 0))
					{
						method_61("<color=green>[TBTkeoxe] :Đã click thành công với NpcDialogMenuManager!");
						Thread.Sleep(100);
					}
					else if (Class71.smethod_59(characterAccountConfig2, 0, 1))
					{
						method_61("<color=green>[TBTkeoxe] :Đã click thành công với DialogType 1!");
						Thread.Sleep(100);
					}
					else
					{
						method_61("<color=red>[TBTkeoxe] :Không thể click vào dòng đầu tiên với tất cả các cách!");
					}
				}
			}
			else
			{
				method_61("<color=white>[TBTkeoxe] :Dialog message không chứa 'mau cho ta biết nhiệm vụ'");
			}
		}
		else
		{
			if (dialogInfo3.NumMessage < 3 || dialogInfo3.NumMessage > 5)
			{
				return;
			}
			string_0 = dialogInfo3.InfoText;
			method_21();
			gclass18_0.yesouTaskDoing_0 = method_10();
			if (gclass18_0.yesouTaskDoing_0 != YesouTaskDoing.Return && gclass18_0.yesouTaskDoing_0 != YesouTaskDoing.Cancel)
			{
				int num4 = gclass18_0.int_0;
				if (num4 < 0)
				{
					num4 = 0;
				}
				if (num4 >= dialogInfo3.NumMessage)
				{
					num4 = 0;
				}
				method_33(num4);
			}
		}
	}

	public void method_6()
	{
		gclass18_0.int_2 = method_27(1021);
		bool flag = false;
		switch (gclass18_0.int_2)
		{
		case 1:
		case 2:
		case 3:
			if (gclass18_0.questAction_0 == QuestAction.UseItem)
			{
				flag = true;
			}
			break;
		case 4:
			if (gclass18_0.questAction_1 == QuestAction.UseItem)
			{
				flag = true;
			}
			break;
		case 5:
			if (gclass18_0.yesouRequiredType_0 == YesouRequiredType.Unknown)
			{
				_ = method_27(1030) - 2;
			}
			switch (gclass18_0.yesouRequiredType_0)
			{
			case YesouRequiredType.JingYan:
				if (gclass18_0.questAction_2 == QuestAction.UseItem)
				{
					flag = true;
				}
				break;
			case YesouRequiredType.MingWang:
				if (gclass18_0.questAction_3 == QuestAction.UseItem)
				{
					flag = true;
				}
				break;
			case YesouRequiredType.FuYuan:
				if (gclass18_0.questAction_4 == QuestAction.UseItem)
				{
					flag = true;
				}
				break;
			case YesouRequiredType.PK:
				if (gclass18_0.questAction_5 == QuestAction.UseItem)
				{
					flag = true;
				}
				break;
			case YesouRequiredType.SongJin:
				if (gclass18_0.questAction_6 == QuestAction.UseItem)
				{
					flag = true;
				}
				break;
			}
			break;
		}
		if (flag)
		{
			string text = null;
			string text2 = null;
			if (method_28("Sơ Đề giang hồ") > 0)
			{
				text = "Sơ Đề giang hồ";
				text2 = "Sơ Đề giang hồ";
			}
			else if (method_28("Phiếu Hoàn Thành Dã Tẩu") > 0)
			{
				text = "Phiếu Hoàn Thành Dã Tẩu";
				text2 = "Phiếu Hoàn Thành Dã Tẩu";
			}
			if (text != null)
			{
				method_59("Đã dùng " + text2 + " trong rương để hoàn thành nhiệm vụ!!");
				method_61("<color=green>[TBTtrain] Đã dùng " + text2 + " trong rương để hoàn thành nhiệm vụ!!");
				if (method_29(text))
				{
					gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Return;
					return;
				}
				method_61("<color=red>[TBTtrain] Lỗi không có " + text2 + " (có thể đang trong hành trang)");
				method_59("Lỗi không có " + text2 + " (có thể đang trong hành trang)");
			}
			else
			{
				method_61($"<color=red>[TBTtrain] Không có Sơ Đề Giang Hồ hoặc Phiếu hoàn thành dã tẩu, sẽ làm nhiệm vụ thủ công (QuestID={gclass18_0.int_2})");
				method_59($"Không có Sơ Đề Giang Hồ hoặc Phiếu hoàn thành dã tẩu, sẽ làm nhiệm vụ thủ công (QuestID={gclass18_0.int_2})");
			}
		}
		switch (gclass18_0.int_2)
		{
		case 1:
			method_11();
			break;
		case 2:
		case 3:
			method_12();
			break;
		case 4:
			method_13();
			break;
		case 5:
			method_14();
			break;
		case 6:
			method_15();
			break;
		}
	}

	public void method_7()
	{
		if (gclass18_0.bool_4)
		{
			int num = method_40();
			int num2 = method_49(num);
			if (num2 != num && method_41(num2))
			{
				return;
			}
		}
		method_3();
		method_22();
		if (int_0 != 0)
		{
			return;
		}
		DialogInfo dialogInfo = method_31();
		if (dialogInfo.IsVisible && (dialogInfo.NumMessage == 3 || dialogInfo.NumMessage == 4 || dialogInfo.NumMessage == 5 || dialogInfo.NumMessage == 6))
		{
			int num3 = gclass18_0.int_1;
			if (num3 < 0)
			{
				num3 = 0;
			}
			if (num3 >= dialogInfo.NumMessage)
			{
				num3 = 0;
			}
			method_33(num3, bool_3: true);
			return;
		}
		DialogInfo dialogInfo2 = method_30();
		if (dialogInfo2.IsVisible)
		{
			if (dialogInfo2.NumMessage == 1)
			{
				if (dialogInfo2.InfoText.Contains("Những việc bạn làm chưa đạt đúng yêu cầu"))
				{
					gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Suspending;
					method_61("<color=yellow>Vật phẩm nhiệm vụ không đúng!");
					method_59("Vật phẩm nhiệm vụ không đúng => Tạm ngưng!");
				}
				method_33(0);
				return;
			}
			if (dialogInfo2.NumMessage == 3 || dialogInfo2.NumMessage == 4 || dialogInfo2.NumMessage == 5)
			{
				int num4 = gclass18_0.int_1;
				if (num4 < 0)
				{
					num4 = 0;
				}
				if (num4 >= dialogInfo2.NumMessage)
				{
					num4 = 0;
				}
				method_33(num4);
				return;
			}
		}
		YeSouBoxInfo yeSouBoxInfo = method_36();
		if (yeSouBoxInfo.IsVisible)
		{
			PlayerItem playerItem_;
			if (yeSouBoxInfo.HasItem)
			{
				method_37();
			}
			else if (!method_23(out playerItem_))
			{
				method_37();
				gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Suspending;
				method_61("<color=yellow>Không thấy vật phẩm nhiệm vụ!");
				method_59("Không thấy vật phẩm nhiệm vụ => Tạm ngưng!");
			}
		}
	}

	public void method_8()
	{
		if (gclass18_0.bool_4)
		{
			int num = method_40();
			int num2 = method_49(num);
			if (num2 != num && method_41(num2))
			{
				return;
			}
		}
		DialogInfo dialogInfo = method_31();
		if (dialogInfo.IsVisible && dialogInfo.NumMessage == 6)
		{
			if (dialogInfo.Messages.Length > 2 && dialogInfo.Messages[2].Contains("Nhiệm vụ lần này khó quá"))
			{
				if (method_28("Sơ Đề giang hồ") > 0)
				{
					method_61("<color=yellow>Hoàn thành nhiệm vụ bằng Sơ Đề Giang Hồ.");
					method_59("Hoàn thành nhiệm vụ bằng Sơ Đề Giang Hồ.\n");
					method_33(3, bool_3: true);
					gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Return;
				}
				else
				{
					method_33(2, bool_3: true);
				}
			}
			return;
		}
		DialogInfo dialogInfo2 = method_30();
		if (!dialogInfo2.IsVisible)
		{
			return;
		}
		if (dialogInfo2.NumMessage == 2 && dialogInfo2.Messages.Length != 0 && dialogInfo2.Messages[0].Contains("Đúng, ta không muốn làm nhiệm vụ"))
		{
			int num3 = method_27(1046);
			method_59($"Hủy nhiệm vụ bằng cơ hội hiện có, số cơ hội còn lại là {num3 - 1}.\n");
			method_33(0);
			if (int_1 > 0)
			{
				int_1--;
			}
			gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.None;
		}
		else if (dialogInfo2.NumMessage == 3 && dialogInfo2.Messages.Length > 1 && dialogInfo2.Messages[1].Contains("100 mảnh sơn Hà Xã Tắc"))
		{
			int num4 = method_27(1027);
			if (num4 >= 100)
			{
				method_59($"Hủy nhiệm vụ bằng 100 mảnh SHXT, số mảnh SHXT còn lại là {num4 - 100}.\n");
				method_33(1);
				if (int_1 > 0)
				{
					int_1--;
				}
				gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.None;
			}
			else
			{
				method_33(2);
				gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Suspending;
			}
		}
		else if (dialogInfo2.NumMessage == 4 && dialogInfo2.Messages.Length > 2 && dialogInfo2.Messages[2].Contains("Nhiệm vụ lần này khó quá"))
		{
			method_33(2);
		}
	}

	public void method_9()
	{
		if (gclass18_0.bool_4)
		{
			int num = method_40();
			int num2 = method_49(num);
			if (num2 != num && method_41(num2))
			{
				return;
			}
		}
		PrizeInfo prizeInfo = method_34();
		if (!prizeInfo.IsVisible)
		{
			return;
		}
		string[] array = new string[3];
		long[] array2 = new long[3];
		for (int i = 0; i < 3; i++)
		{
			if (prizeInfo.Prizes[i] != null)
			{
				array[i] = prizeInfo.Prizes[i].Text ?? "";
			}
		}
		for (int j = 0; j < 3; j++)
		{
		}
		long num3 = 0L;
		int num4 = 0;
		for (int k = 0; k < 3; k++)
		{
			if (array2[k] > num3)
			{
				num4 = k;
				num3 = array2[k];
			}
		}
		method_61($"<color=yellow>Phần thưởng: {array[0]} = {array2[0]}, {array[1]} = {array2[1]}, {array[2]} = {array2[2]}. Chọn: {array[num4]}");
		method_59($"Phần thưởng: {array[0]} = {array2[0]}, {array[1]} = {array2[1]}, {array[2]} = {array2[2]}. Chọn: {array[num4]}.");
		if (method_35(num4))
		{
			gclass18_0.int_5 = 0;
			gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.None;
		}
	}

	public YesouTaskDoing method_10()
	{
		gclass18_0.int_6 = -1;
		gclass18_0.int_7 = -1;
		gclass18_0.int_8 = -1;
		gclass18_0.int_9 = -1;
		gclass18_0.int_10 = -1;
		gclass18_0.int_11 = -1;
		gclass18_0.int_12 = 0;
		gclass18_0.int_13 = 0;
		gclass18_0.int_14 = 1;
		gclass18_0.int_15 = 0;
		gclass18_0.int_16 = 0;
		gclass18_0.yesouRequiredType_0 = YesouRequiredType.Unknown;
		gclass18_0.int_17 = 0;
		gclass18_0.int_5 = 0;
		if (method_39().int_140 != 0)
		{
			int_3 = method_40();
		}
		else
		{
			int_3 = 0;
		}
		gclass18_0.int_4 = method_27(1020);
		gclass18_0.int_2 = method_27(1021);
		int num = method_27(1030);
		int num2 = num - 2;
		if (gclass18_0.int_2 == -1 || gclass18_0.int_2 == 0)
		{
			string text = method_32();
			if (string.IsNullOrEmpty(text))
			{
				text = string_0 ?? "";
				if (string.IsNullOrEmpty(text))
				{
					DialogInfo dialogInfo = method_31();
					if (dialogInfo.IsVisible && !string.IsNullOrEmpty(dialogInfo.InfoText))
					{
						text = dialogInfo.InfoText;
					}
					else
					{
						DialogInfo dialogInfo2 = method_30();
						if (dialogInfo2.IsVisible && !string.IsNullOrEmpty(dialogInfo2.InfoText))
						{
							text = dialogInfo2.InfoText;
						}
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				return YesouTaskDoing.Doing;
			}
			string text2 = Regex.Replace(text, "<[^>]+>", "");
			string text3 = Class0.smethod_1(text2, 1);
			string text4 = text3.ToLower();
			string text5 = text2.ToLower();
			if (!text4.Contains("địa đồ chí") && !text4.Contains("mật chí") && !text4.Contains("tử chí") && !text4.Contains("đồ chí") && !text5.Contains("địa đồ chí") && !text5.Contains("mật chí") && !text5.Contains("tử chí") && !text5.Contains("đồ chí"))
			{
				if ((!text4.Contains("mua") && !text5.Contains("mua")) || (!text4.Contains("đồ") && !text5.Contains("đồ") && !text4.Contains("vật phẩm") && !text5.Contains("vật phẩm")))
				{
					if ((text4.Contains("tìm") || text5.Contains("tìm")) && (text4.Contains("đồ") || text5.Contains("đồ")) && !text4.Contains("trả") && !text5.Contains("trả"))
					{
						gclass18_0.int_2 = 2;
						method_59("Parse QuestID từ quest text: QuestID=2 (Tìm đồ không trả)");
						method_61("<color=green>[TBTtrain] Parse QuestID từ quest text: QuestID=2 (Tìm đồ không trả)");
					}
					else if ((!text4.Contains("tìm") && !text5.Contains("tìm")) || (!text4.Contains("đồ") && !text5.Contains("đồ")) || (!text4.Contains("trả") && !text5.Contains("trả")))
					{
						if (!text4.Contains("kinh nghiệm") && !text5.Contains("kinh nghiệm") && !text4.Contains("danh vọng") && !text5.Contains("danh vọng") && !text4.Contains("phúc duyên") && !text5.Contains("phúc duyên") && !text4.Contains("trị pk") && !text5.Contains("trị pk") && !text4.Contains("tống kim") && !text5.Contains("tống kim") && (!text4.Contains("tăng") || (!text4.Contains("ngoại công") && !text5.Contains("ngoại công") && !text4.Contains("nội công") && !text5.Contains("nội công"))) && (!text5.Contains("tăng") || (!text4.Contains("ngoại công") && !text5.Contains("ngoại công") && !text4.Contains("nội công") && !text5.Contains("nội công"))))
						{
							if (!text4.Contains("shxt") && !text5.Contains("shxt") && !text4.Contains("sơn hà xã tắc") && !text5.Contains("sơn hà xã tắc"))
							{
								return YesouTaskDoing.Doing;
							}
							gclass18_0.int_2 = 6;
							method_59("Parse QuestID từ quest text: QuestID=6 (Thu thập SHXT)");
							method_61("<color=green>[TBTtrain] Parse QuestID từ quest text: QuestID=6 (Thu thập SHXT)");
						}
						else
						{
							gclass18_0.int_2 = 5;
							method_59("Parse QuestID từ quest text: QuestID=5 (Tăng giá trị)");
							method_61("<color=green>[TBTtrain] Parse QuestID từ quest text: QuestID=5 (Tăng giá trị)");
						}
					}
					else
					{
						gclass18_0.int_2 = 3;
						method_59("Parse QuestID từ quest text: QuestID=3 (Tìm đồ trả lại)");
						method_61("<color=green>[TBTtrain] Parse QuestID từ quest text: QuestID=3 (Tìm đồ trả lại)");
					}
				}
				else
				{
					gclass18_0.int_2 = 1;
					method_59("Parse QuestID từ quest text: QuestID=1 (Mua đồ)");
					method_61("<color=green>[TBTtrain] Parse QuestID từ quest text: QuestID=1 (Mua đồ)");
				}
			}
			else
			{
				gclass18_0.int_2 = 4;
				method_59("Parse QuestID từ quest text: QuestID=4 (Thu thập Đồ chí/Mật chí)");
				method_61("<color=green>[TBTtrain] Parse QuestID từ quest text: QuestID=4 (Thu thập Đồ chí/Mật chí)");
			}
		}
		if (gclass18_0.int_2 != 4)
		{
			int_2 = 0;
			if (gclass18_0.int_2 >= 1 && gclass18_0.int_2 <= 6)
			{
				int num3 = gclass18_0.int_2 - 1;
				if (num3 >= 0 && num3 < ys_Task_Header_0.nTaskNum.Length && num2 >= ys_Task_Header_0.nTaskNum[num3])
				{
					method_61("<color=yellow>Không nhận dạng được yêu cầu Dã Tẩu!");
					method_59($"Không nhận dạng được yêu cầu Dã Tẩu! QuestID={gclass18_0.int_2}, nMinorID={num2}, nTaskNum[{num3}]={ys_Task_Header_0.nTaskNum[num3]} => Tạm ngưng!");
					return YesouTaskDoing.Suspending;
				}
			}
		}
		if (!bool_2)
		{
			method_59("TaskInfo chưa được load! Gọi LoadTaskInfo()...");
			if (!method_60())
			{
				method_59("Không thể load TaskInfo => Tạm ngưng!");
				return YesouTaskDoing.Suspending;
			}
		}
		string string_ = $"<color=cyan>[TBTtrain] GetRequiredCondition(): m_nQuestID={gclass18_0.int_2}, nMinorID={num2}, m_nQuestGID={gclass18_0.int_4}, m_nFindItem={gclass18_0.questAction_0}, m_nTuZhi={gclass18_0.questAction_1}, m_nJingYan={gclass18_0.questAction_2}, m_nMingWang={gclass18_0.questAction_3}, m_nFuYuan={gclass18_0.questAction_4}, m_nYesouPK={gclass18_0.questAction_5}, m_nSongJin={gclass18_0.questAction_6}";
		method_59(string_);
		method_61(string_);
		method_59("========== PHÂN LOẠI NHIỆM VỤ ==========");
		method_59($"GetRequiredCondition(): QuestID={gclass18_0.int_2}, nMinorID={num2}, QuestGID={gclass18_0.int_4}");
		string string_2;
		switch (gclass18_0.int_2)
		{
		default:
			method_59($">>> PHÂN LOẠI: QuestID không xác định ({gclass18_0.int_2})");
			method_59("Quyết định: Tự làm nhiệm vụ (ys_doing)");
			goto IL_165b;
		case 1:
			method_59(">>> PHÂN LOẠI: QuestID 1 - MUA ĐỒ TỪ NPC");
			method_61("<color=cyan>[TBTtrain] >>> PHÂN LOẠI: QuestID 1 - MUA ĐỒ TỪ NPC");
			if (gclass18_0.questAction_0 == QuestAction.Cancel)
			{
				method_59("Hủy nhiệm vụ hoặc dùng Sơ Đề theo thiết lập của người chơi!");
				return YesouTaskDoing.Cancel;
			}
			if (gclass18_0.questAction_0 == QuestAction.Ignore)
			{
				method_59("Bỏ qua nhiệm vụ theo thiết lập của người chơi!");
				return YesouTaskDoing.Suspending;
			}
			if (num2 >= 0 && num2 < ys_Task_Header_0.nTaskNum[0] && ys_Task01_Data_0 != null)
			{
				gclass18_0.int_6 = ys_Task01_Data_0[num2].nItemGenre;
				gclass18_0.int_7 = ys_Task01_Data_0[num2].nDetail;
				gclass18_0.int_8 = ys_Task01_Data_0[num2].nParticular;
				gclass18_0.int_9 = ys_Task01_Data_0[num2].nLevel;
				gclass18_0.int_10 = ys_Task01_Data_0[num2].nSeries;
				gclass18_0.int_15 = ys_Task01_Data_0[num2].nNpcID;
				gclass18_0.int_16 = ys_Task01_Data_0[num2].nMapID;
				method_59($"Yêu cầu: Genre={gclass18_0.int_6}, Detail={gclass18_0.int_7}, Particular={gclass18_0.int_8}, Level={gclass18_0.int_9}, Series={gclass18_0.int_10}");
				method_59($"NPC ID={gclass18_0.int_15}, Map ID={gclass18_0.int_16}");
				method_59("Quyết định: Tự làm nhiệm vụ (ys_doing)");
				goto IL_165b;
			}
			method_59($"Không nhận dạng được yêu cầu Dã Tẩu! nMinorID={num2}, nTaskNum[0]={ys_Task_Header_0.nTaskNum[0]}");
			return YesouTaskDoing.Suspending;
		case 2:
			method_59(">>> PHÂN LOẠI: QuestID 2 - TÌM ĐỒ (KHÔNG TRẢ)");
			method_61("<color=cyan>[TBTtrain] >>> PHÂN LOẠI: QuestID 2 - TÌM ĐỒ (KHÔNG TRẢ)");
			if (gclass18_0.questAction_0 == QuestAction.Cancel)
			{
				method_59("Hủy nhiệm vụ hoặc dùng Sơ Đề theo thiết lập của người chơi!");
				return YesouTaskDoing.Cancel;
			}
			if (gclass18_0.questAction_0 == QuestAction.Ignore)
			{
				method_59("Bỏ qua nhiệm vụ theo thiết lập của người chơi!");
				return YesouTaskDoing.Suspending;
			}
			if (num2 >= 0 && num2 < ys_Task_Header_0.nTaskNum[1] && ys_Task02_Data_0 != null)
			{
				gclass18_0.int_6 = ys_Task02_Data_0[num2].nItemGenre;
				gclass18_0.int_7 = ys_Task02_Data_0[num2].nDetail;
				gclass18_0.int_8 = ys_Task02_Data_0[num2].nParticular;
				gclass18_0.int_9 = ys_Task02_Data_0[num2].nLevel;
				gclass18_0.int_10 = ys_Task02_Data_0[num2].nSeries;
				gclass18_0.int_11 = ys_Task02_Data_0[num2].nAttribute;
				gclass18_0.int_12 = ys_Task02_Data_0[num2].nMinValue;
				gclass18_0.int_13 = ys_Task02_Data_0[num2].nMaxValue;
				method_59($"Yêu cầu: Genre={gclass18_0.int_6}, Detail={gclass18_0.int_7}, Particular={gclass18_0.int_8}, Level={gclass18_0.int_9}, Series={gclass18_0.int_10}");
				method_59($"Attribute={gclass18_0.int_11}, MinValue={gclass18_0.int_12}, MaxValue={gclass18_0.int_13}");
				method_59("Quyết định: Tự làm nhiệm vụ (ys_doing)");
				goto IL_165b;
			}
			method_59($"Không nhận dạng được yêu cầu Dã Tẩu! nMinorID={num2}, nTaskNum[1]={ys_Task_Header_0.nTaskNum[1]}");
			return YesouTaskDoing.Suspending;
		case 3:
			method_59(">>> PHÂN LOẠI: QuestID 3 - TÌM ĐỒ (TRẢ LẠI)");
			method_61("<color=cyan>[TBTtrain] >>> PHÂN LOẠI: QuestID 3 - TÌM ĐỒ (TRẢ LẠI)");
			if (gclass18_0.questAction_0 == QuestAction.Cancel)
			{
				method_59("Hủy nhiệm vụ hoặc dùng Sơ Đề theo thiết lập của người chơi!");
				return YesouTaskDoing.Cancel;
			}
			if (gclass18_0.questAction_0 == QuestAction.Ignore)
			{
				method_59("Bỏ qua nhiệm vụ theo thiết lập của người chơi!");
				return YesouTaskDoing.Suspending;
			}
			if (num2 >= 0 && num2 < ys_Task_Header_0.nTaskNum[2] && ys_Task03_Data_0 != null)
			{
				gclass18_0.int_11 = ys_Task03_Data_0[num2].nAttribute;
				gclass18_0.int_12 = ys_Task03_Data_0[num2].nMinValue;
				gclass18_0.int_13 = ys_Task03_Data_0[num2].nMaxValue;
				method_59($"Yêu cầu: Attribute={gclass18_0.int_11}, MinValue={gclass18_0.int_12}, MaxValue={gclass18_0.int_13}");
				method_59("Quyết định: Tự làm nhiệm vụ (ys_doing)");
				goto IL_165b;
			}
			method_59($"Không nhận dạng được yêu cầu Dã Tẩu! nMinorID={num2}, nTaskNum[2]={ys_Task_Header_0.nTaskNum[2]}");
			return YesouTaskDoing.Suspending;
		case 4:
		{
			method_59(">>> PHÂN LOẠI: QuestID 4 - THU THẬP MẬT CHÍ/ĐỒ CHÍ");
			method_61("<color=cyan>[TBTtrain] >>> PHÂN LOẠI: QuestID 4 - THU THẬP MẬT CHÍ/ĐỒ CHÍ");
			if (gclass18_0.questAction_1 == QuestAction.Cancel)
			{
				method_59("Hủy nhiệm vụ hoặc dùng Sơ Đề theo thiết lập của người chơi!");
				return YesouTaskDoing.Cancel;
			}
			if (gclass18_0.questAction_1 == QuestAction.Ignore)
			{
				method_59("Bỏ qua nhiệm vụ theo thiết lập của người chơi!");
				return YesouTaskDoing.Suspending;
			}
			gclass18_0.int_16 = method_27(1031);
			int num5 = method_27(1032);
			if ((num5 & 0xFF) == 1)
			{
				gclass18_0.yesouRequiredType_0 = YesouRequiredType.TuZhi;
			}
			else
			{
				gclass18_0.yesouRequiredType_0 = YesouRequiredType.MiZhi;
			}
			gclass18_0.int_17 = num5 >> 8;
			string arg = ((gclass18_0.yesouRequiredType_0 == YesouRequiredType.TuZhi) ? "Tử Chí" : "Mật Chí");
			method_59($"Yêu cầu: Loại map={arg}, Số lượng cần={gclass18_0.int_17}, Map ID={gclass18_0.int_16}");
			int num6 = method_27(1025);
			method_59($"Số map hiện có={num6}, số map cần={gclass18_0.int_17}");
			if (gclass18_0.int_17 == 0)
			{
				method_59("Quyết định: Tự làm nhiệm vụ (ys_doing) - sẽ đọc lại sau khi nhận nhiệm vụ");
			}
			else
			{
				if (num6 >= gclass18_0.int_17)
				{
					method_59("Đủ map => Quyết định: Trả nhiệm vụ (ys_return)");
					return YesouTaskDoing.Return;
				}
				method_59("Chưa đủ map => Quyết định: Tự làm nhiệm vụ (ys_doing)");
			}
			goto IL_165b;
		}
		case 5:
		{
			method_59(">>> PHÂN LOẠI: QuestID 5 - TĂNG GIÁ TRỊ");
			method_61("<color=cyan>[TBTtrain] >>> PHÂN LOẠI: QuestID 5 - TĂNG GIÁ TRỊ");
			bool flag = false;
			if (!string.IsNullOrEmpty(string_0))
			{
				string text6 = Regex.Replace(string_0, "<[^>]+>", "");
				string text7 = Class0.smethod_1(text6, 1);
				string text8 = text7.ToLower();
				string text9 = text6.ToLower();
				if (!text8.Contains("kinh nghiệm") && !text9.Contains("kinh nghiệm") && !text8.Contains("kinh nghiem") && !text9.Contains("kinh nghiem"))
				{
					if (!text8.Contains("danh vọng") && !text9.Contains("danh vọng") && !text8.Contains("danh vong") && !text9.Contains("danh vong"))
					{
						if (!text8.Contains("phúc duyên") && !text9.Contains("phúc duyên") && !text8.Contains("phuc duyen") && !text9.Contains("phuc duyen"))
						{
							if (!text8.Contains("trị pk") && !text9.Contains("trị pk") && !text8.Contains("tri pk") && !text9.Contains("tri pk"))
							{
								if (!text8.Contains("tống kim") && !text9.Contains("tống kim") && !text8.Contains("tong kim") && !text9.Contains("tong kim"))
								{
									if ((text8.Contains("tăng") || text9.Contains("tăng")) && (text8.Contains("ngoại công") || text9.Contains("ngoại công") || text8.Contains("nội công") || text9.Contains("nội công")))
									{
										gclass18_0.yesouRequiredType_0 = YesouRequiredType.JingYan;
										flag = true;
									}
								}
								else
								{
									gclass18_0.yesouRequiredType_0 = YesouRequiredType.SongJin;
									flag = true;
								}
							}
							else
							{
								gclass18_0.yesouRequiredType_0 = YesouRequiredType.PK;
								flag = true;
							}
						}
						else
						{
							gclass18_0.yesouRequiredType_0 = YesouRequiredType.FuYuan;
							flag = true;
						}
					}
					else
					{
						gclass18_0.yesouRequiredType_0 = YesouRequiredType.MingWang;
						flag = true;
					}
				}
				else
				{
					gclass18_0.yesouRequiredType_0 = YesouRequiredType.JingYan;
					flag = true;
				}
				if (flag)
				{
					Match match = Regex.Match(text7, "(\\d+)");
					if (match.Success && int.TryParse(match.Groups[1].Value, out var result))
					{
						gclass18_0.int_17 = result;
					}
				}
			}
			if (!flag)
			{
				if (num2 < 0 || num2 >= ys_Task_Header_0.nTaskNum[4] || ys_Task05_Data_0 == null)
				{
					if (num2 >= 0)
					{
						method_59($"Không nhận dạng được yêu cầu Dã Tẩu! nMinorID={num2}, nTaskNum[4]={ys_Task_Header_0.nTaskNum[4]}");
						return YesouTaskDoing.Suspending;
					}
					goto IL_165b;
				}
				gclass18_0.yesouRequiredType_0 = (YesouRequiredType)ys_Task05_Data_0[num2].nRqType;
				gclass18_0.int_17 = ys_Task05_Data_0[num2].nRqValue;
			}
			else if (num2 >= 0 && num2 < ys_Task_Header_0.nTaskNum[4] && ys_Task05_Data_0 != null)
			{
				YesouRequiredType nRqType = (YesouRequiredType)ys_Task05_Data_0[num2].nRqType;
				if (nRqType == gclass18_0.yesouRequiredType_0)
				{
					gclass18_0.int_17 = ys_Task05_Data_0[num2].nRqValue;
				}
			}
			string arg2 = "Unknown";
			QuestAction questAction = QuestAction.Auto;
			switch (gclass18_0.yesouRequiredType_0)
			{
			case YesouRequiredType.JingYan:
				arg2 = "Kinh Nghiệm";
				questAction = gclass18_0.questAction_2;
				break;
			case YesouRequiredType.MingWang:
				arg2 = "Danh Vọng";
				questAction = gclass18_0.questAction_3;
				break;
			case YesouRequiredType.FuYuan:
				arg2 = "Phúc Duyên";
				questAction = gclass18_0.questAction_4;
				break;
			case YesouRequiredType.PK:
				arg2 = "Trị PK";
				questAction = gclass18_0.questAction_5;
				break;
			case YesouRequiredType.SongJin:
				arg2 = "Tống Kim";
				questAction = gclass18_0.questAction_6;
				break;
			}
			method_59($"Yêu cầu: Loại={arg2}, Giá trị cần={gclass18_0.int_17}, Thiết lập={questAction}");
			method_61($"<color=cyan>[TBTtrain] Yêu cầu: Loại={arg2}, Giá trị cần={gclass18_0.int_17}, Thiết lập={questAction}");
			switch (gclass18_0.yesouRequiredType_0)
			{
			case YesouRequiredType.JingYan:
				if (gclass18_0.questAction_2 == QuestAction.Cancel)
				{
					method_59("Hủy nhiệm vụ hoặc dùng Sơ Đề theo thiết lập của người chơi!");
					return YesouTaskDoing.Cancel;
				}
				if (gclass18_0.questAction_2 == QuestAction.Ignore)
				{
					method_59("Bỏ qua nhiệm vụ theo thiết lập của người chơi!");
					return YesouTaskDoing.Suspending;
				}
				method_59("Quyết định: Tự làm nhiệm vụ (ys_doing)");
				break;
			case YesouRequiredType.MingWang:
				if (gclass18_0.questAction_3 == QuestAction.Cancel)
				{
					method_59("Hủy nhiệm vụ hoặc dùng Sơ Đề theo thiết lập của người chơi!");
					return YesouTaskDoing.Cancel;
				}
				if (gclass18_0.questAction_3 == QuestAction.Ignore)
				{
					method_59("Bỏ qua nhiệm vụ theo thiết lập của người chơi!");
					return YesouTaskDoing.Suspending;
				}
				method_59("Quyết định: Tự làm nhiệm vụ (ys_doing)");
				break;
			case YesouRequiredType.FuYuan:
				if (gclass18_0.questAction_4 == QuestAction.Cancel)
				{
					method_59("Hủy nhiệm vụ hoặc dùng Sơ Đề theo thiết lập của người chơi!");
					return YesouTaskDoing.Cancel;
				}
				if (gclass18_0.questAction_4 == QuestAction.Ignore)
				{
					method_59("Bỏ qua nhiệm vụ theo thiết lập của người chơi!");
					return YesouTaskDoing.Suspending;
				}
				method_59("Quyết định: Tự làm nhiệm vụ (ys_doing)");
				break;
			case YesouRequiredType.PK:
				if (gclass18_0.questAction_5 == QuestAction.Cancel)
				{
					method_59("Hủy nhiệm vụ hoặc dùng Sơ Đề theo thiết lập của người chơi!");
					return YesouTaskDoing.Cancel;
				}
				if (gclass18_0.questAction_5 == QuestAction.Ignore)
				{
					method_59("Bỏ qua nhiệm vụ theo thiết lập của người chơi!");
					return YesouTaskDoing.Suspending;
				}
				method_59("Quyết định: Tự làm nhiệm vụ (ys_doing)");
				break;
			case YesouRequiredType.SongJin:
				if (gclass18_0.questAction_6 == QuestAction.Cancel)
				{
					method_59("Hủy nhiệm vụ hoặc dùng Sơ Đề theo thiết lập của người chơi!");
					return YesouTaskDoing.Cancel;
				}
				if (gclass18_0.questAction_6 == QuestAction.Ignore)
				{
					method_59("Bỏ qua nhiệm vụ theo thiết lập của người chơi!");
					return YesouTaskDoing.Suspending;
				}
				method_59("Quyết định: Tự làm nhiệm vụ (ys_doing)");
				break;
			}
			goto IL_165b;
		}
		case 6:
			{
				method_59(">>> PHÂN LOẠI: QuestID 6 - THU THẬP MẢNH SHXT");
				method_61("<color=cyan>[TBTtrain] >>> PHÂN LOẠI: QuestID 6 - THU THẬP MẢNH SHXT");
				if (num2 >= 0 && num2 < ys_Task_Header_0.nTaskNum[5] && ys_Task05_Data_1 != null)
				{
					gclass18_0.yesouRequiredType_0 = (YesouRequiredType)ys_Task05_Data_1[num2].nRqType;
					gclass18_0.int_17 = ys_Task05_Data_1[num2].nRqValue;
					int num4 = method_27(1027);
					method_59($"Yêu cầu: Số mảnh SHXT cần={gclass18_0.int_17}");
					method_59($"SHXT: Số mảnh hiện có = {num4}, số mảnh cần = {gclass18_0.int_17}");
					method_61($"<color=yellow>[TBTtrain] SHXT: Số mảnh hiện có = {num4}, số mảnh cần = {gclass18_0.int_17}");
					if (num4 >= gclass18_0.int_17)
					{
						method_59($"SHXT: Đủ mảnh ({num4} >= {gclass18_0.int_17}) => Quyết định: Trả nhiệm vụ (ys_return)");
						method_61($"<color=green>[TBTtrain] SHXT: Đủ mảnh ({num4} >= {gclass18_0.int_17}) => return ys_return");
						return YesouTaskDoing.Return;
					}
					method_59($"SHXT: Thiếu mảnh ({num4} < {gclass18_0.int_17}) => Quyết định: Tạm ngưng (ys_suspending)");
					method_61($"<color=red>[TBTtrain] SHXT: Thiếu mảnh ({num4} < {gclass18_0.int_17}) => return ys_suspending");
					method_59("Số mảnh bản đồ SHXT hiện có quá ít, không đủ trả nhiệm vụ.");
					return YesouTaskDoing.Suspending;
				}
				method_59($"Không nhận dạng được yêu cầu Dã Tẩu! nMinorID={num2}, nTaskNum[5]={ys_Task_Header_0.nTaskNum[5]}");
				return YesouTaskDoing.Suspending;
			}
			IL_165b:
			method_59("==========================================");
			string_2 = "<color=cyan>[TBTtrain] GetRequiredCondition() trả về ys_doing";
			method_59(string_2);
			method_61(string_2);
			dateTime_0 = DateTime.Now;
			return YesouTaskDoing.Doing;
		}
	}

	private void method_11()
	{
		if (gclass18_0.int_5 == 0)
		{
			if (method_23(out var _))
			{
				gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Return;
			}
			else
			{
				gclass18_0.int_5 = 1;
			}
		}
		else
		{
			if (method_41(gclass18_0.int_16))
			{
				return;
			}
			uint[] array = method_50(gclass18_0.int_15, gclass18_0.int_16);
			if (array != null && array.Length >= 2 && array[0] != 0 && array[1] != 0)
			{
				if (gclass18_0.int_5 == 1)
				{
					method_61($"<color=yellow>[TBTkeoxe] :Đang di chuyển đến NPC ID {gclass18_0.int_15}...");
					if (method_43(array))
					{
						gclass18_0.int_5 = 2;
					}
				}
				else if (gclass18_0.int_5 == 2)
				{
					ShopInfo shopInfo = method_38();
					if (!shopInfo.IsVisible)
					{
						if (!method_51(array))
						{
							method_61("<color=red>[TBTkeoxe] :Không thể click vào NPC để mở shop!");
							return;
						}
						Thread.Sleep(100);
						shopInfo = method_38();
						if (!shopInfo.IsVisible)
						{
							method_61("<color=yellow>[TBTkeoxe] :Chưa mở được shop, thử lại...");
							return;
						}
					}
					gclass18_0.int_5 = 3;
				}
				else
				{
					if (gclass18_0.int_5 != 3)
					{
						return;
					}
					ShopInfo shopInfo2 = method_38();
					if (!shopInfo2.IsVisible)
					{
						method_61("<color=red>[TBTkeoxe] :Shop đã đóng, mở lại...");
						gclass18_0.int_5 = 2;
						return;
					}
					ShopItem shopItem = null;
					ShopItem[] items = shopInfo2.Items;
					foreach (ShopItem shopItem2 in items)
					{
						bool flag = true;
						if (gclass18_0.int_6 >= 0 && shopItem2.Genre != gclass18_0.int_6)
						{
							flag = false;
						}
						if (gclass18_0.int_7 >= 0 && shopItem2.Detail != gclass18_0.int_7)
						{
							flag = false;
						}
						if (gclass18_0.int_8 >= 0 && shopItem2.Particular != gclass18_0.int_8)
						{
							flag = false;
						}
						if (gclass18_0.int_9 >= 0 && shopItem2.Level != gclass18_0.int_9)
						{
							flag = false;
						}
						if (gclass18_0.int_10 >= 0 && shopItem2.Series != gclass18_0.int_10)
						{
							flag = false;
						}
						if (flag)
						{
							shopItem = shopItem2;
							break;
						}
					}
					if (shopItem == null)
					{
						method_61("<color=red>[TBTkeoxe] :Không tìm thấy item đúng yêu cầu trong shop!");
						gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Suspending;
					}
					else if (!method_53())
					{
						method_61("<color=yellow>[TBTkeoxe] :Hành trang đầy, cần sắp xếp hoặc chuyển item sang rương...");
						gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Suspending;
					}
					else if (method_52(shopItem))
					{
						method_61("<color=green>[TBTkeoxe] :Đã mua item " + shopItem.ItemName + " từ shop!");
						gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Return;
					}
					else
					{
						method_61("<color=red>[TBTkeoxe] :Không thể mua item từ shop!");
						gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Suspending;
					}
				}
			}
			else
			{
				method_61($"<color=red>[TBTkeoxe] :Không tìm thấy NPC ID {gclass18_0.int_15} ở map {gclass18_0.int_16}!");
				gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Suspending;
			}
		}
	}

	private void method_12()
	{
		if (gclass18_0.int_5 == 0)
		{
			bool_0 = false;
			gclass18_0.int_5 = 1;
		}
		if (gclass18_0.int_5 == 1)
		{
			bool flag;
			if (!(flag = method_23(out var playerItem_)) && (gclass18_0.int_2 == 3 || !gclass18_0.gclass14_0.bool_0))
			{
				bool flag2 = gclass18_0.int_2 == 3 && gclass18_0.gclass14_0.bool_3;
				if (!flag && (gclass18_0.bool_1 || flag2))
				{
					flag = method_23(out playerItem_, 1);
				}
				if (!flag && (gclass18_0.bool_2 || flag2))
				{
					flag = method_23(out playerItem_, 2);
				}
				if (!flag && (gclass18_0.bool_3 || flag2))
				{
					flag = method_23(out playerItem_, 3);
				}
			}
			if (flag)
			{
				if (gclass18_0.int_2 == 3)
				{
					bool_0 = true;
				}
				gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Return;
			}
			else
			{
				gclass18_0.int_5 = 2;
			}
			return;
		}
		if (gclass18_0.int_5 == 2)
		{
			if (gclass18_0.gclass14_0.bool_1)
			{
				gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Cancel;
				method_59("Người chơi không thiết lập mua đồ => Hủy nhiệm vụ!");
				return;
			}
			gclass18_0.int_5 = 3;
		}
		if (gclass18_0.int_5 == 3)
		{
			method_61("<color=yellow>[TBTkeoxe] :Đang tìm mua item từ player stall...");
			gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Suspending;
		}
	}

	private void method_13()
	{
		CharacterAccountConfig characterAccountConfig = method_39();
		if (characterAccountConfig.int_140 == 0)
		{
			return;
		}
		int num = method_27(1025);
		if (num >= gclass18_0.int_17)
		{
			gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Return;
		}
		else if (gclass18_0.int_5 == 0)
		{
			if (gclass18_0.int_16 > 0)
			{
				int num2 = method_40();
				if (num2 != gclass18_0.int_16)
				{
					method_59($"QuestID 4: Di chuyển đến map nhiệm vụ MapID={gclass18_0.int_16} (hiện tại ở MapID={num2})");
					method_61($"<color=yellow>[TBTkeoxe] :Đang di chuyển đến map nhiệm vụ MapID={gclass18_0.int_16}...");
					if (method_41(gclass18_0.int_16))
					{
						return;
					}
				}
			}
			gclass18_0.int_5 = 1;
		}
		else if (gclass18_0.int_5 < 2)
		{
			Class71.smethod_57(characterAccountConfig, "cmd_autohit");
			method_59("QuestID 4: Bật auto hit để thu thập map");
			method_61("<color=yellow>[TBTkeoxe] :Bật auto hit để thu thập map...");
			gclass18_0.int_5 = 2;
		}
		else if (gclass18_0.int_5 < 3)
		{
			Class71.smethod_57(characterAccountConfig, "cmd_setmap");
			method_59($"QuestID 4: Bật auto return với MapID={gclass18_0.int_16}");
			method_61($"<color=yellow>[TBTkeoxe] :Bật auto return với MapID={gclass18_0.int_16}...");
			gclass18_0.int_5 = 3;
		}
	}

	private void method_14()
	{
		switch (gclass18_0.yesouRequiredType_0)
		{
		case YesouRequiredType.JingYan:
		{
			int num = method_27(1034);
			method_27(1033);
			break;
		}
		case YesouRequiredType.MingWang:
		{
			int num = method_27(1026);
			int num2 = method_27(100);
			if (num2 >= num + gclass18_0.int_17)
			{
				gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Return;
			}
			else
			{
				method_17(gclass18_0.int_17);
			}
			break;
		}
		case YesouRequiredType.FuYuan:
		{
			int num = method_27(1026);
			int num2 = method_27(151);
			if (num2 >= num + gclass18_0.int_17)
			{
				gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Return;
			}
			else
			{
				method_18(num + gclass18_0.int_17 - num2);
			}
			break;
		}
		case YesouRequiredType.PK:
		{
			int num = method_27(1026);
			break;
		}
		case YesouRequiredType.SongJin:
			gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Suspending;
			break;
		}
	}

	private void method_15()
	{
		int num = method_27(1027);
		if (num >= gclass18_0.int_17)
		{
			gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Return;
		}
		else
		{
			gclass18_0.yesouTaskDoing_0 = YesouTaskDoing.Suspending;
		}
	}

	private void method_16(int int_4)
	{
	}

	private void method_17(int int_4)
	{
		if (gclass18_0.int_5 == 0)
		{
			gclass18_0.int_5 = 1;
			return;
		}
		if (gclass18_0.int_5 == 1)
		{
			gclass18_0.int_5 = 2;
		}
		if (gclass18_0.int_5 != 2)
		{
		}
		if (gclass18_0.int_5 != 3)
		{
		}
		if (gclass18_0.int_5 != 4)
		{
		}
		if (gclass18_0.int_5 == 5)
		{
		}
	}

	private void method_18(int int_4)
	{
		if (gclass18_0.int_5 == 0)
		{
			gclass18_0.int_5 = 1;
			return;
		}
		if (gclass18_0.int_5 == 1)
		{
			gclass18_0.int_5 = 2;
		}
		if (gclass18_0.int_5 < 2 || gclass18_0.int_5 > 4)
		{
		}
		if (gclass18_0.int_5 > 4)
		{
		}
	}

	private void method_19(int int_4)
	{
	}

	private void method_20(DialogInfo dialogInfo_0)
	{
		try
		{
			if (string.IsNullOrEmpty(dialogInfo_0.InfoText))
			{
				return;
			}
			string text = dialogInfo_0.InfoText;
			int num = text.IndexOf("có thể thực hiện lại", StringComparison.OrdinalIgnoreCase);
			if (num < 0)
			{
				string text2 = Class0.smethod_2(text);
				string value = Class0.smethod_2("có thể thực hiện lại");
				num = text2.IndexOf(value, StringComparison.OrdinalIgnoreCase);
				if (num >= 0)
				{
					text = text2;
				}
			}
			if (num >= 0)
			{
				for (num += 20; num < text.Length && text[num] == ' '; num++)
				{
				}
				string text3 = "";
				for (; num < text.Length && char.IsDigit(text[num]); num++)
				{
					text3 += text[num];
				}
				if (!string.IsNullOrEmpty(text3) && int.TryParse(text3, out var result))
				{
					int_1 = result;
					method_59($"Số nhiệm vụ còn lại: {int_1}");
				}
			}
		}
		catch (Exception ex)
		{
			method_59("Lỗi khi đọc số nhiệm vụ còn lại: " + ex.Message);
		}
	}

	private void method_21()
	{
		int num = (method_27(1044) * 1234 + method_27(1030)) ^ 0x12DB250;
		if (string.IsNullOrEmpty(string_0))
		{
			DialogInfo dialogInfo = method_31();
			if (dialogInfo.IsVisible && !string.IsNullOrEmpty(dialogInfo.InfoText))
			{
				string_0 = dialogInfo.InfoText;
			}
			else
			{
				DialogInfo dialogInfo2 = method_30();
				if (dialogInfo2.IsVisible && !string.IsNullOrEmpty(dialogInfo2.InfoText))
				{
					string_0 = dialogInfo2.InfoText;
				}
			}
		}
		if (string.IsNullOrEmpty(string_0))
		{
			string_0 = "<color=green>";
		}
		gclass18_0.string_0 = string_0;
		try
		{
			CharacterAccountConfig characterAccountConfig = method_39();
			if (characterAccountConfig.int_140 != 0)
			{
				Class71.smethod_52(characterAccountConfig, string_0);
			}
		}
		catch
		{
		}
		method_59($"Dã Tẩu ({num:X8}): {string_0}");
	}

	private void method_22()
	{
		if (int_0 == 0)
		{
			return;
		}
		if (int_0 == 1)
		{
			if (method_54(2, 3, out var _, out var _))
			{
				int_0 = 0;
				return;
			}
			int_0 = 2;
		}
		if (int_0 == 2)
		{
		}
	}

	private bool method_23(out PlayerItem playerItem_2, int int_4 = 0, bool bool_3 = false)
	{
		playerItem_2 = new PlayerItem
		{
			nIdx = -1,
			nPlace = -1,
			nX = -1,
			nY = -1,
			nReserved = -1
		};
		try
		{
			CharacterAccountConfig characterAccountConfig = method_39();
			if (characterAccountConfig.int_140 == 0)
			{
				return false;
			}
			if (int_4 == 0)
			{
				int num = Class83.smethod_4(characterAccountConfig);
				for (uint num2 = 1u; num2 < num; num2++)
				{
					uint num3 = Class83.smethod_7(characterAccountConfig, num2);
					if (num3 == 0)
					{
						continue;
					}
					uint num4 = Class22.smethod_30(Class53.memorySignatureScanConfig_105.uint_0, characterAccountConfig.int_140);
					if (num4 != 0)
					{
						uint num5 = num4 + num3 * Class53.memorySignatureScanConfig_106.uint_0;
						int num6 = Class83.smethod_9(characterAccountConfig, num3);
						int num7 = 0;
						int num8 = 0;
						int num9 = (int)Class22.smethod_30(num5 + Class53.memorySignatureScanConfig_114.uint_0, characterAccountConfig.int_140);
						int num10 = (int)Class22.smethod_30(num5 + Class53.memorySignatureScanConfig_115.uint_0, characterAccountConfig.int_140);
						bool flag = true;
						if (gclass18_0.int_6 >= 0 && num6 != gclass18_0.int_6)
						{
							flag = false;
						}
						if (gclass18_0.int_7 >= 0 && num7 != gclass18_0.int_7)
						{
							flag = false;
						}
						if (gclass18_0.int_8 >= 0 && num8 != gclass18_0.int_8)
						{
							flag = false;
						}
						if (gclass18_0.int_9 >= 0 && num9 != gclass18_0.int_9)
						{
							flag = false;
						}
						if (gclass18_0.int_10 >= 0 && num10 != gclass18_0.int_10)
						{
							flag = false;
						}
						if (flag)
						{
							uint nX = Class83.smethod_5(characterAccountConfig, num2);
							uint nY = Class83.smethod_6(characterAccountConfig, num2);
							playerItem_2 = new PlayerItem
							{
								nIdx = (int)num3,
								nPlace = 0,
								nX = (int)nX,
								nY = (int)nY,
								nReserved = 0
							};
							return true;
						}
					}
				}
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private bool method_24()
	{
		if (gclass18_0.int_5 == 0)
		{
			if (!gclass18_0.gclass16_0.bool_1)
			{
				gclass18_0.int_5 = 3;
			}
			return true;
		}
		if (gclass18_0.int_5 == 1)
		{
			return true;
		}
		if (gclass18_0.int_5 == 2)
		{
			gclass18_0.int_5 = 3;
			return true;
		}
		if (gclass18_0.int_5 == 3)
		{
			gclass18_0.int_5 = 4;
		}
		if (gclass18_0.int_5 == 4)
		{
			gclass18_0.int_5 = 5;
		}
		return false;
	}

	private int method_25()
	{
		if (characterAccountConfig_0.int_140 != 0)
		{
			return characterAccountConfig_0.int_140;
		}
		if (gameLoginSession_0.int_2 != 0)
		{
			return gameLoginSession_0.int_2;
		}
		return 0;
	}

	private uint method_26()
	{
		if (characterAccountConfig_0.uint_7 != 0)
		{
			return characterAccountConfig_0.uint_7;
		}
		if (gameLoginSession_0.uint_1 != 0)
		{
			return gameLoginSession_0.uint_1;
		}
		return 0u;
	}

	private int method_27(int int_4)
	{
		try
		{
			int num = method_25();
			if (num == 0)
			{
				return 0;
			}
			uint num2 = Class22.smethod_30(Class53.memorySignatureScanConfig_11.uint_0, num);
			if (num2 == 0)
			{
				return 0;
			}
			uint num3 = (uint)(33948 + int_4 * 4);
			uint uint_ = num2 + num3;
			return (int)Class22.smethod_30(uint_, num);
		}
		catch (Exception)
		{
			return 0;
		}
	}

	private int method_28(string string_1)
	{
		try
		{
			CharacterAccountConfig characterAccountConfig = method_39();
			if (characterAccountConfig.int_140 == 0)
			{
				return 0;
			}
			int num = 0;
			int num2 = Class83.smethod_4(characterAccountConfig);
			for (uint num3 = 1u; num3 < num2; num3++)
			{
				uint num4 = Class83.smethod_7(characterAccountConfig, num3);
				if (num4 == 0)
				{
					continue;
				}
				string text = Class83.smethod_8(characterAccountConfig, num4);
				if (!string.IsNullOrEmpty(text))
				{
					string value = Class0.smethod_2(string_1);
					if (text.Contains(string_1) || text.Contains(value))
					{
						num++;
					}
				}
			}
			return num;
		}
		catch
		{
			return 0;
		}
	}

	private bool method_29(string string_1)
	{
		try
		{
			CharacterAccountConfig characterAccountConfig = method_39();
			if (characterAccountConfig.int_140 == 0)
			{
				return false;
			}
			bool result;
			if (result = Class71.smethod_44(characterAccountConfig, string_1))
			{
				method_61("<color=green>[TBTkeoxe] :Đã sử dụng " + string_1 + "!");
				Thread.Sleep(100);
			}
			else
			{
				method_61("<color=red>[TBTkeoxe] :Không tìm thấy " + string_1 + " trong hành trang!");
			}
			return result;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi sử dụng item: " + ex.Message);
			return false;
		}
	}

	private DialogInfo method_30()
	{
		DialogInfo dialogInfo = new DialogInfo();
		dialogInfo.IsVisible = false;
		dialogInfo.NumMessage = 0;
		dialogInfo.InfoText = "";
		dialogInfo.InfoLen = 0;
		dialogInfo.Messages = new string[0];
		DialogInfo dialogInfo2 = dialogInfo;
		try
		{
			CharacterAccountConfig account = method_39();
			if (account.int_140 == 0)
			{
				return dialogInfo2;
			}
			bool flag = Class90.ModalDialogTextBox.IsDialogOpen(account);
			int dialogCount = Class90.ModalDialogTextBox.GetDialogCount(account);
			string text = "";
			if (flag || dialogCount > 0)
			{
				text = Class90.ModalDialogTextBox.GetDialogText(account);
			}
			string text2 = "";
			int num = Class90.smethod_0(account);
			if (string.IsNullOrEmpty(text) && num >= 0)
			{
				text2 = num switch
				{
					0 => Class90.DialogTypeA.GetDialogText(account, 512), 
					1 => Class90.DialogTypeB.GetDialogText(account), 
					_ => Class90.smethod_2(account, num), 
				};
			}
			else if (num >= 0)
			{
			}
			string text3 = "";
			if (!string.IsNullOrEmpty(text))
			{
				text3 = text;
			}
			else if (!string.IsNullOrEmpty(text2))
			{
				text3 = text2;
			}
			if (!string.IsNullOrEmpty(text3))
			{
				dialogInfo2.IsVisible = true;
				dialogInfo2.InfoText = text3;
				dialogInfo2.InfoLen = dialogInfo2.InfoText?.Length ?? 0;
				if (num == 0)
				{
					dialogInfo2.NumMessage = Class90.smethod_1(account, 0);
					if (dialogInfo2.NumMessage > 0 && dialogInfo2.NumMessage <= 5)
					{
						dialogInfo2.Messages = new string[dialogInfo2.NumMessage];
						for (int i = 0; i < dialogInfo2.NumMessage; i++)
						{
							dialogInfo2.Messages[i] = Class90.smethod_3(account, i, 0, byte.MaxValue);
							Class0.smethod_2(dialogInfo2.Messages[i] ?? "");
						}
					}
				}
				return dialogInfo2;
			}
			int num2 = method_25();
			if (num2 == 0)
			{
				return dialogInfo2;
			}
			uint num3 = Class22.smethod_30(6927704u, num2);
			if (num3 == 0)
			{
				return dialogInfo2;
			}
			int int_ = 0;
			byte[] array = new byte[4];
			Class22.ReadProcessMemory(num2, num3, array, 4, ref int_);
			uint num4 = BitConverter.ToUInt32(array, 0);
			dialogInfo2.IsVisible = num4 != 0 && num4 != uint.MaxValue;
			if (!dialogInfo2.IsVisible)
			{
				return dialogInfo2;
			}
			for (int j = 4; j <= 12; j += 4)
			{
				Class22.ReadProcessMemory(num2, num3 + (uint)j, array, 4, ref int_);
				int num5 = BitConverter.ToInt32(array, 0);
				if (num5 > 0 && num5 <= 5)
				{
					dialogInfo2.NumMessage = num5;
					break;
				}
			}
			if (dialogInfo2.NumMessage <= 0 || dialogInfo2.NumMessage > 5)
			{
				dialogInfo2.IsVisible = false;
				return dialogInfo2;
			}
			dialogInfo2.InfoText = Class90.DialogTypeA.GetDialogText(account, 512);
			dialogInfo2.InfoLen = dialogInfo2.InfoText?.Length ?? 0;
			dialogInfo2.Messages = new string[dialogInfo2.NumMessage];
			for (int k = 0; k < dialogInfo2.NumMessage; k++)
			{
				dialogInfo2.Messages[k] = Class90.smethod_3(account, k, 0, byte.MaxValue);
			}
		}
		catch (Exception)
		{
			dialogInfo2.IsVisible = false;
		}
		return dialogInfo2;
	}

	private DialogInfo method_31()
	{
		DialogInfo dialogInfo = new DialogInfo();
		dialogInfo.IsVisible = false;
		dialogInfo.NumMessage = 0;
		dialogInfo.InfoText = "";
		dialogInfo.InfoLen = 0;
		dialogInfo.Messages = new string[0];
		DialogInfo dialogInfo2 = dialogInfo;
		try
		{
			CharacterAccountConfig account = method_39();
			if (account.int_140 == 0)
			{
				return dialogInfo2;
			}
			bool flag = Class90.ModalDialogTextBox.IsDialogOpen(account);
			int dialogCount = Class90.ModalDialogTextBox.GetDialogCount(account);
			string text = "";
			if (flag || dialogCount > 0)
			{
				text = Class90.ModalDialogTextBox.GetDialogText(account);
			}
			string text2 = "";
			int num = Class90.smethod_0(account);
			if (string.IsNullOrEmpty(text) && num >= 0)
			{
				text2 = num switch
				{
					0 => Class90.DialogTypeA.GetDialogText(account, 512), 
					1 => Class90.DialogTypeB.GetDialogText(account), 
					_ => Class90.smethod_2(account, num), 
				};
			}
			else if (num >= 0)
			{
			}
			string text3 = "";
			if (!string.IsNullOrEmpty(text))
			{
				text3 = text;
			}
			else if (!string.IsNullOrEmpty(text2))
			{
				text3 = text2;
			}
			if (!string.IsNullOrEmpty(text3))
			{
				dialogInfo2.IsVisible = true;
				dialogInfo2.InfoText = text3;
				dialogInfo2.InfoLen = dialogInfo2.InfoText?.Length ?? 0;
				if (num == 1)
				{
					dialogInfo2.NumMessage = Class90.smethod_1(account, 1);
					if (dialogInfo2.NumMessage > 0 && dialogInfo2.NumMessage <= 6)
					{
						dialogInfo2.Messages = new string[dialogInfo2.NumMessage];
						for (int i = 0; i < dialogInfo2.NumMessage; i++)
						{
							dialogInfo2.Messages[i] = Class90.smethod_3(account, i, 1, byte.MaxValue);
							Class0.smethod_2(dialogInfo2.Messages[i] ?? "");
						}
					}
				}
				return dialogInfo2;
			}
			int num2 = method_25();
			if (num2 == 0)
			{
				return dialogInfo2;
			}
			uint num3 = Class22.smethod_30(6911384u, num2);
			if (num3 == 0)
			{
				return dialogInfo2;
			}
			int int_ = 0;
			byte[] array = new byte[4];
			Class22.ReadProcessMemory(num2, num3, array, 4, ref int_);
			uint num4 = BitConverter.ToUInt32(array, 0);
			dialogInfo2.IsVisible = num4 != 0 && num4 != uint.MaxValue;
			if (!dialogInfo2.IsVisible)
			{
				return dialogInfo2;
			}
			for (int j = 4; j <= 12; j += 4)
			{
				Class22.ReadProcessMemory(num2, num3 + (uint)j, array, 4, ref int_);
				int num5 = BitConverter.ToInt32(array, 0);
				if (num5 > 0 && num5 <= 6)
				{
					dialogInfo2.NumMessage = num5;
					break;
				}
			}
			if (dialogInfo2.NumMessage <= 0 || dialogInfo2.NumMessage > 6)
			{
				dialogInfo2.IsVisible = false;
				return dialogInfo2;
			}
			dialogInfo2.InfoText = Class90.DialogTypeB.GetDialogText(account);
			dialogInfo2.InfoLen = dialogInfo2.InfoText?.Length ?? 0;
			dialogInfo2.Messages = new string[dialogInfo2.NumMessage];
			for (int k = 0; k < dialogInfo2.NumMessage; k++)
			{
				dialogInfo2.Messages[k] = Class90.smethod_3(account, k, 1, byte.MaxValue);
			}
		}
		catch (Exception)
		{
			dialogInfo2.IsVisible = false;
		}
		return dialogInfo2;
	}

	private string method_32()
	{
		try
		{
			if (method_39().int_140 == 0)
			{
				return "";
			}
			int num = method_25();
			if (num == 0)
			{
				return "";
			}
			uint num2 = Class22.smethod_30(6911384u, num);
			if (num2 != 0)
			{
				uint uint_ = num2 + 4788;
				byte[] array = new byte[512];
				int int_ = 0;
				if (Class22.ReadProcessMemory(num, uint_, array, 512, ref int_))
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<color=green>");
					for (int i = 0; i < int_ && array[i] != 0; i++)
					{
						if (array[i] == 2)
						{
							stringBuilder.Append("<color=yellow>");
							i += 3;
						}
						else if (array[i] == 3)
						{
							stringBuilder.Append("<color=green>");
						}
						else if (array[i] != 0)
						{
							stringBuilder.Append((char)array[i]);
						}
					}
					string text = stringBuilder.ToString();
					if (!string.IsNullOrEmpty(text) && text.Length > 13)
					{
						return text;
					}
				}
			}
			uint num3 = Class22.smethod_30(6927704u, num);
			if (num3 != 0)
			{
				uint uint_2 = num3 + 2644;
				byte[] array2 = new byte[512];
				int int_2 = 0;
				if (Class22.ReadProcessMemory(num, uint_2, array2, 512, ref int_2))
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder2.Append("<color=green>");
					for (int j = 0; j < int_2 && array2[j] != 0; j++)
					{
						if (array2[j] == 2)
						{
							stringBuilder2.Append("<color=yellow>");
							j += 3;
						}
						else if (array2[j] == 3)
						{
							stringBuilder2.Append("<color=green>");
						}
						else if (array2[j] != 0)
						{
							stringBuilder2.Append((char)array2[j]);
						}
					}
					string text2 = stringBuilder2.ToString();
					if (!string.IsNullOrEmpty(text2) && text2.Length > 13)
					{
						return text2;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return "";
	}

	private bool method_33(int int_4, bool bool_3 = false)
	{
		try
		{
			if (int_4 < 0)
			{
				int_4 = 0;
			}
			CharacterAccountConfig characterAccountConfig = method_39();
			if (characterAccountConfig.int_140 == 0)
			{
				return false;
			}
			DialogInfo dialogInfo = (bool_3 ? method_31() : method_30());
			if (dialogInfo.IsVisible && dialogInfo.NumMessage > 0)
			{
				if (int_4 >= dialogInfo.NumMessage)
				{
					int_4 = 0;
				}
				int num = Class90.smethod_0(characterAccountConfig);
				if (num < 0)
				{
					int num2 = Class90.smethod_1(characterAccountConfig, 0);
					int num3 = Class90.smethod_1(characterAccountConfig, 1);
					if (num2 > 0 && num2 == dialogInfo.NumMessage)
					{
						num = 0;
					}
					else if (num3 > 0 && num3 == dialogInfo.NumMessage)
					{
						num = 1;
					}
					else if (num2 > 0)
					{
						num = 0;
					}
					else if (num3 > 0)
					{
						num = 1;
					}
				}
				if (dialogInfo.Messages != null && dialogInfo.Messages.Length != 0)
				{
					for (int i = 0; i < dialogInfo.Messages.Length; i++)
					{
						string text = dialogInfo.Messages[i] ?? "";
						Class0.smethod_2(text);
					}
				}
				bool flag = false;
				if (num >= 0)
				{
					flag = Class71.smethod_59(characterAccountConfig, int_4, num);
				}
				if (!flag)
				{
					flag = Class71.smethod_59(characterAccountConfig, int_4, 0);
				}
				if (!flag)
				{
					method_61("<color=white>[TBTkeoxe] :Thử click với DialogType 1...");
					flag = Class71.smethod_59(characterAccountConfig, int_4, 1);
				}
				if (!flag)
				{
					method_61("<color=white>[TBTkeoxe] :Thử click với NpcDialogMenuManager.SelectMenuEntry...");
					flag = Class90.smethod_5(characterAccountConfig, int_4);
				}
				if (flag)
				{
					method_61("<color=green>[TBTkeoxe] :click menu thành công");
					Thread.Sleep(100);
				}
				else
				{
					method_61($"<color=red>[TBTkeoxe] :Không thể click vào menu entry {int_4} với tất cả các cách!");
				}
				return flag;
			}
			method_61("<color=red>[TBTkeoxe] :Dialog không hiển thị hoặc không có message!");
			return false;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi click dialog menu: " + ex.Message);
			return false;
		}
	}

	private PrizeInfo method_34()
	{
		PrizeInfo prizeInfo = new PrizeInfo
		{
			IsVisible = false
		};
		try
		{
			CharacterAccountConfig account = method_39();
			if (account.int_140 == 0)
			{
				return prizeInfo;
			}
			int num = Class90.smethod_0(account);
			bool flag = Class90.ModalDialogTextBox.IsDialogOpen(account);
			string text = "";
			if (flag)
			{
				text = Class90.ModalDialogTextBox.GetDialogText(account);
			}
			else
			{
				switch (num)
				{
				case 0:
					text = Class90.DialogTypeA.GetDialogText(account, 512);
					break;
				case 1:
					text = Class90.DialogTypeB.GetDialogText(account);
					break;
				}
			}
			bool flag2;
			if (!(flag2 = !string.IsNullOrEmpty(text) && (text.IndexOf("Phần thưởng nhiệm vụ", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("PhÇn th\u00adëng nhiÖm vô", StringComparison.OrdinalIgnoreCase) >= 0)) && !flag && num < 0)
			{
				uint num2 = Class22.smethod_30(6927688u, method_25());
				if (num2 != 0)
				{
					int int_ = 0;
					byte[] array = new byte[4];
					Class22.ReadProcessMemory(method_25(), num2, array, 4, ref int_);
					uint num3 = BitConverter.ToUInt32(array, 0);
					prizeInfo.IsVisible = num3 != 0;
				}
				if (!prizeInfo.IsVisible)
				{
					return prizeInfo;
				}
			}
			else
			{
				prizeInfo.IsVisible = flag2 || flag || num >= 0;
			}
			if (!prizeInfo.IsVisible)
			{
				return prizeInfo;
			}
			int num4 = 0;
			int num5 = num;
			if (num < 0)
			{
				num5 = 0;
			}
			num4 = Class90.smethod_1(account, num5);
			if (num4 <= 0 && num5 == 0)
			{
				num4 = Class90.smethod_1(account, 1);
				if (num4 > 0)
				{
					num5 = 1;
				}
			}
			if (num4 > 0 && num4 <= 10)
			{
				for (int i = 0; i < Math.Min(3, num4); i++)
				{
					string text2 = Class90.smethod_3(account, i, num5, 128);
					prizeInfo.Prizes[i] = new PrizeItem
					{
						Text = (text2 ?? ""),
						Icon = "",
						ItemId = 0u
					};
					uint num6 = ((num5 == 0) ? Class53.memorySignatureScanConfig_147.uint_0 : Class53.memorySignatureScanConfig_149.uint_0);
					uint num7 = ((num5 == 0) ? Class53.memorySignatureScanConfig_148.uint_0 : Class53.memorySignatureScanConfig_150.uint_0);
					if (account.uint_7 == 0 || num6 == 0 || num7 == 0)
					{
						continue;
					}
					int int_2 = 0;
					byte[] array2 = new byte[4];
					Class22.ReadProcessMemory(account.int_140, account.uint_7 + num6, array2, 4, ref int_2);
					uint num8 = BitConverter.ToUInt32(array2, 0);
					if (num8 == 0)
					{
						continue;
					}
					uint uint_ = num8 + num7 + (Class53.memorySignatureScanConfig_146.uint_0 - 4);
					Class22.ReadProcessMemory(account.int_140, uint_, array2, 4, ref int_2);
					uint num9 = BitConverter.ToUInt32(array2, 0);
					uint uint_2 = num9 + (uint)(i * 4);
					Class22.ReadProcessMemory(account.int_140, uint_2, array2, 4, ref int_2);
					uint num10 = BitConverter.ToUInt32(array2, 0);
					if (num10 == 0)
					{
						continue;
					}
					for (int j = 0; j <= 100; j += 4)
					{
						uint uint_3 = num10 + (uint)j;
						Class22.ReadProcessMemory(account.int_140, uint_3, array2, 4, ref int_2);
						uint num11 = BitConverter.ToUInt32(array2, 0);
						if (num11 == 0 || num11 >= 50000 || num11 == uint.MaxValue || num11 == 4294967294u)
						{
							continue;
						}
						string text3 = Class83.smethod_8(account, num11);
						if (!string.IsNullOrEmpty(text3) && text3.Length >= 2 && text3.Length <= 100)
						{
							prizeInfo.Prizes[i].ItemId = num11;
							if (string.IsNullOrEmpty(prizeInfo.Prizes[i].Text))
							{
								prizeInfo.Prizes[i].Text = text3;
							}
							break;
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi đọc KUiPrizeSel: " + ex.Message);
			prizeInfo.IsVisible = false;
		}
		return prizeInfo;
	}

	private bool method_35(int int_4)
	{
		try
		{
			if (int_4 >= 0 && int_4 < 3)
			{
				CharacterAccountConfig characterAccountConfig = method_39();
				if (characterAccountConfig.int_140 == 0)
				{
					return false;
				}
				PrizeInfo prizeInfo = method_34();
				if (!prizeInfo.IsVisible)
				{
					return false;
				}
				int num = Class90.smethod_0(characterAccountConfig);
				if (num < 0)
				{
					int num2 = Class90.smethod_1(characterAccountConfig, 0);
					if (num2 > 0)
					{
						num = 0;
					}
					else
					{
						int num3 = Class90.smethod_1(characterAccountConfig, 1);
						if (num3 > 0)
						{
							num = 1;
						}
					}
				}
				if (num < 0)
				{
					return false;
				}
				int num4 = Class90.smethod_1(characterAccountConfig, num);
				if (int_4 >= num4)
				{
					int_4 = 0;
				}
				bool result;
				if (result = Class90.smethod_5(characterAccountConfig, int_4))
				{
					method_61($"<color=green>[TBTkeoxe] :Đã chọn phần thưởng {int_4 + 1}!");
					Thread.Sleep(100);
				}
				else
				{
					method_61($"<color=red>[TBTkeoxe] :Không thể click phần thưởng {int_4 + 1}!");
				}
				return result;
			}
			return false;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi click phần thưởng: " + ex.Message);
			return false;
		}
	}

	private YeSouBoxInfo method_36()
	{
		YeSouBoxInfo yeSouBoxInfo = new YeSouBoxInfo
		{
			IsVisible = false,
			HasItem = false
		};
		try
		{
			uint num = Class22.smethod_30(6910100u, method_25());
			if (num == 0)
			{
				return yeSouBoxInfo;
			}
			int int_ = 0;
			byte[] array = new byte[4];
			Class22.ReadProcessMemory(method_25(), num, array, 4, ref int_);
			uint num2 = BitConverter.ToUInt32(array, 0);
			yeSouBoxInfo.IsVisible = num2 != 0;
			if (!yeSouBoxInfo.IsVisible)
			{
				return yeSouBoxInfo;
			}
			Class22.ReadProcessMemory(method_25(), num + 16, array, 4, ref int_);
			uint num3 = BitConverter.ToUInt32(array, 0);
			yeSouBoxInfo.HasItem = num3 != 0;
		}
		catch
		{
			yeSouBoxInfo.IsVisible = false;
		}
		return yeSouBoxInfo;
	}

	private bool method_37()
	{
		try
		{
			CharacterAccountConfig characterAccountConfig = method_39();
			if (characterAccountConfig.int_140 == 0)
			{
				return false;
			}
			YeSouBoxInfo yeSouBoxInfo = method_36();
			if (!yeSouBoxInfo.IsVisible)
			{
				return false;
			}
			bool result;
			if (result = Class90.smethod_5(characterAccountConfig, 0))
			{
				method_61("<color=green>[TBTkeoxe] :Đã xác nhận hộp dã tẩu!");
				Thread.Sleep(100);
			}
			else
			{
				int num = Class90.smethod_1(characterAccountConfig, 0);
				if (num > 0 && (result = Class90.smethod_5(characterAccountConfig, num - 1)))
				{
					method_61("<color=green>[TBTkeoxe] :Đã xác nhận hộp dã tẩu!");
					Thread.Sleep(100);
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi xác nhận hộp dã tẩu: " + ex.Message);
			return false;
		}
	}

	private ShopInfo method_38()
	{
		ShopInfo shopInfo = new ShopInfo();
		shopInfo.IsVisible = false;
		shopInfo.ObjCount = 0;
		shopInfo.Items = new ShopItem[0];
		ShopInfo shopInfo2 = shopInfo;
		try
		{
			CharacterAccountConfig characterAccountConfig = method_39();
			if (characterAccountConfig.int_140 == 0)
			{
				return shopInfo2;
			}
			uint num = Class22.smethod_30(6906976u, method_25());
			if (num == 0)
			{
				return shopInfo2;
			}
			int int_ = 0;
			byte[] array = new byte[4];
			Class22.ReadProcessMemory(method_25(), num, array, 4, ref int_);
			uint num2 = BitConverter.ToUInt32(array, 0);
			shopInfo2.IsVisible = num2 != 0;
			if (!shopInfo2.IsVisible)
			{
				return shopInfo2;
			}
			for (int i = 4; i <= 16; i += 4)
			{
				Class22.ReadProcessMemory(method_25(), num + (uint)i, array, 4, ref int_);
				int num3 = BitConverter.ToInt32(array, 0);
				if (num3 > 0 && num3 < 1000)
				{
					shopInfo2.ObjCount = num3;
					break;
				}
			}
			if (shopInfo2.ObjCount <= 0)
			{
				return shopInfo2;
			}
			List<ShopItem> list = new List<ShopItem>();
			uint num4 = characterAccountConfig.uint_7 + Class53.memorySignatureScanConfig_19.uint_0;
			if (num4 != 0)
			{
				Class22.ReadProcessMemory(characterAccountConfig.int_140, Class53.memorySignatureScanConfig_11.uint_0, array, 4, ref int_);
				uint num5 = BitConverter.ToUInt32(array, 0);
				if (num5 != 0)
				{
					Class22.ReadProcessMemory(characterAccountConfig.int_140, num5 + Class53.memorySignatureScanConfig_18.uint_0, array, 4, ref int_);
					uint num6 = BitConverter.ToUInt32(array, 0);
					if (num6 != 0 && num6 < 10000 && num6 != uint.MaxValue)
					{
						Class22.ReadProcessMemory(characterAccountConfig.int_140, num4 + Class53.memorySignatureScanConfig_20.uint_0 - 4, array, 4, ref int_);
						uint num7 = BitConverter.ToUInt32(array, 0);
						uint num8 = 0u;
						if (num6 != 0 && num6 <= 10000)
						{
							Class22.ReadProcessMemory(characterAccountConfig.int_140, num7 + num6 * 4, array, 4, ref int_);
							num8 = BitConverter.ToUInt32(array, 0);
						}
						if (num8 != 0 && num8 != uint.MaxValue)
						{
							for (uint num9 = 0u; num9 < Math.Min(num6, (uint)shopInfo2.ObjCount); num9++)
							{
								Class22.ReadProcessMemory(characterAccountConfig.int_140, num8 + num9 * 4, array, 4, ref int_);
								uint num10 = BitConverter.ToUInt32(array, 0);
								if (num10 == 0 || num10 == uint.MaxValue)
								{
									continue;
								}
								Class22.ReadProcessMemory(characterAccountConfig.int_140, num10 + 36, array, 4, ref int_);
								uint num11 = BitConverter.ToUInt32(array, 0);
								if (num11 == 0 || num11 >= 50000)
								{
									continue;
								}
								string text = Class83.smethod_8(characterAccountConfig, num11);
								if (!string.IsNullOrEmpty(text))
								{
									uint num12 = Class22.smethod_30(Class53.memorySignatureScanConfig_105.uint_0, characterAccountConfig.int_140);
									if (num12 != 0)
									{
										uint num13 = num12 + num11 * Class53.memorySignatureScanConfig_106.uint_0;
										int genre = Class83.smethod_9(characterAccountConfig, num11);
										int level = (int)Class22.smethod_30(num13 + Class53.memorySignatureScanConfig_114.uint_0, characterAccountConfig.int_140);
										int series = (int)Class22.smethod_30(num13 + Class53.memorySignatureScanConfig_115.uint_0, characterAccountConfig.int_140);
										list.Add(new ShopItem
										{
											ItemId = num11,
											ItemName = text,
											Price = 0,
											Genre = genre,
											Detail = 0,
											Particular = 0,
											Level = level,
											Series = series
										});
									}
								}
							}
						}
					}
				}
			}
			shopInfo2.Items = list.ToArray();
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi đọc KUiShop: " + ex.Message);
			shopInfo2.IsVisible = false;
		}
		return shopInfo2;
	}

	private CharacterAccountConfig method_39()
	{
		if (characterAccountConfig_0.int_140 != 0)
		{
			return characterAccountConfig_0;
		}
		CharacterAccountConfig result = default(CharacterAccountConfig);
		if (method_25() == 0)
		{
		}
		return result;
	}

	private int method_40()
	{
		try
		{
			int int_ = 0;
			byte[] array = new byte[4];
			Class22.ReadProcessMemory(method_25(), Class53.memorySignatureScanConfig_27.uint_0, array, 4, ref int_);
			return BitConverter.ToInt32(array, 0);
		}
		catch
		{
			return 0;
		}
	}

	private bool method_41(int int_4)
	{
		try
		{
			CharacterAccountConfig characterAccountConfig = method_39();
			if (characterAccountConfig.int_140 == 0)
			{
				return false;
			}
			int num = method_40();
			if (num == int_4)
			{
				return true;
			}
			uint[] array = Class35.smethod_30(characterAccountConfig);
			if (array != null && array.Length >= 2)
			{
				uint[] array2 = method_46(num, array);
				if (array2 != null && array2.Length >= 2 && array2[0] != 0 && array2[1] != 0)
				{
					long num2 = Class61.smethod_18(array, array2);
					if (num2 >= 11250L)
					{
						method_59($"ChangeMap: Di chuyển đến Xa phu (cách {Math.Sqrt(num2):F0} pixels)...");
						method_61($"<color=yellow>[TBTkeoxe] :Đang di chuyển đến Xa phu (cách {Math.Sqrt(num2):F0} pixels)...");
						if (!method_43(array2))
						{
							method_59("ChangeMap: Không thể di chuyển đến Xa phu");
							return false;
						}
					}
					Thread.Sleep(300);
					Class35.smethod_10(characterAccountConfig, 0u);
					Thread.Sleep(500);
					if (Class27.smethod_7(characterAccountConfig, int_4))
					{
						method_59($"ChangeMap: Đã teleport đến map {int_4}");
						method_61($"<color=green>[TBTkeoxe] :Đã teleport đến map {int_4}");
						for (int i = 0; i < 50; i++)
						{
							Thread.Sleep(100);
							int num3 = method_40();
							if (num3 == int_4)
							{
								method_59($"ChangeMap: Đã đến map {int_4}");
								return true;
							}
						}
					}
					return false;
				}
				method_59($"ChangeMap: Không tìm thấy Xa phu ở map {num}");
				method_61($"<color=red>[TBTkeoxe] :Không tìm thấy Xa phu ở map {num}!");
				return false;
			}
			return false;
		}
		catch (Exception ex)
		{
			method_59($"ChangeMap: Lỗi khi di chuyển đến map {int_4}: {ex.Message}");
			return false;
		}
	}

	private bool method_42(uint[] uint_0, ref int int_4, out bool bool_3)
	{
		return method_44(uint_0, ref int_4, out bool_3);
	}

	private bool method_43(uint[] uint_0)
	{
		int int_ = 0;
		bool bool_ = false;
		return method_44(uint_0, ref int_, out bool_);
	}

	private bool method_44(uint[] uint_0, ref int int_4, out bool bool_3)
	{
		bool_3 = false;
		try
		{
			if (uint_0 != null && uint_0.Length >= 2 && uint_0[0] != 0 && uint_0[1] != 0)
			{
				CharacterAccountConfig characterAccountConfig = method_39();
				if (characterAccountConfig.int_140 == 0)
				{
					return false;
				}
				uint[] array = Class35.smethod_30(characterAccountConfig);
				if (array != null && array.Length >= 2 && array[0] != 0 && array[1] != 0)
				{
					uint num = Class35.smethod_0(array, uint_0);
					Math.Sqrt(num);
					if (num < 10000)
					{
						return true;
					}
					Class71.smethod_61(characterAccountConfig, uint_0);
					method_61("<color=yellow>[TBTkeoxe] :Đã gửi lệnh di chuyển...");
					uint[] array2 = new uint[2]
					{
						array[0],
						array[1]
					};
					int num2 = 0;
					int num3 = 0;
					int num4 = -1;
					int num5 = 0;
					double num7;
					while (true)
					{
						if (num5 < 400)
						{
							Thread.Sleep(100);
							uint[] array3 = Class35.smethod_30(characterAccountConfig);
							if (array3 != null && array3.Length >= 2 && array3[0] != 0 && array3[1] != 0)
							{
								uint num6 = Class35.smethod_0(array3, uint_0);
								num7 = Math.Sqrt(num6);
								if (num6 < 10000)
								{
									break;
								}
								if (num5 % 15 == 0 && num5 > 0)
								{
									uint num8 = Class35.smethod_0(array2, array3);
									double num9 = Math.Sqrt(num8);
									if (num9 < 200.0)
									{
										if (num4 != num5)
										{
											num2++;
											num4 = num5;
										}
										int_4 = num2;
										method_61($"<color=yellow>[TBTkeoxe] :Phát hiện kẹt (lần {num2}), đang xử lý...");
										bool flag = false;
										if (num2 <= 2)
										{
											uint[] array4 = new uint[2]
											{
												(array3[0] + uint_0[0]) / 2,
												(array3[1] + uint_0[1]) / 2
											};
											method_61($"<color=yellow>[TBTkeoxe] :Thử di chuyển đến vị trí trung gian [{array4[0]}, {array4[1]}]...");
											Class71.smethod_61(characterAccountConfig, array4);
											Thread.Sleep(1000);
											uint[] array5 = Class35.smethod_30(characterAccountConfig);
											if (array5 != null && array5.Length >= 2)
											{
												uint num10 = Class35.smethod_0(array3, array5);
												if (num10 > 500)
												{
													method_61("<color=green>[TBTkeoxe] :Đã thoát khỏi kẹt bằng vị trí trung gian!");
													flag = true;
													bool_3 = true;
													array2[0] = array5[0];
													array2[1] = array5[1];
													num3 = 0;
													num4 = -1;
													uint num11 = Class35.smethod_0(array3, uint_0);
													uint num12 = Class35.smethod_0(array5, uint_0);
													if (num11 > num12 + 1000)
													{
														num2 = 0;
														int_4 = 0;
														method_61("<color=green>[TBTkeoxe] :Đã tiến gần đến đích, reset counter kẹt!");
													}
												}
											}
										}
										if (!flag && num2 <= 4)
										{
											int num13 = (int)(array3[0] - uint_0[0]);
											int num14 = (int)(array3[1] - uint_0[1]);
											double num15 = Math.Sqrt(num13 * num13 + num14 * num14);
											if (num15 > 0.0)
											{
												uint[] array6 = new uint[2]
												{
													(uint)(array3[0] + (int)((double)num13 / num15 * 500.0)),
													(uint)(array3[1] + (int)((double)num14 / num15 * 500.0))
												};
												method_61($"<color=yellow>[TBTkeoxe] :Thử di chuyển ngược lại [{array6[0]}, {array6[1]}] để thoát kẹt...");
												Class71.smethod_61(characterAccountConfig, array6);
												Thread.Sleep(2000);
												method_61("<color=yellow>[TBTkeoxe] :Thử lại di chuyển đến đích...");
												Class71.smethod_61(characterAccountConfig, uint_0);
												Thread.Sleep(1000);
												uint[] array7 = Class35.smethod_30(characterAccountConfig);
												if (array7 != null && array7.Length >= 2)
												{
													uint num16 = Class35.smethod_0(array3, array7);
													if (num16 > 300)
													{
														method_61("<color=green>[TBTkeoxe] :Đã thoát khỏi kẹt bằng cách di chuyển ngược lại!");
														flag = true;
														array2[0] = array7[0];
														array2[1] = array7[1];
														num3 = 0;
														num4 = -1;
														uint num17 = Class35.smethod_0(array3, uint_0);
														uint num18 = Class35.smethod_0(array7, uint_0);
														if (num17 > num18 + 1000)
														{
															num2 = 0;
															int_4 = 0;
															method_61("<color=green>[TBTkeoxe] :Đã tiến gần đến đích, reset counter kẹt!");
														}
													}
												}
											}
										}
										if (!flag)
										{
											if (num3 >= 3)
											{
												method_61("<color=red>[TBTkeoxe] :Đã retry quá nhiều lần, không thể di chuyển đến vị trí!");
												return false;
											}
											method_61($"<color=yellow>[TBTkeoxe] :Gửi lại lệnh di chuyển đến đích (retry {num3 + 1}/{3})...");
											Class71.smethod_61(characterAccountConfig, uint_0);
											num3++;
											array2[0] = array3[0];
											array2[1] = array3[1];
										}
									}
									else if (num9 >= 400.0)
									{
										array2[0] = array3[0];
										array2[1] = array3[1];
										num2 = 0;
										int_4 = 0;
										num3 = 0;
										num4 = -1;
									}
								}
								if (num5 % 20 == 0 && num5 > 0 && num != 0 && num6 < num)
								{
								}
							}
							num5++;
							continue;
						}
						method_61("<color=red>[TBTkeoxe] :Timeout khi di chuyển đến vị trí!");
						return false;
					}
					method_61($"<color=green>[TBTkeoxe] :Đã đến vị trí! Khoảng cách={num7:F0} pixels");
					return true;
				}
				method_61("<color=red>[TBTkeoxe] :Không thể đọc vị trí ban đầu!");
				return false;
			}
			return false;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi di chuyển: " + ex.Message);
			return false;
		}
	}

	private bool method_45()
	{
		try
		{
			CharacterAccountConfig characterAccountConfig = method_39();
			if (characterAccountConfig.int_140 == 0)
			{
				method_61("<color=red>[TBTkeoxe] :Không thể lấy thông tin account!");
				return false;
			}
			int num = method_40();
			method_61("<color=yellow>[TBTkeoxe] :Đang mở thần hành phù để tìm maps thành thị...");
			int[] array = new int[10] { 1, 11, 30, 31, 36, 37, 78, 80, 162, 176 };
			string[] array2 = new string[10] { "Phượng Tường|Ph\u00adîng T\u00adêng", "Thành Đô|Thµnh §«", "Phúc Thành|Phóc Thµnh|Vô Danh Thành|V« Danh Thµnh", "Việt Thành|ViÖt Thµnh", "Khánh Hòa Thành|Kh\u00b8nh Hßa Thµnh", "Biện Kinh|BiÖn Kinh", "Tương Dương|T\u00ad¬ng D\u00ad¬ng", "Dương Châu|D\u00ad¬ng Ch©u", "Đại Lý|§¹i Lý", "Lâm An|L©m An" };
			string[] array3 = new string[4] { "Thần Hành Phù", "ThÇn Hµnh Phï", "Thần hành phù", "ThÇn hµnh phï" };
			bool flag = false;
			string[] array4 = array3;
			foreach (string text in array4)
			{
				if (Class71.smethod_44(characterAccountConfig, text))
				{
					method_61("<color=green>[TBTkeoxe] :Đã tìm thấy và click " + text + "!");
					flag = true;
					Thread.Sleep(800);
					break;
				}
			}
			if (!flag)
			{
				method_61("<color=red>[TBTkeoxe] :Không tìm thấy thần hành phù trong hành trang!");
				return false;
			}
			DialogInfo dialogInfo = method_30();
			if (!dialogInfo.IsVisible || dialogInfo.NumMessage <= 0)
			{
				dialogInfo = method_31();
			}
			if (dialogInfo.IsVisible && dialogInfo.NumMessage > 0)
			{
				List<int> list = new List<int>();
				List<int> list2 = new List<int>();
				for (int j = 0; j < dialogInfo.NumMessage && j < dialogInfo.Messages.Length; j++)
				{
					string text2 = dialogInfo.Messages[j] ?? "";
					string text3 = Class0.smethod_2(text2);
					for (int k = 0; k < array2.Length && k < array.Length; k++)
					{
						string[] array5 = array2[k].Split('|');
						string[] array6 = array5;
						foreach (string value in array6)
						{
							string value2 = Class0.smethod_2(value);
							if (text2.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf(value2, StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf(value2, StringComparison.OrdinalIgnoreCase) >= 0)
							{
								if (!list.Contains(array[k]))
								{
									list.Add(array[k]);
									list2.Add(j);
									method_61($"<color=green>[TBTkeoxe] :Tìm thấy map thành thị: MapID={array[k]}, MenuIndex={j}, Text={text3}");
								}
								break;
							}
						}
					}
				}
				if (list.Count == 0)
				{
					method_61("<color=red>[TBTkeoxe] :Không tìm thấy maps thành thị trong menu!");
					return false;
				}
				int num2 = -1;
				int num3 = -1;
				if (list.Contains(num))
				{
					int index = list.IndexOf(num);
					num2 = num;
					num3 = list2[index];
					method_61($"<color=yellow>[TBTkeoxe] :Chọn map hiện tại: MapID={num2}");
				}
				else
				{
					Random random = new Random();
					int index2 = random.Next(list.Count);
					num2 = list[index2];
					num3 = list2[index2];
					method_61($"<color=yellow>[TBTkeoxe] :Chọn map ngẫu nhiên: MapID={num2}");
				}
				method_61($"<color=yellow>[TBTkeoxe] :Đang click menu entry {num3} để teleport đến map {num2}...");
				if (Class90.smethod_5(characterAccountConfig, num3))
				{
					Thread.Sleep(1000);
					DialogInfo dialogInfo2 = method_30();
					if (!dialogInfo2.IsVisible || dialogInfo2.NumMessage <= 0)
					{
						dialogInfo2 = method_31();
					}
					if (dialogInfo2.IsVisible && dialogInfo2.NumMessage > 0)
					{
						int num4 = -1;
						for (int m = 0; m < dialogInfo2.NumMessage && m < dialogInfo2.Messages.Length; m++)
						{
							string text4 = dialogInfo2.Messages[m] ?? "";
							string text5 = Class0.smethod_2(text4);
							if (text4.IndexOf("Trung Tâm", StringComparison.OrdinalIgnoreCase) >= 0 || text4.IndexOf("Tâm", StringComparison.OrdinalIgnoreCase) >= 0 || text5.IndexOf("Trung T©m", StringComparison.OrdinalIgnoreCase) >= 0 || text5.IndexOf("T©m", StringComparison.OrdinalIgnoreCase) >= 0 || text4.IndexOf("Center", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								num4 = m;
								method_61($"<color=green>[TBTkeoxe] :Tìm thấy menu Trung Tâm tại index {m}");
								break;
							}
						}
						if (num4 >= 0)
						{
							Class90.smethod_5(characterAccountConfig, num4);
							Thread.Sleep(1500);
						}
						else
						{
							method_61("<color=yellow>[TBTkeoxe] :Không tìm thấy menu Trung Tâm, chọn menu đầu tiên...");
							Class90.smethod_5(characterAccountConfig, 0);
							Thread.Sleep(1500);
						}
					}
					Thread.Sleep(2000);
					int num5 = method_40();
					if (num5 != num2 && (num5 == num || num5 <= 0))
					{
						method_61($"<color=yellow>[TBTkeoxe] :Chưa teleport (MapID hiện tại: {num5}, mong đợi: {num2})");
						return false;
					}
					method_61($"<color=green>[TBTkeoxe] :Đã teleport đến map {num5}!");
					return true;
				}
				method_61("<color=red>[TBTkeoxe] :Không thể click menu entry!");
				return false;
			}
			method_61("<color=red>[TBTkeoxe] :Không thể đọc dialog menu từ thần hành phù!");
			return false;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi sử dụng thần hành phù: " + ex.Message);
			return false;
		}
	}

	private uint[] method_46(int int_4, uint[] uint_0)
	{
		try
		{
			if (uint_0 != null && uint_0.Length >= 2 && uint_0[0] != 0 && uint_0[1] != 0)
			{
				string[] array = new string[8] { "Vận Tiêu", "VËn Tiªu", "Xa phu", "Xa Phu", "Bến Tàu", "BÕn Tµu", "Vận tiêu", "VËn tiªu" };
				uint[] array2 = null;
				long num = -1L;
				string[] array3 = array;
				foreach (string text in array3)
				{
					string text2 = Class0.smethod_2(text);
					uint[] array4 = Class42.smethod_11(uint_0, int_4, text2, bool_0: false);
					if (array4 != null && array4.Length >= 2 && array4[0] != 0 && array4[1] != 0)
					{
						long num2 = Class35.smethod_0(uint_0, array4);
						if (array2 == null || num < 0L || num2 < num)
						{
							array2 = array4;
							num = num2;
						}
					}
					array4 = Class42.smethod_11(uint_0, int_4, text, bool_0: false);
					if (array4 != null && array4.Length >= 2 && array4[0] != 0 && array4[1] != 0)
					{
						long num3 = Class35.smethod_0(uint_0, array4);
						if (array2 == null || num < 0L || num3 < num)
						{
							array2 = array4;
							num = num3;
						}
					}
				}
				if (array2 != null)
				{
					method_61($"<color=green>[TBTkeoxe] :Tìm thấy Xa phu gần nhất tại [{array2[0]}, {array2[1]}] (khoảng cách={Math.Sqrt(num):F0} pixels)");
				}
				return array2;
			}
			return null;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi tìm Xa phu: " + ex.Message);
			return null;
		}
	}

	private bool method_47(int int_4)
	{
		try
		{
			CharacterAccountConfig characterAccountConfig = method_39();
			if (characterAccountConfig.int_140 == 0)
			{
				method_61("<color=red>[TBTkeoxe] :Không thể lấy thông tin account!");
				return false;
			}
			uint[] array = method_48(int_4);
			if (array != null && array.Length >= 2 && array[0] != 0 && array[1] != 0)
			{
				method_61($"<color=yellow>[TBTkeoxe] :Đang teleport đến trung tâm map [{array[0]}, {array[1]}]...");
				uint[] array2 = Class35.smethod_30(characterAccountConfig);
				if (array2 == null || array2.Length < 2)
				{
					array2 = new uint[2];
				}
				method_61("<color=yellow>[TBTkeoxe] :Thử teleport bằng MapNavigationManager.TeleportToMap...");
				bool result;
				if (result = Class27.smethod_7(characterAccountConfig, int_4, null, array))
				{
					method_61("<color=green>[TBTkeoxe] :Đã gửi lệnh teleport!");
					Thread.Sleep(2500);
					uint[] array3 = Class35.smethod_30(characterAccountConfig);
					if (array3 != null && array3.Length >= 2 && array3[0] != 0 && array3[1] != 0)
					{
						uint num = Class35.smethod_0(array3, array);
						uint num2 = Class35.smethod_0(array3, array2);
						if (num < 50000 || num2 > 10000)
						{
							method_61($"<color=green>[TBTkeoxe] :Đã teleport thành công! (khoảng cách đến trung tâm={Math.Sqrt(num):F0} pixels)");
							return true;
						}
					}
				}
				method_61("<color=yellow>[TBTkeoxe] :Thử teleport bằng menu path...");
				string[] array4 = new string[4] { "Trung Tâm", "Trung Tam", "Trung tâm", "Center" };
				string[] array5 = array4;
				int num3 = 0;
				uint num4;
				while (true)
				{
					if (num3 < array5.Length)
					{
						string text = array5[num3];
						string string_ = Class0.smethod_2(text);
						if (Class27.smethod_5(characterAccountConfig, string_))
						{
							method_61("<color=green>[TBTkeoxe] :Đã gửi lệnh teleport qua menu '" + text + "'!");
							Thread.Sleep(2500);
							uint[] array6 = Class35.smethod_30(characterAccountConfig);
							if (array6 != null && array6.Length >= 2 && array6[0] != 0 && array6[1] != 0)
							{
								num4 = Class35.smethod_0(array6, array);
								uint num5 = Class35.smethod_0(array6, array2);
								if (num4 < 50000 || num5 > 10000)
								{
									break;
								}
							}
						}
						num3++;
						continue;
					}
					method_61("<color=yellow>[TBTkeoxe] :Thử teleport với các direction hint phổ biến...");
					string[] array7 = new string[5] { "b¾c", "nam", "®«ng", "t©y", "t©m" };
					string[] array8 = array7;
					int num6 = 0;
					string text2;
					uint num7;
					while (true)
					{
						if (num6 < array8.Length)
						{
							text2 = array8[num6];
							if (Class27.smethod_7(characterAccountConfig, int_4, text2, array))
							{
								method_61("<color=green>[TBTkeoxe] :Đã gửi lệnh teleport với direction '" + text2 + "'!");
								Thread.Sleep(2500);
								uint[] array9 = Class35.smethod_30(characterAccountConfig);
								if (array9 != null && array9.Length >= 2 && array9[0] != 0 && array9[1] != 0)
								{
									num7 = Class35.smethod_0(array9, array);
									uint num8 = Class35.smethod_0(array9, array2);
									if (num7 < 50000 || num8 > 10000)
									{
										break;
									}
								}
							}
							num6++;
							continue;
						}
						method_61("<color=yellow>[TBTkeoxe] :Đã thử nhiều cách teleport, có thể đang được xử lý...");
						return result;
					}
					method_61($"<color=green>[TBTkeoxe] :Đã teleport thành công với direction '{text2}'! (khoảng cách={Math.Sqrt(num7):F0} pixels)");
					return true;
				}
				method_61($"<color=green>[TBTkeoxe] :Đã teleport thành công qua menu! (khoảng cách={Math.Sqrt(num4):F0} pixels)");
				return true;
			}
			method_61("<color=red>[TBTkeoxe] :Không tìm thấy tọa độ trung tâm map!");
			return false;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi teleport: " + ex.Message);
			return false;
		}
	}

	private uint[] method_48(int int_4)
	{
		try
		{
			CharacterAccountConfig characterAccountConfig = method_39();
			if (characterAccountConfig.int_140 == 0)
			{
				return null;
			}
			uint[] array = Class35.smethod_30(characterAccountConfig);
			if (array == null || array.Length < 2)
			{
				array = new uint[2];
			}
			string[] array2 = new string[5] { "Trung Tâm", "Trung Tam", "Center", "Trung tâm", "trung tâm" };
			string[] array3 = array2;
			int num = 0;
			uint[] array4;
			while (true)
			{
				if (num < array3.Length)
				{
					string text = array3[num];
					string text2 = Class0.smethod_2(text);
					array4 = Class42.smethod_11(array, int_4, text2, bool_0: false);
					if (array4 == null || array4.Length < 2 || array4[0] == 0 || array4[1] == 0)
					{
						array4 = Class42.smethod_11(array, int_4, text, bool_0: false);
						if (array4 != null && array4.Length >= 2 && array4[0] != 0 && array4[1] != 0)
						{
							break;
						}
						num++;
						continue;
					}
					return array4;
				}
				uint[] array5 = Class42.smethod_12(int_4, "Trung Tâm");
				if (array5 != null && array5.Length >= 2 && array5[0] != 0 && array5[1] != 0)
				{
					return array5;
				}
				method_61("<color=yellow>[TBTkeoxe] :Không tìm thấy 'Trung Tâm' trong MapNavigationData, sử dụng tọa độ mặc định...");
				return new uint[2] { 1000u, 1000u };
			}
			return array4;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi lấy tọa độ trung tâm map: " + ex.Message);
			return null;
		}
	}

	private int method_49(int int_4)
	{
		return int_4;
	}

	private uint[] method_50(int int_4, int int_5)
	{
		try
		{
			CharacterAccountConfig characterAccountConfig = method_39();
			if (characterAccountConfig.int_140 == 0)
			{
				return null;
			}
			uint[] array = Class35.smethod_30(characterAccountConfig);
			if (array == null || array.Length < 2)
			{
				array = new uint[2];
			}
			int num = Class2.smethod_1(characterAccountConfig);
			if (num > 0 && num < 1000)
			{
				for (int i = 0; i < num; i++)
				{
					int num2 = Class2.smethod_6(characterAccountConfig, i);
					if (num2 == int_4)
					{
						method_61($"<color=green>[TBTkeoxe] :Tìm thấy NPC ID {int_4} trong memory (index {i})!");
						break;
					}
				}
			}
			method_61($"<color=yellow>[TBTkeoxe] :Không tìm thấy NPC ID {int_4} trong memory, cần implement đọc tọa độ từ entity data...");
			return null;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi lấy tọa độ NPC: " + ex.Message);
			return null;
		}
	}

	private bool method_51(uint[] uint_0)
	{
		try
		{
			CharacterAccountConfig characterAccountConfig = method_39();
			if (characterAccountConfig.int_140 == 0)
			{
				return false;
			}
			uint[] uint_1 = null;
			int num = Class2.smethod_15(characterAccountConfig, "", ref uint_1, 3, bool_0: false, 250000);
			if (num > 0 && uint_1 != null && uint_1.Length >= 2)
			{
				uint num2 = Class35.smethod_0(uint_1, uint_0);
				if (num2 > 250000)
				{
					num = 0;
				}
			}
			if (num <= 0)
			{
				method_61("<color=yellow>[TBTkeoxe] :Không tìm thấy NPC trong memory, thử click vào tọa độ...");
				Class71.smethod_61(characterAccountConfig, uint_0);
				Thread.Sleep(500);
				num = Class2.smethod_15(characterAccountConfig, "", ref uint_1, 3, bool_0: false, 250000);
			}
			if (num > 0)
			{
				Class90.smethod_8(characterAccountConfig);
				Thread.Sleep(100);
				Class35.smethod_10(characterAccountConfig, (uint)num);
				method_61($"<color=green>[TBTkeoxe] :Đã click vào NPC (EntityID: {num})!");
				Thread.Sleep(600);
				if (Class90.smethod_0(characterAccountConfig) >= 0)
				{
					string string_ = "Mua|Giao|Trao ®æi|Shop|ua d\u00adîc p";
					int num3 = Class90.smethod_6(characterAccountConfig, string_);
					if (num3 > 0)
					{
						method_61("<color=green>[TBTkeoxe] :Đã mở shop!");
						Thread.Sleep(1000);
						return true;
					}
				}
				return false;
			}
			method_61("<color=red>[TBTkeoxe] :Không thể tìm thấy NPC để mở shop!");
			return false;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi mở shop: " + ex.Message);
			return false;
		}
	}

	private bool method_52(ShopItem shopItem_0)
	{
		try
		{
			if (method_39().int_140 == 0)
			{
				return false;
			}
			method_61($"<color=yellow>[TBTkeoxe] :Đang mua item {shopItem_0.ItemName} (ID: {shopItem_0.ItemId}) từ shop...");
			method_61("<color=red>[TBTkeoxe] :Chức năng mua item từ shop chưa được implement!");
			return false;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi mua item từ shop: " + ex.Message);
			return false;
		}
	}

	private bool method_53()
	{
		try
		{
			CharacterAccountConfig characterAccountConfig = method_39();
			if (characterAccountConfig.int_140 == 0)
			{
				return false;
			}
			int num = Class83.smethod_4(characterAccountConfig);
			int num2 = 0;
			for (uint num3 = 1u; num3 < num; num3++)
			{
				if (Class83.smethod_7(characterAccountConfig, num3) != 0)
				{
					num2++;
				}
			}
			int num4 = num - num2;
			method_61($"<color=cyan>[TBTkeoxe] :Hành trang: {num2}/{num} slots đã dùng, còn {num4} slots trống");
			return num4 > 0;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi kiểm tra chỗ trống: " + ex.Message);
			return false;
		}
	}

	private bool method_54(int int_4, int int_5, out int int_6, out int int_7)
	{
		int_6 = -1;
		int_7 = -1;
		try
		{
			if (method_39().int_140 == 0)
			{
				return false;
			}
			if (method_53())
			{
				int_6 = 0;
				int_7 = 0;
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi tìm chỗ trống: " + ex.Message);
			return false;
		}
	}

	private bool method_55(PlayerItem playerItem_2)
	{
		try
		{
			if (method_39().int_140 == 0)
			{
				return false;
			}
			method_61($"<color=yellow>[TBTkeoxe] :Đang lấy item từ rương (Place: {playerItem_2.nPlace}, ID: {playerItem_2.nIdx})...");
			method_61("<color=red>[TBTkeoxe] :Chức năng lấy item từ rương chưa được implement!");
			return false;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi lấy item từ rương: " + ex.Message);
			return false;
		}
	}

	private bool method_56(PlayerItem playerItem_2)
	{
		try
		{
			if (method_39().int_140 == 0)
			{
				return false;
			}
			method_61($"<color=yellow>[TBTkeoxe] :Đang đặt item vào rương (ID: {playerItem_2.nIdx})...");
			method_61("<color=red>[TBTkeoxe] :Chức năng đặt item vào rương chưa được implement!");
			return false;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi đặt item vào rương: " + ex.Message);
			return false;
		}
	}

	private bool method_57(int int_4)
	{
		try
		{
			if (method_39().int_140 == 0)
			{
				return false;
			}
			method_61($"<color=yellow>[TBTkeoxe] :Đang rút {int_4} tiền từ ngân hàng...");
			method_61("<color=red>[TBTkeoxe] :Chức năng rút tiền từ ngân hàng chưa được implement!");
			return false;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi rút tiền: " + ex.Message);
			return false;
		}
	}

	private bool method_58(uint[] uint_0)
	{
		try
		{
			if (uint_0 != null && uint_0.Length >= 2 && uint_0[0] != 0 && uint_0[1] != 0)
			{
				CharacterAccountConfig characterAccountConfig = method_39();
				if (characterAccountConfig.int_140 == 0)
				{
					return false;
				}
				Thread.Sleep(300);
				string text = Class0.smethod_2("Dã Tẩu");
				uint[] uint_1 = null;
				int num = Class2.smethod_15(characterAccountConfig, text, ref uint_1, 3, bool_0: false);
				if (num <= 0)
				{
					num = Class2.smethod_15(characterAccountConfig, "Dã Tẩu", ref uint_1, 3, bool_0: false);
				}
				if (num > 0 && uint_1 != null)
				{
					if (Class90.smethod_0(characterAccountConfig) < 0)
					{
						Class90.smethod_8(characterAccountConfig);
						Thread.Sleep(100);
						Class35.smethod_10(characterAccountConfig, (uint)num);
						Thread.Sleep(100);
						if (Class90.smethod_0(characterAccountConfig) >= 0)
						{
							return true;
						}
						method_61("<color=red>[TBTkeoxe] : Lỗi dialog Dã tẩu");
						Class35.smethod_10(characterAccountConfig, (uint)num);
						Thread.Sleep(100);
						return Class90.smethod_0(characterAccountConfig) >= 0;
					}
					return true;
				}
				method_61("<color=red>[TBTkeoxe] :Không tìm thấy NPC Dã Tẩu , Vui lòng đổi thành!");
				Class71.smethod_61(characterAccountConfig, uint_0);
				Thread.Sleep(100);
				return false;
			}
			return false;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi Đối thoại NPC: " + ex.Message);
			return false;
		}
	}

	private void method_59(string string_1)
	{
		try
		{
			if (method_39().int_140 != 0)
			{
				string text = "Unknown";
				if (!string.IsNullOrEmpty(characterAccountConfig_0.string_22))
				{
					text = characterAccountConfig_0.string_22;
				}
				string text2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Datau", "Logs");
				if (!Directory.Exists(text2))
				{
					Directory.CreateDirectory(text2);
				}
				string path = Path.Combine(text2, text + ".log");
				string text3 = Class0.smethod_2(string_1);
				string text4 = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
				string contents = "[" + text4 + "] " + text3 + "\r\n";
				File.AppendAllText(path, contents, Encoding.GetEncoding(1258));
			}
		}
		catch (Exception)
		{
		}
	}

	private bool method_60()
	{
		try
		{
			string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
			string text = Path.Combine(baseDirectory, "Maps", "YSInfoX.dat");
			if (!File.Exists(text))
			{
				method_61("<color=red>[TBTkeoxe] :Không tìm thấy file YSInfoX.dat!");
				method_59("Không tìm thấy file YSInfoX.dat tại: " + text);
				return false;
			}
			using (FileStream input = new FileStream(text, FileMode.Open, FileAccess.Read))
			{
				using BinaryReader binaryReader = new BinaryReader(input);
				ys_Task_Header_0.szVersion = binaryReader.ReadBytes(12);
				ys_Task_Header_0.nTaskNum = new int[8];
				for (int i = 0; i < 8; i++)
				{
					ys_Task_Header_0.nTaskNum[i] = binaryReader.ReadInt32();
				}
				string versionString = ys_Task_Header_0.GetVersionString();
				if (versionString != "VLAUTO_0600")
				{
					method_61("<color=red>[TBTkeoxe] :Version không đúng! Expected: VLAUTO_0600, Got: " + versionString);
					method_59("Version không đúng! Expected: VLAUTO_0600, Got: " + versionString);
					return false;
				}
				if (ys_Task_Header_0.nTaskNum[0] > 0)
				{
					ys_Task01_Data_0 = new YS_Task01_Data[ys_Task_Header_0.nTaskNum[0]];
					for (int j = 0; j < ys_Task_Header_0.nTaskNum[0]; j++)
					{
						ys_Task01_Data_0[j].nMajorID = binaryReader.ReadInt32();
						ys_Task01_Data_0[j].nMinorID = binaryReader.ReadInt32();
						ys_Task01_Data_0[j].nItemGenre = binaryReader.ReadInt32();
						ys_Task01_Data_0[j].nDetail = binaryReader.ReadInt32();
						ys_Task01_Data_0[j].nParticular = binaryReader.ReadInt32();
						ys_Task01_Data_0[j].nLevel = binaryReader.ReadInt32();
						ys_Task01_Data_0[j].nSeries = binaryReader.ReadInt32();
						ys_Task01_Data_0[j].nNpcID = binaryReader.ReadInt32();
						ys_Task01_Data_0[j].nMapID = binaryReader.ReadInt32();
					}
				}
				if (ys_Task_Header_0.nTaskNum[1] > 0)
				{
					ys_Task02_Data_0 = new YS_Task02_Data[ys_Task_Header_0.nTaskNum[1]];
					for (int k = 0; k < ys_Task_Header_0.nTaskNum[1]; k++)
					{
						ys_Task02_Data_0[k].nMajorID = binaryReader.ReadInt32();
						ys_Task02_Data_0[k].nMinorID = binaryReader.ReadInt32();
						ys_Task02_Data_0[k].nItemGenre = binaryReader.ReadInt32();
						ys_Task02_Data_0[k].nDetail = binaryReader.ReadInt32();
						ys_Task02_Data_0[k].nParticular = binaryReader.ReadInt32();
						ys_Task02_Data_0[k].nLevel = binaryReader.ReadInt32();
						ys_Task02_Data_0[k].nSeries = binaryReader.ReadInt32();
						ys_Task02_Data_0[k].nAttribute = binaryReader.ReadInt32();
						ys_Task02_Data_0[k].nMinValue = binaryReader.ReadInt32();
						ys_Task02_Data_0[k].nMaxValue = binaryReader.ReadInt32();
					}
				}
				if (ys_Task_Header_0.nTaskNum[2] > 0)
				{
					ys_Task03_Data_0 = new YS_Task03_Data[ys_Task_Header_0.nTaskNum[2]];
					for (int l = 0; l < ys_Task_Header_0.nTaskNum[2]; l++)
					{
						ys_Task03_Data_0[l].nMajorID = binaryReader.ReadInt32();
						ys_Task03_Data_0[l].nMinorID = binaryReader.ReadInt32();
						ys_Task03_Data_0[l].nAttribute = binaryReader.ReadInt32();
						ys_Task03_Data_0[l].nMinValue = binaryReader.ReadInt32();
						ys_Task03_Data_0[l].nMaxValue = binaryReader.ReadInt32();
					}
				}
				if (ys_Task_Header_0.nTaskNum[4] > 0)
				{
					ys_Task05_Data_0 = new YS_Task05_Data[ys_Task_Header_0.nTaskNum[4]];
					for (int m = 0; m < ys_Task_Header_0.nTaskNum[4]; m++)
					{
						ys_Task05_Data_0[m].nMajorID = binaryReader.ReadInt32();
						ys_Task05_Data_0[m].nMinorID = binaryReader.ReadInt32();
						ys_Task05_Data_0[m].nRqType = binaryReader.ReadInt32();
						ys_Task05_Data_0[m].nRqValue = binaryReader.ReadInt32();
					}
				}
				if (ys_Task_Header_0.nTaskNum[5] > 0)
				{
					ys_Task05_Data_1 = new YS_Task05_Data[ys_Task_Header_0.nTaskNum[5]];
					for (int n = 0; n < ys_Task_Header_0.nTaskNum[5]; n++)
					{
						ys_Task05_Data_1[n].nMajorID = binaryReader.ReadInt32();
						ys_Task05_Data_1[n].nMinorID = binaryReader.ReadInt32();
						ys_Task05_Data_1[n].nRqType = binaryReader.ReadInt32();
						ys_Task05_Data_1[n].nRqValue = binaryReader.ReadInt32();
					}
				}
			}
			bool_2 = true;
			method_61("<color=green>[TBTkeoxe] :Đã load TaskInfo thành công!");
			method_59($"Đã load TaskInfo: Task01={ys_Task_Header_0.nTaskNum[0]}, Task02={ys_Task_Header_0.nTaskNum[1]}, Task03={ys_Task_Header_0.nTaskNum[2]}, Task05={ys_Task_Header_0.nTaskNum[4]}, Task06={ys_Task_Header_0.nTaskNum[5]}");
			return true;
		}
		catch (Exception ex)
		{
			method_61("<color=red>[TBTkeoxe] :Lỗi khi load TaskInfo: " + ex.Message);
			method_59("Lỗi khi load TaskInfo: " + ex.Message);
			bool_2 = false;
			return false;
		}
	}

	private void method_61(string string_1)
	{
		try
		{
			CharacterAccountConfig characterAccountConfig = method_39();
			if (characterAccountConfig.int_140 != 0)
			{
				string text = Class0.smethod_2(string_1);
				Class71.smethod_52(characterAccountConfig, text);
			}
		}
		catch
		{
		}
	}
}
