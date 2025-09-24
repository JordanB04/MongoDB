using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace MongoConnector.Lib
{
    public class MongoDBConnector
    {
        private readonly string _connectionString;
        private readonly MongoClient _client;

        // constructor stores the connection string and client
        public MongoDBConnector(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            _client = new MongoClient(_connectionString);
        }

        /// <summary>
        /// Pings MongoDB admin database. No params. Returns true on success, false on failure.
        /// </summary>
        public async Task<bool> PingAsync()
        {
            try
            {
                var db = _client.GetDatabase("admin");
                await db.RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1));
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
