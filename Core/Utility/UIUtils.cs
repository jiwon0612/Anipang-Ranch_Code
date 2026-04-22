using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace Core.Utility
{
    public static class UIUtils
    {
        public static IEnumerator TextAnimation(this TextMeshProUGUI textUI, string text,float duration, Action endCallback = null)
        {
            textUI.SetText(text);
            textUI.maxVisibleCharacters = 0;

            for (int i = 0; i < text.Length; i++)
            {
                textUI.maxVisibleCharacters++;
                yield return new WaitForSeconds(duration);
            }
            
            endCallback?.Invoke();
        }
    }
}