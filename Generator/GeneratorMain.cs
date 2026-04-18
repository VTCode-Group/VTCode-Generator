namespace Generator
{
	public class GeneratorMain
	{
		public static void Main(string[] args)
		{
			int dimension = args.Length ==0?3:int.Parse(args[0]);
			int totalBits = args.Length == 0 ? 32 : int.Parse(args[1]);
			string outputDir = args.Length == 0 ? "./" : args[2];
			Generator gen = new Generator(dimension, totalBits, outputDir);
			gen.Generate();
		}
	}
}
