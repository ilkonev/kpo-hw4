using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Messages;
using OrdersService.Infrastructure.MessageHandlers;

namespace OrdersService.Infrastructure.Messaging;

public static class MassTransitConfiguration
{
    public static IServiceCollection AddMassTransitConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMassTransit(x =>
        {
            x.AddConsumer<PaymentCompletedMessageHandler>();
            x.AddConsumer<PaymentFailedMessageHandler>();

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

                cfg.Message<PaymentRequestMessage>(r => r.SetEntityName("PaymentRequest"));
                cfg.Message<PaymentCompletedMessage>(r => r.SetEntityName("PaymentCompleted"));
                cfg.Message<PaymentFailedMessage>(r => r.SetEntityName("PaymentFailed"));

                cfg.ReceiveEndpoint("orders-service", e =>
                {
                    e.Bind("PaymentCompleted");
                    e.Bind("PaymentFailed");
                    e.ConfigureConsumer<PaymentCompletedMessageHandler>(context);
                    e.ConfigureConsumer<PaymentFailedMessageHandler>(context);
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}
