using System;
using System.Collections.Generic;

namespace CafeOrdering
{
    public interface IBeverage
    {
        string Description { get; }
        decimal Cost();
    }

    public abstract class Beverage : IBeverage
    {
        public abstract string Description { get; }
        public abstract decimal Cost();
    }

    public sealed class Espresso : Beverage
    {
        public override string Description => "Espresso";
        public override decimal Cost() => 2.00m;
    }

    public sealed class Tea : Beverage
    {
        public override string Description => "Tea";
        public override decimal Cost() => 1.50m;
    }

    public sealed class Latte : Beverage
    {
        public override string Description => "Latte";
        public override decimal Cost() => 3.25m;
    }

    public sealed class Mocha : Beverage
    {
        public override string Description => "Mocha";
        public override decimal Cost() => 3.75m;
    }

    public abstract class BeverageDecorator : Beverage
    {
        protected readonly Beverage beverage;
        protected BeverageDecorator(Beverage beverage) => this.beverage = beverage;
        public override string Description => beverage.Description;
        public override decimal Cost() => beverage.Cost();
    }

    public sealed class Milk : BeverageDecorator
    {
        private readonly decimal price;
        public Milk(Beverage beverage, decimal price = 0.40m) : base(beverage) => this.price = price;
        public override string Description => $"{beverage.Description}, Milk";
        public override decimal Cost() => beverage.Cost() + price;
    }

    public sealed class Sugar : BeverageDecorator
    {
        private readonly decimal price;
        public Sugar(Beverage beverage, decimal price = 0.10m) : base(beverage) => this.price = price;
        public override string Description => $"{beverage.Description}, Sugar";
        public override decimal Cost() => beverage.Cost() + price;
    }

    public sealed class WhippedCream : BeverageDecorator
    {
        private readonly decimal price;
        public WhippedCream(Beverage beverage, decimal price = 0.75m) : base(beverage) => this.price = price;
        public override string Description => $"{beverage.Description}, Whipped Cream";
        public override decimal Cost() => beverage.Cost() + price;
    }

    public sealed class Syrup : BeverageDecorator
    {
        private readonly string flavor;
        private readonly decimal price;
        public Syrup(Beverage beverage, string flavor, decimal price = 0.50m) : base(beverage)
        {
            this.flavor = flavor;
            this.price = price;
        }
        public override string Description => $"{beverage.Description}, Syrup({flavor})";
        public override decimal Cost() => beverage.Cost() + price;
    }

    public sealed class Soy : BeverageDecorator
    {
        private readonly decimal price;
        public Soy(Beverage beverage, decimal price = 0.45m) : base(beverage) => this.price = price;
        public override string Description => $"{beverage.Description}, Soy";
        public override decimal Cost() => beverage.Cost() + price;
    }

    public interface IPaymentProcessor
    {
        void ProcessPayment(decimal amount);
    }

    public sealed class PayPalPaymentProcessor : IPaymentProcessor
    {
        private readonly string merchantId;
        public PayPalPaymentProcessor(string merchantId) => this.merchantId = merchantId;
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"paypal: processing payment of {amount:C} for merchant {merchantId}");
            Console.WriteLine("paypal: payment completed");
        }
    }

    public sealed class StripePaymentService
    {
        private readonly string apiKey;
        public StripePaymentService(string apiKey) => this.apiKey = apiKey;
        public bool MakeTransaction(double totalAmount)
        {
            Console.WriteLine($"stripe: executing transaction of {totalAmount:C} with api key {apiKey}");
            Console.WriteLine("stripe: transaction successful");
            return true;
        }
    }

    public sealed class StripePaymentAdapter : IPaymentProcessor
    {
        private readonly StripePaymentService stripe;
        public StripePaymentAdapter(StripePaymentService stripe) => this.stripe = stripe;
        public void ProcessPayment(decimal amount)
        {
            var success = stripe.MakeTransaction((double)amount);
            if (!success) throw new InvalidOperationException("stripe: transaction failed");
        }
    }

    public sealed class KaspiPaymentService
    {
        private readonly string clientId;
        public KaspiPaymentService(string clientId) => this.clientId = clientId;
        public string SendPayment(decimal amount)
        {
            Console.WriteLine($"kaspi: sending payment of {amount:C} for client {clientId}");
            Console.WriteLine("kaspi: payment success");
            return "ok";
        }
    }

    public sealed class KaspiPaymentAdapter : IPaymentProcessor
    {
        private readonly KaspiPaymentService kaspi;
        public KaspiPaymentAdapter(KaspiPaymentService kaspi) => this.kaspi = kaspi;
        public void ProcessPayment(decimal amount)
        {
            var result = kaspi.SendPayment(amount);
            if (result != "ok") throw new InvalidOperationException("kaspi: payment failed");
        }
    }

    internal static class Program
    {
        private static void Main()
        {
            var combos = new List<Beverage>
            {
                new Milk(new Espresso()),
                new Sugar(new Milk(new Latte())),
                new Syrup(new WhippedCream(new Mocha()), "vanilla"),
                new Soy(new Syrup(new Espresso(), "caramel")),
                new WhippedCream(new Sugar(new Tea())),
                new Milk(new Milk(new Milk(new Latte())))
            };

            foreach (var beverage in combos)
            {
                Console.WriteLine($"{beverage.Description} => {beverage.Cost():C}");
            }

            var total = 0.0m;
            foreach (var b in combos) total += b.Cost();

            Console.WriteLine();
            Console.WriteLine($"order total: {total:C}");

            IPaymentProcessor paypal = new PayPalPaymentProcessor("merchant-123");
            IPaymentProcessor stripe = new StripePaymentAdapter(new StripePaymentService("sk_live_abc"));
            IPaymentProcessor kaspi = new KaspiPaymentAdapter(new KaspiPaymentService("kaspi_001"));

            Console.WriteLine();
            paypal.ProcessPayment(total);
            stripe.ProcessPayment(total);
            kaspi.ProcessPayment(total);
        }
    }
}
