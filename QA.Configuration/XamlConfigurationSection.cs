// Owners: Karlov Nikolay

using System.Configuration;
using System.Xml;
#if NET_STANDARD
using Portable.Xaml;
#else
using System.Xaml;
#endif

namespace QA.Configuration
{
    /// <summary>
    /// Обработчик Xaml-секции конфигурационного файла
    /// </summary>
    public class XamlConfigurationSection : IConfigurationSectionHandler
    {
        public object Create(object parent, object configContext, XmlNode section)
        {
            return XamlServices.Parse(section.OuterXml);
        }
    }
}
