using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHomeController
{
    public class DeviceStorage
    {

        private string filepath;

        public string Filepath
        {
            get { return filepath; }
            set { filepath = value; }
        }

        // Constructor

        public DeviceStorage(string csv_filepath)
        {
            this.filepath = csv_filepath;
        }

        public bool FileExists()
        {
            return System.IO.File.Exists(filepath);
        }
    }
}
