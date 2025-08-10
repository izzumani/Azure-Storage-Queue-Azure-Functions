using System;
using Azure.Storage.Queues.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Common.Services
{
    public class QueueTrigger
    {
        private readonly ILogger<QueueTrigger> _logger;

        public QueueTrigger(ILogger<QueueTrigger> logger)
        {
            _logger = logger;
        }

        [Function(nameof(QueueTrigger))]
        public void Run([QueueTrigger("appqueue", Connection = "62c5fc_STORAGE")] QueueMessage message)
        {
            _logger.LogInformation($"C# Queue trigger function processed: {message.MessageText}");
        }
    }
}
