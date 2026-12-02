using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookWeb.Service.Service
{
    public class NewBookScannerService : IHostedService
    {
        private readonly ILogger<NewBookScannerService> _logger;

        public NewBookScannerService(ILogger<NewBookScannerService> logger) 
        {
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine("START ASYNC");

            cancellationToken.Register(() =>
            {
                Console.WriteLine("START TOKEN CANCELLED");
            });

            while (!cancellationToken.IsCancellationRequested)
            {
                Console.WriteLine("CICLO IN ESECUZIONE");

                await Task.Delay(10000, cancellationToken);
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine("STOP ASYNC CALLED!");

            cancellationToken.Register(() =>
            {
                Console.WriteLine("STOP TOKEN CANCELLED");
            });

            return Task.CompletedTask;
        }
    }
}
