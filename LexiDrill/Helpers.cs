using System.Reflection;

namespace LexiDrill
{
    public static class Helpers
    {
        public static string ReadEmbeddedResourceasText(string resourceName)
        {
            var assembly = Assembly.GetExecutingAssembly();            
            

            var names= assembly.GetManifestResourceNames();
            var fr = names.FirstOrDefault(z => z.Contains(resourceName));
            
            using Stream? stream = assembly.GetManifestResourceStream(fr);
            if (stream == null)
            {
                throw new FileNotFoundException($"Resource '{resourceName}' not found.");
            }

            using var reader = new StreamReader(stream);
            string text = reader.ReadToEnd();
            return text;
        }
    }
}
