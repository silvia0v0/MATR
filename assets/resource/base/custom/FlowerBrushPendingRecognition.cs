using MaaFramework.Binding;
using MaaFramework.Binding.Custom;
using MFAAvalonia.Helper;
using System;
using System.IO;

namespace MFAAvalonia.Extensions.MaaFW.Custom;

/// <summary>
/// 识别上次活动刷花是否被中断：FlowerBrushPendingAction 写入的标记仍存在时命中。
/// 资源脚本按文件单独编译，因此标记路径规则与 FlowerBrushPendingAction 保持一致、各自实现。
/// </summary>
public sealed class FlowerBrushPendingRecognition : IMaaCustomRecognition
{
    public string Name { get; set; } = nameof(FlowerBrushPendingRecognition);

    public bool Analyze<T>(T context, in AnalyzeArgs args, in AnalyzeResults results) where T : IMaaContext
    {
        try
        {
            var instanceId = ActionParamHelper.ResolveOwnerProcessor(context)?.InstanceId ?? "default";
            var path = Path.Combine(AppPaths.ConfigDirectory, $"flowerbrush_pending_{instanceId}.flag");
            if (!File.Exists(path))
                return false;

            var since = File.ReadAllText(path).Trim();
            LoggerHelper.Info($"[刷花标记] 检测到上次活动刷花未完成（开始于 {since}），先继续刷花并恢复队伍");
            return true;
        }
        catch (Exception e)
        {
            LoggerHelper.Error($"[刷花标记] 读取标记失败：{e.Message}");
            return false;
        }
    }
}
