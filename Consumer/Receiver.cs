using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace Consumer
{
    public class Receiver
    {
        public static void Main(string[] args)
        {
            // 1. Create a connection factory
            // The factory sets up the connection to the RabbitMQ server.
            var factory = new ConnectionFactory() { HostName = "localhost" };

            try
            {
                // 2. Create a connection and a channel
                // These are long-lived objects, so we don't use 'using' here in the same way as the sender.
                // The connection will stay open to listen for messages.
                var connection = factory.CreateConnection();
                var channel = connection.CreateModel();

                // 3. Declare the queue
                // We declare the queue here as well. This is a good practice as it ensures
                // that the queue exists before we try to consume from it. It's idempotent.
                channel.QueueDeclare(queue: "testQueue",
                                     durable: false,
                                     exclusive: false,
                                     autoDelete: false,
                                     arguments: null);

                // 4. Create a consumer
                // The EventingBasicConsumer will use an event handler to process incoming messages.
                var consumer = new EventingBasicConsumer(channel);

                // 5. Set up the event handler for received messages
                consumer.Received += (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    Console.WriteLine($" [x] Received '{message}'");
                };

                // 6. Start consuming messages from the queue
                // - queue: The name of the queue to consume from.
                // - autoAck: If true, the message is automatically acknowledged once received.
                //            If false, you would need to manually acknowledge it.
                // - consumer: The consumer object that will handle the messages.
                channel.BasicConsume(queue: "testQueue",
                                     autoAck: true,
                                     consumer: consumer);

                Console.WriteLine(" Press [enter] to exit.");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                // Handle connection or other RabbitMQ-related errors
                Console.WriteLine($"An error occurred: {ex.Message}");
                Console.WriteLine(" Press [enter] to exit.");
                Console.ReadLine();
            }
        }
    }
}
