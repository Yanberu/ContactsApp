using ContactsApp.DTOs;
using ContactsApp.Models;
using Dapper;
using Microsoft.Data.Sqlite;
using System.Data;

namespace ContactsApp.Repositories
{
    public class DapperContactRepository : IContactRepository
    {
        private readonly string _connectionString;
        public DapperContactRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection => new SqliteConnection(_connectionString);

        public async Task<PagedResult<Contact>> GetPagedAsync(int page, int pageSize, string? search = null)
        {
            using var db = Connection;
            int offset = (page - 1) * pageSize;

            string whereClause = "";
            if (!string.IsNullOrWhiteSpace(search))
                whereClause = "WHERE Name LIKE @search OR MobilePhone LIKE @search";

            var countSql = $"SELECT COUNT(*) FROM Contacts {whereClause}";
            var totalCount = await db.ExecuteScalarAsync<int>(countSql, new { search = $"%{search}%" });

            var dataSql = $@"
                SELECT Id, Name, MobilePhone, JobTitle, BirthDate 
                FROM Contacts 
                {whereClause}
                ORDER BY Name 
                LIMIT @pageSize OFFSET @offset";

            var items = await db.QueryAsync<Contact>(dataSql, new { search = $"%{search}%", pageSize, offset });

            return new PagedResult<Contact>
            {
                Items = items.AsList(),
                TotalCount = totalCount,
                PageIndex = page,
                PageSize = pageSize
            };
        }

        public async Task<Contact?> GetByIdAsync(int id)
        {
            using var db = Connection;
            return await db.QueryFirstOrDefaultAsync<Contact>(
                "SELECT Id, Name, MobilePhone, JobTitle, BirthDate FROM Contacts WHERE Id = @Id",
                new { Id = id });
        }

        public async Task<int> CreateAsync(Contact contact)
        {
            using var db = Connection;
            var sql = @"
                INSERT INTO Contacts (Name, MobilePhone, JobTitle, BirthDate) 
                VALUES (@Name, @MobilePhone, @JobTitle, @BirthDate);
                SELECT last_insert_rowid();";
            return await db.ExecuteScalarAsync<int>(sql, contact);
        }

        public async Task<bool> UpdateAsync(Contact contact)
        {
            using var db = Connection;
            var sql = @"
                UPDATE Contacts 
                SET Name = @Name, MobilePhone = @MobilePhone, JobTitle = @JobTitle, BirthDate = @BirthDate
                WHERE Id = @Id";
            var rows = await db.ExecuteAsync(sql, contact);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var db = Connection;
            var rows = await db.ExecuteAsync("DELETE FROM Contacts WHERE Id = @Id", new { Id = id });
            return rows > 0;
        }
    }
}