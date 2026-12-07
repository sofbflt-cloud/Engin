using UnityEngine;

namespace Engin.VehicleAudio
{
    /// <summary>
    /// Drives a continuous engine loop and optional RPM-band layers.
    /// Call SetEngineState(rpm, load01) from the vehicle's engine simulation.
    /// All AudioSources should use seamless loop clips.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Engin/Vehicle Audio/Engine Audio Controller")]
    public sealed class EngineAudioController : MonoBehaviour
    {
        [Header("Audio Sources")]
        [SerializeField] private AudioSource baseLoop;
        [SerializeField] private AudioSource idleLayer;
        [SerializeField] private AudioSource midLayer;
        [SerializeField] private AudioSource highLayer;

        [Header("Engine RPM")]
        [SerializeField, Min(0f)] private float minRPM = 800f;
        [SerializeField, Min(1f)] private float maxRPM = 7000f;
        [SerializeField, Min(0f)] private float idleToMidRPM = 2500f;
        [SerializeField, Min(0f)] private float midToHighRPM = 4800f;
        [SerializeField, Min(0f)] private float initialRPM = 900f;
        [SerializeField, Range(0f, 1f)] private float initialLoad = 0.15f;

        [Header("Audio Response")]
        [SerializeField, Range(0f, 1f)] private float masterVolume = 1f;
        [SerializeField, Min(0f)] private float rpmSmoothing = 8f;
        [SerializeField, Min(0.1f)] private float basePitchAtMinRPM = 0.8f;
        [SerializeField, Min(0.1f)] private float basePitchAtMaxRPM = 1.65f;
        [SerializeField, Range(0f, 1f)] private float minimumLoadVolume = 0.65f;
        [SerializeField] private bool playOnEnable = true;
        [SerializeField] private bool stopOnDisable = true;

        private float targetRPM;
        private float currentRPM;
        private float targetLoad;
        private float currentLoad;

        public float CurrentRPM => currentRPM;
        public float CurrentLoad => currentLoad;
        public float NormalizedRPM => Mathf.InverseLerp(minRPM, Mathf.Max(minRPM + 1f, maxRPM), currentRPM);

        private void Awake()
        {
            minRPM = Mathf.Max(0f, minRPM);
            maxRPM = Mathf.Max(minRPM + 100f, maxRPM);
            targetRPM = Mathf.Clamp(initialRPM, minRPM, maxRPM);
            currentRPM = targetRPM;
            targetLoad = Mathf.Clamp01(initialLoad);
            currentLoad = targetLoad;
            ConfigureLoop(baseLoop);
            ConfigureLoop(idleLayer);
            ConfigureLoop(midLayer);
            ConfigureLoop(highLayer);
        }

        private void OnEnable()
        {
            if (playOnEnable)
                StartLoops();
        }

        private void OnDisable()
        {
            if (stopOnDisable)
                StopLoops();
        }

        private void OnValidate()
        {
            minRPM = Mathf.Max(0f, minRPM);
            maxRPM = Mathf.Max(minRPM + 100f, maxRPM);
            idleToMidRPM = Mathf.Clamp(idleToMidRPM, minRPM + 1f, maxRPM - 1f);
            midToHighRPM = Mathf.Clamp(midToHighRPM, idleToMidRPM + 1f, maxRPM);
            initialRPM = Mathf.Clamp(initialRPM, minRPM, maxRPM);
        }

        /// <summary>Set engine RPM and normalized engine load (0..1).</summary>
        public void SetEngineState(float rpm, float load01)
        {
            targetRPM = Mathf.Clamp(rpm, minRPM, maxRPM);
            targetLoad = Mathf.Clamp01(load01);
        }

        /// <summary>Set RPM while keeping the most recently supplied load value.</summary>
        public void SetRPM(float rpm)
        {
            targetRPM = Mathf.Clamp(rpm, minRPM, maxRPM);
        }

        /// <summary>Set engine load from 0 (no load) to 1 (full load).</summary>
        public void SetLoad(float load01)
        {
            targetLoad = Mathf.Clamp01(load01);
        }

        public void StartLoops()
        {
            PlayLoop(baseLoop);
            PlayLoop(idleLayer);
            PlayLoop(midLayer);
            PlayLoop(highLayer);
        }

        public void StopLoops()
        {
            StopLoop(baseLoop);
            StopLoop(idleLayer);
            StopLoop(midLayer);
            StopLoop(highLayer);
        }

        private void Update()
        {
            float blend = rpmSmoothing <= 0f
                ? 1f
                : 1f - Mathf.Exp(-rpmSmoothing * Time.deltaTime);

            currentRPM = Mathf.Lerp(currentRPM, targetRPM, blend);
            currentLoad = Mathf.Lerp(currentLoad, targetLoad, blend);

            float safeMin = minRPM;
            float safeMax = Mathf.Max(safeMin + 100f, maxRPM);
            float safeIdleToMid = Mathf.Clamp(idleToMidRPM, safeMin + 1f, safeMax - 1f);
            float safeMidToHigh = Mathf.Clamp(midToHighRPM, safeIdleToMid + 1f, safeMax);

            float idleProgress = Smooth01(Mathf.InverseLerp(safeMin, safeIdleToMid, currentRPM));
            float highProgress = Smooth01(Mathf.InverseLerp(safeMidToHigh, safeMax, currentRPM));

            float idleWeight = 1f - idleProgress;
            float midWeight = idleProgress * (1f - highProgress);
            float highWeight = highProgress;

            float loadVolume = Mathf.Lerp(minimumLoadVolume, 1f, currentLoad);
            float normalizedRPM = Mathf.InverseLerp(safeMin, safeMax, currentRPM);

            ApplyBaseLoop(
                baseLoop,
                masterVolume * loadVolume,
                Mathf.Lerp(basePitchAtMinRPM, basePitchAtMaxRPM, normalizedRPM));

            ApplyLayer(idleLayer, idleWeight, currentLoad, masterVolume, 0.85f, 1.15f);
            ApplyLayer(midLayer, midWeight, currentLoad, masterVolume, 0.85f, 1.2f);
            ApplyLayer(highLayer, highWeight, currentLoad, masterVolume, 0.9f, 1.25f);
        }

        private static float Smooth01(float value)
        {
            value = Mathf.Clamp01(value);
            return value * value * (3f - 2f * value);
        }

        private static void ConfigureLoop(AudioSource source)
        {
            if (source == null)
                return;

            source.loop = true;
            source.playOnAwake = false;
        }

        private static void PlayLoop(AudioSource source)
        {
            if (source != null && source.clip != null && !source.isPlaying)
                source.Play();
        }

        private static void StopLoop(AudioSource source)
        {
            if (source != null && source.isPlaying)
                source.Stop();
        }

        private static void ApplyBaseLoop(AudioSource source, float volume, float pitch)
        {
            if (source == null || source.clip == null)
                return;

            source.volume = Mathf.Clamp01(volume);
            source.pitch = Mathf.Clamp(pitch, 0.1f, 3f);
        }

        private static void ApplyLayer(
            AudioSource source,
            float rpmWeight,
            float load01,
            float outputVolume,
            float lowPitch,
            float highPitch)
        {
            if (source == null || source.clip == null)
                return;

            float loadWeight = Mathf.Lerp(0.35f, 1f, load01);
            source.volume = Mathf.Clamp01(rpmWeight * loadWeight * outputVolume);
            source.pitch = Mathf.Lerp(lowPitch, highPitch, load01);
        }
    }
}
