using System;
using System.IO;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using SPTushonka.Reflection.Patching;
using AdaptiveTraderUI.Patches;

namespace AdaptiveTraderUI
{
    /// <summary>
    /// 插件入口（SPT 5.0 / BepInXDX 6 / IL2CPP）。
    ///
    /// Forge 要求：
    ///   - GUID 使用本项目自己的反向域名：com.henryplaytime.adaptivetraderui
    ///   - [BepInPlugin] 名称必须是"用户名-ModName"：henryplaytime-AdaptiveTraderUI
    ///   - 版本号必须与 csproj / 发布包 / Forge 页面一致：2.0.0
    ///
    /// 配置文件名由 GUID 派生：BepInEx\config\com.henryplaytime.adaptivetraderui.cfg
    ///
    /// SPT 5.0 迁移要点：
    ///   - 基类由 BepInEx 5 的 BaseUnityPlugin 改为 BepInEx 6(BepInXDX) 的 BasePlugin；
    ///   - 入口由 Awake() 改为 override Load()；
    ///   - 依赖 com.sptushonka.core（同时启用主线程调度器，并保证 SPT 模块先加载）；
    ///   - Harmony 补丁统一走 SPTushonka.Reflection.Patching.ModulePatch（直接 Harmony.Patch 会被 SPT 禁用）。
    ///
    /// 注意：本插件与原 Kaeno-TraderScrolling / AdjustableTraderRows 功能重叠。
    /// 安装前必须移除旧 DLL；启动时也会检测旧 Kaeno 插件，若仍存在则本次不启用任何 patch，
    /// 避免两个插件同时修改同一套商人界面。
    /// </summary>
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency("com.sptushonka.core")]
    public sealed class Plugin : BasePlugin
    {
        public const string PluginGuid = "com.henryplaytime.adaptivetraderui";
        public const string PluginName = "henryplaytime-AdaptiveTraderUI";
        public const string PluginVersion = "2.0.0";

        private const string LegacyKaenoPluginFileName = "Kaeno-TraderScrolling.dll";

        public override void Load()
        {
            // 本文件里的静态日志类也叫 Log，和 BasePlugin.Log 属性重名，必须加命名空间限定。
            AdaptiveTraderUI.Log.Init(base.Log);
            AdaptiveTraderUI.Log.Info("正在加载 v" + PluginVersion + "（SPT 5.0 / BepInXDX 6 / IL2CPP，GUID=" + PluginGuid + "）");

            try
            {
                ModConfig.Bind(Config);
            }
            catch (Exception ex)
            {
                AdaptiveTraderUI.Log.Exception("加载配置失败，插件将继续以默认值运行", ex);
            }

            // 旧 Kaeno 模组与本插件修改同一套商人界面；同时启用会互相覆盖布局，必须阻止。
            if (DetectLegacyKaenoPlugin())
            {
                AdaptiveTraderUI.Log.Error("检测到旧 Kaeno-TraderScrolling.dll 仍安装在 BepInEx\\plugins 下。"
                          + "本插件不能与它同时启用，本次不启用任何 patch。"
                          + "请删除或改名旧的 Kaeno-TraderScrolling.dll（例如改为 .dll.bak）后重启游戏。");
                return;
            }

            // 每个 patch 单独 try/catch：任何一个 patch 启用失败都不影响其它功能。
            EnablePatch(new TraderScreensGroupPatch(), "EFT.UI.TraderScreensGroup.Show（商人界面顶部卡片条）");
            EnablePatch(new MerchantsListPatch(), "EFT.UI.MerchantsList.Show（商人选择列表）");
            EnablePatch(new PlayerCardPatch(), "EFT.UI.DisplayMoneyPanelTMPText.Show（玩家卡美化）");

            // SPT 5.0 建议：在 Load 末尾汇总一次补丁启用/缺失状态（LogOutput.log 里一行可查）。
            try
            {
                ModulePatch.Summarise(PluginName);
            }
            catch (Exception ex)
            {
                AdaptiveTraderUI.Log.Warn("ModulePatch.Summarise 失败（忽略）: " + ex.Message);
            }

            AdaptiveTraderUI.Log.Info("v" + PluginVersion + " 加载完成。MerchantsMode=" + ModConfig.MerchantsMode
                     + " perRow=" + ModConfig.PerRow
                     + " traderStripScrolling=" + ModConfig.TraderStripScrollingEnabled
                     + " diagnosticDump=" + ModConfig.DiagnosticDumpEnabled);

            if (ModConfig.DiagnosticDumpEnabled)
            {
                AdaptiveTraderUI.Log.Info("诊断输出已启用：BepInEx\\HPT-AdaptiveTraderUI-diag.txt（仅排障时建议开启）");
            }
        }

        private static bool DetectLegacyKaenoPlugin()
        {
            try
            {
                var pluginPath = Path.Combine(BepInEx.Paths.BepInExRootPath, "plugins");
                if (string.IsNullOrEmpty(pluginPath) || !Directory.Exists(pluginPath))
                {
                    return false;
                }

                var matches = Directory.GetFiles(pluginPath, LegacyKaenoPluginFileName, SearchOption.AllDirectories);
                if (matches.Length > 0)
                {
                    AdaptiveTraderUI.Log.Warn("发现旧模组文件：" + matches[0]);
                    return true;
                }
            }
            catch (Exception ex)
            {
                AdaptiveTraderUI.Log.Warn("检测旧 Kaeno 模组失败（将按未安装处理）: " + ex.Message);
            }

            return false;
        }

        private static void EnablePatch(ModulePatch patch, string description)
        {
            try
            {
                patch.Enable();
                AdaptiveTraderUI.Log.Info("已启用 patch: " + description);
            }
            catch (Exception ex)
            {
                AdaptiveTraderUI.Log.Error("启用 patch 失败（该功能将不可用，其它功能不受影响）: " + description);
                AdaptiveTraderUI.Log.Exception("patch 启用失败", ex);
            }
        }
    }
}
