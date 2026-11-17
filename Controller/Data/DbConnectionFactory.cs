using System;
using System.Configuration;
using Model.Data;

namespace Controller.Data
{
    public static class DbConnectionFactory
    {
        public static LifeBalanceDbContext CreateContext()
        {
            var conn = ConfigurationManager.ConnectionStrings["LifeBalanceConnection"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(conn))
                throw new InvalidOperationException("La chaîne 'LifeBalanceConnection' est introuvable dans App.config.");

            return new LifeBalanceDbContext(conn);
        }
    }
}