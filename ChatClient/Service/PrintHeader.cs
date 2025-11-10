using System;

namespace ChatClient.Service
{
    public class PrintHeader
    {
        public void HeaderPrinter()
        {

            Console.WriteLine("Connecting to chat server...");

            Console.WriteLine(@"
   ____ _           _   
  / ___| |__   __ _| |_ 
 | |   | '_ \ / _` | __|
 | |___| | | | (_| | |_ 
  \____|_| |_|\__,_|\__|
                        
 ");
        }
    }
}
