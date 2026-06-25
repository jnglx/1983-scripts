using UnityEngine;
using TMPro;
using System.Collections;

public class NowPlaying : MonoBehaviour
{
    [System.Serializable]
    public class Track
    {
        public AudioClip clip;
        public string artistName;
        public string trackName;
    }

    [Header("Треки")]
    public Track[] tracks;
    public AudioSource musicSource;

    [Header("UI")]
    public TextMeshProUGUI nowPlayingText;
    public CanvasGroup canvasGroup;

    [Header("Тайминг")]
    public float fadeDuration = 1f;

    private int _currentTrack = 0;

    void Start()
    {
        StartCoroutine(PlayLoop());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.N))
        {
            NextTrack();
        }
    }

    void NextTrack()
    {
        musicSource.Stop();

        _currentTrack = (_currentTrack + 1) % tracks.Length;

        Track track = tracks[_currentTrack];

        musicSource.clip = track.clip;
        musicSource.Play();

        nowPlayingText.text = $"{track.artistName} — {track.trackName}";

        StopAllCoroutines();
        StartCoroutine(PlayLoop());
    }

    IEnumerator PlayLoop()
    {
        while (true)
        {
            Track track = tracks[_currentTrack];

            musicSource.clip = track.clip;
            musicSource.Play();

            nowPlayingText.text = $"{track.artistName} — {track.trackName}";

            // Показываем надпись
            yield return StartCoroutine(Fade(0f, 1f));
            yield return new WaitForSeconds(4f);
            yield return StartCoroutine(Fade(1f, 0f));

            // Ждём конца трека
            yield return new WaitUntil(() => !musicSource.isPlaying);

            _currentTrack = (_currentTrack + 1) % tracks.Length;
        }
    }

    IEnumerator Fade(float from, float to)
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(from, to, elapsed / fadeDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = to;
    }
}