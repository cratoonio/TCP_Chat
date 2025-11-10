using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatServer.Service
{
    public   class PrintHeader
    {
        public PrintHeader()
        {
            
        }
        public  void HeaderPrinter()
        {

            Console.WriteLine("Starting Chat Server...");
            Console.WriteLine(@"
                  ____                           
                 / ___|  ___ _ ____   _____ _ __ 
                 \___ \ / _ \ '__\ \ / / _ \ '__|
                  ___) |  __/ |   \ V /  __/ |   
                 |____/ \___|_|    \_/ \___|_|   
                                 
                ");
        }

    }
}
