using System;
using System.Threading;

namespace StockApplication
{
    /*
     * This class represents a stock
     * It simulates the stock's price changes over time and raises an event when the stock's value exceeds a specified threshold
     */
    public class Stock
    {
        // This event will be raised when the stock's value exceeds the threshold
        public event EventHandler<StockNotification> StockEvent;


        // private variables that store the stock's data/fields
        private string _name;
        private int _initialValue;
        private int _maxChange;
        private int _threshold;
        private int _numChanges;
        private int _currentValue;
        private readonly Thread _thread; // A Thread object is used to simulate stock price changes over time

        public string StockName { get => _name; set => _name = value; }
        public int InitialValue { get => _initialValue; set => _initialValue = value; }
        public int CurrentValue { get => _currentValue; set => _currentValue = value; }
        public int MaxChange { get => _maxChange; set => _maxChange = value; }
        public int Threshold { get => _threshold; set => _threshold = value; }
        public int NumChanges { get => _numChanges; set => _numChanges = value; }

        // Constructor that initializes the stock's data/fields
        public Stock(string name, int startingValue, int maxChange, int threshold)
        {
            _name = name;
            _initialValue = startingValue;
            _currentValue = InitialValue;
            _maxChange = maxChange;
            _threshold = threshold;
            _thread = new Thread(new ThreadStart(Activate)); // The thread is initialized with the Activate method
            _thread.Start();
        }

        // This method is called when the thread is started, Simulates stock price changes over time
        public void Activate()
        {
            for (int i = 0; i < 25; i++)
            {
                Thread.Sleep(500); // 1/2 second
                ChangeStockValue();
            }
        }

        // This method changes the stock's value and raises the StockEvent event if the stock's value exceeds the threshold
        public void ChangeStockValue()
        {
            var rand = new Random();
            CurrentValue += rand.Next(1, MaxChange);
            NumChanges++;
            if ((CurrentValue - InitialValue) > Threshold)
            {
                StockNotification args = new StockNotification(StockName, CurrentValue, NumChanges); // Create a new StockNotification object
                OnStockEvent(args); // Raise the StockEvent event
            }
        }

        // This method raises the StockEvent event
        protected virtual void OnStockEvent(StockNotification e)
        {
            StockEvent?.Invoke(this, e);
        }
    }
}