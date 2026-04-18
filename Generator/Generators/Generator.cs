using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generator
{
	public class Generator
	{
		private int m_Dimension;

		private int m_TotalBits;

		private int m_CoordinateBits;

		private int m_MaxLayer;

		private string m_OutputDir;



		public Generator(int dimension, int totalBits, string outputDir)
		{
			m_Dimension = dimension;
			m_TotalBits = totalBits;
			m_CoordinateBits = totalBits / dimension;
			m_MaxLayer = totalBits / dimension;
			m_OutputDir = outputDir;
		}

		public void Generate()
		{
			using (FileStream vtCodeFile = File.Create(m_OutputDir + "/" + "VTCode.cs"))
			{
				using (StreamWriter sw = new StreamWriter(vtCodeFile))
				{
					string codeType = m_TotalBits == 32 ? "UInt32" : "UInt64";

					string intent = "";

					TitleComment(sw);
					UsingNameSpace(sw, "System");
					UsingNameSpace(sw, "System.Collections.Generic");
					BeginNameSpace(sw, ref intent);
					BeginClass(sw, true, ref intent);

					WriteInvalidCode(sw, true, codeType, ref intent);
					WriteMaxLayer(sw, true, "int", m_MaxLayer, ref intent);
					WriteCoordinateMaxValue(sw, true, m_MaxLayer, ref intent);
					WriteOne(sw, true, codeType, ref intent);
					if (m_Dimension > 0)
					{
						if (m_TotalBits == 32)
						{
							UInt32 fullXCoordinate = Util32.GenerateFullXCoordiateCode(m_CoordinateBits);
							GenerateCoordinateMask(sw, true, codeType, fullXCoordinate, Util32.RightMostMask(fullXCoordinate), Define.X_COORDINATE_MASK, ref intent);

							WriteEmptyLine(sw);

							GenerateCoordinateOffset(sw, true, "int", fullXCoordinate, Util32.RightMostMask(fullXCoordinate), Define.X_COORDINATE_OFFSET, ref intent);
						}
						else if (m_TotalBits == 64)
						{
							UInt64 fullXCoordinate = Util64.GenerateFullXCoordiateCode(m_CoordinateBits);
							GenerateCoordinateMask(sw, true, codeType, fullXCoordinate, Util64.RightMostMask(fullXCoordinate), Define.X_COORDINATE_MASK, ref intent);

							WriteEmptyLine(sw);

							GenerateCoordinateOffset(sw, true, "int", fullXCoordinate, Util64.RightMostMask(fullXCoordinate), Define.X_COORDINATE_OFFSET, ref intent);

						}
					}

					if (m_Dimension > 1)
					{
						if (m_TotalBits == 32)
						{
							UInt32 fullZCoordinate = Util32.GenerateFullZCoordiateCode(m_CoordinateBits);
							GenerateCoordinateMask(sw, true, codeType, fullZCoordinate, Util32.RightMostMask(fullZCoordinate), Define.Z_COORDINATE_MASK, ref intent);

							WriteEmptyLine(sw);

							GenerateCoordinateOffset(sw, true, "int", fullZCoordinate, Util32.RightMostMask(fullZCoordinate), Define.Z_COORDINATE_OFFSET, ref intent);
						}
						else if (m_TotalBits == 64)
						{
							UInt64 fullZCoordinate = Util64.GenerateFullZCoordiateCode(m_CoordinateBits);
							GenerateCoordinateMask(sw, true, codeType, fullZCoordinate, Util64.RightMostMask(fullZCoordinate), Define.Z_COORDINATE_MASK, ref intent);

							WriteEmptyLine(sw);

							GenerateCoordinateOffset(sw, true, "int", fullZCoordinate, Util64.RightMostMask(fullZCoordinate), Define.Z_COORDINATE_OFFSET, ref intent);
						}
					}

					if (m_Dimension > 2)
					{
						if (m_TotalBits == 32)
						{
							UInt32 fullYCoordinate = Util32.GenerateFullYCoordiateCode(m_CoordinateBits);
							GenerateCoordinateMask(sw, true, codeType, fullYCoordinate, Util32.RightMostMask(fullYCoordinate), Define.Y_COORDINATE_MASK, ref intent);

							WriteEmptyLine(sw);

							GenerateCoordinateOffset(sw, true, "int", fullYCoordinate, Util32.RightMostMask(fullYCoordinate), Define.Y_COORDINATE_OFFSET, ref intent);
						}
						else if (m_TotalBits == 64)
						{
							UInt64 fullYCoordinate = Util64.GenerateFullYCoordiateCode(m_CoordinateBits);
							GenerateCoordinateMask(sw, true, codeType, fullYCoordinate, Util64.RightMostMask(fullYCoordinate), Define.Y_COORDINATE_MASK, ref intent);

							WriteEmptyLine(sw);

							GenerateCoordinateOffset(sw, true, "int", fullYCoordinate, Util64.RightMostMask(fullYCoordinate), Define.Y_COORDINATE_OFFSET, ref intent);
						}
					}

					WriteEmptyLine(sw);

					GenerateLogMapping(sw, true, "UInt32", "int", Define.LOG_MAPPING, 20, ref intent);

					GeneratePowMapping(sw, true, "int", "UInt32", Define.POW_MAPPING, 20, ref intent);

					GenerateEncodeMethod(sw, true, KeyWords.PUBLIC, codeType, m_Dimension, ref intent);

					GenerateEncodeToLowerMethod(sw, true, KeyWords.PUBLIC, codeType, m_Dimension, ref intent);

					GenerateEncodeToUpperMethod(sw, true, KeyWords.PUBLIC, codeType, m_Dimension, ref intent);

					GenerateRightMostBitMethod(sw, true, KeyWords.PRIVATE, codeType, ref intent);

					GenerateDecodeLayerMethod(sw, true, KeyWords.PUBLIC, codeType, ref intent);

					if (m_Dimension > 0)
					{
						GenerateDecodeXMethod(sw, true, KeyWords.PUBLIC, codeType, ref intent);
					}

					if (m_Dimension > 1)
					{
						GenerateDecodeZMethod(sw, true, KeyWords.PUBLIC, codeType, ref intent);
					}

					if (m_Dimension > 2)
					{
						GenerateDecodeYMethod(sw, true, KeyWords.PUBLIC, codeType, ref intent);
					}

					GenerateDecodeMethod(sw, true, KeyWords.PUBLIC, codeType, m_Dimension, ref intent);

					GenerateCalcNegativeAdjValue(sw, true, KeyWords.PRIVATE, codeType, ref intent);

					GenerateCalcPositiveAdjValue(sw, true, KeyWords.PRIVATE, codeType, ref intent);

					if (m_Dimension > 0)
					{
						GenerateEncodeToNegativeAdjCode(sw, true, KeyWords.PUBLIC, codeType, Define.ENCODE_TO_NEGATIVE_ADJ_X_FUNC_NAME, "x", m_Dimension, 0, ref intent);
						GenerateEncodeToPositiveAdjCode(sw, true, KeyWords.PUBLIC, codeType, Define.ENCODE_TO_POSITIVE_ADJ_X_FUNC_NAME, "x", m_Dimension, 0, ref intent);
					}

					if (m_Dimension > 1)
					{
						GenerateEncodeToNegativeAdjCode(sw, true, KeyWords.PUBLIC, codeType, Define.ENCODE_TO_NEGATIVE_ADJ_Z_FUNC_NAME, "z", m_Dimension, 1, ref intent);
						GenerateEncodeToPositiveAdjCode(sw, true, KeyWords.PUBLIC, codeType, Define.ENCODE_TO_POSITIVE_ADJ_Z_FUNC_NAME, "z", m_Dimension, 1, ref intent);
					}

					if (m_Dimension > 2)
					{
						GenerateEncodeToNegativeAdjCode(sw, true, KeyWords.PUBLIC, codeType, Define.ENCODE_TO_NEGATIVE_ADJ_Y_FUNC_NAME, "y", m_Dimension, 2, ref intent);
						GenerateEncodeToPositiveAdjCode(sw, true, KeyWords.PUBLIC, codeType, Define.ENCODE_TO_POSITIVE_ADJ_Y_FUNC_NAME, "y", m_Dimension, 2, ref intent);
					}

					EndClass(sw, ref intent);

					EndNameSpace(sw, ref intent);
				}
			}
		}

		public void UsingNameSpace(StreamWriter sw, string name)
		{
			sw.WriteLine($"using {name};");
		}

		private void GenerateEncodeToNegativeAdjCode(StreamWriter sw, bool isStatic, string visibleProp, string codeType, string methodName,
			string targetField, int dimension, int curDimension, ref string intent)
		{
			string codeName = "code";
			string layerName = "layer";
			BeginMethod(sw, ref intent, visibleProp, isStatic, methodName,
				new string[] { "bool", codeType },
				new string[] { codeType },
				new string[] { codeName });

			sw.WriteLine($"{intent}bool overflow = false;");

			GenerateDecodeProcedure(sw, ref intent, codeType, codeName, layerName, dimension);

			string newValueName = $"new{targetField.ToUpper()}";

			sw.WriteLine($"{intent}{codeType} maxValue = {s_EncodeCoordinateMasksOrder[curDimension]}[{layerName}] >> {s_EncodeCoordinateOffsetOrder[curDimension]}[{layerName}];");
			sw.WriteLine($"{intent}{codeType} {newValueName} = {Define.CALC_NEGATIVE_ADJ_VALUE_FUNC_NAME}({targetField}, maxValue);");

			BeginIfCondition(sw, $"{newValueName} > {targetField}", ref intent);
			sw.WriteLine($"{intent}overflow = true;");
			EndIfCondition(sw, ref intent);

			sw.WriteLine($"{intent}{targetField} = {newValueName};");

			sw.WriteLine($"{intent}{KeyWords.RETURN} (overflow,{Define.ENCODER_FUNC_NAME}(x,y,z,{layerName}));");

			EndMethod(sw, ref intent);
		}

		private void GenerateEncodeToPositiveAdjCode(StreamWriter sw, bool isStatic, string visibleProp, string codeType, string methodName,
			string targetField, int dimension, int curDimension, ref string intent)
		{
			string codeName = "code";
			string layerName = "layer";
			BeginMethod(sw, ref intent, visibleProp, isStatic, methodName,
				new string[] { "bool", codeType },
				new string[] { codeType },
				new string[] { codeName });

			sw.WriteLine($"{intent}bool overflow = false;");

			GenerateDecodeProcedure(sw, ref intent, codeType, codeName, layerName, dimension);

			string newValueName = $"new{targetField.ToUpper()}";

			sw.WriteLine($"{intent}{codeType} maxValue = {s_EncodeCoordinateMasksOrder[curDimension]}[{layerName}] >> {s_EncodeCoordinateOffsetOrder[curDimension]}[{layerName}];");
			sw.WriteLine($"{intent}{codeType} {newValueName} = {Define.CALC_POSITIVE_ADJ_VALUE_FUNC_NAME}({targetField}, maxValue);");

			BeginIfCondition(sw, $"{newValueName} < {targetField}", ref intent);
			sw.WriteLine($"{intent}overflow = true;");
			EndIfCondition(sw, ref intent);

			sw.WriteLine($"{intent}{targetField} = {newValueName};");

			sw.WriteLine($"{intent}{KeyWords.RETURN} (overflow,{Define.ENCODER_FUNC_NAME}(x,y,z,{layerName}));");

			EndMethod(sw, ref intent);
		}

		private void GenerateCalcNegativeAdjValue(StreamWriter sw, bool isStatic, string visibleProp, string codeType, ref string intent)
		{
			BeginMethod(sw, ref intent, visibleProp, isStatic, Define.CALC_NEGATIVE_ADJ_VALUE_FUNC_NAME,
				new string[] { codeType },
				new string[] { codeType, codeType },
				new string[] { "v", "maxValue" });
			BeginIfCondition(sw, "v == 0", ref intent);
			sw.WriteLine($"{intent}{KeyWords.RETURN} maxValue;");
			EndIfCondition(sw, ref intent);

			sw.WriteLine($"{intent}{KeyWords.RETURN} v - 1;");

			EndMethod(sw, ref intent);
		}

		private void GenerateCalcPositiveAdjValue(StreamWriter sw, bool isStatic, string visibleProp, string codeType, ref string intent)
		{
			BeginMethod(sw, ref intent, visibleProp, isStatic, Define.CALC_POSITIVE_ADJ_VALUE_FUNC_NAME,
				new string[] { codeType },
				new string[] { codeType, codeType },
				new string[] { "v", "maxValue" });
			BeginIfCondition(sw, "v == maxValue", ref intent);
			sw.WriteLine($"{intent}{KeyWords.RETURN} 0;");
			EndIfCondition(sw, ref intent);

			sw.WriteLine($"{intent}{KeyWords.RETURN} v + 1;");

			EndMethod(sw, ref intent);
		}

		private void TitleComment(StreamWriter sw)
		{
			sw.WriteLine("/***********************************");
			sw.WriteLine(" * These Code is Auto Generated.");
			sw.WriteLine($" * Date: {DateTime.Now.ToString("yyyy-MM-dd  H:m:ss")}");
			sw.WriteLine(" ***********************************/");
		}

		private void BeginNameSpace(StreamWriter sw, ref string intent)
		{
			sw.WriteLine($"{intent}{KeyWords.NAMESPACE} {Define.NAME_SAPCE}");
			sw.WriteLine($"{intent}" + "{");
			intent += "\t";
		}

		private void BeginClass(StreamWriter sw, bool isStatic, ref string intent)
		{
			if (!isStatic)
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.CLASS} {Define.CLASS_NAME}");
			}
			else
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.STATIC} {KeyWords.CLASS} {Define.CLASS_NAME}");
			}
			sw.WriteLine($"{intent}" + "{");
			intent += "\t";
		}

		private void WriteInvalidCode(StreamWriter sw, bool isStatic, string codeType, ref string intent)
		{
			if (!isStatic)
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.READONLY} {codeType} {Define.INVALID_CODE} = {codeType}.MaxValue;");
			}
			else
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.STATIC} {KeyWords.READONLY} {codeType} {Define.INVALID_CODE} = {codeType}.MaxValue;");
			}
		}

		private void WriteMaxLayer(StreamWriter sw, bool isStatic, string codeType, int maxLayer, ref string intent)
		{
			if (!isStatic)
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.READONLY} {codeType} {Define.MAX_LAYER} = {maxLayer};");
			}
			else
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.STATIC} {KeyWords.READONLY} {codeType} {Define.MAX_LAYER} = {maxLayer};");
			}
		}

		private void WriteCoordinateMaxValue(StreamWriter sw, bool isStatic, int maxLayer, ref string intent)
		{
			UInt32 value = maxLayer >= 32 ? UInt32.MaxValue : ((1u << maxLayer) - 1u);
			if (!isStatic)
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.READONLY} UInt32 {Define.COORDINATE_MAX_VALUE} = 0x{value.ToString("X8")};");
			}
			else
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.STATIC} {KeyWords.READONLY} UInt32 {Define.COORDINATE_MAX_VALUE} = 0x{value.ToString("X8")};");
			}
		}

		private void WriteOne(StreamWriter sw, bool isStatic, string type, ref string intent)
		{
			if (!isStatic)
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.READONLY} {type} ONE = {1};");
			}
			else
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.STATIC} {KeyWords.READONLY} {type} ONE = {1};");
			}
		}

		private void GenerateCoordinateMask(StreamWriter sw, bool isStatic, string codeType, UInt32 code, UInt32 mask, string coordinateMaskName, ref string intent)
		{
			if (!isStatic)
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.READONLY} {codeType}[] {coordinateMaskName} = ");
			}
			else
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.STATIC} {KeyWords.READONLY} {codeType}[] {coordinateMaskName} = ");
			}
			BeginArray(sw, ref intent);
			int i = 0;
			while (code != 0)
			{
				sw.WriteLine($"{intent}0x{code.ToString("X8")}, // {i++}");
				code = code & (~mask);
				mask <<= 1;
			}
			sw.WriteLine($"{intent}0x{code.ToString("X8")}, // {i++}");
			EndArray(sw, ref intent);
		}

		private void GenerateCoordinateMask(StreamWriter sw, bool isStatic, string codeType, UInt64 code, UInt64 mask, string coordinateMaskName, ref string intent)
		{
			if (!isStatic)
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.READONLY} {codeType}[] {coordinateMaskName} = ");
			}
			else
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.STATIC} {KeyWords.READONLY} {codeType}[] {coordinateMaskName} = ");
			}
			BeginArray(sw, ref intent);
			int i = 0;
			while (code != 0)
			{
				sw.WriteLine($"{intent}0x{code.ToString("X16")}, // {i++}");
				code = code & (~mask);
				mask <<= 1;
			}
			sw.WriteLine($"{intent}0x{code.ToString("X16")}, // {i++}");
			EndArray(sw, ref intent);
		}

		private void GenerateCoordinateOffset(StreamWriter sw, bool isStatic, string offsetType, UInt32 code, UInt32 mask, string coordinateOffsetName, ref string intent)
		{
			if (!isStatic)
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.READONLY} {offsetType}[] {coordinateOffsetName} = ");
			}
			else
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.STATIC} {KeyWords.READONLY} {offsetType}[] {coordinateOffsetName} = ");
			}
			BeginArray(sw, ref intent);
			int i = 0;
			while (code != 0)
			{
				UInt64 offset = Util64.BitLoc(code);
				sw.WriteLine($"{intent}{offset}, // {i++}");
				code = code & (~mask);
				mask <<= 1;
			}
			sw.WriteLine($"{intent}-1, // {i++}");
			EndArray(sw, ref intent);
		}

		private void GenerateCoordinateOffset(StreamWriter sw, bool isStatic, string offsetType, UInt64 code, UInt64 mask, string coordinateOffsetName, ref string intent)
		{
			if (!isStatic)
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.READONLY} {offsetType}[] {coordinateOffsetName} = ");
			}
			else
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.STATIC} {KeyWords.READONLY} {offsetType}[] {coordinateOffsetName} = ");
			}
			BeginArray(sw, ref intent);
			int i = 0;
			while (code != 0)
			{
				UInt64 offset = Util64.BitLoc(code);
				sw.WriteLine($"{intent}{offset}, // {i++}");
				code = code & (~mask);
				mask <<= 1;
			}
			sw.WriteLine($"{intent}-1, // {i++}");
			EndArray(sw, ref intent);
		}

		private void GenerateLogMapping(StreamWriter sw, bool isStatic, string keyType, string valueType, string logMappingName, int count, ref string intent)
		{
			if (!isStatic)
			{
				sw.WriteLine($"{intent}{KeyWords.PRIVATE} {KeyWords.READONLY} Dictionary<{keyType}, {valueType}> {logMappingName} = new Dictionary<{keyType}, {valueType}>()");
			}
			else
			{
				sw.WriteLine($"{intent}{KeyWords.PRIVATE} {KeyWords.STATIC} {KeyWords.READONLY} Dictionary<{keyType}, {valueType}> {logMappingName} = new Dictionary<{keyType}, {valueType}>()");
			}
			sw.WriteLine($"{intent}" + "{");
			intent += "\t";
			for (int i = 0; i < count; i++)
			{
				ulong key = (ulong)1 << i;
				string comma = i < count - 1 ? "," : "";
				sw.WriteLine($"{intent}{{ {key}, {i} }}{comma} // 2^{i} = {key}, log2({key}) = {i}");
			}
			if (intent.Length > 0)
			{
				intent = intent.Substring(0, intent.Length - 1);
			}
			sw.WriteLine($"{intent}" + "};");
		}

		private void GeneratePowMapping(StreamWriter sw, bool isStatic, string keyType, string valueType, string powMappingName, int count, ref string intent)
		{
			if (!isStatic)
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.READONLY} Dictionary<{keyType}, {valueType}> {powMappingName} = new Dictionary<{keyType}, {valueType}>()");
			}
			else
			{
				sw.WriteLine($"{intent}{KeyWords.PUBLIC} {KeyWords.STATIC} {KeyWords.READONLY} Dictionary<{keyType}, {valueType}> {powMappingName} = new Dictionary<{keyType}, {valueType}>()");
			}
			sw.WriteLine($"{intent}" + "{");
			intent += "\t";
			for (int i = 0; i < count; i++)
			{
				ulong value = (ulong)1 << i;
				string comma = i < count - 1 ? "," : "";
				sw.WriteLine($"{intent}{{ {i}, {value} }}{comma} // pow(2, {i}) = {value}");
			}
			if (intent.Length > 0)
			{
				intent = intent.Substring(0, intent.Length - 1);
			}
			sw.WriteLine($"{intent}" + "};");
		}


		private void BeginArray(StreamWriter sw, ref string intent)
		{
			sw.WriteLine($"{intent}" + "{");
			intent += "\t";
		}

		private static readonly string[] s_FieldsOrder =
		{
			"x",
			"y",
			"z"
		};

		private static readonly string[] s_EncodeFieldsOrder =
		{
			"x",
			"z",
			"y"
		};

		private static readonly string[] s_FieldOffsetsOrder =
		{
			"xoffset",
			"yoffset",
			"zoffset"
		};

		private static readonly string[] s_EncodeCoordinateMasksOrder =
		{
			Define.X_COORDINATE_MASK,
			Define.Z_COORDINATE_MASK,
			Define.Y_COORDINATE_MASK
		};

		private static readonly string[] s_EncodeCoordinateOffsetOrder =
		{
			Define.X_COORDINATE_OFFSET,
			Define.Z_COORDINATE_OFFSET,
			Define.Y_COORDINATE_OFFSET
		};

		private static readonly string[] s_DecodeCoordinateMasksOrder =
		{
			Define.X_COORDINATE_MASK,
			Define.Y_COORDINATE_MASK,
			Define.Z_COORDINATE_MASK
		};

		private static readonly string[] s_DecodeCoordinateOffsetOrder =
		{
			Define.X_COORDINATE_OFFSET,
			Define.Y_COORDINATE_OFFSET,
			Define.Z_COORDINATE_OFFSET
		};

		private void GenerateEncodeMethod(StreamWriter sw, bool isStatic, string visibleProp, string codeType, int dimension, ref string intent)
		{
			string[] paramTypes = new string[dimension + 1];
			for (int i = 0; i < dimension; i++)
			{
				paramTypes[i] = codeType;
			}
			paramTypes[paramTypes.Length - 1] = "int";

			string[] paramNames = new string[dimension + 1];
			for (int i = 0; i < dimension; i++)
			{
				paramNames[i] = s_FieldsOrder[i];
			}

			string[] encodeOrders = new string[dimension];
			for (int i = 0; i < dimension; i++)
			{
				encodeOrders[i] = s_EncodeFieldsOrder[i];
			}

			string layerName = "layer";
			paramNames[paramNames.Length - 1] = layerName;

			string encodeExpresion = $"({Define.ONE} << {layerName})";
			for (int i = 0; i < dimension; i++)
			{
				encodeExpresion = $"(({encodeOrders[i]} << ({s_EncodeCoordinateOffsetOrder[i]}[{layerName}])) & {s_EncodeCoordinateMasksOrder[i]}[{layerName}])| {encodeExpresion}";
			}

			BeginMethod(sw, ref intent, visibleProp, isStatic, Define.ENCODER_FUNC_NAME,
			new string[] { codeType },
			paramTypes,
			paramNames);

			GenerateMaxLayerPromiseCondition(sw, codeType, ref intent);
			sw.WriteLine($"{intent}{KeyWords.RETURN} {encodeExpresion};");
			EndMethod(sw, ref intent);
		}

		private void GenerateEncodeToLowerMethod(StreamWriter sw, bool isStatic, string visibleProp, string codeType, int dimension, ref string intent)
		{
			string[] paramsType = new string[dimension + 1];
			paramsType[0] = codeType;
			for (int i = 0; i < dimension; i++)
			{
				paramsType[i + 1] = codeType;
			}

			string codeName = "code";
			string layerName = "layer";

			string[] paramsName = new string[dimension + 1];
			paramsName[0] = codeName;
			for (int i = 0; i < dimension; i++)
			{
				paramsName[i + 1] = s_FieldOffsetsOrder[i];
			}

			BeginMethod(sw, ref intent, visibleProp, isStatic, Define.ENCODE_TO_LOWER_FUNC_NAME,
				new string[] { codeType },
				paramsType, paramsName);

			GenerateDecodeProcedure(sw, ref intent, codeType, codeName, layerName, dimension);

			BeginIfCondition(sw, $"{layerName} <= 0", ref intent);
			sw.WriteLine($"{intent}{KeyWords.RETURN} {Define.INVALID_CODE};");
			EndIfCondition(sw, ref intent);

			string encodeParams = "layer - 1";
			for (int i = dimension - 1; i >= 0; i--)
			{
				encodeParams = $"({s_FieldsOrder[i]} << 1) | {s_FieldOffsetsOrder[i]}, {encodeParams}";
			}

			sw.WriteLine($"{intent}{KeyWords.RETURN} {Define.ENCODER_FUNC_NAME}({encodeParams});");

			EndMethod(sw, ref intent);
		}

		private void GenerateEncodeToUpperMethod(StreamWriter sw, bool isStatic, string visibleProp, string codeType, int dimension, ref string intent)
		{
			string[] paramsType = new string[1];
			paramsType[0] = codeType;

			string codeName = "code";
			string layerName = "layer";

			string[] paramsName = new string[1];
			paramsName[0] = codeName;

			BeginMethod(sw, ref intent, visibleProp, isStatic, Define.ENCODE_TO_UPPER_FUNC_NAME,
				new string[] { codeType },
				paramsType, paramsName);

			GenerateDecodeProcedure(sw, ref intent, codeType, codeName, layerName, dimension);

			BeginIfCondition(sw, $"{layerName} >= {Define.MAX_LAYER}", ref intent);
			sw.WriteLine($"{intent}{KeyWords.RETURN} {Define.INVALID_CODE};");
			EndIfCondition(sw, ref intent);

			string encodeParams = "layer + 1";
			for (int i = dimension - 1; i >= 0; i--)
			{
				encodeParams = $"{s_FieldsOrder[i]} >> 1, {encodeParams}";
			}

			sw.WriteLine($"{intent}{KeyWords.RETURN} {Define.ENCODER_FUNC_NAME}({encodeParams});");

			EndMethod(sw, ref intent);
		}

		private void GenerateDecodeProcedure(StreamWriter sw, ref string intent, string codeType, string codeName, string layerName, int dimension)
		{
			string retExpresion = $"int {layerName}";
			for (int i = dimension - 1; i >= 0; i--)
			{
				retExpresion = $"{codeType} {s_FieldsOrder[i]}, {retExpresion}";
			}
			sw.WriteLine($"{intent}({retExpresion}) = {Define.DECODE_FUNC_NAME}({codeName});");
		}

		private void GenerateDecodeLayerMethod(StreamWriter sw, bool isStatic, string visibleProp, string codeType, ref string intent)
		{
			BeginMethod(sw, ref intent, visibleProp, isStatic, Define.DECODE_LAYER_FUNC_NAME,
				new string[] { "int" },
				new string[] { codeType },
				new string[] { "code" });
			sw.WriteLine($"{intent}{KeyWords.RETURN} {Define.LOG_MAPPING}[{Define.RIGHT_MOST_BIT_FUNC_NAME}(code)];");
			EndMethod(sw, ref intent);
		}

		private void GenerateDecodeXMethod(StreamWriter sw, bool isStatic, string visibleProp, string codeType, ref string intent)
		{
			BeginMethod(sw, ref intent, visibleProp, isStatic, Define.DECODE_X_FUNC_NAME,
				new string[] { codeType },
				new string[] { codeType },
				new string[] { "code" });
			GenerateDecodeLayerProcedure(sw, "layer", "code", ref intent);
			GenerateMaxLayerPromiseCondition(sw, codeType, ref intent);
			sw.WriteLine($"{intent}{KeyWords.RETURN} (code & ({Define.X_COORDINATE_MASK}[layer])) >> ({Define.X_COORDINATE_OFFSET}[layer]);");
			EndMethod(sw, ref intent);
		}

		private void GenerateDecodeYMethod(StreamWriter sw, bool isStatic, string visibleProp, string codeType, ref string intent)
		{
			BeginMethod(sw, ref intent, visibleProp, isStatic, Define.DECODE_Y_FUNC_NAME,
				new string[] { codeType },
				new string[] { codeType },
				new string[] { "code" });
			GenerateDecodeLayerProcedure(sw, "layer", "code", ref intent);
			GenerateMaxLayerPromiseCondition(sw, codeType, ref intent);
			sw.WriteLine($"{intent}{KeyWords.RETURN} (code & ({Define.Y_COORDINATE_MASK}[layer])) >> ({Define.Y_COORDINATE_OFFSET}[layer]);");
			EndMethod(sw, ref intent);
		}

		private void GenerateDecodeZMethod(StreamWriter sw, bool isStatic, string visibleProp, string codeType, ref string intent)
		{
			BeginMethod(sw, ref intent, visibleProp, isStatic, Define.DECODE_Z_FUNC_NAME,
				new string[] { codeType },
				new string[] { codeType },
				new string[] { "code" });
			GenerateDecodeLayerProcedure(sw, "layer", "code", ref intent);
			GenerateMaxLayerPromiseCondition(sw, codeType, ref intent);
			sw.WriteLine($"{intent}{KeyWords.RETURN} (code & ({Define.Z_COORDINATE_MASK}[layer])) >> ({Define.Z_COORDINATE_OFFSET}[layer]);");
			EndMethod(sw, ref intent);
		}

		private void GenerateDecodeMethod(StreamWriter sw, bool isStatic, string vidibleProp, string codeType, int dimension, ref string intent)
		{
			string[] retTypes = new string[dimension + 1];
			for (int i = 0; i < dimension; i++)
			{
				retTypes[i] = codeType;
			}
			retTypes[retTypes.Length - 1] = "int";

			string layerName = "layer";
			string codeName = "code";

			BeginMethod(sw, ref intent, vidibleProp, isStatic, Define.DECODE_FUNC_NAME,
				retTypes,
				new string[] { codeType },
				new string[] { codeName });

			GenerateDecodeLayerProcedure(sw, layerName, codeName, ref intent);

			BeginIfCondition(sw, $"{layerName} > {Define.MAX_LAYER}", ref intent);

			string invalidResultExp = "layer";
			for (int i = 0; i < dimension; i++)
			{
				invalidResultExp = $"{Define.INVALID_CODE}, {invalidResultExp}";
			}

			sw.WriteLine($"{intent}{KeyWords.RETURN} ({invalidResultExp});");
			EndIfCondition(sw, ref intent);

			string decodeExpresion = $"{layerName}";

			for (int i = dimension - 1; i >= 0; i--)
			{
				decodeExpresion = $"({codeName} & ({s_DecodeCoordinateMasksOrder[i]}[{layerName}])) >> ({s_DecodeCoordinateOffsetOrder[i]}[{layerName}]), {decodeExpresion}";
			}

			sw.WriteLine($"{intent}{KeyWords.RETURN} ({decodeExpresion});");

			EndMethod(sw, ref intent);
		}

		private void GenerateDecodeLayerProcedure(StreamWriter sw, string layerName, string codeName, ref string intent)
		{
			sw.WriteLine($"{intent}int {layerName} = {Define.DECODE_LAYER_FUNC_NAME}({codeName});");
		}

		private void GenerateRightMostBitMethod(StreamWriter sw, bool isStatic, string visibleProp, string codeType, ref string intent)
		{
			BeginMethod(sw, ref intent, visibleProp, isStatic, Define.RIGHT_MOST_BIT_FUNC_NAME,
				new string[] { codeType },
				new string[] { codeType },
				new string[] { "v" });
			sw.WriteLine($"{intent}{KeyWords.RETURN} (v & (v - 1)) ^ v;");
			EndMethod(sw, ref intent);
		}

		private void GenerateMaxLayerPromiseCondition(StreamWriter sw, string codeType, ref string intent)
		{
			BeginIfCondition(sw, $"layer > MAX_LAYER", ref intent);
			sw.WriteLine($"{intent}{KeyWords.RETURN} {Define.INVALID_CODE};");
			EndIfCondition(sw, ref intent);
		}

		private void BeginIfCondition(StreamWriter sw, string condition, ref string intent)
		{
			sw.WriteLine($"{intent}if({condition})");
			sw.WriteLine($"{intent}" + "{");
			intent += "\t";
		}

		private void EndIfCondition(StreamWriter sw, ref string intent)
		{
			if (intent.Length > 0)
			{
				intent = intent.Substring(0, intent.Length - 1);
			}
			sw.WriteLine($"{intent}" + "}");
		}

		private void BeginMethod(StreamWriter sw, ref string intent, string visibleProp, bool isStatic, string methodName, string[] retTypes, string[] paramsType, string[] paramsNames)
		{
			string declare = $"{intent}{visibleProp}";
			if (isStatic)
			{
				declare = $"{declare} {KeyWords.STATIC}";
			}
			if (retTypes.Length == 1)
			{
				declare = $"{declare} {retTypes[0]}";
			}
			else
			{
				declare = $"{declare} (";
				for (int i = 0; i < retTypes.Length; i++)
				{
					string append = i != retTypes.Length - 1 ? retTypes[i] + "," : retTypes[i] + ")";
					declare = $"{declare}{append}";
				}
			}

			declare = $"{declare} {methodName}";

			if (paramsType.Length > 0)
			{
				declare = $"{declare}(";
				for (int i = 0; i < paramsType.Length; i++)
				{
					string append = $"{paramsType[i]} {paramsNames[i]}";
					if (i != paramsType.Length - 1)
					{
						append += ",";
					}
					else
					{
						append += ")";
					}
					declare = $"{declare}{append}";
				}
			}
			else
			{
				declare = $"{declare}()";
			}
			sw.WriteLine(declare);
			sw.WriteLine($"{intent}" + "{");
			intent += "\t";
		}

		private void EndMethod(StreamWriter sw, ref string intent)
		{
			if (intent.Length > 0)
			{
				intent = intent.Substring(0, intent.Length - 1);
			}
			sw.WriteLine($"{intent}" + "}");
		}

		private void EndArray(StreamWriter sw, ref string intent)
		{
			if (intent.Length > 0)
			{
				intent = intent.Substring(0, intent.Length - 1);
			}
			sw.WriteLine($"{intent}" + "};");
		}

		private void WriteEmptyLine(StreamWriter sw)
		{
			sw.WriteLine("");
		}

		private void EndClass(StreamWriter sw, ref string intent)
		{
			if (intent.Length > 0)
			{
				intent = intent.Substring(0, intent.Length - 1);
			}
			sw.WriteLine($"{intent}" + "}");
		}

		private void EndNameSpace(StreamWriter sw, ref string intent)
		{
			if (intent.Length > 0)
			{
				intent = intent.Substring(0, intent.Length - 1);
			}
			sw.WriteLine($"{intent}" + "}");
		}
	}
}
