

using UnityEngine;

namespace Swipemata
{
    public static class Services
    {
        public static ISaveService Save { get; private set; }
        public static SettingsService Settings { get; private set; }
        public static IConfigService Config { get; private set; }

        public static bool IsReady { get; private set; }

        public static void Initialize()
        {
            if (IsReady)
                return;

            Save = new SaveService();
            Debug.Log("1. SaveService initialized");

            Settings = new SettingsService(Save);
            Debug.Log("2. SettingsService initialized");

            IsReady = true;
            Debug.Log("Services ready");
        }

        public static void RegisterConfig(EconomyConfig economy)
        {
            if (economy == null)
            {
                Debug.LogError("EconomyConfig is missing!");
                return;
            }

            Config = new ConfigService(economy);
            Debug.Log("3. ConfigService initialized");
        }
    }
}




/*
using UnityEngine;

namespace Swipemata
{
    public static class Services
    {
        public static ISaveService Save { get; private set; }

        public static SettingsService Settings { get; private set; }

        public static bool IsReady { get; private set; }

        public static void Initialize()
        {
            if (IsReady)
                return;

            Save = new SaveService();
            Debug.Log("1. SaveService initialized");

            Settings = new SettingsService(Save);
            Debug.Log("2. SettingsService initialized");

            IsReady = true;
            Debug.Log("All services ready");
        }
    }
}










/*
using UnityEngine;

namespace Swipemata
{
    public static class Services
    {
        public static ISaveService Save { get; private set; }

        public static bool IsReady { get; private set; }

        public static void Initialize()
        {
            if (IsReady)
                return;

            Save = new SaveService();
            Debug.Log("1. SaveService initialized");

            IsReady = true;
            Debug.Log("Services ready");
        }
    }
}
*/