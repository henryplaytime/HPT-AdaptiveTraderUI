using System;
using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace AdaptiveTraderUI.Patches
{
    /// <summary>
    /// 在 TraderScreensGroup.Show(TraderScreenController) 执行完后处理顶部商人卡片条（TraderCards）。
    /// SPT 5.0 事实：EFT.UI.TraderScreensGroup.Show(EFT.UI.TraderScreensGroup+TraderScreenController)
    /// 是独立的 native 方法（非内联、非共享体，spt-il2cpp-doctor inspect 已确认 Patchable）。
    /// </summary>
    internal sealed class TraderScreensGroupPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(
                typeof(TraderScreensGroup),
                nameof(TraderScreensGroup.Show),
                new[] { typeof(TraderScreensGroup.TraderScreenController) });
        }

        [PatchPostfix]
        private static void Postfix(TraderScreensGroup __instance)
        {
            try
            {
                TraderCardsController.OnTraderScreenShown(__instance);
            }
            catch (Exception ex)
            {
                // 绝不把异常抛回游戏循环；最坏情况就是本模组不生效，原版界面照常可用。
                Log.Exception("TraderScreensGroup.Show postfix", ex);
            }
        }
    }
}
