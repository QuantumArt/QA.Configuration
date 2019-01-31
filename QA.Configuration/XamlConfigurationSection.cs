// Owners: Karlov Nikolay

using System.Configuration;
using System.Xml;
using System;
#if NET_STANDARD
using Portable.Xaml.Markup;
#else
using System.Xaml;
using System.Windows.Markup;
#endif

namespace QA.Configuration
{
#if !NET_STANDARD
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
#endif
}
