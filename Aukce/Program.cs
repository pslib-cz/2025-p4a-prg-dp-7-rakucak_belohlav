using System;
using System.Collections.Generic;

namespace AuctionSystem
{
    public interface IAuctionObserver
    {
        void OnPriceChanged(string itemName, decimal newPrice);
    }

    public interface IAuctionItemSubject
    {
        void Subscribe(IAuctionObserver observer);
        void Unsubscribe(IAuctionObserver observer);
        void NotifyObservers();
    }

    public class AuctionItem : IAuctionItemSubject
    {
        private readonly string _name;
        private decimal _currentPrice;
        
        private readonly List<IAuctionObserver> _observers = new List<IAuctionObserver>();

        public AuctionItem(string name, decimal startingPrice)
        {
            _name = name;
            _currentPrice = startingPrice;
        }

        public void SetPrice(decimal price)
        {
            if (price <= _currentPrice)
            {
                Console.WriteLine($"[Systém] Nová cena ({price}) musí být vyšší než aktuální ({_currentPrice}). Změna zamítnuta.");
                return;
            }

            _currentPrice = price;
            Console.WriteLine($"\n--- Změna ceny {_name} na {_currentPrice} Kč ---");
            NotifyObservers();
        }

        public void Subscribe(IAuctionObserver observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
            }
        }

        public void Unsubscribe(IAuctionObserver observer)
        {
            if (_observers.Contains(observer))
            {
                _observers.Remove(observer);
            }
        }

        public void NotifyObservers()
        {
            foreach (var observer in _observers)
            {
                observer.OnPriceChanged(_name, _currentPrice);
            }
        }
    }

    public class Bidder : IAuctionObserver
    {
        public string Name { get; }

        public Bidder(string name)
        {
            Name = name;
        }

        public void OnPriceChanged(string itemName, decimal newPrice)
        {
            Console.WriteLine($"[Zájemce {Name}] Notifikace: Cena předmětu '{itemName}' je nyní {newPrice} Kč. Přemýšlím o příhozu...");
        }
    }

    public class AutoBot : IAuctionObserver
    {
        public void OnPriceChanged(string itemName, decimal newPrice)
        {
             Console.WriteLine($"[BOT] Zaznamenal změnu ceny u '{itemName}'. Analyzuji data...");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vítejte v aukčním systému\n");

            AuctionItem item = new AuctionItem("Vzácný obraz", 1000);

            Bidder bidder1 = new Bidder("Petr");
            Bidder bidder2 = new Bidder("Jana");

            item.Subscribe(bidder1);
            item.Subscribe(bidder2);

            item.SetPrice(1200);

            Console.WriteLine("\n[Systém] Petr se odhlašuje z aukce...");
            item.Unsubscribe(bidder1);

            item.SetPrice(1500);

            Console.WriteLine("\n[Systém] Připojuje se analytický robot...");
            AutoBot bot = new AutoBot();
            item.Subscribe(bot);

            item.SetPrice(2000);

            Console.ReadKey();
        }
    }
}