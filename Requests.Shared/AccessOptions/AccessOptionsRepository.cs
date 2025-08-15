using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Requests.Shared.AccessOptions
{
    // TODO: убрать IConfiguration, вместо это инжектить коннекшн или какой-то провайдер/фабрику коннекшена
    public class AccessOptionsRepository(IConfiguration configuration) : IAccessOptionsRepository
    {
        public async Task<IEnumerable<AccessOptionDto>> GetAsync(int userId, IEnumerable<int>? programIds = null, bool withCaching = true)
        {
            var sql = $@"
            SELECT *
            FROM
            (
			    SELECT
				    v.Опция_доступа_id {nameof(AccessOptionDto.Id)},
				    v.Наименование_опции {nameof(AccessOptionDto.Name)},
				    v.Значение_опции {nameof(AccessOptionDto.Value)},
				    v.Программа_id {nameof(AccessOptionDto.ProgramId)},
                    v.Пользователь_id {nameof(AccessOptionDto.UserId)}
			    FROM КРОСТ..adm_Опции_доступа_v v
            ) T
			/**where**/
            ";

            var builder = new SqlBuilder();
            var template = builder.AddTemplate(sql);

            builder.Where($"{nameof(AccessOptionDto.UserId)} = @{nameof(userId)}", new { userId });
            if (programIds != null && programIds.Any())
            {
                builder.Where($"{nameof(AccessOptionDto.ProgramId)} IN @{nameof(programIds)}", new { programIds });
            }

            using var connection = new SqlConnection(configuration.GetConnectionString("HelpDesk"));

            await connection.OpenAsync();

            return await connection.QueryAsync<AccessOptionDto>(template.RawSql, template.Parameters);
        }

        public async Task<bool> HasOptionAsync(int userId, string optionName, int programId)
        {
            var sql = $@"
            IF EXISTS
			(
				SELECT 1
				FROM КРОСТ..adm_Опции_доступа_v v
				WHERE v.Пользователь_id = @{nameof(userId)}
					AND	v.Программа_id = @{nameof(programId)}
					AND v.Наименование_опции = @{nameof(optionName)}
					AND	v.Значение_опции = '1'
			) SELECT 1
			ELSE SELECT 0
			";

            using var connection = new SqlConnection(configuration.GetConnectionString("HelpDesk"));
            await connection.OpenAsync();

            return await connection.QuerySingleAsync<bool>(sql, new
            {
                userId,
                programId,
                optionName,
            });
        }
    }
}
