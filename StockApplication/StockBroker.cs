using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace StockApplication
{
    /*
     * This class represents a stock broker
     * It listens to stock events and writes notifications to the console and a text file when a stock's value exceeds the threshold
     */
    public class StockBroker
    {
        public string BrokerName { get; set; }
        public List<Stock> stocks = new List<Stock>();
        readonly string destPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Lab1_output.txt");
        public string header = "Broker".PadRight(16) + "Stock".PadRight(15) +
                                            "Value".PadRight(10) + "Changes".PadRight(10) +
                                            "Date and Time";
        // add a static object for locking
        private static readonly object _lock = new object();

        // Constructor that initializes the stock broker's name
        public StockBroker(string brokerName)
        {
            BrokerName = brokerName;
        }

        // This method adds a stock to the stock broker's list of stocks
        public void AddStock(Stock stock)
        {
            stocks.Add(stock);
            stock.StockEvent += EventHandler;
        }

        // This method is called when a stock's value exceeds the threshold
        private void EventHandler(object sender, StockNotification e)
        {
            Helper(sender, e);
        }

        // This method writes a notification to the console and a text file when a stock's value exceeds the threshold
        private static bool headerPrinted = false; // Flag to track if header has been printed

        private async void Helper(object sender, StockNotification e)
        {
            Stock newStock = (Stock)sender;
            string message = $"{BrokerName.PadRight(16)}{e.StockName.PadRight(15)}" +
                             $"{e.CurrentValue.ToString().PadRight(10)}" +
                             $"{e.NumChanges.ToString().PadRight(10)}" +
                             $"{DateTime.Now}";

            try
            {
                // Open the file for appending
                using (StreamWriter outputFile = new StreamWriter(destPath, true))
                {
                    // Write header if it's the first entry
                    if (!headerPrinted)
                    {
                        string header = "Broker".PadRight(16) + "Stock".PadRight(15) +
                                        "Value".PadRight(10) + "Changes".PadRight(10) +
                                        "Date and Time";

                        // Write the header to both the file and the console
                        Console.WriteLine(header);
                        await outputFile.WriteLineAsync(header); // Asynchronous file write

                        headerPrinted = true; // Set the flag after printing the header
                    }

                    // Write the stock message to both the file and the console
                    await outputFile.WriteLineAsync(message); // Asynchronous file write
                }
            }
            catch (IOException ex)
            {
                
            }

            // Console write can stay synchronous as it doesn't block the main thread
            Console.WriteLine(message);
        }
    }
}
