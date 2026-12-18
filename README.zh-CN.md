<p align="center"><a href="README.md">English</a> · <strong>简体中文</strong></p>

![双核逃脱，月夜工厂前的小核](Media/Cover.png)

<p align="center">
  <a href="https://github.com/wengmingxiong98-prog/Dual-Core-Escape/releases/latest/download/DualCoreEscape-Windows-x64.zip"><img src="https://img.shields.io/badge/Download_Windows_x64-ZIP_101_MB-40e4e9?style=for-the-badge&amp;labelColor=102337" alt="Download Windows x64 ZIP (101 MB)"></a>
  <a href="https://github.com/wengmingxiong98-prog/Dual-Core-Escape/releases"><img src="https://img.shields.io/badge/Release_notes-v1.0.0-ffb743?style=for-the-badge&amp;labelColor=102337" alt="Release notes v1.0.0"></a>
</p>

# 双核逃脱 · Dual Core Escape

小核在一间上了锁的仓库里醒来。面前的木箱能压住开门的踏板，也能垫在脚下，帮你够到二楼的梯子。你会先走哪条路？

| **仓库** · 借木箱跳上高处 | **屋顶** · 看准预警灯的节奏 |
| :---: | :---: |
| ![小核跃过机械师，落在木箱上](Media/Jump.gif) | ![黄色预警灯亮起后，红色激光依次启动](Media/Lasers.gif) |

## 在 Windows 上试玩

[下载 Windows 64 位游戏包](https://github.com/wengmingxiong98-prog/Dual-Core-Escape/releases/latest/download/DualCoreEscape-Windows-x64.zip)，**完整解压**后双击 `DualCoreEscape.exe`。请保留同目录下的数据文件夹和 DLL。无需安装 Unity。游戏内文字为英文。

> **存档提醒**　确认 **New Game** 会清空**两关**的检查点、最佳时间、宝石和星数。想保留进度，请点 **Continue**，选关后从最近的检查点继续。

## 两关怎么玩

**01 · 双核逃脱**　沿维修竖井向上爬，在木板倾斜时起跳，给货梯通电后登上屋顶。沿途找齐三枚研究芯片，交给屋顶的林博士，就能解锁另一种结局。

**02 · 能源危机**　冲刺穿越激光，用磁力手套吸引铁箱，再升高水位，踩着浮箱登上高台。试试救回三台无人机，再挑战最后的 30 秒限时撤离。

![泵站里的浮箱、水面和上升气流](Media/PumpStation.png)

**每关最多三颗星。** 成功通关、单局收集至少一半宝石、死亡不超过三次，每项各得一星。

## 键盘操作

| 按键 | 功能 |
| --- | --- |
| A / D · W / S | 左右移动和推箱 · 攀爬梯子或绳索 |
| 空格 | 跳跃，解锁二段跳后可在空中再按一次 |
| E | 对话、操作机关、救援无人机或开门 |
| Shift | 获得冲刺电池后向前冲刺 |
| 按住 F | 吸引铁箱或召来隐藏平台 |
| R | 游戏中重置机关，通关后重玩本关 |
| J / Tab · H · Esc | 任务日志 · 操作说明 · 暂停或返回 |

## 在 Unity 中打开

1. 克隆仓库，在 Unity Hub 中添加项目根目录。
2. 使用 **Unity 6000.3.25f1** 打开，等待依赖包恢复。
3. 打开 [SampleScene](Assets/Scenes/SampleScene.unity) 并点击 **Play**。关卡会在运行时生成。

可以从[关卡生成](Assets/DualCore/Scripts/Level)、[角色控制](Assets/DualCore/Scripts/Player/PlayerController.cs)和[水流与气流渲染](Assets/DualCore/Scripts/Mechanics/PumpFlow.cs)读起。构建 Windows 版本时，需要安装 Windows Build Support，并在 Build Profiles 中选择 Windows x86-64。
