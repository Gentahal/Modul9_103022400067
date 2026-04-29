using System;
using System.Collections.Generic;
using System.Text;

namespace Modul9_103022400067
{
    internal class Config
    {
        public string lang { get; set; }
        public Transfer tf { get; set; }
        public Confirmation confirmation { get; set; }

        public List<string> method { get; set; }

        public Config() {}

        public Config(string lang, Transfer tf, Confirmation confirmation, List<string> method)
        {
            this.lang = lang;
            this.tf = tf;
            this.confirmation = confirmation;
            this.method = method;
        }
    }
}
