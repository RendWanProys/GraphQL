using Transport.DataAccess.Entity;
using HotChocolate;
using HotChocolate.Execution;
using HotChocolate.Subscriptions;
using HotChocolate.Types;

namespace Transport.DataAccess.Data
{
    public class Subscription
    {
        public ValueTask<ISourceStream<Waylist>> SubscribeToWaylistCreated(
            [Service] ITopicEventReceiver eventReceiver,
            CancellationToken cancellationToken) =>
            eventReceiver.SubscribeAsync<Waylist>("WaylistCreated", cancellationToken);

        [Subscribe(With = nameof(SubscribeToWaylistCreated))]
        public Waylist OnWaylistCreated([EventMessage] Waylist waylist) => waylist;

        public ValueTask<ISourceStream<Driver>> SubscribeToDriverCreated(
            [Service] ITopicEventReceiver eventReceiver,
            CancellationToken cancellationToken) =>
            eventReceiver.SubscribeAsync<Driver>("DriverCreated", cancellationToken);

        [Subscribe(With = nameof(SubscribeToDriverCreated))]
        public Driver OnDriverCreated([EventMessage] Driver driver) => driver;

        public ValueTask<ISourceStream<Vehicle>> SubscribeToVehicleCreated(
            [Service] ITopicEventReceiver eventReceiver,
            CancellationToken cancellationToken) =>
            eventReceiver.SubscribeAsync<Vehicle>("VehicleCreated", cancellationToken);

        [Subscribe(With = nameof(SubscribeToVehicleCreated))]
        public Vehicle OnVehicleCreated([EventMessage] Vehicle vehicle) => vehicle;

        public ValueTask<ISourceStream<Client>> SubscribeToClientCreated(
            [Service] ITopicEventReceiver eventReceiver,
            CancellationToken cancellationToken) =>
            eventReceiver.SubscribeAsync<Client>("ClientCreated", cancellationToken);

        [Subscribe(With = nameof(SubscribeToClientCreated))]
        public Client OnClientCreated([EventMessage] Client client) => client;
    }
}