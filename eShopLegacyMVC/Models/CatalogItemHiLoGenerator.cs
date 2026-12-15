using System;
using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace eShopLegacyMVC.Models
{
    public class CatalogItemHiLoGenerator
    {
        private const int HiLoIncrement = 10;
        private int sequenceId = -1;
        private int remainningLoIds = 0;
        private object sequenceLock = new object();

        public int GetNextSequenceValue(CatalogDBContext db)
        {
            lock (sequenceLock)
            {
                if (remainningLoIds == 0)
                {
                    sequenceId = (int)NextSequenceValue(db, "catalog_hilo");
                    remainningLoIds = HiLoIncrement - 1;
                    return sequenceId;
                }
                else
                {
                    remainningLoIds--;
                    return ++sequenceId;
                }
            }
        }

        // NEXT VALUE FOR cannot be wrapped in a subquery, so it is run directly through ADO.NET.
        internal static long NextSequenceValue(DbContext db, string sequenceName)
        {
            var connection = db.Database.GetDbConnection();
            var wasClosed = connection.State != ConnectionState.Open;
            if (wasClosed)
            {
                connection.Open();
            }

            try
            {
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = $"SELECT NEXT VALUE FOR {sequenceName};";
                    command.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();
                    return Convert.ToInt64(command.ExecuteScalar());
                }
            }
            finally
            {
                if (wasClosed)
                {
                    connection.Close();
                }
            }
        }
    }
}
