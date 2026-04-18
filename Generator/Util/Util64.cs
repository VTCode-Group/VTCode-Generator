using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Generator
{
	public static class Util64
	{
		public static UInt64 RightMostMask(UInt64 code)
		{
			return (code & (code - 1)) ^ code;
		}

		public static UInt64 BitLoc(UInt64 code)
		{
			return (UInt64)Math.Log2(RightMostMask(code));
		}

		public static UInt64 GenerateFullXCoordiateCode(int fullBits)
		{
			UInt64 code = 0;
			for (int i = 0; i < fullBits; i++)
			{
				code <<= 1;
				code |= 1;
			}

			code <<= 1; //	偏离Layer位
			return code;
		}

		public static UInt64 GenerateFullZCoordiateCode(int fullBits)
		{
			UInt64 code = GenerateFullXCoordiateCode(fullBits); //	从X维度开始
			code <<= fullBits;  //	偏移 fullBits
			return code;
		}

		public static UInt64 GenerateFullYCoordiateCode(int fullBits)
		{
			UInt64 code = GenerateFullZCoordiateCode(fullBits); //	从Z维度开始
			code <<= fullBits;  //	偏移 fullBits
			return code;
		}
	}
}
