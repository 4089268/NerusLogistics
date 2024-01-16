using System;
using System.Collections.Generic;

namespace NerusLogistics.Models
{

    public class ViajeResumenMensual
    {
        public DateTimeOffset Periodo { get; set; }

        public long TotalViajes { get; set; }

        public long Abiertos { get; set; }

        public long Cerrados { get; set; }

        public long Cancelados { get; set; }

        public decimal Facturados { get; set; }

        public double ImporteTotal { get; set; }

        public Dictionary<string, long> Fases { get; set; }

        public Dictionary<string, long> Usuarios { get; set; }

        public Dictionary<string, long> Clientes { get; set; }

        public IEnumerable<ViajeResumen> Ultimos { get; set; }
    }
    
}