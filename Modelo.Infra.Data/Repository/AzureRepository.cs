using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Table;
using Modelo.Infra.Data.Interface;
using System;

namespace Modelo.Infra.Data.Repository
{
    public class AzureRepository : IAzureRepository
    {
        private const string NomeVariavelConexao = "AZURE_STORAGE_CONNECTION_STRING";
              
        private static string ObterConnectionString()
        {
            var connectionString = Environment.GetEnvironmentVariable(NomeVariavelConexao);

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"Defina a variável de ambiente {NomeVariavelConexao} com a connection string do Azure Storage.");
            }

            return connectionString;
        }

        public CloudTable ObterTabela(string nomeTabela)
        {
            CloudStorageAccount storageAccount;
            storageAccount = CloudStorageAccount.Parse(ObterConnectionString());

            CloudTableClient tableClient =  storageAccount.CreateCloudTableClient();
            CloudTable table = tableClient.GetTableReference(nomeTabela);
            table.CreateIfNotExistsAsync().Wait();

            return table;
        }

        

    }
}
