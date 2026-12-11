using System.IO;
using System;
using System.Xml;
using System.Xml.Linq;
using Portable.Xaml;

namespace QA.Configuration
{
	public static class XamlConfigurationParser
	{
		/// <summary>
		/// Default Portable.Xaml InvokerOptions is DeferCompile, which caches Add delegates
		/// under the XAML dictionary key. With UsableDuringInitialization that key can be null
		/// and ConcurrentDictionary throws. Keep reflection-based invoke for our validators.
		/// </summary>
		static readonly XamlSchemaContext SchemaContext = new XamlSchemaContext(
			new XamlSchemaContextSettings
			{
				InvokerOptions = XamlInvokerOptions.None
			});

		public static object CreateFrom(string text)
        {
            text = text.Replace("XmlMappingBehavior.CachePeriod>", "Content.CachePeriod>");
            text = text.Replace("XmlMappingBehavior.CachePeriod", "CachePeriod");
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

			return Parse(document.ToString());
		}

		public static object LoadFrom(Stream stream)
		{
			using (var reader = new StreamReader(stream))
			{
				return CreateFrom(reader.ReadToEnd());
			}
		}

        public static object LoadFrom(string path)
        {
            using (var reader = XmlReader.Create(path))
            {
                return Load(reader);
            }
        }

        public static void SaveTo(string path, object obj)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new ArgumentNullException(nameof(path));
            }

            var settings = new XmlWriterSettings() {Indent = true, OmitXmlDeclaration = true};
            using (var writer = XmlWriter.Create(path, settings))
            {
                SaveTo(writer, obj);
                writer.Flush();
            }
        }

        public static void SaveTo(XmlWriter writer, object obj)
        {
            XamlServices.Save(writer, obj);
        }

        public static void SaveTo(Stream stream, object obj)
        {
            XamlServices.Save(stream, obj);
        }


		public static string Save(object obj)
		{
			var result = XamlServices.Save(obj);
            var document = XDocument.Parse(result);
            if (document.Root != null)
            {
                var defs = document.Root.Descendants(
                    (XName) "{http://artq.com/validation}PropertyDefinition");
                foreach (var defItem in defs)
                {
                    var elem = defItem.Element((XName) "{http://schemas.microsoft.com/winfx/2006/xaml}String");
                    if (elem != null)
                    {
                        defItem.Add((object) new XAttribute((XName) "{http://schemas.microsoft.com/winfx/2006/xaml}Key", (object) elem.Value));
                        elem.Remove();
                    }
                }
            }

            return document.ToString();
        }

		public static object Parse(string xaml)
		{
			using (var xmlReader = XmlReader.Create(new StringReader(xaml)))
			{
				return Load(xmlReader);
			}
		}

		public static object Load(XmlReader xmlReader)
		{
			var reader = new XamlXmlReader(xmlReader, SchemaContext);
			var writer = new XamlObjectWriter(SchemaContext);
			XamlServices.Transform(reader, writer);
			return writer.Result;
		}
	}
}
