using MauiAppTest1.Shared.Services;

namespace MauiAppTest1.Services
{
    public class FormFactor : IFormFactor
    {
        public string GetFormFactor()
        {
            try
            {
                return DeviceInfo.Idiom.ToString();
            }
            catch (Exception)
            {
                return "Unknown";
            }
        }

        public string GetPlatform()
        {
            try
            {
                return $"{DeviceInfo.Platform} - {DeviceInfo.VersionString}";
            }
            catch (Exception)
            {
                return "Unknown";
            }
        }
    }
}
