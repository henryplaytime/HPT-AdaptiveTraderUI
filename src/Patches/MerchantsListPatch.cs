using System;
using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace AdaptiveTraderUI.Patches
{
    /// <summary>
    /// 在 MerchantsList.Show(...) 执行完后处理“商人选择列表”（Traders Container，FlowLayoutGroup）。
    /// 这是旧 AdjustableTraderRows 真正生效的界面：默认一行约 5 张商人卡，列数可通过本模组配置。
    /// SPT 5.0 事实：EFT.UI.MerchantsList.Show 的 7 个参数类型已按 interop 签名逐个给出
    /// （IEnumerable 是 Il2CppSystem.Collections.Generic.IEnumerable，不是 BCL 版本）；
    /// 该方法非内联、非共享体，spt-il2cpp-doctor inspect 已确认 Patchable。
    /// </summary>
    internal sealed class MerchantsListPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(MerchantsList),
                nameof(MerchantsList.Show),
                new[]
                {
                    typeof(Il2CppSystem.Collections.Generic.IEnumerable<EFT.Trading.Trader>),
                    typeof(EFT.Quests.QuestController),
                    typeof(EFT.Achievements.AchievementsController),
                    typeof(EFT.InventoryLogic.InventoryController),
                    typeof(EFT.HealthSystem.IHealthController),
                    typeof(EFT.IEftSession),
                    typeof(EFT.Profile)
                });
        }

        [PatchPostfix]
        private static void Postfix(MerchantsList __instance)
        {
            try
            {
                MerchantsListController.OnMerchantsListShown(__instance);
            }
            catch (Exception ex)
            {
                Log.Exception("MerchantsList.Show postfix", ex);
            }
        }
    }
}
