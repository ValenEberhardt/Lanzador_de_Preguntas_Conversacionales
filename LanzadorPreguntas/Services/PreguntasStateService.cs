using System;

namespace LanzadorPreguntas.Services;

public class PreguntasStateService
{
    public string UltimaPregunta { get; set; } = string.Empty;
    public DateTime UltimaActualizacion { get; set; } = DateTime.MinValue;
    

}
