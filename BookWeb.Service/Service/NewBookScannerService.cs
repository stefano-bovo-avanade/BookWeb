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
            while (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogInformation("NewBookScannerService starts.");
                await Task.Delay(10000, cancellationToken); // Simulate some startup work
                _logger.LogInformation("Elaborazione completata");

                await Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
            }
            
        }


        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("NewBookScannerService is stopping.");
            return Task.CompletedTask;
        }
    }
}
