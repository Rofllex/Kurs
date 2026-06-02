using Microsoft.Extensions.DependencyInjection;

namespace Kurs.Plugin.Contract
{
    /// <summary>
    /// Интерфейс плагина.
    /// </summary>
    public interface IPlugin
    {
        /// <summary>
        /// Название плагина.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Регистрация плагина в системе.
        /// </summary>
        /// <param name="services">DI контейнер</param>
        void Register(PluginEnvironment environment, IServiceCollection services);
    }

    /// <summary>
    /// Параметры "окружения" плагина.
    /// </summary>
    public class PluginEnvironment
    {
        public PluginEnvironment(string homePath)
        {
            HomePath = homePath;
        }

        /// <summary>
        /// Путь в котором находится плагин.
        /// </summary>
        public string HomePath { get; set; }

        public Dictionary<string, object> PropertiesBag { get; set; } = new Dictionary<string, object>();
    }
}
