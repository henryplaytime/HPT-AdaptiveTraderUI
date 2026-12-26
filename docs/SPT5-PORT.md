# SPT 5.0（IL2CPP）移植说明

> 本文记录 HPT-AdaptiveTraderUI 从 SPT 4.1.6（Mono / BepInEx 5 / `netstandard2.1`）迁移到
> SPT 5.0（IL2CPP / BepInXDX 6 / `net10.0`）的差异、依据与验证记录。
> 参考：<https://wiki.sp-tushonka.com/modding/SPT_50_Modding> 及该 wiki 的
> `Client_Modding_Guide_50` / `Working_With_IL2CPP` / `Porting_Client_Mods_41_to_50` / `NuGet_Packages` 页。

## 1. 目标环境

| 项 | SPT 4.1.6 时代（v1.x） | SPT 5.0（v2.0.0） |
|---|---|---|
| 客户端 | EFT 0.16.9.5.40743 | EFT 1.3.5.1.48982 |
| 运行时 | Mono | IL2CPP（Unity 6000.5.7f1） |
| 模组运行时 | Mono（.NET Framework） | CoreCLR .NET 10 |
| 加载器 | BepInEx 5.4.23.5 | BepInXDX 6.0.0-be.94 |
| 插件基类 | `BaseUnityPlugin` | `BepInEx.Unity.IL2CPP.BasePlugin` |
| 游戏程序集 | 可反编译的 `Assembly-CSharp.dll` | `BepInEx\interop` 生成的包装程序集 |
| SPT 模块 | `spt-*.dll`（`SPT.*` 命名空间） | `SPTushonka.*.dll`（`SPTushonka.*` 命名空间） |
| 补丁类型 | Prefix / Postfix / Finalizer / **Transpiler** | Prefix / Postfix / Finalizer / Reverse（**没有 Transpiler**） |
| 目标框架 | `netstandard2.1` | `net10.0` |

编译引用（`nuget.config` 已把 `BepInEx.*` / `Il2CppInterop.*` / `UnityEngine.Modules*` /
`EscapeFromTushonka.*` / `SPTushonka.*` 映射到 SP-Tushonka 源）：

- `BepInEx.Unity.IL2CPP` **6.0.0-be.94**（与本地 SPT 5.0 安装内 BepInXDX 一致）
- `EscapeFromTushonka.GameLibs` **1.3.5.1-48982.8**（客户端 1.3.5.1.48982 的 hollowed 引用程序集）
- `SPTushonka.Modules` **5.0.0**（`ModulePatch`、`SPTushonka.Reflection.Il2Cpp` 辅助）
- 三者都带 `PrivateAssets=all`，不会复制到输出目录。

> 说明：本地 SPT 5.0 的 BepInXDX 是 6.0.0-be.94（Il2CppInterop 1.6.26），比
> `spt-il2cpp-doctor 1.1.0` 的基线（be.96 / 1.6.27）旧两个小版本；doctor 会给出提示，但结论仍适用。
> 如以后更新 SPT 5.0，请同步把 `BepInEx.Unity.IL2CPP` 版本改成新安装里的 BepInXDX 版本。

## 2. 移植前的 spt-il2cpp-doctor 基线

对已发布的 v1.1.0（4.1.6 构建）DLL 运行 `scan`（`--spt-dir` 指向本地 SPT 5.0）：

- `LEGACY_FRAMEWORK` ×3：引用了 `BepInEx 5.4.23.5`、`spt-reflection 4.1.6.0`、`BepInEx.BaseUnityPlugin`；
- 3 个补丁的 `GetTargetMethod()` 因为旧代码用反射（`PatchTools.FindDeclaredMethod`）而无法静态解析
  （`UNRESOLVED_DYNAMIC_TARGET`）；
- 状态：`API MIGRATION NEEDED`。

对三个目标方法的 `inspect`（SPT 5.0 interop + native RVA）：

| 目标方法 | 结论 | token | RVA | 共享/内联 |
|---|---|---|---|---|
| `EFT.UI.TraderScreensGroup.Show(TraderScreenController)` | **Patchable** | `0x0602E1AC` | `0x16E8120` | NotShared / 非内联 |
| `EFT.UI.MerchantsList.Show(7 args)` | **Patchable** | `0x0602D9A4` | `0x1692810` | NotShared / 非内联 |
| `EFT.UI.DisplayMoneyPanelTMPText.Show(IEnumerable<Item>)` | **Patchable** | `0x0602B44C` | `0x14D7E40` | NotShared / 非内联 |

因此 3 个 postfix 补丁在 SPT 5.0 上仍然合法，不需要找“内联调用者”。

## 3. 源码改动清单（逐类）

### 3.1 工程 / 插件入口

- `HPT-AdaptiveTraderUI.csproj`：`netstandard2.1` → `net10.0`，`AllowUnsafeBlocks=true`，
  去掉 4.1 的本地 DLL `<Reference>`，改为上面 3 个 NuGet `PackageReference`。
- 新增 `nuget.config`（与 wiki 相同的 `packageSourceMapping`，防止 NuGet 从 nuget.org 选到官方 BepInEx 包）。
- `Plugin.cs`：`BaseUnityPlugin.Awake()` → `BasePlugin.Load()`；`Logger` → `base.Log`；
  `[BepInDependency("com.sptushonka.core")]`；`SPT.Reflection.Patching` → `SPTushonka.Reflection.Patching`；
  加载末尾加 `ModulePatch.Summarise(PluginName)`（在 `LogOutput.log` 里输出补丁汇总）。
- 版本号：`2.0.0`（程序集 `2.0.0.0`）；GUID / Mod Name / 配置路径不变。

### 3.2 补丁目标（去掉动态反射）

旧 `PatchTools.FindDeclaredMethod(typeof(T), "Show", N)` 改为带**完整参数类型**的
`AccessTools.Method`，让 doctor 能静态解析：

- `TraderScreensGroup.Show` → `typeof(TraderScreensGroup.TraderScreenController)`
- `MerchantsList.Show` → `Il2CppSystem.Collections.Generic.IEnumerable<EFT.Trading.Trader>`、
  `QuestController`、`AchievementsController`、`InventoryController`、`IHealthController`、`IEftSession`、`Profile`
- `DisplayMoneyPanelTMPText.Show` → `Il2CppSystem.Collections.Generic.IEnumerable<EFT.InventoryLogic.Item>`

> 注意：SPT 5.0 的 interop 签名里 `Show` 的参数是 `Il2CppSystem.Collections.Generic.IEnumerable<T>`，
> 不是 BCL 的 `System.Collections.Generic.IEnumerable<T>`；`AccessTools.Method` 必须用 interop 类型。
> `Patches/PatchTools.cs` 已删除。

### 3.3 字段变成属性（IL2CPP interop）

IL2CPP 的 interop 生成器会把游戏字段暴露为 **public 属性**（读写都可以，但不能 `ref` 传递）。
旧代码用反射按名字找字段，现在直接访问：

| 旧代码（反射） | SPT 5.0（直接属性） |
|---|---|
| `_containerField = typeof(TraderScreensGroup).GetField("_traderCardsContainer")` | `screen._traderCardsContainer`（`Transform`） |
| `_spawnedCardsField` | `screen._spawnedCards`（`Il2CppSystem.Collections.Generic.List<TraderCard>`） |
| `_cardPrefabField` | `screen._traderCardPrefab`（`TraderCard`） |
| `_tradersContainerField = ...("_tradersContainer")` | `list._tradersContainer`（`RectTransform`） |
| `_traderPanelTemplateField = ...("_traderPanelTemplate")` | `list._traderPanelTemplate`（`TraderPanel`） |

另外新增了更稳的 `Right Person` 解析：优先 `TraderScreensGroup._playerPanel.transform`，
找不到才退回按子节点名 `"Right Person"` 查找（原 4.1 的节点名逻辑保留）。

### 3.4 MonoBehaviour / IL2CPP 对象

- `TraderCardsController`、`MerchantsListController` 各补一个
  `public XxxController(IntPtr pointer) : base(pointer) { }` 构造函数（IL2CPP 注入类必需）。
- Transform → RectTransform 的 `as` 全部换成 `TryCast<RectTransform>()`
  （`UILayoutTools.ToRect(Transform)`）。`as` 对基类包装器不保证拿到实际子类；`TryCast` 检查真实 IL2CPP 类。
- `new GameObject(name, typeof(RectTransform))` → `new GameObject(name, Il2CppType.Of<RectTransform>())`
  （`GameObject` 的组件参数是 `Il2CppSystem.Type`）。
- `UILayoutTools.FindCustomLayoutGroup` 用 `TryCast<GridLayoutGroup>()` /
  `TryCast<HorizontalOrVerticalLayoutGroup>()` 判断是否要跳过标准布局组。
- `UnityEngine.UI.Extensions.FlowLayoutGroup` 在 SPT 5.0 interop 里可直接引用；
  `SpacingX` / `SpacingY` 是属性，`TryReadCustomLayoutParams` 走强类型读取（旧的反射回退保留给其它自定义布局）。
- `ScrollRect.onValueChanged.AddListener/RemoveListener`：缓存 `UnityAction<Vector2>`，
  由 `new System.Action<Vector2>(OnStripScrolled)` 隐式转换（`UnityAction<T>` 定义了
  `implicit operator UnityAction<T>(Action<T>)`）。
- `PlayerCardTweak`：`Comfort.Common.Singleton<MenuUI>.Instance` → `MenuUI.Instance`
  （SPT 5.0 的 `MenuUI : MonoBehaviourSingleton<MenuUI>`，静态 `Instance` 在 `CoreServices.dll`）。
- 诊断代码：`_spawnedCards` 从 `IList` 改为 IL2CPP `List<TraderCard>`，直接索引/`Count`。

### 3.5 命名空间 / 类型位置观察

- `TraderCard` 在 SPT 5.0 interop 里位于**全局命名空间**（`Class TraderCard`，没有 `EFT.UI` 前缀）；
  源码里直接写 `TraderCard` 即可解析。
- `TraderScreensGroup.TraderScreenController` 是 `TraderScreensGroup` 的嵌套 public 类。
- `MerchantsList._tradersContainer` / `_traderPanelTemplate` 等都在 interop 的 `EFT.UI.MerchantsList` 上。

### 3.6 没改的部分

- 配置项、配置路径、GUID、DLL 名、Mod Name 不变；v1.1.0 的“卡条记忆 / 选中商人匹配”逻辑原样保留。
- 界面几何算法、ScrollRect 方案、CHECK1~7 的判定逻辑未改。

## 4. 例子：SPT 5.0 更新模组的写法（本机 `BepInEx/plugins` 抽样）

对已安装的 `KaansQoL 2.1.1`（反编译）核对到的写法：

- 插件入口：`public class Plugin : BasePlugin` + `public override void Load()`；`AddComponent<Treiber>()` 添加常驻
  `MonoBehaviour`；`Treiber(nint pointer) : base(pointer)`。
- 补丁：`using SPTushonka.Reflection.Patching;` + `class X : ModulePatch` + `AccessTools.Method(...)` +
  `[PatchPrefix]` / `[PatchPostfix]`。
- 直接访问原私有字段：`fenster._friendsButton`（interop 属性）。
- `Transform → RectTransform` 用 `TryCast<RectTransform>()`。
- `Button.onClick.AddListener(UnityAction.op_Implicit((Action)(() => ...)))`（等价于我们用的隐式转换）。

这些与本次移植采用的写法一致。

## 5. 验证记录（静态）

| 检查 | 结果 |
|---|---|
| `dotnet build -c Release` | **0 warning / 0 error**；`SPTushonka.Analyzers.IL2CPP` 已作为 analyzer 参与编译 |
| `spt-il2cpp-doctor scan <DLL> --spt-dir <SPT5>` | **CLEAN**，0 诊断；Patch resolution 3/3（0 dynamic / 0 missing / 3 verified in native RVA map） |
| `spt-il2cpp-doctor scan <csproj> --spt-dir <SPT5>` | CLEAN（2 targets） |
| `spt-il2cpp-doctor check-project <csproj>` | CLEAN |
| `spt-il2cpp-doctor check-patches <DLL>` | CLEAN，3/3 目标验证 |
| 依赖版本 | be.94 / GameLibs 48982.8 / SPTushonka.Modules 5.0.0；与本地 SPT 5.0 安装一致（doctor 提示本地旧于其基线） |

## 6. 运行时验收清单（进游戏后逐项打勾）

静态工具不跑游戏循环，以下必须在真实 SPT 5.0 客户端确认：

1. `BepInEx\LogOutput.log` 出现 `正在加载 v2.0.0（SPT 5.0 / BepInXDX 6 / IL2CPP …）` 和 3 条
   `已启用 patch: …`；没有 `[Warning:Il2CppInterop]` detour 警告；`ModulePatch.Summarise` 行显示 3/3。
2. 进入商人界面（顶部卡片条）：
   - 商人卡超过一屏时可用滚轮横向滚动，滚到最右端最后一张卡可见、无空白尾；
   - 切换商人后卡条自动匹配；退出再进停在上次位置（v1.1.0 行为）。
3. 商人选择列表（主界面点商人图标）：`Wrap` 8/11 正常换行、可纵向滚动、点击可切换商人；
   `Horizontal` / `None` 切换正常。
4. 玩家卡美化：Money 右移、间距 10、Background Tile 激活加宽、Background 变黑（可在配置关闭）。
5. 打开 `[Advanced] Diagnostic Dump = true` 后复现一次操作，检查
   `BepInEx\HPT-AdaptiveTraderUI-diag.txt` 里 CHECK1~CHECK7 的结论；重点看 `Right Person` 几何是否解析成功
   （日志里 `容器=TraderCards source=property _traderCardsContainer`）。
6. 退出游戏：进程正常退出，不挂起（若挂起，检查是否有后台线程接触 IL2CPP 对象——本插件没有后台线程）。

> 若节点命名在 1.3.5.1 有变化：界面A 容器与玩家面板已改为走字段属性（`_traderCardsContainer` / `_playerPanel`），
> `MerchantsList` 容器与模板也走属性；仍按名字查找的只剩玩家卡美化里的 `"Money"` / `"Background Tile"` /
> `"Background"` 与回退用的 `"Right Person"` / `"TraderCards"` / `"Traders Container"`。
> 诊断文件会把这些节点的实际层级打印出来，便于快速修正。
