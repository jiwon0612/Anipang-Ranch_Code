using Code.CoreSystem;
using JES.Code.SoundSystem;
using UnityEngine;
using Work.JES.Code.Event;

namespace Code.Feedbacks
{
    public class SoundFeedback : Feedback
    {
        [SerializeField] private SoundSO sound;
        
        public override void CreateFeedback()
        {
            Bus<SoundPlayEvent>.Raise(new SoundPlayEvent(sound,transform.position));
        }

        public override void StopFeedback()
        {
            
        }
    }
}