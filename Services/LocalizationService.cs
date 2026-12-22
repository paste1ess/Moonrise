using Microsoft.Windows.ApplicationModel.Resources;

namespace Moonrise.Services
{
    public static class Loc
    {
        private static readonly ResourceLoader _resourceLoader = new();

        public static string Get(string key)
        {
            return _resourceLoader.GetString(key.Replace('.', '/'));
        }

        public static string Format(string key, params object[] args)
        {
            return string.Format(Get(key), args);
        }
    }
}
