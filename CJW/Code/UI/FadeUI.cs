using System;
using System.Collections;
using Code.Core.Events;
using Code.CoreSystem;
using Code.Player;
using Core.CoreSystem.SaveSystem;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Code.UI
{
    public class FadeUI : MonoBehaviour
    {
        public UnityEvent OnFadeInComplete;

        [SerializeField] private float maxFadeValue;
        [SerializeField] private float fadeDuration;
        [SerializeField] private float fadeInDelay;
        
        [SerializeField] private Material fadeInMaterial;
        private Material _fadeMat;
        private readonly int _fadeValueHash = Shader.PropertyToID("_Value");
        
        private void Awake()
        {
            var image = GetComponent<Image>();

            _fadeMat = new Material(fadeInMaterial); 
            image.material = _fadeMat;

            Bus<FadeInOutEvent>.OnEvent += HandleFadeEvent;
            
            StartCoroutine(FadeCoroutine(true, ()=> OnFadeInComplete?.Invoke()));
        }

        private IEnumerator FadeCoroutine(bool fadeIn, Action onComplete = null)
        {
            float startValue = fadeIn ? maxFadeValue : 0;
            float endValue = fadeIn ? 0 : maxFadeValue;
            _fadeMat.SetFloat(_fadeValueHash, startValue);
            //Time.timeScale = 0;

            if (fadeIn)
                Bus<LoadGameEvent>.Raise(new LoadGameEvent(false));
            else 
                Bus<SaveGameEvent>.Raise(new SaveGameEvent(false));

            if (fadeIn)
                yield return new WaitForSecondsRealtime(fadeInDelay);

            float dt = 0f;
            while (dt < fadeDuration)
            {
                dt += Time.deltaTime;
                float t = dt / fadeDuration;
                _fadeMat.SetFloat(_fadeValueHash, Mathf.Lerp(startValue, endValue, t));
                yield return null;
            }

            _fadeMat.SetFloat(_fadeValueHash, endValue);
            onComplete?.Invoke();
            //Time.timeScale = 1;
        }

        private void OnDestroy()
        {
            Bus<FadeInOutEvent>.OnEvent -= HandleFadeEvent;
        }

        private void HandleFadeEvent(FadeInOutEvent evt)
        {
            StartCoroutine(FadeCoroutine(evt.IsIn, evt.OnComplete));
        }
    }
}