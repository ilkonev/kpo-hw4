using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Messages;
using PaymentsService.Infrastructure.MessageHandlers;

namespace PaymentsService.Infrastructure.Messaging;

public static class MassTransitConfiguration
{
    public static IServiceCollection AddMassTransitConfiguration(this IServiceCollection services, IConfiguration configuration)
    {

        services.AddMassTransit(x =>
        {
            x.AddConsumer<PaymentRequestMessageHandler>();

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(configuration["RabbitMQ:HostName"], h =>
                {
                    h.Username(configuration["RabbitMQ:UserName"]);
                    h.Password(configuration["RabbitMQ:Password"]);
                });

                cfg.UseMessageRetry(r => r.Intervals(1000, 2000, 5000, 10000));

                cfg.Message<PaymentRequestMessage>(r => r.SetEntityName("PaymentRequest"));
                cfg.Message<PaymentCompletedMessage>(r => r.SetEntityName("PaymentCompleted"));
                cfg.Message<PaymentFailedMessage>(r => r.SetEntityName("PaymentFailed"));

                cfg.ReceiveEndpoint("payments-service", e =>
                {
                    e.Bind("PaymentRequest");
                    e.ConfigureConsumer<PaymentRequestMessageHandler>(context);
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}
