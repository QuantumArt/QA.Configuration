using System.IO;
using System;
using System.Xml.Linq;
#if NET_STANDARD
using Portable.Xaml;
#else
using System.Xaml;
using System.Windows.Markup;
#endif

namespace QA.Configuration
{
	public static class XamlConfigurationParser
	{
		public static object CreateFrom(string text)
		{
            var document = XDocument.Parse(text);
            if (document.Root != null)
            {
                var refs = document.Root.Descendants("{http://schemas.microsoft.com/winfx/2006/xaml}Reference");
                foreach (var refItem in refs)
                {
                    var key = refItem.Element("{http://schemas.microsoft.com/winfx/2006/xaml}Key");
                    if (key == null) continue;
                    refItem.Add(new XAttribute("{http://schemas.microsoft.com/winfx/2006/xaml}Key", key.Value));
                    key.Remove();
                }
            }

			return XamlServices.Parse(document.ToString());
		}

		public static object CreateFrom(Stream stream)
		{
			using (var reader = new StreamReader(stream))
			{
				return CreateFrom(reader.ReadToEnd());
			}
		}

		public static string CreateFromObject(object obj)
		{
			return XamlServices.Save(obj);
		}
	}
}
