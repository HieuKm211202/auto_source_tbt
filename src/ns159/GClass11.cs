using System;
using System.Net;
using System.Windows.Forms;
using Microsoft.Win32;
using ns109;
using ns156;
using ns158;

namespace ns159;

public class GClass11
{
	private const string string_0 = "SOFTWARE\\AutoVL\\License";

	private const string string_1 = "LicenseStatus";

	private const string string_2 = "LicenseKey";

	private const string string_3 = "ExpiryDate";

	private const string string_4 = "MachineId";

	private const string string_5 = "LastCheck";

	public static void smethod_0(string string_6, string string_7, string string_8)
	{
		try
		{
			using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\AutoVL\\License"))
			{
				if (registryKey != null)
				{
					registryKey.SetValue("LicenseStatus", "ACTIVE");
					registryKey.SetValue("LicenseKey", string_7);
					registryKey.SetValue("ExpiryDate", string_8);
					registryKey.SetValue("MachineId", string_6);
					registryKey.SetValue("LastCheck", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"));
				}
			}
			smethod_4();
		}
		catch (Exception)
		{
		}
	}

	public static GClass10 smethod_1()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\AutoVL\\License");
			object obj;
			if (registryKey != null)
			{
				object value = registryKey.GetValue("LicenseStatus");
				if (value == null)
				{
					obj = null;
				}
				else
				{
					obj = value.ToString();
					if (obj != null)
					{
						goto IL_003a;
					}
				}
				obj = "";
				goto IL_003a;
			}
			goto end_IL_0011;
			IL_007c:
			object obj2;
			string text = (string)obj2;
			object value2 = registryKey.GetValue("MachineId");
			object obj3;
			if (value2 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = value2.ToString();
				if (obj3 != null)
				{
					goto IL_009e;
				}
			}
			obj3 = "";
			goto IL_009e;
			IL_005b:
			object obj4;
			string value3 = (string)obj4;
			object value4 = registryKey.GetValue("ExpiryDate");
			if (value4 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = value4.ToString();
				if (obj2 != null)
				{
					goto IL_007c;
				}
			}
			obj2 = "";
			goto IL_007c;
			IL_009e:
			object value5 = registryKey.GetValue("LastCheck");
			object obj5;
			if (value5 == null)
			{
				obj5 = null;
			}
			else
			{
				obj5 = value5.ToString();
				if (obj5 != null)
				{
					goto IL_00bf;
				}
			}
			obj5 = "";
			goto IL_00bf;
			IL_00bf:
			string text2;
			if (!string.IsNullOrEmpty(text2) && text2 == "ACTIVE" && !string.IsNullOrEmpty(value3) && !string.IsNullOrEmpty(text) && DateTime.TryParse(text, out var result))
			{
				DateTime? dateTime = smethod_5();
				DateTime dateTime2 = ((!dateTime.HasValue) ? DateTime.UtcNow : dateTime.Value);
				if (result > dateTime2)
				{
					return new GClass10
					{
						Boolean_0 = true,
						Boolean_1 = true,
						String_1 = value3,
						String_2 = text,
						String_0 = "License hợp lệ (từ Registry)"
					};
				}
				smethod_2();
			}
			goto end_IL_0011;
			IL_003a:
			text2 = (string)obj;
			object value6 = registryKey.GetValue("LicenseKey");
			if (value6 == null)
			{
				obj4 = null;
			}
			else
			{
				obj4 = value6.ToString();
				if (obj4 != null)
				{
					goto IL_005b;
				}
			}
			obj4 = "";
			goto IL_005b;
			end_IL_0011:;
		}
		catch (Exception)
		{
		}
		return new GClass10
		{
			Boolean_0 = false,
			Boolean_1 = false,
			String_0 = "Không có thông tin license trong Registry"
		};
	}

	public static void smethod_2()
	{
		try
		{
			Registry.CurrentUser.DeleteSubKeyTree("SOFTWARE\\AutoVL\\License", throwOnMissingSubKey: false);
			try
			{
				smethod_4();
			}
			catch
			{
			}
		}
		catch (Exception)
		{
		}
	}

	public static bool smethod_3()
	{
		GClass10 gClass = smethod_1();
		return gClass.Boolean_0 && gClass.Boolean_1;
	}

	public static void smethod_4()
	{
		try
		{
			string text = null;
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\AutoVL\\License"))
			{
				if (registryKey != null)
				{
					text = registryKey.GetValue("ExpiryDate")?.ToString();
				}
			}
			if (Application.OpenForms == null)
			{
				return;
			}
			foreach (Form openForm in Application.OpenForms)
			{
				Form1 f1 = openForm as Form1;
				if (f1 != null && f1.textBoxHSD != null)
				{
					string text2 = (string.IsNullOrEmpty(text) ? "Chưa đăng ký hoặc hết hạn sử dụng" : text);
					Action action = delegate
					{
						f1.textBoxHSD.Text = text2;
					};
					if (f1.InvokeRequired)
					{
						f1.BeginInvoke(action);
					}
					else
					{
						action();
					}
					break;
				}
			}
		}
		catch
		{
		}
	}

	private static DateTime? smethod_5()
	{
		try
		{
			GClass8.smethod_0();
			using WebClient webClient = new WebClient();
			webClient.Headers[HttpRequestHeader.Accept] = "application/json";
			ServicePointManager.DefaultConnectionLimit = 1;
			string text = webClient.DownloadString("http://103.167.89.105:7001/time");
			if (!string.IsNullOrEmpty(text) && text.Contains("\"serverTime\":"))
			{
				string s = smethod_6(text, "serverTime");
				if (DateTime.TryParse(s, out var result))
				{
					return result;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private static string smethod_6(string string_6, string string_7)
	{
		try
		{
			string text = "\"" + string_7 + "\":\"";
			int num = string_6.IndexOf(text);
			if (num >= 0)
			{
				num += text.Length;
				int num2 = string_6.IndexOf("\"", num);
				if (num2 >= 0)
				{
					return string_6.Substring(num, num2 - num);
				}
			}
		}
		catch
		{
		}
		return "";
	}
}
