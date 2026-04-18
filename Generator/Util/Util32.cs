using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Generator
{
	public static class Util32
	{
		public static UInt32 RightMostMask(UInt32 code)
		{
			return (code & (code - 1)) ^ code;
		}

		public static UInt32 BitLoc(UInt32 code)
		{
			return (UInt32)Math.Log2(RightMostMask(code));
		}

		public static UInt32 GenerateFullXCoordiateCode(int fullBits)
		{
			UInt32 code = 0;
			for(int i = 0; i < fullBits; i++)
			{
				code <<= 1;
				code |= 1;
			}

			code <<= 1; //	偏离Layer位
			return code;
		}

		public static UInt32 GenerateFullZCoordiateCode(int fullBits)
		{
			UInt32 code = GenerateFullXCoordiateCode(fullBits); //	从X维度开始
			code <<= fullBits;  //	偏移 fullBits
			return code;
		}

		public static UInt32 GenerateFullYCoordiateCode(int fullBits)
		{
			UInt32 code = GenerateFullZCoordiateCode(fullBits); //	从Z维度开始
			code <<= fullBits;  //	偏移 fullBits
			return code;
		}

		
	}
}
