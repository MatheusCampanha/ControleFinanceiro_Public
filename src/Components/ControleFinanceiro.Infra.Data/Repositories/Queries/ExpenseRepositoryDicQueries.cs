namespace ControleFinanceiro.Infra.Data.Repositories.Queries
{
    public static class ExpenseRepositoryDicQueries
    {
        public const string GetById = @"
        SELECT
            e.""Id"",
            e.""Description"",
            e.""PurchaseDate"",
            e.""EndDate"",
            e.""TotalAmount"",
            e.""InstallmentQty"",
            e.""IsRecurring"",
            e.""CategoryId"",
            cat.""Name"" AS CategoryName,
            e.""CardId"",
            c.""Name"" AS CardName,
            e.""DueDate"",
            e.""IsActive""
        FROM ""Expense"" e
        INNER JOIN ""Category"" cat
            ON e.""CategoryId"" = cat.""Id""
        LEFT JOIN ""Card"" c
            ON e.""CardId"" = c.""Id""
        WHERE e.""Id"" = @Id";

        public const string GetAll = @"
        SELECT
            e.""Id"",
            e.""Description"",
            e.""PurchaseDate"",
            e.""EndDate"",
            e.""TotalAmount"",
            e.""InstallmentQty"",
            e.""IsRecurring"",
            e.""CategoryId"",
            cat.""Name"" AS CategoryName,
            e.""CardId"",
            c.""Name"" AS CardName,
            e.""IsActive""
        FROM ""Expense"" e
        INNER JOIN ""Category"" cat
            ON e.""CategoryId"" = cat.""Id""
        LEFT JOIN ""Card"" c
            ON e.""CardId"" = c.""Id""";

        public const string GetByQuery = @"
        SELECT
            e.""Id"",
            e.""Description"",
            e.""PurchaseDate"",
            e.""EndDate"",
            e.""TotalAmount"",
            e.""InstallmentQty"",
            e.""IsRecurring"",
            e.""CategoryId"",
            cat.""Name"" AS CategoryName,
            e.""CardId"",
            c.""Name"" AS CardName,
            e.""DueDate"",
            e.""IsActive""
        FROM ""Expense"" e
        INNER JOIN ""Category"" cat
            ON e.""CategoryId"" = cat.""Id""
        LEFT JOIN ""Card"" c
            ON e.""CardId"" = c.""Id""
        WHERE
          (@Id IS NULL OR e.""Id"" = @Id)
          AND (@Description IS NULL OR e.""Description"" = @Description)
          AND (@PurchaseDate IS NULL OR e.""PurchaseDate"" = @PurchaseDate)
          AND (@EndDate IS NULL OR e.""EndDate"" = @EndDate)
          AND (@TotalAmount IS NULL OR e.""TotalAmount"" = @TotalAmount)
          AND (@InstallmentQty IS NULL OR e.""InstallmentQty"" = @InstallmentQty)
          AND (@IsRecurring IS NULL OR e.""IsRecurring"" = @IsRecurring)
          AND (@CategoryId IS NULL OR e.""CategoryId"" = @CategoryId)
          AND (@CardId IS NULL OR e.""CardId"" = @CardId)
          AND (@DueDate IS NULL OR (e.""CardId"" IS NOT NULL AND e.""CardId"" = @CardId))
          AND (@IsActive IS NULL OR e.""IsActive"" = @IsActive)";

        public const string GetForList = @"
        SELECT
            e.""Id"",
            e.""Description"",
            e.""PurchaseDate"",
            e.""EndDate"",
            e.""TotalAmount"",
            e.""InstallmentQty"",
            e.""IsRecurring"",
            e.""CategoryId"",
            cat.""Name"" AS CategoryName,
            e.""CardId"",
            c.""Name"" AS CardName,
            e.""DueDate"",
            e.""IsActive""
        FROM ""Expense"" e
        INNER JOIN ""Category"" cat
            ON e.""CategoryId"" = cat.""Id""
        LEFT JOIN ""Card"" c
            ON e.""CardId"" = c.""Id""
        WHERE e.""IsRecurring"" = true
          AND e.""PurchaseDate"" <= @TargetMonthYear
          AND (e.""EndDate"" IS NULL OR e.""EndDate"" >= @TargetMonthYear)
          AND (@CardId IS NULL OR c.""Id"" = @CardId)";

        public const string GetRecurringActive = @"
        SELECT
            e.""Id"",
            e.""Description"",
            e.""PurchaseDate"",
            e.""EndDate"",
            e.""TotalAmount"",
            e.""InstallmentQty"",
            e.""IsRecurring"",
            e.""CategoryId"",
            cat.""Name"" AS CategoryName,
            e.""CardId"",
            c.""Name"" AS CardName,
            e.""IsActive""
        FROM ""Expense"" e
        INNER JOIN ""Category"" cat
            ON e.""CategoryId"" = cat.""Id""
        LEFT JOIN ""Card"" c
            ON e.""CardId"" = c.""Id""
        WHERE
          e.""IsActive"" = true
          AND e.""IsRecurring"" = true
          AND e.""PurchaseDate"" <= @EndDate
          AND (e.""EndDate"" IS NULL OR e.""EndDate"" >= @StartDate)";

        public const string Create = @"
        INSERT INTO ""Expense""
            (""Description"",
            ""PurchaseDate"",
            ""EndDate"",
            ""TotalAmount"",
            ""InstallmentQty"",
            ""IsRecurring"",
            ""CategoryId"",
            ""CardId"",
            ""IsActive"")
        VALUES
            (@Description,
            @PurchaseDate,
            @EndDate,
            @TotalAmount,
            @InstallmentQty,
            @IsRecurring,
            @CategoryId,
            @CardId,
            @IsActive)
        RETURNING ""Id"";";

        public const string Update = @"
        UPDATE ""Expense""
        SET ""Description"" = @Description,
            ""PurchaseDate"" = @PurchaseDate,
            ""EndDate"" = @EndDate,
            ""TotalAmount"" = @TotalAmount,
            ""InstallmentQty"" = @InstallmentQty,
            ""IsRecurring"" = @IsRecurring,
            ""CategoryId"" = @CategoryId,
            ""CardId"" = @CardId,
            ""DueDate"" = @DueDate,
            ""IsActive"" = @IsActive
        WHERE ""Id"" = @Id;";

        public const string Delete = @"
        DELETE FROM ""Expense"" WHERE ""Id"" = @Id";
    }
}