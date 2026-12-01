using UnityEditor;
using UnityEngine;
using System.IO;

public class CreateAssetBundles
{
	[MenuItem("Assets/Build AssetBundles")]
	static void BuildAllAssetBundles()
	{
  	    if (!Directory.Exists(Application.streamingAssetsPath))
    	    Directory.CreateDirectory(_assetBundleDirectory);

        // Native bundle compilation needs safety handles; WebGL reference assemblies omit them.
        BuildPipeline.BuildAssetBundles(new BuildAssetBundlesParameters
        {
            outputPath = _assetBundleDirectory,
            options = BuildAssetBundleOptions.None,
            targetPlatform = EditorUserBuildSettings.activeBuildTarget,
            extraScriptingDefines = EditorUserBuildSettings.activeBuildTarget == BuildTarget.WebGL
                ? System.Array.Empty<string>()
                : new[] { "ENABLE_UNITY_COLLECTIONS_CHECKS" }
        });
	}

    private const string _assetBundleDirectory = "Assets/StreamingAssets";
}
