namespace MyGameFK.Location
{
    public interface ILocationManager
    {
        int Language { get; }
        string GetLocationStr(string id);
        void SetLanguage(int language);
    }
}