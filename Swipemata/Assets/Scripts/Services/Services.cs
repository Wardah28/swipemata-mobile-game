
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
