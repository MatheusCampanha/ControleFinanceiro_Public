namespace ControleFinanceiro.Infra.Data.Repositories.Queries
{
    public static class CardRepositoryDicQueries
    {
        public const string GetById = @"
        SELECT
             c.""Id"",
             c.""Name"",
             c.""DueDate"",
             c.""BestPurchaseDay"",
             c.""IsActive""
        FROM ""Card"" c
        WHERE c.""Id"" = @Id";

        public const string GetAll = @"
        SELECT
             c.""Id"",
             c.""Name"",
             c.""DueDate"",
             c.""BestPurchaseDay"",
             c.""IsActive""
        FROM ""Card"" c";

        public const string GetByQuery = @"
        SELECT
             c.""Id"",
             c.""Name"",
             c.""DueDate"",
             c.""BestPurchaseDay"",
             c.""IsActive""
        FROM ""Card"" c
        WHERE
            (@Id IS NULL OR c.""Id"" = @Id)
        AND (@Name IS NULL OR c.""Name"" = @Name)
        AND (@IsActive IS NULL OR c.""IsActive"" = @IsActive)";

        public const string Create = @"
        INSERT INTO ""Card""
            (""Name"", ""DueDate"", ""BestPurchaseDay"", ""IsActive"")
        VALUES
            (@Name, @DueDate, @BestPurchaseDay, @IsActive)
        RETURNING ""Id"";";

        public const string Update = @"
        UPDATE ""Card""
        SET ""Name"" = @Name,
            ""DueDate"" = @DueDate,
            ""BestPurchaseDay"" = @BestPurchaseDay,
            ""IsActive"" = @IsActive
        WHERE ""Id"" = @Id;";

        public const string Delete = @"
        DELETE FROM ""Card"" WHERE ""Id"" = @Id;";
    }
}