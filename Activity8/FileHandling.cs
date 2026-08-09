using System;
using System.IO;

namespace CSharp.Activity.CoreUtilities
{
    public class FileHandling
    {
        private string filePath;

        public FileHandling(string filePath) {
            this.filePath = filePath;
        }

        public void WriteToDisk(string data) {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.Write(data);
            }
        }

        public string ReadFromDisk() {
            using (StreamReader reader = new StreamReader(filePath))
            {
                return reader.ReadToEnd();
            }
        }
    }
}
