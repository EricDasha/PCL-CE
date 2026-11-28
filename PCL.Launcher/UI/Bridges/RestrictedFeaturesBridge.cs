namespace PCL.UI.Bridges;

/// <summary>区域限制已移除：所有功能一律放行，不再进行区域判定与提示。</summary>
public sealed class RestrictedFeaturesBridge : IRestrictedFeatures
{
    public bool IsRestricted => false;

    public bool Check(string feature) => true;

    public void ThrowIfRestricted(string feature)
    {
    }
}
