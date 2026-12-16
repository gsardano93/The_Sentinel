using System.Collections;
using Cinemachine;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [SerializeField] AudioClip[] playerGunShootSounds;
    [SerializeField] AudioClip[] explosionSounds;
    [SerializeField] AudioClip[] hurtSounds;
    [SerializeField] AudioClip[] jumpSounds;
    [SerializeField] AudioClip[] deathSounds;
    [SerializeField] AudioClip[] reloadSounds;
    [SerializeField] AudioClip neutralClick;
    [SerializeField] AudioClip neutralClick2;
    [SerializeField] AudioClip positiveClick;
    [SerializeField] AudioClip specialClick;
    [SerializeField] AudioClip swordSound;
    [SerializeField] AudioClip swordSound2;

    [SerializeField] AudioClip alarmSound;
    [Header("Soundtrack settings")]
    [SerializeField] float defaultVolume = 0.5f;
    [SerializeField] AudioClip mainMenuTheme;
    [SerializeField] AudioClip mainGameTheme;
    [SerializeField] AudioClip bossTheme;
    [SerializeField] AudioClip theEndTheme;
    AudioSource audioSource;

    Vector2 minBoundary;
    Vector2 maxBoundary;
    Vector3 camPos;
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        audioSource = FindObjectOfType<AudioSource>();
    }
    void Update()
    {
        camPos = Camera.main.transform.position;
        minBoundary = Camera.main.ViewportToWorldPoint(new Vector2(0, 0));
        maxBoundary = Camera.main.ViewportToWorldPoint(new Vector2(1, 1));
    }
    private bool ShouldMuteSound(Vector2 soundSource)
    {
        float distanceFromCamera = 20f;
        return (Vector2.Distance(Camera.main.transform.position, soundSource) > distanceFromCamera);
    }
    void PlaySoundAtCamera(AudioClip clip)
    {
        GameObject mainCamera = GameObject.Find("Main Camera");
        AudioSource audio = mainCamera.AddComponent<AudioSource>();
        audio.clip = clip;
        audio.Play();
        Destroy(audio, 1f);
        Debug.Log(mainCamera);
    }
    public void PlayShoot(Vector2 soundSource)
    {
        if (ShouldMuteSound(soundSource))
            return;
        int i = Random.Range(0, playerGunShootSounds.Length);
        PlaySoundAtCamera(playerGunShootSounds[i]);
        //AudioSource.PlayClipAtPoint(playerGunShootSounds[i], camPos, volumeplayerGunShoot);
    }
    public void PlayExplosion(Vector2 soundSource)
    {
        if (ShouldMuteSound(soundSource))
            return;
        int i = Random.Range(0, explosionSounds.Length);
        PlaySoundAtCamera(explosionSounds[i]);
        //AudioSource.PlayClipAtPoint(explosionSounds[i], camPos, volumeexplosionSounds);
    }
    public void PlayHurt(Vector2 soundSource)
    {
        if (ShouldMuteSound(soundSource))
            return;
        int i = Random.Range(0, hurtSounds.Length);
        PlaySoundAtCamera(hurtSounds[i]);
        //AudioSource.PlayClipAtPoint(hurtSounds[i], camPos, volumehurtSounds);
    }
    public void PlayJump()
    {

        int i = Random.Range(0, jumpSounds.Length);
        PlaySoundAtCamera(jumpSounds[i]);
        //AudioSource.PlayClipAtPoint(jumpSounds[i], camPos, volumejumpSounds);
    }
    public void PlayReload(Vector2 soundSource)
    {
        if (ShouldMuteSound(soundSource))
            return;
        int i = Random.Range(0, reloadSounds.Length);
        PlaySoundAtCamera(reloadSounds[i]);
        //AudioSource.PlayClipAtPoint(reloadSounds[i], camPos, volumereloadSounds);
    }
    public void PlayDeath()
    {
        int i = Random.Range(0, deathSounds.Length);
        PlaySoundAtCamera(deathSounds[i]);
        //AudioSource.PlayClipAtPoint(deathSounds[i], camPos, volumedeathSounds);
    }
    public void PlayNeutralClick()
    {
        PlaySoundAtCamera(neutralClick);
        //AudioSource.PlayClipAtPoint(neutralClick, camPos, 0.5f);
    }
    public void PlaySwordSound()
    {
        PlaySoundAtCamera(swordSound);
        //AudioSource.PlayClipAtPoint(neutralClick, camPos, 0.5f);
    }
    public void PlaySwordSound2()
    {
        PlaySoundAtCamera(swordSound2);
        //AudioSource.PlayClipAtPoint(neutralClick, camPos, 0.5f);
    }
    public void PlayPositiveClick()
    {
        PlaySoundAtCamera(positiveClick);
        //AudioSource.PlayClipAtPoint(positiveClick, camPos, 0.5f);
    }
    public void PlayAlarmSound()
    {
        PlaySoundAtCamera(alarmSound);
        //AudioSource.PlayClipAtPoint(alarmSound, camPos, 0.5f);
    }

    public void PlayNeutralClick2(Vector2 soundSource)
    {
        if (ShouldMuteSound(soundSource))
            return;
        PlaySoundAtCamera(neutralClick2);
        // AudioSource.PlayClipAtPoint(neutralClick2, camPos, volumereNeutralClick2);
    }
    public void PlaySpecialClick(Vector2 soundSource)
    {
        if (ShouldMuteSound(soundSource))
            return;
        PlaySoundAtCamera(specialClick);
        // AudioSource.PlayClipAtPoint(neutralClick2, camPos, volumereNeutralClick2);
    }
    public IEnumerator FadeOutTrackRoutine()
    {
        float duration = 1f;
        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(defaultVolume, 0, time / duration);
            yield return null;
        }
    }
    public IEnumerator FadeInTrackRoutine(AudioClip newTrack)
    {
        audioSource.clip = newTrack;
        audioSource.Play();
        float duration = 1f;
        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(0, defaultVolume, time / duration);
            yield return null;
        }
    }
    public AudioClip GetMainMenuTheme() => mainMenuTheme;
    public AudioClip GetMainGameTheme() => mainGameTheme;
    public AudioClip GetBossTheme() => bossTheme;
    public AudioClip GetEndTheme() => theEndTheme;

}
