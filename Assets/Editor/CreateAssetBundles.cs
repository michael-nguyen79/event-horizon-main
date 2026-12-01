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

        // Collections 6.6 requires safety handles when compiling scripts for an AssetBundle.
        BuildPipeline.BuildAssetBundles(new BuildAssetBundlesParameters
        {
            outputPath = _assetBundleDirectory,
            options = BuildAssetBundleOptions.None,
            targetPlatform = EditorUserBuildSettings.activeBuildTarget,
            extraScriptingDefines = new[] { "ENABLE_UNITY_COLLECTIONS_CHECKS" }
        });
	}

    private const string _assetBundleDirectory = "Assets/StreamingAssets";
}
