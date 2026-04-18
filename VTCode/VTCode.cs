/***********************************
 * These Code is Auto Generated.
 * Date: 2025-06-29  17:0:52
 ***********************************/
using System;
namespace VTCode
{
	public static class VTCode
	{
		public static readonly UInt32 INVALID_CODE = UInt32.MaxValue;
		public static readonly UInt32 MAX_LAYER = 16;
		public static readonly UInt32 ONE = 1;
		public static readonly UInt32[] X_COORDINATE_MASK =
		{
			0x0001FFFE, // 0
			0x0001FFFC, // 1
			0x0001FFF8, // 2
			0x0001FFF0, // 3
			0x0001FFE0, // 4
			0x0001FFC0, // 5
			0x0001FF80, // 6
			0x0001FF00, // 7
			0x0001FE00, // 8
			0x0001FC00, // 9
			0x0001F800, // 10
			0x0001F000, // 11
			0x0001E000, // 12
			0x0001C000, // 13
			0x00018000, // 14
			0x00010000, // 15
			0x00000000, // 16
		};

		public static readonly int[] X_COORDINATE_OFFSET =
		{
			1, // 0
			2, // 1
			3, // 2
			4, // 3
			5, // 4
			6, // 5
			7, // 6
			8, // 7
			9, // 8
			10, // 9
			11, // 10
			12, // 11
			13, // 12
			14, // 13
			15, // 14
			16, // 15
			-1, // 16
		};
		public static readonly UInt32[] Z_COORDINATE_MASK =
		{
			0xFFFE0000, // 0
			0xFFFC0000, // 1
			0xFFF80000, // 2
			0xFFF00000, // 3
			0xFFE00000, // 4
			0xFFC00000, // 5
			0xFF800000, // 6
			0xFF000000, // 7
			0xFE000000, // 8
			0xFC000000, // 9
			0xF8000000, // 10
			0xF0000000, // 11
			0xE0000000, // 12
			0xC0000000, // 13
			0x80000000, // 14
			0x00000000, // 15
		};

		public static readonly int[] Z_COORDINATE_OFFSET =
		{
			17, // 0
			18, // 1
			19, // 2
			20, // 3
			21, // 4
			22, // 5
			23, // 6
			24, // 7
			25, // 8
			26, // 9
			27, // 10
			28, // 11
			29, // 12
			30, // 13
			31, // 14
			-1, // 15
		};
		public static UInt32 Encode(UInt32 x, UInt32 y, int layer)
		{
			if ((UInt32)layer > MAX_LAYER)
			{
				return INVALID_CODE;
			}
			return ((y << (Z_COORDINATE_OFFSET[layer])) & Z_COORDINATE_MASK[layer]) | ((x << (X_COORDINATE_OFFSET[layer])) & X_COORDINATE_MASK[layer]) | (ONE << layer);
		}
		public static UInt32 EncodeToLower(UInt32 code, UInt32 xoffset, UInt32 yoffset)
		{
			(UInt32 x, UInt32 z, int layer) = Decode(code);
			if (layer <= 0)
			{
				return INVALID_CODE;
			}
			return Encode((x << 1) | xoffset, (z << 1) | yoffset, layer - 1);
		}
		public static UInt32 EncodeToUpper(UInt32 code)
		{
			(UInt32 x, UInt32 z, int layer) = Decode(code);
			if ((UInt32)layer >= MAX_LAYER)
			{
				return INVALID_CODE;
			}
			return Encode(x >> 1, z >> 1, layer + 1);
		}
		private static UInt32 RightMostBit(UInt32 v)
		{
			return (v & (v - 1)) ^ v;
		}
		public static int DecodeLayer(UInt32 code)
		{
			return (int)Math.Log(RightMostBit(code), 2);
		}
		public static UInt32 DecodeX(UInt32 code)
		{
			int layer = DecodeLayer(code);
			if ((UInt32)layer > MAX_LAYER)
			{
				return INVALID_CODE;
			}
			return (code & (X_COORDINATE_MASK[layer])) >> (X_COORDINATE_OFFSET[layer]);
		}
		public static UInt32 DecodeZ(UInt32 code)
		{
			int layer = DecodeLayer(code);
			if ((UInt32)layer > MAX_LAYER)
			{
				return INVALID_CODE;
			}
			return (code & (Z_COORDINATE_MASK[layer])) >> (Z_COORDINATE_OFFSET[layer]);
		}
		public static (UInt32, UInt32, int) Decode(UInt32 code)
		{
			int layer = DecodeLayer(code);
			if ((UInt32)layer > MAX_LAYER)
			{
				return (INVALID_CODE, INVALID_CODE, layer);
			}
			return ((code & (X_COORDINATE_MASK[layer])) >> (X_COORDINATE_OFFSET[layer]), (code & (Z_COORDINATE_MASK[layer])) >> (Z_COORDINATE_OFFSET[layer]), layer);
		}
		private static UInt32 CalcNegativeAdjValue(UInt32 v, UInt32 maxValue)
		{
			if (v == 0)
			{
				return maxValue;
			}
			return v - 1;
		}
		private static UInt32 CalcPositiveAdjValue(UInt32 v, UInt32 maxValue)
		{
			if (v == maxValue)
			{
				return 0;
			}
			return v + 1;
		}
		public static (bool, UInt32) EncodeToNegativeAdjX(UInt32 code)
		{
			bool overflow = false;
			(UInt32 x, UInt32 z, int layer) = Decode(code);
			UInt32 maxValue = X_COORDINATE_MASK[layer] >> X_COORDINATE_OFFSET[layer];
			UInt32 newX = CalcNegativeAdjValue(x, maxValue);
			if (newX > x)
			{
				overflow = true;
			}
			x = newX;
			return (overflow, Encode(x, z, layer));
		}
		public static (bool, UInt32) EncodeToPositiveAdjX(UInt32 code)
		{
			bool overflow = false;
			(UInt32 x, UInt32 z, int layer) = Decode(code);
			UInt32 maxValue = X_COORDINATE_MASK[layer] >> X_COORDINATE_OFFSET[layer];
			UInt32 newX = CalcPositiveAdjValue(x, maxValue);
			if (newX < x)
			{
				overflow = true;
			}
			x = newX;
			return (overflow, Encode(x, z, layer));
		}
		public static (bool, UInt32) EncodeToNegativeAdjZ(UInt32 code)
		{
			bool overflow = false;
			(UInt32 x, UInt32 z, int layer) = Decode(code);
			UInt32 maxValue = Z_COORDINATE_MASK[layer] >> Z_COORDINATE_OFFSET[layer];
			UInt32 newZ = CalcNegativeAdjValue(z, maxValue);
			if (newZ > z)
			{
				overflow = true;
			}
			z = newZ;
			return (overflow, Encode(x, z, layer));
		}
		public static (bool, UInt32) EncodeToPositiveAdjZ(UInt32 code)
		{
			bool overflow = false;
			(UInt32 x, UInt32 z, int layer) = Decode(code);
			UInt32 maxValue = Z_COORDINATE_MASK[layer] >> Z_COORDINATE_OFFSET[layer];
			UInt32 newZ = CalcPositiveAdjValue(z, maxValue);
			if (newZ < z)
			{
				overflow = true;
			}
			z = newZ;
			return (overflow, Encode(x, z, layer));
		}
	}
}
