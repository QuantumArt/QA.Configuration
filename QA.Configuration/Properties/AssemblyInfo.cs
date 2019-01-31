using System.Reflection;
using System.Runtime.InteropServices;
using System;
#if NET_STANDARD
using Portable.Xaml.Markup;
#else
using System.Xaml;
using System.Windows.Markup;
#endif

[assembly: ComVisible(false)]
[assembly: Guid("536dd446-5ec3-4b43-a142-7c93e6accb2b")]
[assembly: XmlnsDefinition("http://schemas.microsoft.com/winfx/2006/xaml", "QA.Configuration")]
[assembly: XmlnsDefinition("http://artq.com/configuration", "QA.Configuration")]
