
namespace Swipemata
{
    public sealed class SettingsService
    {
        private readonly ISaveService save;

        public bool SoundOn { get; private set; }

        public SettingsService(ISaveService saveService)
        {
            save = saveService;
            SoundOn = save.GetInt("SoundOn", 1) == 1;
        }

        public void ToggleSound()
        {
            SoundOn = !SoundOn;
            save.SetInt("SoundOn", SoundOn ? 1 : 0);
        }
    }
}
