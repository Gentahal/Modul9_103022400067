using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Modul9_103022400067
{
    internal class BankTransferConfig
    {
        public Config config;

        private const string filePath = @"bank_transfer_config.json";

        public BankTransferConfig()
        {
            try
            {
                ReadConfigFile();
            }
            catch
            {
                SetDefault();
                WriteConfigFile();
            }
        }

        public void ReadConfigFile()
        {
            string hasil = File.ReadAllText(filePath);
            config = JsonSerializer.Deserialize<Config>(hasil);
        }

        public void WriteConfigFile()
        {
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
        }

        public void SetDefault()
        {
            config = new Config
            {
                lang = "en",
                tf = new Transfer
                {
                    threshold = 25000000,
                    low_fee = 6500,
                    high_fee = 15000
                },
                confirmation = new Confirmation
                {
                    en = "yes",
                    id = "ya"
                },
                method = new List<string> { "RTO (real-time)", "SKN", "RTGS", "BI FAST" }
            };
        }

    }
}






