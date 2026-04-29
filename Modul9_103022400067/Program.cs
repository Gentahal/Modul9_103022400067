using Modul9_103022400067;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main(string[] args)
    {

        BankTransferConfig bankConfig = new BankTransferConfig();

        if (bankConfig.config.lang == "en")
        {
            Console.WriteLine("Please insert the amount of money to transfer");
        }
        else if (bankConfig.config.lang == "id")
        {
            Console.WriteLine("Masukkan jumlah uang yang akan ditransfer");
        }
        ;

        double jumlah = Convert.ToDouble(Console.ReadLine());
        double biayaAdmin = 0;

        if (jumlah < bankConfig.config.tf.threshold)
        {
            biayaAdmin = bankConfig.config.tf.low_fee;
        }
        else
        {
            biayaAdmin = bankConfig.config.tf.high_fee;
        }


        if (bankConfig.config.lang == "en")
        {
            Console.WriteLine($"Transfer fee = {biayaAdmin}");
            Console.WriteLine($"Total amount = {jumlah + biayaAdmin}");
        }
        else if (bankConfig.config.lang == "id")
        {
            Console.WriteLine($"Biaya admin = {biayaAdmin}");
            Console.WriteLine($"Total biaya = {jumlah + biayaAdmin}");
        }

        if (bankConfig.config.lang == "en")
        {
            Console.WriteLine($"Transfer fee =  {biayaAdmin}");
        }
        else if (bankConfig.config.lang == "id")
        {
            Console.WriteLine($"Biaya Transfer = {biayaAdmin}");
        }

    }

}
