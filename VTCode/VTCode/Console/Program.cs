namespace Consoles
{
	internal class Program
	{
		static void Main(string[] args)
		{
			UInt32 cur =  0x7FE00000;
			UInt32 mask = 0x00200000;
			int i = 0;
			Console.WriteLine("{");
			do
			{
				Console.WriteLine("0x"+cur.ToString("X8")+$",\t// {i}");
				cur = (cur & (~mask));
				mask <<= 1;
				i++;
			} while (i<=10);
			//Console.WriteLine("0x" + cur.ToString("X8"));
			Console.WriteLine("}");
			Console.Read();
		}
	}
}
