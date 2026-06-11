using System;
using System.Diagnostics;
using System.Threading;
using ns0;
using ns1;
using ns10;
using ns109;
using ns128;
using ns157;
using ns162;
using ns20;
using ns22;
using ns49;
using ns53;
using ns63;
using ns79;
using ns91;

namespace ns45;

internal class Class45
{
	public static int[] int_0 = null;

	public static int[] int_1 = null;

	public static bool bool_0 = false;

	public static int int_2 = 0;

	public static bool bool_1 = false;

	public static bool bool_2 = false;

	private static int int_3 = 0;

	public const int int_4 = 2;

	private static void smethod_0()
	{
		Process[] processesByName = Process.GetProcessesByName("WerFault");
		if (processesByName != null && processesByName.Length != 0)
		{
			for (int i = 0; i < processesByName.Length; i++)
			{
				Class22.smethod_53(processesByName[i]);
			}
		}
	}

	private static void smethod_1()
	{
		string text = Class63.smethod_7(Class53.string_4, 0);
		if (text == null || text == string.Empty)
		{
			return;
		}
		Class63.smethod_11(Class63.smethod_1(), Class53.string_4, "", "", 0);
		string[] array = text.Split('|');
		bool flag = false;
		for (int i = 0; i < array.Length; i++)
		{
			int num = Class10.smethod_11(array[i]);
			if (num > 0)
			{
				flag = true;
				Class10.smethod_38(ref ThemXoaDanhsach.int_0, num);
			}
		}
		if (flag)
		{
			Form1.string_25 = null;
			Form1.int_139 = 0;
			Form1.bool_26 = true;
		}
	}

	public static void smethod_2()
	{
		while (true)
		{
			if (!Class53.bool_1)
			{
				if (!Class10.bool_0)
				{
					Thread.Sleep(100);
					continue;
				}
				break;
			}
			Class20.smethod_2();
			Class20.smethod_3();
			while (true)
			{
				try
				{
					smethod_3();
					break;
				}
				catch
				{
				}
			}
			break;
		}
	}

	private static void smethod_3()
	{
		int num = -1;
		int num2 = 0;
		int num3 = 0;
		Process process = null;
		uint num4 = 0u;
		uint num5 = 0u;
		int num6 = 0;
		int num7 = 0;
		string text = string.Empty;
		int num8 = 200;
		long long_ = 0L;
		long long_2 = 0L;
		while (true)
		{
			IL_0038:
			Thread.Sleep(450);
			if (Class10.bool_0)
			{
				break;
			}
			if (!Form1.bool_15 && Class10.smethod_28(long_) > 60000L)
			{
				smethod_0();
				long_ = Class10.smethod_27();
			}
			if (Class10.smethod_28(long_2) > 6000L)
			{
				smethod_1();
				long_2 = Class10.smethod_27();
			}
			Class45.int_2 = -1;
			if (bool_0)
			{
				if (int_0 != null)
				{
					Class1.smethod_0("Login dừng lại bởi người dùng.");
					int_0 = null;
				}
				process = null;
				bool_0 = false;
				Class45.int_2 = 0;
				num = -1;
			}
			if (0 <= num)
			{
				goto IL_03d5;
			}
			if (bool_1 || int_0 == null || int_0.Length == 0)
			{
				continue;
			}
			if (!Form1.bool_15 && (Form1.bool_14 || GClass9.bool_1 || GClass9.string_4 == null || GClass9.string_4 == string.Empty || Form1.int_8 > Form1.int_7))
			{
				int_0 = null;
				continue;
			}
			num = int_0[0];
			int num13;
			if (num >= 0 && FormLogin.gameLoginSession_0.Length > num)
			{
				GameLoginSession gameLoginSession_ = FormLogin.gameLoginSession_0[num];
				if (gameLoginSession_.int_1 > 0 && !Class22.smethod_52(gameLoginSession_.process_0))
				{
					uint num9 = Class22.smethod_30(Class91.uint_0, gameLoginSession_.int_2);
					uint num10 = Class22.smethod_30(num9 + Class91.uint_2, gameLoginSession_.int_2) * Class91.uint_3;
					uint num11 = Class22.smethod_30(Class91.uint_3, gameLoginSession_.int_2);
					uint num12 = num11 + num10;
					num3 = Class49.smethod_33(gameLoginSession_);
					if (num3 > 1)
					{
						string text2 = Class22.smethod_28(num12 + Class91.uint_5, gameLoginSession_.int_2);
						if (text2 != null && text2.Length > 5)
						{
							goto IL_12f8;
						}
					}
					Class22.smethod_48(gameLoginSession_.int_1);
				}
				if (bool_2 && Class79.int_4 > 0)
				{
					int[] array = Class22.smethod_24(Class53.string_21);
					if (array != null && Class79.int_4 <= array.Length)
					{
						goto IL_12f8;
					}
				}
				string text3 = Class10.smethod_15(FormLogin.gameLoginSession_0[num].string_1);
				if (text3 != null && !(text3 == string.Empty) && text3[0] <= text3.Length - 1 && FormLogin.gameLoginSession_0[num].string_0 != null && !(FormLogin.gameLoginSession_0[num].string_0 == string.Empty))
				{
					text = text3.Substring(1, text3[0]);
					num2 = 0;
					num6 = -1;
					num7 = -1;
					string string_ = FormLogin.gameLoginSession_0[num].string_2;
					string string_2 = FormLogin.gameLoginSession_0[num].string_3;
					string text4 = Class0.smethod_1(FormLogin.gameLoginSession_0[num].string_4, 1);
					if (text4 == string.Empty)
					{
						text4 = FormLogin.gameLoginSession_0[num].string_0;
					}
					Class1.smethod_0("Đang đăng nhập <" + text4 + "> đợi chút xíu...");
					for (int i = 0; i < FormLogin.string_6.Length; i++)
					{
						string[] array2 = FormLogin.string_6[i].Split('|');
						if (array2[0] != string_)
						{
							continue;
						}
						num7 = i;
						num13 = 1;
						while (num13 < array2.Length)
						{
							if (!(array2[num13] == string_2))
							{
								num13++;
								continue;
							}
							goto IL_03cf;
						}
					}
					Class1.smethod_0("Lỗi dữ liệu không đúng Phân đà và Server, không thể login.");
				}
			}
			goto IL_12f8;
			IL_1254:
			int num14;
			while (!Class10.bool_0 && int_3 > 0 && num14 < 15)
			{
				num14++;
				Thread.Sleep(100);
			}
			int id;
			int_3 = id;
			new Thread(smethod_4).Start();
			goto IL_12f8;
			IL_03cf:
			num6 = num13 - 1;
			goto IL_03d5;
			IL_129c:
			Class45.int_2 = 0;
			num2++;
			if (num2 < 3)
			{
				continue;
			}
			Class1.smethod_0("Không thể login !");
			goto IL_12b9;
			IL_088d:
			int num15 = 0;
			GameLoginSession gameLoginSession_2;
			while (true)
			{
				if (num15 % 3 == 0)
				{
					Class49.smethod_22(gameLoginSession_2, text);
				}
				num15++;
				Thread.Sleep(100);
				if (num15 > 10 || Class22.smethod_52(gameLoginSession_2.process_0))
				{
					break;
				}
				string text5 = Class49.smethod_23(gameLoginSession_2, text.Length + 1);
				if (!(text5 == text))
				{
					continue;
				}
				goto IL_08f2;
			}
			goto IL_129c;
			IL_03d5:
			FormLogin.gameLoginSession_0[num].int_1 = 0;
			FormLogin.gameLoginSession_0[num].int_2 = 0;
			FormLogin.gameLoginSession_0[num].uint_0 = 0u;
			FormLogin.gameLoginSession_0[num].uint_1 = 0u;
			FormLogin.gameLoginSession_0[num].uint_2 = 0u;
			FormLogin.gameLoginSession_0[num].uint_3 = 0u;
			FormLogin.gameLoginSession_0[num].int_0 = 0;
			num4 = 0u;
			num5 = 0u;
			Process process2 = Class1.smethod_3();
			if (!Class22.smethod_52(process))
			{
				Class22.smethod_53(process);
				Thread.Sleep(100);
			}
			process = process2;
			if (process == null)
			{
				Thread.Sleep(100);
			}
			else
			{
				int num16 = 0;
				int num17 = 0;
				while (true)
				{
					bool flag = false;
					WindowWithChildren[] array3;
					if (num16 == 0)
					{
						array3 = Class22.smethod_62(process.Id, "WIN_CLASS:#32770|CTR_CLASS:Button");
						if (array3 != null && array3.Length != 0 && array3[0].childWindowEntry_0 != null)
						{
							for (int j = 0; j < array3[0].childWindowEntry_0.Length; j++)
							{
								if (array3[0].childWindowEntry_0[j].int_0 == 1)
								{
									Class22.smethod_4(array3[0].childWindowEntry_0[j].uint_0, 32u);
									Thread.Sleep(300);
									flag = true;
									break;
								}
							}
						}
						num16 = 1;
						if (flag)
						{
							smethod_0();
							continue;
						}
					}
					if (num17 != 0)
					{
						break;
					}
					array3 = Class22.smethod_62(process.Id, "CTR_INSTANCE:1");
					if (array3 != null && array3.Length != 0)
					{
						for (num13 = 0; num13 < array3.Length; num13++)
						{
							if (array3[num13].childWindowEntry_0 == null)
							{
								continue;
							}
							for (int k = 0; k < array3[num13].childWindowEntry_0.Length; k++)
							{
								if (array3[num13].childWindowEntry_0[k].int_0 == 1)
								{
									Class22.smethod_4(array3[num13].childWindowEntry_0[k].uint_0, 32u);
									Thread.Sleep(300);
									flag = true;
								}
							}
						}
					}
					num17 = 1;
					if (!flag)
					{
						break;
					}
					smethod_0();
				}
				num14 = 0;
				id = process.Id;
				while (num4 == 0)
				{
					try
					{
						num4 = (uint)(int)process.MainModule.BaseAddress;
					}
					catch
					{
					}
					num14++;
					if (num14 <= 10)
					{
						Thread.Sleep(300);
						continue;
					}
					goto IL_129c;
				}
				num5 = 0u;
				WindowWithChildren[] array4 = Class22.smethod_62(id, "WIN_CLASS:" + Class53.string_21);
				if (array4 != null && array4.Length != 0)
				{
					num5 = array4[0].uint_0;
				}
				FormLogin.gameLoginSession_0[num].int_1 = id;
				FormLogin.gameLoginSession_0[num].int_2 = Class22.OpenProcess(2035711, bool_0: false, id);
				FormLogin.gameLoginSession_0[num].process_0 = process;
				FormLogin.gameLoginSession_0[num].uint_0 = num5;
				FormLogin.gameLoginSession_0[num].uint_1 = num4;
				if (Class49.smethod_2(ref FormLogin.gameLoginSession_0[num]) >= 0)
				{
					gameLoginSession_2 = FormLogin.gameLoginSession_0[num];
					if (Class49.smethod_15(gameLoginSession_2))
					{
						Thread.Sleep(100 + num8);
						if (Class49.smethod_16(gameLoginSession_2))
						{
							Thread.Sleep(100 + num8);
							if (Class49.smethod_17(gameLoginSession_2, num7))
							{
								Thread.Sleep(200 + num8);
								if (Class49.smethod_18(gameLoginSession_2, num6))
								{
									Thread.Sleep(200 + num8);
									if (Class49.smethod_19(gameLoginSession_2))
									{
										if (FormLogin.int_8 > 1000)
										{
											Class1.smethod_0("Chờ " + FormLogin.int_8 / 1000 + " giây trước khi nhập tài khoản...");
										}
										long long_3 = Class10.smethod_27();
										while (!Class10.bool_0)
										{
											Thread.Sleep(100);
											if (bool_0)
											{
												goto IL_0038;
											}
											long num18 = Class10.smethod_28(long_3);
											if (num18 > FormLogin.int_8)
											{
												break;
											}
											Class45.int_2 = (int)(FormLogin.int_8 - num18);
										}
										num15 = 0;
										while (true)
										{
											if (num15 % 3 == 0)
											{
												Class49.smethod_20(gameLoginSession_2, gameLoginSession_2.string_0);
											}
											num15++;
											Thread.Sleep(100);
											if (num15 > 80 || Class22.smethod_52(gameLoginSession_2.process_0))
											{
												break;
											}
											string text6 = Class49.smethod_21(gameLoginSession_2, gameLoginSession_2.string_0.Length + 1);
											if (!(text6 == gameLoginSession_2.string_0))
											{
												continue;
											}
											goto IL_088d;
										}
									}
								}
							}
						}
					}
				}
				else
				{
					FormLogin.gameLoginSession_0[num].int_1 = 0;
					FormLogin.gameLoginSession_0[num].process_0 = null;
				}
			}
			goto IL_129c;
			IL_12f8:
			Class10.smethod_39(ref int_0, num);
			if (FormLogin.bool_0)
			{
				Class10.smethod_38(ref int_1, num);
			}
			process = null;
			num = -1;
			continue;
			IL_08f2:
			Thread.Sleep(100);
			string text11;
			if (Class49.smethod_24(gameLoginSession_2))
			{
				uint num19 = 2699940u;
				uint num20 = 4880u;
				uint num21 = 472u;
				int num22 = 6 + Convert.ToByte(FormLogin.int_4 <= 0) * 14;
				int l = 0;
				string text7 = string.Empty;
				for (; l < num22; l++)
				{
					if (!(text7 == string.Empty))
					{
						break;
					}
					uint num23 = Class22.smethod_30(gameLoginSession_2.uint_1 + num19, gameLoginSession_2.int_2);
					text7 = Class22.smethod_28(num23 + num20 + num21, gameLoginSession_2.int_2);
					Thread.Sleep(100);
				}
				Thread.Sleep(600 + num8);
				if (Class49.smethod_25(gameLoginSession_2, gameLoginSession_2.int_4 - 1))
				{
					Thread.Sleep(200 + num8);
					bool flag2 = false;
					if (FormLogin.bool_1 != null && num < FormLogin.bool_1.Length)
					{
						flag2 = FormLogin.bool_1[num];
					}
					if (flag2)
					{
						string string_3 = "TẠO NHÂN VẬT";
						string string_4 = "[" + gameLoginSession_2.string_0 + "] Đã vào giao diện tạo nhân vật...";
						Class10.smethod_29(ref Class10.string_17, string_4);
						if (FormLogin.bool_0)
						{
							Class10.smethod_29(ref FormLogin.string_0, string_4);
						}
						FormLogin.gameLoginSession_0[num].string_4 = string_3;
						FormLogin.gameLoginSession_0[num].int_0 = 1;
						Thread.Sleep(500);
						uint uint_ = gameLoginSession_2.uint_0;
						Class22.POINT point_ = default(Class22.POINT);
						Class22.GetCursorPos(out point_);
						Class1.smethod_0("Bước 1: Click vào nút Tạo nhân vật tại (200, 560)...");
						Class22.POINT point_2 = new Class22.POINT
						{
							x = 200,
							y = 560
						};
						Class22.ClientToScreen(uint_, ref point_2);
						Class22.SetCursorPos(point_2.x, point_2.y);
						Thread.Sleep(100);
						Class22.mouse_event(2, 0, 0, 0, 0);
						Thread.Sleep(50);
						Class22.mouse_event(4, 0, 0, 0, 0);
						Thread.Sleep(800);
						Class1.smethod_0("Bước 2: Gọi DLL C++ để gửi phím Enter...");
						try
						{
							int num24 = Class22.SendEnterKey(uint_);
							if (num24 == 1)
							{
								Class1.smethod_0("Đã gửi phím Enter thành công qua DLL.");
							}
							else
							{
								Class1.smethod_0("Lỗi gửi phím Enter qua DLL, code: " + num24);
							}
						}
						catch (Exception ex)
						{
							Class1.smethod_0("Lỗi gọi DLL: " + ex.Message);
						}
						Thread.Sleep(800);
						string text8 = "Kim";
						if (FormLogin.string_1 != null && num < FormLogin.string_1.Length)
						{
							text8 = FormLogin.string_1[num];
						}
						if (text8.Trim() == "Kim")
						{
							Class1.smethod_0("Bước 3: Hệ Kim được chọn - Giữ nguyên mặc định, không click.");
						}
						else
						{
							FormLogin.smethod_0(text8, out var int_, out var int_2);
							Class1.smethod_0("Bước 3: Click chọn hệ " + text8 + " tại tọa độ (" + int_ + ", " + int_2 + ")...");
							Class22.POINT point_3 = default(Class22.POINT);
							Class22.GetCursorPos(out point_3);
							Class22.POINT point_4 = new Class22.POINT
							{
								x = int_,
								y = int_2
							};
							Class22.ClientToScreen(uint_, ref point_4);
							Class1.smethod_0("Tọa độ screen: (" + point_4.x + ", " + point_4.y + ")");
							Class22.SetCursorPos(point_4.x, point_4.y);
							Thread.Sleep(150);
							Class1.smethod_0("Đang thực hiện click chuột...");
							Class22.mouse_event(2, 0, 0, 0, 0);
							Thread.Sleep(100);
							Class22.mouse_event(4, 0, 0, 0, 0);
							Thread.Sleep(200);
							Class22.SetCursorPos(point_3.x, point_3.y);
							Class1.smethod_0("Đã click chọn hệ " + text8 + " thành công.");
						}
						if (!string.IsNullOrEmpty(FormLogin.string_2))
						{
							int num25 = num + 1;
							int num26 = FormLogin.smethod_6(FormLogin.string_2);
							Class1.smethod_0("Bước 4: Đọc tên nhân vật từ file (dòng " + num25 + "/" + num26 + ")...");
							if (num25 <= num26)
							{
								string text9 = FormLogin.smethod_1(FormLogin.string_2, num25);
								if (!string.IsNullOrEmpty(text9))
								{
									Class1.smethod_0("Tên nhân vật (dòng " + num25 + "): " + text9);
									Thread.Sleep(300);
									if (FormLogin.smethod_7(uint_, text9))
									{
										Class1.smethod_0("Đã gửi tên nhân vật thành công.");
									}
									else
									{
										Class1.smethod_0("Lỗi gửi tên nhân vật.");
									}
								}
								else
								{
									Class1.smethod_0("Dòng " + num25 + " trống - bỏ qua nhập tên.");
								}
							}
							else
							{
								Class1.smethod_0("File chỉ có " + num26 + " dòng, không đủ cho account " + num25 + " - bỏ qua nhập tên.");
							}
						}
						else
						{
							Class1.smethod_0("Chưa chọn file tên nhân vật - bỏ qua bước nhập tên.");
						}
						Class1.smethod_0("Đã hoàn thành quy trình tạo nhân vật hệ " + text8);
						Thread.Sleep(500);
						if (!string.IsNullOrEmpty(FormLogin.string_2))
						{
							Class1.smethod_0("Bước 5: Gửi Enter để xác nhận tên nhân vật...");
							try
							{
								int num27 = Class22.SendEnterKey(uint_);
								if (num27 == 1)
								{
									Class1.smethod_0("Đã gửi Enter thành công qua DLL.");
								}
								else
								{
									Class1.smethod_0("Lỗi gửi Enter qua DLL, code: " + num27);
								}
							}
							catch (Exception ex2)
							{
								Class1.smethod_0("Lỗi gọi DLL Enter: " + ex2.Message);
							}
							Thread.Sleep(500);
						}
						Class1.smethod_0("Bước 6: Đóng game bằng ProcessKill...");
						Thread.Sleep(3000);
						try
						{
							if (gameLoginSession_2.process_0 != null && !gameLoginSession_2.process_0.HasExited)
							{
								gameLoginSession_2.process_0.Kill();
								Class1.smethod_0("Đã đóng game thành công bằng ProcessKill.");
							}
							else
							{
								Class1.smethod_0("Process đã đóng hoặc không tồn tại.");
							}
						}
						catch (Exception ex3)
						{
							Class1.smethod_0("Lỗi ProcessKill: " + ex3.Message);
							try
							{
								if (gameLoginSession_2.int_1 > 0)
								{
									Class22.smethod_48(gameLoginSession_2.int_1);
									Class1.smethod_0("Đã fallback kill gameProcess bằng TerminateProcess.");
								}
							}
							catch (Exception ex4)
							{
								Class1.smethod_0("Fallback lỗi: " + ex4.Message);
							}
						}
						Class1.smethod_0("Đã hoàn thành tạo nhân vật hệ " + text8 + " cho: " + gameLoginSession_2.string_0);
						if (FormLogin.int_9 > 0)
						{
							Class22.ShowWindow(num5, Class22.int_26);
						}
						if (FormLogin.bool_1 != null && num < FormLogin.bool_1.Length)
						{
							FormLogin.bool_1[num] = false;
						}
						num14 = 0;
						goto IL_1254;
					}
					string text10 = string.Empty;
					bool flag3 = false;
					num14 = 0;
					long long_4 = Class10.smethod_27();
					while (true)
					{
						if (Class10.bool_0)
						{
							goto IL_1176;
						}
						if (bool_0)
						{
							break;
						}
						if (num14 % 60 != 0 || Class49.smethod_26(gameLoginSession_2) || num14 != 0)
						{
							Thread.Sleep(100);
							text11 = Class49.smethod_27(gameLoginSession_2);
							if (0 > text11.IndexOf("Xin nhËp vµo Tµi") && 0 > text11.IndexOf("KÕt nèi m\u00b8y chñ th") && 0 > text11.IndexOf("HÖ thèng ®ang bËn"))
							{
								if (0 <= text11.IndexOf("Xin h·y n¹p tµi kho¶n") || 0 <= text11.IndexOf("Tµi kho¶n nµy ®· bÞ khãa") || 0 <= text11.IndexOf("Tµi kho¶n nµy hiÖn ®ang") || 0 <= text11.IndexOf("Tµi kho¶n hoÆc MËt khÈu"))
								{
									goto IL_1150;
								}
								num3 = Class49.smethod_33(gameLoginSession_2);
								if (num3 > 1)
								{
									uint num28 = Class22.smethod_30(Class91.uint_0, gameLoginSession_2.int_2);
									uint num29 = Class22.smethod_30(num28 + Class91.uint_2, gameLoginSession_2.int_2) * Class91.uint_4;
									uint num30 = Class22.smethod_30(Class91.uint_3, gameLoginSession_2.int_2);
									uint num31 = num30 + num29;
									text10 = Class22.smethod_28(num31 + Class91.uint_5, gameLoginSession_2.int_2);
									if (text10 != null && text10 != string.Empty && text10.Length > 5)
									{
										flag3 = true;
										goto IL_1176;
									}
								}
								long num32 = Class10.smethod_28(long_4);
								if (num32 <= FormLogin.int_7)
								{
									Class45.int_2 = (int)(FormLogin.int_7 - num32);
									num14++;
									continue;
								}
								Class1.smethod_0("Không thể đăng nhập, đang thử lại...");
							}
							else
							{
								Class1.smethod_0(Class0.smethod_1(text11, 1));
							}
						}
						goto IL_129c;
						IL_1176:
						string string_5 = "[" + Class0.smethod_1(text10, 1) + "] Đã đăng nhập...";
						Class10.smethod_29(ref Class10.string_17, string_5);
						if (FormLogin.bool_0)
						{
							Class10.smethod_29(ref FormLogin.string_0, string_5);
						}
						FormLogin.gameLoginSession_0[num].string_4 = text10;
						FormLogin.gameLoginSession_0[num].int_0 = 1;
						if (flag3 && FormLogin.gameLoginSession_0[num].string_5 != text10)
						{
							FormLogin.gameLoginSession_0[num].string_5 = text10;
							Class20.smethod_1();
						}
						if (FormLogin.int_9 > 0)
						{
							Class22.ShowWindow(num5, Class22.int_26);
						}
						if (FormLogin.int_12 > 0)
						{
							try
							{
								FormLogin.smethod_8();
							}
							catch
							{
							}
						}
						num14 = 0;
						goto IL_1254;
					}
					continue;
				}
			}
			goto IL_129c;
			IL_1150:
			Class1.smethod_0(Class0.smethod_1(text11, 1));
			goto IL_12b9;
			IL_12b9:
			Class22.smethod_53(process);
			if (FormLogin.gameLoginSession_0 != null && 0 <= num && num < FormLogin.gameLoginSession_0.Length)
			{
				FormLogin.gameLoginSession_0[num].int_1 = 0;
				FormLogin.gameLoginSession_0[num].process_0 = null;
			}
			goto IL_12f8;
		}
	}

	private static void smethod_4()
	{
		int num = 0;
		while (!Class10.bool_0 && int_3 > 0 && num < 20)
		{
			Thread.Sleep(100);
			num++;
		}
		if (int_3 > 0)
		{
			Form1.string_25 = null;
			Class10.smethod_38(ref ThemXoaDanhsach.int_0, int_3);
		}
		int_3 = 0;
		Form1.int_139 = 0;
		Form1.bool_26 = true;
	}

	public static string smethod_5()
	{
		int num = 0;
		int[] array = Class22.smethod_24(Class53.string_21);
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					WindowWithChildren[] array2 = Class22.smethod_62(array[i], "WIN_CLASS:Sword3 Class");
					if (array2 == null || array2.Length == 0)
					{
						Class22.smethod_48(array[i]);
						Thread.Sleep(100);
						num++;
					}
				}
				catch
				{
				}
			}
		}
		if (!(Class53.string_19 == string.Empty) && Class53.string_19 != null)
		{
			string processName = Class53.string_19;
			if (Class10.smethod_1(Class53.string_19.ToUpper(), ".EXE") > 0)
			{
				string[] array3 = Class10.smethod_14(Class53.string_19, '.');
				processName = array3[0];
			}
			Process[] processesByName = Process.GetProcessesByName(processName);
			if (processesByName == null || processesByName.Length == 0)
			{
				processesByName = Process.GetProcessesByName(Class53.string_19 + "\u00a0");
				if (processesByName == null || processesByName.Length == 0)
				{
					goto IL_013d;
				}
			}
			for (int j = 0; j < processesByName.Length; j++)
			{
				try
				{
					WindowWithChildren[] array4 = Class22.smethod_62(processesByName[j].Id, "WIN_CLASS:Sword3 Class");
					if (array4 == null || array4.Length == 0)
					{
						Class22.smethod_48(processesByName[j].Id);
						num++;
					}
				}
				catch
				{
				}
			}
		}
		goto IL_013d;
		IL_013d:
		if (num == 0)
		{
			return "Không tìm thấy game hư chạy ngầm nào.";
		}
		return "Đã thoát " + num + " game hư đang chạy ngầm.";
	}
}
