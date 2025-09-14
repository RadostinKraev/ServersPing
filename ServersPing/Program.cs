using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Threading;

class Program

{

    static void Main(string[] args)

    {
        // List whit servest by name and IP address
        var servers = new Dictionary<string, string>
        {
           // { "Server-1", "10.98.152.01" },
           // put more servers by name and ip address....
       
        };
        // Ping servers every 20 sec 
        while (true)
        {
            Console.Clear(); // Clear console before new row 

            bool anyOffline = false; // Offline server check flag

            int offlineCount = 0;

            foreach (var server in servers)
            {
                Ping ping = new Ping();
                try
                {
                    PingReply reply = ping.Send(server.Value);

                    if (reply.Status == IPStatus.Success)
                    {
                        // Server is online
                        // We don't show anything about online servers
                    }
                    else
                    {
                        // Server is offline

                        Console.WriteLine($"{server.Key} offline.");

                        anyOffline = true; 

                        offlineCount++;
                    }
                }
                catch (Exception ex)
                {
                    // Can't be reach 

                    Console.WriteLine($"{server.Key} can't be reach. Error {ex.Message}");

                    anyOffline = true; 

                    offlineCount++;
                }
            }
            // Check for offline servers
            if (anyOffline)
            {
                Console.WriteLine($"Offline servers - {offlineCount}");
            }
            else
            {
                Console.WriteLine("All servers are online");
            }
            Console.WriteLine($"End of the inspection : {DateTime.Now.ToString("HH:mm:ss")}");
            Console.WriteLine();
            // Wait 20 seconds before pinging again
            Thread.Sleep(20000);
        }
    }
}