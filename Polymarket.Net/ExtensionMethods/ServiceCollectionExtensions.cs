using CryptoExchange.Net;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.OrderBook.V2.Interfaces;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polymarket.Net;
using Polymarket.Net.Clients;
using Polymarket.Net.Interfaces;
using Polymarket.Net.Interfaces.Clients;
using Polymarket.Net.Objects.Options;
using Polymarket.Net.SymbolOrderBooks;
using System;
using System.Net.Http;
using System.Threading;

namespace Microsoft.Extensions.DependencyInjection
{
    /// <summary>
    /// Extensions for DI
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Add services such as the IPolymarketRestClient and IPolymarketSocketClient. Configures the services based on the provided configuration.<br />
        /// See <see href="https://github.com/JKorf/Polymarket.Net/blob/main/Examples/example-config.json" /> for an example of how to set up the configuration.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration(section) containing the options</param>
        /// <returns></returns>
        public static IServiceCollection AddPolymarket(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var options = PolymarketOptions.CreateFromConfiguration(configuration);


            services.AddSingleton(x => Options.Options.Create(options.Rest));
            services.AddSingleton(x => Options.Options.Create(options.Socket));

            return AddPolymarketCore(services, options.SocketClientLifeTime);
        }

        /// <summary>
        /// Add services such as the IPolymarketRestClient and IPolymarketSocketClient. Services will be configured based on the provided options.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="optionsDelegate">Set options for the Polymarket services</param>
        /// <returns></returns>
        public static IServiceCollection AddPolymarket(
            this IServiceCollection services,
            Action<PolymarketOptions>? optionsDelegate = null)
        {
            var options = PolymarketOptions.Create(optionsDelegate);

            services.AddSingleton(x => Options.Options.Create(options.Rest));
            services.AddSingleton(x => Options.Options.Create(options.Socket));

            return AddPolymarketCore(services, options.SocketClientLifeTime);
        }

        private static IServiceCollection AddPolymarketCore(
            this IServiceCollection services,
            ServiceLifetime? socketClientLifeTime = null)
        {
            services.AddHttpClient<IPolymarketRestClient, PolymarketRestClient>((client, serviceProvider) =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<PolymarketRestOptions>>().Value;
                client.Timeout = options.RequestTimeout;
                return new PolymarketRestClient(client, serviceProvider.GetRequiredService<ILoggerFactory>(), serviceProvider.GetRequiredService<IOptions<PolymarketRestOptions>>());
            }).ConfigurePrimaryHttpMessageHandler((serviceProvider) => {
                var options = serviceProvider.GetRequiredService<IOptions<PolymarketRestOptions>>().Value;
                return LibraryHelpers.CreateHttpClientMessageHandler(options);
            }).SetHandlerLifetime(Timeout.InfiniteTimeSpan);
            services.Add(new ServiceDescriptor(typeof(IPolymarketSocketClient), x => { return new PolymarketSocketClient(x.GetRequiredService<IOptions<PolymarketSocketOptions>>(), x.GetRequiredService<ILoggerFactory>()); }, socketClientLifeTime ?? ServiceLifetime.Singleton));

            services.AddTransient<IClientOrderBookFactory, PolymarketClientOrderBookFactory>();
            services.AddTransient<IPolymarketOrderBookFactory, PolymarketOrderBookFactory>();
            services.AddTransient<IPolymarketTrackerFactory, PolymarketTrackerFactory>();
            services.AddTransient<ITrackerFactory, PolymarketTrackerFactory>();
            services.AddSingleton<IPolymarketUserClientProvider, PolymarketUserClientProvider>(x =>
                new PolymarketUserClientProvider(
                    x.GetRequiredService<IHttpClientFactory>().CreateClient(typeof(IPolymarketRestClient).Name),
                    x.GetRequiredService<ILoggerFactory>(),
                    x.GetRequiredService<IOptions<PolymarketRestOptions>>(),
                    x.GetRequiredService<IOptions<PolymarketSocketOptions>>()));

            services.RegisterSharedApiClient<
                IPolymarketSharedApiClient,
                PolymarketSharedApiClient>(sharedApis => sharedApis
                    .Add(client => client.PerpsRest)
                    .Add(client => client.PerpsSocket));

            return services;
        }
    }
}
