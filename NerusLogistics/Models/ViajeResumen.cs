using System;

namespace NerusLogistics.Models
{
    public class ViajeResumen
    {

        public int IdViaje { get; set; }
        public string? Remision { get; set; }
        public string? NumPedido { get; set; }
        public string? NumCarga { get; set; }
        public DateTime FechaActualizacion { get; set; }
        public DateTime FechaCargaProg { get; set; }
        public string? Status { get; set; }
        public string? Tractor { get; set; }
        public string? IdOperador { get; set; }
        public string? Operador { get; set; }
        public string? IdRuta { get; set; }
        public string? IdCliente { get; set; }
        public string? Cliente { get; set; }
        public int Fase { get; set; }
        public int Bloqueado { get; set; }
        public int Facturado { get; set; }
        public decimal Importe { get; set; }
        public string? Usuario { get; set; }
        public string? Agencia { get; set; }
    }
}