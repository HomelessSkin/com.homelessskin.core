using System.Threading.Tasks;

using Unity.Collections;

using UnityEngine;
using UnityEngine.Networking;

namespace Core
{
    public static class Web
    {
        public static async Task<long> CheckFileSize(string url)
        {
            var result = -1L;

            using (var request = UnityWebRequest.Get(url))
            {
                request.SetRequestHeader("Range", "bytes=0-0");

                await request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    var range = request.GetResponseHeader("Content-Range");
                    if (!string.IsNullOrEmpty(range))
                    {
                        var slash = range.LastIndexOf('/');
                        if (slash >= 0 &&
                             slash < range.Length - 1 &&
                             long.TryParse(range.Substring(slash + 1).Trim(), out long size))
                            result = size;
                    }
                }
                else
                    Log.Error(request, $"{request.error}");
            }

            return result;
        }
        public static async Task<Frame> DownloadSpriteData(string url, Allocator allocator = Allocator.Temp)
        {
            var texture = await DownloadSpriteTexture(url);
            if (!texture)
                return null;

            var frame = new Frame(texture.width, texture.height, allocator);

            var pixels = texture.GetPixels32();
            for (int p = 0; p < pixels.Length; p++)
                frame.RawImage[p] = pixels[p];

            return frame;
        }
        public static async Task<Texture2D> DownloadSpriteTexture(string url)
        {
            using (var request = UnityWebRequestTexture.GetTexture(url))
            {
                await request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                    return DownloadHandlerTexture.GetContent(request);
                else
                {
                    Log.Error(request, request.error);

                    return null;
                }
            }
        }
        public static async Task<byte[]> LoadData(string url)
        {
            using (var request = UnityWebRequest.Get(url))
            {
                await request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                    return request.downloadHandler.data;
                else
                    Log.Error(request, $"File:\n{url}\nwas not loaded:\n{request.error}");
            }

            return null;
        }
    }
}