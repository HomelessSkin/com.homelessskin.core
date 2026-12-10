using System;
using System.Threading.Tasks;

using UnityEngine;
using UnityEngine.Networking;

namespace Core
{
    public static class Audio
    {
        public static async Task<AudioClip> LoadClip(string url)
        {
            using (var request = UnityWebRequestMultimedia.GetAudioClip(new Uri(url).AbsoluteUri, AudioType.MPEG))
            {
                var handler = (DownloadHandlerAudioClip)request.downloadHandler;
                handler.streamAudio = false;

                await request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                    return DownloadHandlerAudioClip.GetContent(request);
                else
                    Log.Error(request, $"Sound Clip:\n{url}\nwas not loaded:\n{request.error}");
            }

            return null;
        }
        public static void LoadAndPlay(Clip clip, Vector3 position, float globalVolume = 1f) =>
            LoadAndPlay(clip.Path, position, globalVolume * clip.Volume);
        public static async void LoadAndPlay(string url, Vector3 position, float volume = 1f)
        {
            var clip = await LoadClip(url);
            if (clip)
                PlayAudioAndDestroy.Play(clip, position, volume);
        }
    }

    [Serializable]
    public class Clip : ILogTarget
    {
        [LogInfo] public string Path;

        public float Volume;

        public Clip() { }
        public Clip(Clip clip)
        {
            Volume = clip.Volume;
            Path = clip.Path;
        }
    }

    /// <summary>
    /// Plays audio once and destroy itself and audio clip.
    /// </summary>
    public class PlayAudioAndDestroy : MonoBehaviour
    {
        AudioSource _source;

        void Update()
        {
            if (!_source)
            {
                Destroy(gameObject);

                return;
            }

            if (!_source.isPlaying)
            {
                if (_source.clip)
                    Destroy(_source.clip);

                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Play audio clip once and destroy it.
        /// </summary>
        public static void Play(AudioClip clip, float volume = 1f) => Play(clip, Vector3.zero, volume);
        /// <summary>
        /// Play audio clip once and destroy it.
        /// </summary>
        public static void Play(AudioClip clip, Vector3 position, float volume = 1f)
        {
            Debug.Log(clip.name);

            var go = new GameObject("One shot audio");
            go.transform.position = position;
            var source = go.AddComponent<AudioSource>();
            source.clip = clip;
            source.spatialBlend = 1.0f;
            source.volume = volume;
            source.Play();

            var comp = go.AddComponent<PlayAudioAndDestroy>();
            comp._source = source;
        }
    }
}