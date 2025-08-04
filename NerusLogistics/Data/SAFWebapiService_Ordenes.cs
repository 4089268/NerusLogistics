using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using NerusLogistics.Models;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Reflection;

namespace NerusLogistics.Data
{
    public partial class SAFWebapiService
    {    

        public async Task<Object?> OrdenesResumenMensual(int anio, int mes)
        {
            await Task.Delay(100);
            throw new NotImplementedException("No Impementeado");
        }
    }

}