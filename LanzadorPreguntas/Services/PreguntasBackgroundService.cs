using System;

namespace LanzadorPreguntas.Services;

public class PreguntasBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PreguntasBackgroundService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromMinutes(10); // Intervalo de 30 minutos

    public PreguntasBackgroundService(IServiceProvider serviceProvider, ILogger<PreguntasBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var iaApiService = scope.ServiceProvider.GetRequiredService<IaApiService>();

                    // Aquí puedes definir el tema o obtenerlo de alguna fuente
                    string tema = "tecnología"; // Ejemplo de tema

                    var pregunta = await iaApiService.GenerarPregunta(tema);
                    _logger.LogInformation($"Pregunta generada: {pregunta}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al generar la pregunta.");
            }

            await Task.Delay(_interval, stoppingToken);
        }
    }


}
