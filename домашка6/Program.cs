using System;
using System.Collections.Generic;

namespace PatternsDemo
{
    // =========================
    // ===== STRATEGY ==========
    // =========================

    public interface IPaymentStrategy
    {
        void Pay(decimal amount);
    }

    public class CreditCardPayment : IPaymentStrategy
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Оплата {amount} тг выполнена банковской картой.");
        }
    }

    public class PayPalPayment : IPaymentStrategy
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Оплата {amount} тг выполнена через PayPal.");
        }
    }

    public class CryptoPayment : IPaymentStrategy
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Оплата {amount} тг выполнена с помощью криптовалюты.");
        }
    }

    public class PaymentContext
    {
        private IPaymentStrategy _strategy;

        public void SetStrategy(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }

        public void ExecutePayment(decimal amount)
        {
            if (_strategy == null)
            {
                Console.WriteLine("Способ оплаты не выбран!");
                return;
            }

            _strategy.Pay(amount);
        }
    }

    // =========================
    // ===== OBSERVER ==========
    // =========================

    public interface IObserver
    {
        void Update(string currency, decimal rate);
    }

    public interface ISubject
    {
        void Attach(IObserver observer);
        void Detach(IObserver observer);
        void Notify(string currency, decimal rate);
    }

    public class CurrencyExchange : ISubject
    {
        private List<IObserver> _observers = new List<IObserver>();

        public void Attach(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            _observers.Remove(observer);
        }

        public void SetRate(string currency, decimal rate)
        {
            Console.WriteLine($"\nКурс {currency} изменён на {rate}");
            Notify(currency, rate);
        }

        public void Notify(string currency, decimal rate)
        {
            foreach (var observer in _observers)
            {
                observer.Update(currency, rate);
            }
        }
    }

    public class BankObserver : IObserver
    {
        public void Update(string currency, decimal rate)
        {
            Console.WriteLine($"Банк получил обновление: {currency} = {rate}");
        }
    }

    public class InvestorObserver : IObserver
    {
        public void Update(string currency, decimal rate)
        {
            Console.WriteLine($"Инвестор анализирует курс {currency}: {rate}");
        }
    }

    public class ExchangeOfficeObserver : IObserver
    {
        public void Update(string currency, decimal rate)
        {
            Console.WriteLine($"Обменный пункт обновил курс {currency} до {rate}");
        }
    }

    // =========================
    // ========= MAIN ==========
    // =========================

    class Program
    {
        static void Main(string[] args)
        {
            // ===== Strategy Demo =====
            Console.WriteLine("=== STRATEGY PATTERN ===");

            PaymentContext paymentContext = new PaymentContext();

            Console.Write("Введите сумму оплаты: ");
            decimal amount = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Выберите способ оплаты:");
            Console.WriteLine("1 - Банковская карта");
            Console.WriteLine("2 - PayPal");
            Console.WriteLine("3 - Криптовалюта");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    paymentContext.SetStrategy(new CreditCardPayment());
                    break;
                case 2:
                    paymentContext.SetStrategy(new PayPalPayment());
                    break;
                case 3:
                    paymentContext.SetStrategy(new CryptoPayment());
                    break;
                default:
                    Console.WriteLine("Неверный выбор!");
                    return;
            }

            paymentContext.ExecutePayment(amount);

            // ===== Observer Demo =====
            Console.WriteLine("\n=== OBSERVER PATTERN ===");

            CurrencyExchange exchange = new CurrencyExchange();

            BankObserver bank = new BankObserver();
            InvestorObserver investor = new InvestorObserver();
            ExchangeOfficeObserver office = new ExchangeOfficeObserver();

            exchange.Attach(bank);
            exchange.Attach(investor);
            exchange.Attach(office);

            exchange.SetRate("USD", 480);
            exchange.SetRate("EUR", 520);

            Console.ReadLine();
        }
    }
}