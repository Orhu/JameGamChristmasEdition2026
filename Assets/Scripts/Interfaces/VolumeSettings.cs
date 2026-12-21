using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [System.Serializable]
    public class Channel
    {
        public string parameter MasterVolume;
        public Slider slider;
        [Range(0.0001f, 1f)] public float defaultValue = 0.8f;

    }
    [SerializeField] AudioMixer mixer;
    [SerializeField] Channel[] channels;

    void Start()
    {
        foreach (Channel c in channels)
        {
            float saved = PlayerPrefs.GetFloat(c.parameter, c.defaultValue);
            Apply(c.parameter, saved);

            if (c.slider == null) continue;
            c.slider.minValue = 0.0001f;
            c.slider.maxValue = 1f;
            c.slider.SetValueWithoutNotify(saved);

            string param = c.parameter;
            c.slider.onValueChanged.AddListener(v => { Apply(param, v); PlayerPrefs.SetFloat(param, v); });
        }
    }
    void Apply(string parameter, float linear)
    {
        mixer.SetFloat(parameter, Mathf.Log10(Mathf.Max(linear, 0.0001f)) * 20f);
    }

    void OnDisable() => PlayerPrefs.Save();
  
}