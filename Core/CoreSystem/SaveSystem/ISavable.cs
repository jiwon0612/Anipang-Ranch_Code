namespace Core.CoreSystem.SaveSystem
{
    public interface ISavable
    {
        public SaveIdSO SaveID { get; }
        public string GetSaveData();
        public void RestoreData(string loadedData);
    }
}