namespace ControleFinanceiro.Infra.Data.Repositories.Queries
{
    public static class CategoryRepositoryDicQueries
    {
        public const string GetById = @"
        SELECT
            c.""Id"",
            c.""Name"",
            c.""IsActive""
        FROM ""Category"" c
        WHERE c.""Id"" = @Id";

        public const string GetAll = @"
        SELECT
            c.""Id"",
            c.""Name"",
            c.""IsActive""
        FROM ""Category"" c";

        public const string GetByQuery = @"
        SELECT
            c.""Id"",
            c.""Name"",
            c.""IsActive""
        FROM ""Category"" c
        WHERE
            (@Id IS NULL OR c.""Id"" = @Id)
        AND (@Name IS NULL OR c.""Name"" = @Name)
        AND (@IsActive IS NULL OR c.""IsActive"" = @IsActive)";

        public const string Create = @"
        INSERT INTO ""Category"" (""Name"", ""IsActive"")
        VALUES (@Name, @IsActive)
        RETURNING ""Id"";";

        public const string Update = @"
        UPDATE ""Category""
        SET ""Name"" = @Name,
            ""IsActive"" = @IsActive
        WHERE ""Id"" = @Id;";

        public const string Delete = @"
        DELETE FROM ""Category"" WHERE ""Id"" = @Id;";
    }
}