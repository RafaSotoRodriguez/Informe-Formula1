using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formula1
{
    public class F1ApiService
    {
        private readonly HttpClient _http = new HttpClient();

        public async Task<List<Driver>> GetDrivers2025Async()
        {
            string url = "https://api.jolpi.ca/ergast/f1/2024/drivers.json";
            var json = await _http.GetStringAsync(url);

            var data = JObject.Parse(json);
            var driversJson = data["MRData"]["DriverTable"]["Drivers"];

            var drivers = new List<Driver>();

            foreach (var d in driversJson)
            {
                string id = (string)d["driverId"];
                string nombre = $"{d["givenName"]} {d["familyName"]}";
                string numero = (string)d["permanentNumber"] ?? "-";
                string nacionalidad = (string)d["nationality"];

                // Abreviatura estilo FA14, MV1, LH44...
                string abreviatura = $"{d["givenName"].ToString()[0]}{d["familyName"].ToString()[0]}{numero}";

                drivers.Add(new Driver
                {
                    Id = id,
                    Nombre = nombre,
                    Numero = numero,
                    Nacionalidad = nacionalidad,
                    Victorias = 0,   
                    Podios = 0,
                    Abreviatura = abreviatura
                });
            }

            return drivers;
        }
    }
}
