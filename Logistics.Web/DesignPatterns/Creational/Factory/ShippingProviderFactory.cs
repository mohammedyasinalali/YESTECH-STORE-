using Logistics.Web.DesignPatterns.Structural.Adapter;
using System;

namespace Logistics.Web.DesignPatterns.Creational.Factory
{
    // 2. Factory Method Pattern
    // Creates the appropriate Cargo Provider based on user input, hiding instantiation logic.
    public class ShippingProviderFactory
    {
        public static ICargoProvider CreateProvider(string providerName)
        {
            return providerName.ToLower() switch
            {
                "aras" => new ArasAdapter(),
                "yurtici" => new YurticiAdapter(),
                // Extensibility: adding new providers here is easy
                _ => throw new ArgumentException($"Provider {providerName} is not supported.")
            };
        }
    }
}
