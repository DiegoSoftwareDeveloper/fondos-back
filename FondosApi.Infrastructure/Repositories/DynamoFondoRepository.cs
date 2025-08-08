using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using FondosApi.Core.Domain;
using FondosApi.Core.Interfaces;

namespace FondosApi.Infrastructure.Repositories
{
    public class DynamoFondoRepository : IFondoRepository
    {
        private readonly IAmazonDynamoDB _dynamoClient;
        private const string TableName = "Fondos";

        public DynamoFondoRepository(IAmazonDynamoDB dynamoClient)
        {
            _dynamoClient = dynamoClient;
        }

        public async Task<Fondo> ObtenerPorIdAsync(int fondoId)
        {
            var request = new GetItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    { "Id", new AttributeValue { N = fondoId.ToString() } }
                }
            };

            var response = await _dynamoClient.GetItemAsync(request);
            return new Fondo
            {
                Id = int.Parse(response.Item["Id"].N),
                Nombre = response.Item["Nombre"].S,
                MontoMinimo = decimal.Parse(response.Item["MontoMinimo"].N),
                Categoria = response.Item["Categoria"].S
            };
        }

        public async Task<decimal> ObtenerSaldoAsync()
        {
            // Asume que el saldo se almacena en una tabla "Saldos" con clave "UsuarioId"
            var request = new GetItemRequest
            {
                TableName = "Saldos",
                Key = new Dictionary<string, AttributeValue>
                {
                    { "UsuarioId", new AttributeValue { S = "1" } } // Ejemplo para un usuario fijo
                }
            };

            var response = await _dynamoClient.GetItemAsync(request);
            return decimal.Parse(response.Item["Saldo"].N);
        }

        public async Task RegistrarTransaccionAsync(int fondoId, string tipoTransaccion)
        {
            var request = new PutItemRequest
            {
                TableName = "Transacciones",
                Item = new Dictionary<string, AttributeValue>
                {
                    { "Id", new AttributeValue { S = Guid.NewGuid().ToString() } },
                    { "FondoId", new AttributeValue { N = fondoId.ToString() } },
                    { "Tipo", new AttributeValue { S = tipoTransaccion } },
                    { "Fecha", new AttributeValue { S = DateTime.UtcNow.ToString("o") } }
                }
            };

            await _dynamoClient.PutItemAsync(request);
        }

        public async Task<(IEnumerable<Transaccion>, string?)> ObtenerHistorialTransaccionesAsync(
            int limit = 50,
            string? lastEvaluatedKey = null,
            DateTime? startDate = null,
            DateTime? endDate = null
        )
        {
            var request = new ScanRequest
            {
                TableName = "Transacciones",
                Limit = limit,
                ExclusiveStartKey = !string.IsNullOrEmpty(lastEvaluatedKey) ?
                        new Dictionary<string, AttributeValue>
                        {
                            { "Id", new AttributeValue(lastEvaluatedKey) }
                        }
                        : null
            };

            // Filtrado por rango de fechas (opcional)
            if (startDate.HasValue && endDate.HasValue)
            {
                request.FilterExpression = "Fecha BETWEEN :start AND :end";
                request.ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                    {
                        { ":start", new AttributeValue { S = startDate.Value.ToString("o") } },
                        { ":end", new AttributeValue { S = endDate.Value.ToString("o") } }
                    };
            }

            var response = await _dynamoClient.ScanAsync(request);

            var transacciones = response.Items.Select(item => new Transaccion
            {
                Id = item["Id"].S,
                Fecha = DateTime.Parse(item["Fecha"].S),
                FondoId = int.Parse(item["FondoId"].N),
                Tipo = item["Tipo"].S
            }).ToList();

            // Devuelve los resultados + el último key para paginación
            return (transacciones, response.LastEvaluatedKey?["Id"].S);
        }

        public async Task<string> ObtenerNombreFondoAsync(int fondoId)
        {
            var response = await _dynamoClient.GetItemAsync(new GetItemRequest
            {
                TableName = "Fondos",
                Key = new Dictionary<string, AttributeValue>
                    {
                        { "Id", new AttributeValue { N = fondoId.ToString() } }
                    }
            });
            return response.Item["Nombre"].S;
        }

        public async Task<decimal> ObtenerMontoMinimoAsync(int fondoId)
        {
            var response = await _dynamoClient.GetItemAsync(new GetItemRequest
            {
                TableName = "Fondos",
                Key = new Dictionary<string, AttributeValue>
                    {
                        { "Id", new AttributeValue { N = fondoId.ToString() } }
                    }
            });
            return decimal.Parse(response.Item["MontoMinimo"].N);
        }

        public async Task<Dictionary<int, (string nombre, decimal monto)>> ObtenerDatosFondosBatchAsync(IEnumerable<int> fondosIds)
        {
            var batchRequest = new BatchGetItemRequest
            {
                RequestItems = new Dictionary<string, KeysAndAttributes>
                {
                    ["Fondos"] = new KeysAndAttributes
                    {
                        Keys = fondosIds.Select(id => new Dictionary<string, AttributeValue>
                {
                    { "Id", new AttributeValue { N = id.ToString() } }
                }).ToList()
                    }
                }
            };

            var response = await _dynamoClient.BatchGetItemAsync(batchRequest);

            return response.Responses["Fondos"].ToDictionary(
                item => int.Parse(item["Id"].N),
                item => (item["Nombre"].S, decimal.Parse(item["MontoMinimo"].N))
            );
        }
    }
}