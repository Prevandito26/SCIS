using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowService.Console
{
    class Program
    {
        static void  Main(string[] args)
        {
            System.Console.WriteLine("====== RUNNING PROCESS ======");
            System.Console.WriteLine("====== Read Email Exchange======");
            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();

            sw.Start();
            Task t = MainAsync(args);
            t.Wait();
            sw.Stop();

            System.Console.WriteLine(sw.ElapsedMilliseconds.ToString());
            System.Console.WriteLine("====== PROCESS DONE ======");
            
       
        }
        static async Task MainAsync(string[] args)
        {
            await Library.Library.ReadEmailExchange();
        }
    }
   
}
