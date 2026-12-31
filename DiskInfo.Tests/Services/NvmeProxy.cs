namespace DiskInfo.Services;

using System.Globalization;
using System.Reflection;

public class NvmeProxy : DispatchProxy
{
    protected override object Invoke(MethodInfo? targetMethod, object?[]? args) =>
        Convert.ChangeType(targetMethod!.Name == "get_LastUpdate" ? 0 : 1, targetMethod.ReturnType, CultureInfo.InvariantCulture);
}
