using ArtMart.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ArtMart.Infrastructure.StoredProcedures
{
    public class StoredProcedureExecutor
    {
        private readonly ArtMartDbContext _context;
        private readonly ILogger<StoredProcedureExecutor>? _logger;

        public StoredProcedureExecutor(ArtMartDbContext context, ILogger<StoredProcedureExecutor>? logger = null)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<T>> ExecuteQueryAsync<T>(string procedureName, params object[] parameters) where T : class
        {
            try
            {
                var sql = BuildSql(procedureName, parameters);
                var results = await _context.Set<T>().FromSqlRaw(sql, parameters).AsNoTracking().ToListAsync();
                return results.AsEnumerable();
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("required column") && ex.Message.Contains("was not present"))
            {
                _logger?.LogError("Missing column in stored procedure {ProcedureName}: {Error}", procedureName, ex.Message);
                throw new InvalidOperationException($"Stored procedure '{procedureName}' is missing required columns for entity {typeof(T).Name}. Please update the procedure to include all entity properties.", ex);
            }
        }

        public async Task<T?> ExecuteQuerySingleAsync<T>(string procedureName, params object[] parameters) where T : class
        {
            try
            {
                var sql = BuildSql(procedureName, parameters);
                var results = await _context.Set<T>().FromSqlRaw(sql, parameters).AsNoTracking().ToListAsync();
                return results.FirstOrDefault();
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("required column") && ex.Message.Contains("was not present"))
            {
                _logger?.LogError("Missing column in stored procedure {ProcedureName}: {Error}", procedureName, ex.Message);
                throw new InvalidOperationException($"Stored procedure '{procedureName}' is missing required columns for entity {typeof(T).Name}. Please update the procedure to include all entity properties.", ex);
            }
        }

        private static string BuildSql(string procedureName, object[] parameters)
        {
            var sql = $"EXEC {procedureName}";
            if (parameters.Length > 0)
            {
                var paramPlaceholders = string.Join(", ", parameters.Select((_, i) => $"{{{i}}}"));
                sql += $" {paramPlaceholders}";
            }
            return sql;
        }

        public async Task ExecuteNonQueryAsync(string procedureName, params object[] parameters)
        {
            var sql = $"EXEC {procedureName}";
            if (parameters.Length > 0)
            {
                var paramPlaceholders = string.Join(", ", parameters.Select((_, i) => $"{{{i}}}"));
                sql += $" {paramPlaceholders}";
            }
            
            await _context.Database.ExecuteSqlRawAsync(sql, parameters);
        }
    }
}