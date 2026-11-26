using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookWeb.Service.Service
{
    public class BookScannerService : IHostedService
    {
        private Task _executingTask { get; set; }
        CancellationTokenSource _cts;


        /*
            Questo è il nostro servizio in background.

            La sua responsabilità è esclusivamente quella di gestire il ciclo di esecuzione.

            Deve:
            - Avviarsi quando parte ASP.NET Core.
            - Eseguire il controllo ogni 5 minuti.
            - Fermarsi quando l'applicazione termina.
            - Avviare il processo di scansione.
            Non dovrebbe conoscere i dettagli di Excel o del database.
         

            Domande:
            1.  Se inseriamo direttamente un ciclo infinito dentro StartAsync(), 
                rischiamo di bloccare l'avvio dell'applicazione.
                Il problema è che StartAsync() non termina e ASP.NET Core potrebbe rimanere 
                in attesa del completamento dell'avvio del servizio.
            2.  Se il nostro ciclo controlla IsCancellationRequested soltanto all'inizio di ogni iterazione, 
                cosa succede se la richiesta di arresto arriva mentre stiamo elaborando un libro?
            3.  Se la richiesta di arresto arriva mentre stiamo salvando un libro nel database, cosa succede? 
                Potremmo lasciare il database in uno stato incoerente.
                
                Se il nostro Excel contiene 100 libri è meglio:

                A. Salvare tutti i 100 libri con un unico SaveChangesAsync() alla fine dell'elaborazione.
                B. Salvare ogni libro singolarmente, man mano che viene elaborato.
         */

        public Task StartAsync(CancellationToken cancellationToken)
        {   
            _cts = new CancellationTokenSource();
            _executingTask = ExecuteAsync(_cts.Token);
            return Task.CompletedTask;
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _cts.Cancel();
            await _executingTask.WaitAsync(cancellationToken);
        }

        protected async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                // Controllo Excel

                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

    }
}
