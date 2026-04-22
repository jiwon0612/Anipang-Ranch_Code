using Code.CoreSystem;

namespace Core.CoreSystem.SaveSystem
{
    public struct SaveGameEvent :IEvent
    {
        public bool IsSaveFile { get; }
        public SaveGameEvent(bool isSaveFile)
        {
            IsSaveFile = isSaveFile;
        }
    }
    public struct LoadGameEvent :IEvent
    {
        public bool IsSaveFile { get; }
        public LoadGameEvent(bool isSaveFile)
        {
            IsSaveFile = isSaveFile;
        }
    }
}