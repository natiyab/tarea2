using System;

namespace tarea2.Models
{
    public class RecordatorioViewModel
    {
        public long Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaRecordatorio { get; set; }
        public bool Completado { get; set; }
        public string? Estado { get; set; }
        public string? Situacion { get; set; }
    }
}