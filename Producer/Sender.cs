using RabbitMQ.Client;
using System.Text;

namespace Producer
{
    public class Sender
    {
        public static void Main(string[] args)
        {
            // 1. Create a connection factory
            // The factory sets up the connection to the RabbitMQ server.
            // We are connecting to a server on the local machine, hence "localhost".
            var factory = new ConnectionFactory() { HostName = "localhost" };

            // 2. Create a connection and a channel
            // The 'using' statements ensure that the connection and channel are properly closed
            // even if an error occurs.
            try
            {
                using (var connection = factory.CreateConnection())
                using (var channel = connection.CreateModel())
                {
                    // 3. Declare a queue
                    // This will create the queue if it doesn't already exist.
                    // - queue: The name of the queue.
                    // - durable: If true, the queue will survive a broker restart.
                    // - exclusive: If true, used by only one connection and the queue will be deleted when that connection closes.
                    // - autoDelete: If true, the queue is deleted when the last consumer unsubscribes.
                    // - arguments: Other properties (plugins, etc.).
                    channel.QueueDeclare(queue: "testQueue",
                                         durable: false,
                                         exclusive: false,
                                         autoDelete: false,
                                         arguments: null);

                    // 4. Prepare the message
                    string message = "Hello World!";
                    var body = Encoding.UTF8.GetBytes(message);

                    // 5. Publish the message
                    // - exchange: The name of the exchange to publish to. An empty string means the default exchange.
                    // - routingKey: The routing key. For the default exchange, this is the queue name.
                    // - basicProperties: Other properties for the message, like headers.
                    // - body: The message body as a byte array.
                    channel.BasicPublish(exchange: "",
                                         routingKey: "testQueue",
                                         basicProperties: null,
                                         body: body);

                    Console.WriteLine($" [x] Sent '{message}'");
                }
            }
            catch (Exception ex)
            {
                // Handle connection or other RabbitMQ-related errors
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            Console.WriteLine(" Press [enter] to exit.");
            Console.ReadLine();
        }
    }
}
