using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using NerusLogistics.Models;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace NerusLogistics.Data
{
    public partial class SAFWebapiService(IHttpClientFactory httpClientFactory)
    {    
        public async Task<IEnumerable<ViajeResumen>?> UltimosViajes()
        {
            using HttpClient httpClient = httpClientFactory.CreateClient("saf");
            var httpResponse = await httpClient.GetAsync("viajes?chunk=10");
            if(!httpResponse.IsSuccessStatusCode){
                // TODO: Write log
                Console.WriteLine("not success");
                return null;
            }

            var bodyStringContent = await httpResponse.Content.ReadAsStringAsync();
            var response = JsonConvert.DeserializeObject<IEnumerable<ViajeResumen>>(bodyStringContent);
            return response;
        }

        public async Task<ViajeResumenMensual?> ResumenMensual(int anio, int mes)
        {
            using HttpClient httpClient = httpClientFactory.CreateClient("saf");
            var httpResponse = await httpClient.GetAsync( $"viajes/resume?anio={anio}&mes={mes}");
            if(!httpResponse.IsSuccessStatusCode){
                // TODO: Write log
                Console.WriteLine("not success");
                return null;
            }

            var bodyStringContent = await httpResponse.Content.ReadAsStringAsync();
            var response = JsonConvert.DeserializeObject<ViajeResumenMensual>(bodyStringContent);
            return response;
        }
    }

}