using System;
using System.IO;
using System.Text;

namespace ns98;

internal static class Class98
{
	public static void smethod_0(string string_0 = "abc.txt")
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("FullGStructLogger stub - " + DateTime.Now.ToString("O"));
			stringBuilder.AppendLine("This file was restored to satisfy the project compile include.");
			File.WriteAllText(string_0, stringBuilder.ToString(), Encoding.UTF8);
		}
		catch
		{
		}
	}
}
