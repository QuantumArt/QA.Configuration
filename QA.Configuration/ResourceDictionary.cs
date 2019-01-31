// Owners: Karlov Nikolay

using System;
#if NET_STANDARD
using Portable.Xaml.Markup;
#else
using System.Xaml;
using System.Windows.Markup;
#endif

namespace QA.Configuration
{
    /// <summary>
    /// Ресурсный словарь
    /// </summary>
    [Ambient]
    [UsableDuringInitializationAttribute(true)]
    public class ResourceDictionary : ResourceDictionary<object, object>
    {
        public ResourceDictionary(Object parentNode) : base(parentNode) { }
    }
}
