<div align="center">

# VTCode

**Variable-Tree Code — 可变维度层级空间编码系统**

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Language](https://img.shields.io/badge/C%23-12.0-239120?logo=csharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![License](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

将多维空间坐标压缩为单个整数，用位运算实现 O(1) 的编码、解码与层级遍历。

</div>

---

## 这是什么？

VTCode 是一种**层级式空间编码（Hierarchical Spatial Encoding）**方案。它把多维坐标 (x, z) 或 (x, y, z) 编码进一个 32 位或 64 位整数中，同时保留**层级（Layer）**信息。

### 核心思想

```
┌─────────────────────────────────────────────────────┐
│                   32-bit VTCode                      │
├──────────┬──────────┬────────────────────────────────┤
│  Layer   │  Z 坐标  │         X 坐标                 │
│  (1 bit) │ (N bits) │        (N bits)                │
├──────────┴──────────┴────────────────────────────────┤
│  Layer 0  → 15 bit X + 15 bit Z  → 精度最高          │
│  Layer 15 →  0 bit X +  0 bit Z  → 表示整个空间      │
└─────────────────────────────────────────────────────┘
```

- **Layer 越小** → 坐标精度越高，表示的网格越小
- **Layer 越大** → 坐标精度越低，表示的区域越大
- 最低位 1 的位置决定 Layer（类似 Morton Code 的层级标识）

### 特性

| 特性 | 说明 |
|------|------|
| **可变维度** | 支持 2D (x, z) 和 3D (x, y, z) |
| **可变位宽** | 支持 32 位 (`UInt32`) 和 64 位 (`UInt64`) |
| **O(1) 编解码** | 纯位运算，无循环，零分配 |
| **层级遍历** | O(1) 获取父节点、子节点 |
| **邻域查询** | O(1) 获取相邻格子的编码 |
| **溢出检测** | 邻域查询自动检测边界溢出 |
| **代码生成** | 通过 Generator 按需生成，零运行时依赖 |

---

## 项目结构

```
VTCode/
├── VTCode.sln               # Visual Studio 解决方案
├── Generator/               # 🔧 代码生成器（独立工具）
│   ├── GeneratorMain.cs     #   入口
│   ├── Generators/
│   │   ├── Generator.cs     #   核心生成逻辑
│   │   ├── Define.cs        #   名称/常量定义
│   │   └── KeyWords.cs      #   C# 关键字映射
│   └── Util/
│       ├── Util32.cs        #   32位位运算工具
│       └── Util64.cs        #   64位位运算工具
├── VTCode/                  # 📦 生成的运行时库（示例输出）
│   ├── VTCode.cs            #   自动生成的编解码 API
│   └── VTCodeSystem.cs      #   系统参数初始化接口
└── Console/                 # 🧪 测试/调试控制台
    └── Program.cs
```

---

## 快速开始

### 环境要求

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 v17.8+（可选）

### 1. 生成 VTCode 库

使用 Generator 根据你的维度和位宽需求生成代码：

```bash
cd Generator

# 默认：3维 / 32位 / 输出到当前目录
dotnet run

# 自定义参数：<维度> <总位数> <输出目录>
# 2维 (x,z) 编码，32位
dotnet run -- 2 32 ../VTCode/

# 3维 (x,y,z) 编码，64位
dotnet run -- 3 64 ../VTCode/
```

**参数说明：**

| 参数 | 说明 | 可选值 |
|------|------|--------|
| `dimension` | 空间维度 | `2` (XZ) 或 `3` (XYZ) |
| `totalBits` | 整数位宽 | `32` 或 `64` |
| `outputDir` | 输出目录路径 | 任意有效路径 |

### 2. 使用生成的 API

将生成的 `VTCode.cs` 引入你的项目，即可使用：

```csharp
using VTCode;

// ── 编码 ──
uint code = VTCode.Encode(x: 100, z: 50, layer: 5);

// ── 解码 ──
(uint x, uint z, int layer) = VTCode.Decode(code);
int    layer = VTCode.DecodeLayer(code);
uint   x     = VTCode.DecodeX(code);
uint   z     = VTCode.DecodeZ(code);

// ── 层级遍历 ──
uint parent       = VTCode.EncodeToUpper(code);                    // 父节点
uint child        = VTCode.EncodeToLower(code, xOff: 1, zOff: 0); // 子节点

// ── 邻域查询 ──
(bool overflowXNeg, uint negX) = VTCode.EncodeToNegativeAdjX(code); // X-1
(bool overflowXPos, uint posX) = VTCode.EncodeToPositiveAdjX(code); // X+1
(bool overflowZNeg, uint negZ) = VTCode.EncodeToNegativeAdjZ(code); // Z-1
(bool overflowZPos, uint posZ) = VTCode.EncodeToPositiveAdjZ(code); // Z+1
```

### 3. 典型应用场景

#### 游戏地图 — 四叉树/八叉树空间索引

```csharp
// 将世界坐标映射到 VTCode 层级网格
uint cell = VTCode.Encode(
    x: (uint)(worldX / cellSize),
    z: (uint)(worldZ / cellSize),
    layer: targetLayer);

// 查找所有相邻格子（用于 AOI / 碰撞检测）
var neighbors = new List<uint>();
foreach (var adj in new[] {
    VTCode.EncodeToNegativeAdjX(cell),
    VTCode.EncodeToPositiveAdjX(cell),
    VTCode.EncodeToNegativeAdjZ(cell),
    VTCode.EncodeToPositiveAdjZ(cell)
})
{
    if (!adj.Item1) neighbors.Add(adj.Item2); // 跳过越界
}
```

#### LOD（Level of Detail）层级管理

```csharp
// 低 LOD → 高 Layer（大范围低精度）
uint lod0 = VTCode.Encode(worldX, worldZ, layer: 10);

// 高 LOD → 低 Layer（小范围高精度）
uint lod2 = VTCode.EncodeToLower(lod0, xOffset: 0, zOffset: 0);
```

---

## API 参考

| 方法 | 返回值 | 说明 |
|------|--------|------|
| `Encode(x, z, layer)` | `UInt32` | 将坐标编码为 VTCode |
| `Decode(code)` | `(UInt32, UInt32, int)` | 解码为 (x, z, layer) |
| `DecodeLayer(code)` | `int` | 解码层级 |
| `DecodeX(code)` | `UInt32` | 解码 X 坐标 |
| `DecodeZ(code)` | `UInt32` | 解码 Z 坐标 |
| `EncodeToUpper(code)` | `UInt32` | 获取父节点（更高层） |
| `EncodeToLower(code, xOff, zOff)` | `UInt32` | 获取指定子节点 |
| `EncodeToNegativeAdjX(code)` | `(bool, UInt32)` | X 方向相邻（小），bool 为溢出标记 |
| `EncodeToPositiveAdjX(code)` | `(bool, UInt32)` | X 方向相邻（大），bool 为溢出标记 |
| `EncodeToNegativeAdjZ(code)` | `(bool, UInt32)` | Z 方向相邻（小），bool 为溢出标记 |
| `EncodeToPositiveAdjZ(code)` | `(bool, UInt32)` | Z 方向相邻（大），bool 为溢出标记 |

> 3D 模式下额外提供 `DecodeY`、`EncodeToNegativeAdjY`、`EncodeToPositiveAdjY` 等方法。

---

## 编码原理

以 2D / 32 位为例：

```
32-bit 整数布局:
Bit:  31  30  29 ... 17  16  15  14  13 ... 2  1  0
      ├── Z 坐标域 ──┤   ├── X 坐标域 ──┤  L

L = Layer 位（最低位的 1）
X = 坐标在 L 之上的位段
Z = 坐标在 X 之上的位段
```

**关键公式：**

```
Layer = log2(code & -code)       // 提取最低位 1 的位置
X = (code & MASK_X[layer]) >> OFFSET_X[layer]
Z = (code & MASK_Z[layer]) >> OFFSET_Z[layer]
```

每向上一层（Layer + 1），X 和 Z 各丢弃最低 1 bit，区域扩大 2 倍。

---

## 构建与测试

```bash
# 克隆仓库
git clone https://github.com/VTCodeGroup/VTCode.git
cd VTCode

# 还原依赖
dotnet restore

# 构建
dotnet build

# 运行 Generator（生成 VTCode.cs）
dotnet run --project Generator -- 2 32 ./VTCode/
```

---

## 后续开发计划

- [ ] **NuGet 包发布** — 将 VTCode 打包为 NuGet 库，支持一键引入
- [ ] **更多语言支持** — Generator 增加 C++、Rust、Go 输出后端
- [ ] **范围查询** — 给定一个 VTCode，快速枚举其下所有子节点的编码范围
- [ ] **批量编码/解码** — SIMD 加速的批量操作 API
- [ ] **序列化支持** — JSON / Protocol Buffers / MessagePack 集成
- [ ] **可视化调试工具** — Web 端 VTCode 可视化查看器
- [ ] **单元测试覆盖** — 完整的边界条件测试与性能基准
- [ ] **Configurable 生成** — 支持自定义命名空间、类名、访问修饰符
- [ ] **Unity/Unreal 插件** — 游戏引擎集成包

---

## 贡献

欢迎提交 Issue 和 Pull Request。

1. Fork 本仓库
2. 创建特性分支 (`git checkout -b feature/amazing-feature`)
3. 提交更改 (`git commit -m 'Add amazing feature'`)
4. 推送到分支 (`git push origin feature/amazing-feature`)
5. 提交 Pull Request

---

## 许可证

本项目基于 [MIT License](LICENSE) 开源。

---

<div align="center">

**VTCode** — 把空间塞进一个整数里。

</div>
