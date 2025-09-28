using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using HMS_RoomBooking_System.Models;
using MongoDB.Driver;

namespace HMS_RoomBooking_System.AppDBContext
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext()
        {
            var connectionString = ConfigurationManager.AppSettings["MongoDbConnection"];
            var databaseName = ConfigurationManager.AppSettings["MongoDbDatabase"];

            var client = new MongoClient(connectionString); // Replace with your MongoDB connection string
            _database = client.GetDatabase(databaseName); // Replace with your database name
        }
        public IMongoCollection<Employee> Employee => _database.GetCollection<Employee>("Employee");
    }
}