using System;
using System.IO;
using UnityEngine;
using Services.Audio;
#if UNITY_WEBGL && !UNITY_EDITOR
using UnityEngine.Networking;
#endif

namespace Services.Assets
{
    public class LocalAssetLoader : IAssetLoader, IDisposable
    {
        public void LoadMusicBundle(Action<IMusicPlaylist> onCompleteAction) 
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            // StreamingAssets is an HTTP URL in the browser, not a local file path.
            var request = UnityWebRequestAssetBundle.GetAssetBundle(Application.streamingAssetsPath + "/" + _bundleName);
            _musicRequest = request;
            request.SendWebRequest().completed += operation =>
            {
                if (_musicRequest != request) return;
                _musicRequest = null;
                try
                {
                    if (request.result != UnityWebRequest.Result.Success)
                    {
                        Debug.LogError("Failed to load music AssetBundle: " + request.error);
                        return;
                    }

                    CompleteMusicBundle(DownloadHandlerAssetBundle.GetContent(request), onCompleteAction);
                }
                finally
                {
                    request.Dispose();
                }
            };
#else
            CompleteMusicBundle(AssetBundle.LoadFromFile(Path.Combine(Application.streamingAssetsPath, _bundleName)), onCompleteAction);
#endif
        }

        private void CompleteMusicBundle(AssetBundle assetBundle, Action<IMusicPlaylist> onCompleteAction)
        {
            if (assetBundle == null)
            {
                Debug.LogError("Failed to load AssetBundle!");
                return;
            }

            _musicAsset = assetBundle;
            var playlist = _musicAsset.LoadAsset<MusicPlaylist>(_assetName);
            onCompleteAction.Invoke(playlist);
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        public Status Status => _musicRequest != null ? Status.Busy : Status.Idle;
#else
        public Status Status => Status.Idle;
#endif

        public void Dispose()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            var request = _musicRequest;
            _musicRequest = null;
            if (request != null)
            {
                request.Abort();
                request.Dispose();
            }
#endif
            if (_musicAsset) _musicAsset.Unload(true);
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        private UnityWebRequest _musicRequest;
#endif
        private AssetBundle _musicAsset;

        private const string _assetName = "Playlist";
        private const string _bundleName = "musicbundle";
    }
}
