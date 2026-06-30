using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using Yarn.Markup;
using Yarn.Unity;

/// <summary>
/// Yarn Spinner ActionMarkupHandler - LinePresenter'in typewriter efektiyle harf harf yazdigi
/// her karakterde bir "yazma" sesi calar. LinePresenter'in Inspector'daki "eventHandlers"
/// listesine eklenmelidir.
///
/// ONEMLI (performans/ses kanali yonetimi): Bu handler eskiden sesi paylasimli
/// EffectManager.PlayEffect() -> tek bir AudioSource.PlayOneShot() yoluyla caliyordu.
/// Typewriter saniyede onlarca karakter yazdigi icin bu, Unity'nin global "real voice"
/// havuzunu (ProjectSettings/AudioManager: m_RealVoiceCount = 32) ust uste binen yazma
/// sesleriyle dolduruyordu; havuz dolunca ayni onceligi paylasan diger oyun sesleri
/// (ayak sesi, saldiri vb.) virtualize edilip (sessize alinip) susuyordu ve diyalog
/// bitince normale donuyordu. Cozum: yazma sesi artik bu bilesene ait OZEL, paylasimsiz
/// bir AudioSource uzerinden Play() ile calar — yeni karakter onceki sesi yeniden baslatir,
/// asla ust uste binmez ve en fazla 1 voice tuketir. Ek olarak zaman bazli bir throttle
/// (minSecondsBetweenSounds) cok hizli typewriter'larda tetikleme frekansini sinirlar.
/// </summary>
public class DialogueTypewriterSound : ActionMarkupHandler
{
    [SerializeField] private EffectData typingSound;

    [Tooltip("Ses kac karakterde bir calinsin (1 = her karakter).")]
    [SerializeField] private int characterStride = 1;

    [Tooltip("Iki yazma sesi arasinda gecmesi gereken minimum sure (saniye). Typewriter cok " +
             "hizliysa sesin asiri sik tetiklenmesini onler. 0 = zaman bazli throttle kapali.")]
    [SerializeField] private float minSecondsBetweenSounds = 0.04f;

    [Tooltip("Yazma sesinin yonlendirilecegi AudioMixer grubu (orn. MainMixer > SFX). " +
             "Atanmazsa ses dogrudan AudioListener'a gider (mixer/master volume slider'indan etkilenmez).")]
    [SerializeField] private AudioMixerGroup outputMixerGroup;

    private int charactersSinceLastSound;
    private float lastSoundTime = -999f;

    /// <summary>
    /// Yazma sesine ozel, paylasimsiz AudioSource. Calisma aninda olusturulur (prefab'i temiz
    /// tutmak ve ActionMarkupHandler'in olasi Awake davranisini ezmemek icin lazy-init edilir).
    /// </summary>
    private AudioSource _audioSource;

    public override void OnPrepareForLine(MarkupParseResult line, TMP_Text text)
    {
        charactersSinceLastSound = 0;
    }

    public override void OnLineDisplayBegin(MarkupParseResult line, TMP_Text text) { }

    public override YarnTask OnCharacterWillAppear(int currentCharacterIndex, MarkupParseResult line, CancellationToken cancellationToken)
    {
        if (typingSound != null && typingSound.AudioClip != null && !cancellationToken.IsCancellationRequested)
        {
            charactersSinceLastSound++;
            if (charactersSinceLastSound >= characterStride)
            {
                charactersSinceLastSound = 0;
                PlayTypingSound();
            }
        }

        return YarnTask.CompletedTask;
    }

    public override void OnLineDisplayComplete() { }

    public override void OnLineWillDismiss() { }

    /// <summary>
    /// Yazma sesini kendi ozel AudioSource'unda yeniden baslatarak calar. Play() onceki
    /// calmayi keser (ust uste binme yok), boylece typewriter ne kadar hizli olursa olsun
    /// en fazla bir voice kullanilir ve global ses kanali havuzu dolmaz.
    /// </summary>
    private void PlayTypingSound()
    {
        // Zaman bazli throttle: timeScale'den bagimsiz olmak icin unscaledTime kullanilir.
        if (minSecondsBetweenSounds > 0f && Time.unscaledTime - lastSoundTime < minSecondsBetweenSounds)
            return;

        lastSoundTime = Time.unscaledTime;

        EnsureAudioSource();

        _audioSource.pitch = typingSound.RandomPitch;
        _audioSource.volume = typingSound.Volume;
        _audioSource.clip = typingSound.AudioClip;
        _audioSource.Play();
    }

    /// <summary>Ozel AudioSource'u ilk kullanimda olusturur.</summary>
    private void EnsureAudioSource()
    {
        if (_audioSource != null)
            return;

        _audioSource = gameObject.AddComponent<AudioSource>();
        _audioSource.playOnAwake = false;
        _audioSource.loop = false;
        _audioSource.outputAudioMixerGroup = outputMixerGroup;
    }
}
