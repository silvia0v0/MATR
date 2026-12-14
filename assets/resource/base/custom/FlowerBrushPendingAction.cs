using MaaFramework.Binding;
using MaaFramework.Binding.Custom;
using MFAAvalonia.Helper;
using System;
using System.IO;

namespace MFAAvalonia.Extensions.MaaFW.Custom;

/// <summary>
/// 记录或清除「活动刷花进行中」标记。刷花会临时拆队，标记在拆队前写入、用部队记录恢复后清除；
/// 任务中途被打断时标记会保留，供 FlowerBrushPendingRecognition 在下次活动开始时识别。
/// 参数：{"op": "set"} 写入标记，{"op": "clear"} 清除标记。
/// </summary>
public sealed class FlowerBrushPendingAction : IMaaCustomAction
{
    public string Name { get; set; } = nameof(FlowerBrushPendingAction);

    public bool Run<T>(T context, in RunArgs args, in RunResults results) where T : IMaaContext
    {
        try
        {
            var parameters = ActionParamHelper.Parse(args.ActionParam);
            var op = (string?)parameters["op"] ?? string.Empty;
            var instanceId = ActionParamHelper.ResolveOwnerProcessor(context)?.InstanceId ?? "default";
            var path = Path.Combine(AppPaths.ConfigDirectory, $"flowerbrush_pending_{instanceId}.flag");

            if (op == "set")
            {
                File.WriteAllText(path, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                LoggerHelper.Info($"[刷花标记] 已记录活动刷花进行中：{path}");
            }
            else if (op == "clear")
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                    LoggerHelper.Info($"[刷花标记] 队伍已用部队记录恢复，清除标记：{path}");
                }
            }
            else
            {
                LoggerHelper.Warning($"[刷花标记] 未知操作：{op}");
            }

            return true;
        }
        catch (Exception e)
        {
            // 标记读写失败不应中断刷花本身。
            LoggerHelper.Error($"[刷花标记] 操作失败：{e.Message}");
            return true;
        }
    }
}
