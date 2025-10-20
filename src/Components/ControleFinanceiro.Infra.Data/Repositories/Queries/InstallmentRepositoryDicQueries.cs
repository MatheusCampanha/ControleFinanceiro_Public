namespace ControleFinanceiro.Infra.Data.Repositories.Queries
{
    public static class InstallmentRepositoryDicQueries
    {
        public const string GetById = @"
        SELECT
             i.""Id"",
             e.""Description"",
             i.""Amount"",
             i.""BillMonthYear"",
             i.""DueDate"",
             e.""CardId""
        FROM ""Installment"" i
        INNER JOIN ""Expense"" e
            ON i.""ExpenseId"" = e.""Id""
        WHERE i.""Id"" = @Id";

        public const string GetAll = @"
        SELECT
             i.""Id"",
             i.""ExpenseId"",
             i.""InstallmentNumber"",
             i.""Amount"",
             i.""BillMonthYear"",
             i.""DueDate"",
             i.""IsPaid"",
             i.""IsChecked""
        FROM ""Installment"" i";

        public const string GetByQuery = @"
        SELECT
            i.""Id"",
            i.""ExpenseId"",
            e.""Description"" AS ""ExpenseDescription"",
            i.""InstallmentNumber"",
            i.""Amount"",
            i.""BillMonthYear"",
            i.""IsPaid"",
            i.""IsChecked""
        FROM ""Installment"" i
        INNER JOIN ""Expense"" e
            ON i.""ExpenseId"" = e.""Id""
        WHERE
          (@Id IS NULL OR i.""Id"" = @Id)
          AND (@ExpenseId IS NULL OR i.""ExpenseId"" = @ExpenseId)
          AND (@InstallmentNumber IS NULL OR i.""InstallmentNumber"" = @InstallmentNumber)
          AND (@Amount IS NULL OR i.""Amount"" = @Amount)
          AND (@BillMonthYear IS NULL OR i.""BillMonthYear"" = @BillMonthYear)
          AND (@IsPaid IS NULL OR i.""IsPaid"" = @IsPaid)";

        public const string GetForList = @"
        SELECT
            i.""Id"",
            e.""Id"" AS ""ExpenseId"",
            e.""Description"",
            i.""Amount"" AS ""InstallmentValue"",
            i.""InstallmentNumber"",
            e.""InstallmentQty"",
            e.""TotalAmount"",
            e.""PurchaseDate"",
            cat.""Name"" AS ""CategoryName"",
            c.""Name"" AS ""CardName"",
            e.""IsRecurring"",
            e.""EndDate"",
            i.""IsPaid"",
            i.""IsChecked""
        FROM ""Installment"" i
        INNER JOIN ""Expense"" e
            ON i.""ExpenseId"" = e.""Id""
        INNER JOIN ""Category"" cat
            ON e.""CategoryId"" = cat.""Id""
        INNER JOIN ""Card"" c
            ON e.""CardId"" = c.""Id""
        WHERE
          (@CardId IS NULL OR c.""Id"" = @CardId)
          AND (@TargetMonthYear IS NULL OR i.""BillMonthYear"" = @TargetMonthYear)";

        public const string GetByTargetMonthYear = @"
        SELECT
             e.""CardId"" AS ""Identifier"",
             c.""Name"" AS ""Description"",
             SUM(i.""Amount"") AS ""Value"",
             i.""BillMonthYear"" AS ""TargetMonthYear"",
             -- build DueDate using card due day and bill month/year, adjusting for month length
             MAKE_DATE(
                 CAST(SPLIT_PART(i.""BillMonthYear"", '/', 2) AS INTEGER), -- year
                 CAST(SPLIT_PART(i.""BillMonthYear"", '/', 1) AS INTEGER), -- month
                 LEAST(
                     c.""DueDate"",
                     CAST(EXTRACT(DAY FROM (MAKE_DATE(
                         CAST(SPLIT_PART(i.""BillMonthYear"", '/', 2) AS INTEGER),
                         CAST(SPLIT_PART(i.""BillMonthYear"", '/', 1) AS INTEGER),
                         1
                     ) + INTERVAL '1 month' - INTERVAL '1 day')) AS INTEGER)
                 )
             ) AS ""DueDate"",
             i.""IsPaid"",
             true AS ""IsCardRelated""
        FROM ""Installment"" i
        INNER JOIN ""Expense"" e
            ON i.""ExpenseId"" = e.""Id""
        INNER JOIN ""Card"" c
            ON e.""CardId"" = c.""Id""
        WHERE i.""BillMonthYear"" = @TargetMonthYear
        GROUP BY e.""CardId"", c.""Name"", i.""BillMonthYear"", c.""DueDate"", i.""IsPaid""

        UNION ALL

        SELECT
             i.""Id"" AS ""Identifier"",
             CASE
                    WHEN e.""InstallmentQty"" IS NOT NULL
                        THEN e.""Description"" || ' ' || i.""InstallmentNumber"" || '/' || e.""InstallmentQty""
                    ELSE e.""Description""
             END AS ""Description"",
             i.""Amount"" AS ""Value"",
             i.""BillMonthYear"" AS ""TargetMonthYear"",
             i.""DueDate"",
             i.""IsPaid"",
             false AS ""IsCardRelated""
        FROM ""Installment"" i
        INNER JOIN ""Expense"" e
            ON i.""ExpenseId"" = e.""Id""
        WHERE i.""BillMonthYear"" = @TargetMonthYear
        AND e.""CardId"" IS NULL";

        public const string GetGroupedByCategory = @"
        SELECT
             c.""Name"" AS ""Category"",
             SUM(i.""Amount"") AS ""Value""
        FROM ""Installment"" i
        INNER JOIN ""Expense"" e
            ON i.""ExpenseId"" = e.""Id""
        INNER JOIN ""Category"" c
            ON e.""CategoryId"" = c.""Id""
        WHERE i.""BillMonthYear"" BETWEEN @StartDate AND @EndDate
        AND (@CardId IS NULL OR e.""CardId"" = @CardId)
        GROUP BY c.""Name""
        ORDER BY ""Value"" DESC";

        public const string Create = @"
        INSERT INTO ""Installment""
            (""ExpenseId"",
            ""InstallmentNumber"",
            ""Amount"",
            ""BillMonthYear"",
            ""DueDate"",
            ""IsPaid"")
        VALUES
            (@ExpenseId,
            @InstallmentNumber,
            @Amount,
            @BillMonthYear,
            @DueDate,
            @IsPaid)
        RETURNING ""Id"";";

        public const string Update = @"
        UPDATE ""Installment""
        SET ""Amount"" = @Amount,
            ""BillMonthYear"" = @BillMonthYear,
            ""DueDate"" = @DueDate
        WHERE ""Id"" = @Id;";

        public const string DeleteUnpaidByExpenseId = @"
        DELETE FROM ""Installment""
        WHERE ""ExpenseId"" = @ExpenseId
        AND ""IsPaid"" = false";

        public const string Delete = @"
        DELETE FROM ""Installment""
        WHERE ""Id"" = @InstallmentId";

        public const string TogglePayment = @"
        UPDATE ""Installment""
        SET ""IsPaid"" = CASE WHEN ""IsPaid"" = true THEN false ELSE true END
        WHERE
            ""BillMonthYear"" = @TargetMonthYear
        AND
            (
              (@IsCardRelated = true AND ""ExpenseId"" IN (
                  SELECT ""Id"" FROM ""Expense"" WHERE ""CardId"" = @Identifier
              ))
              OR
              (@IsCardRelated = false AND ""Id"" = @Identifier)
            );";

        public const string DeleteAfterMonth = @"
        DELETE FROM ""Installment""
        WHERE ""ExpenseId"" = @ExpenseId
          AND ""BillMonthYear"" > @BillMonthYear
          AND ""IsPaid"" = false";

        public const string GetByCardAndMonth = @"
        SELECT i.""Id"", i.""ExpenseId"", i.""InstallmentNumber"", i.""Amount"", i.""BillMonthYear"", i.""IsPaid""
        FROM ""Installment"" i
        INNER JOIN ""Expense"" e ON i.""ExpenseId"" = e.""Id""
        WHERE e.""CardId"" = @CardId AND i.""BillMonthYear"" = @BillMonthYear";

        public const string GetByExpenseAndMonth = @"
        SELECT i.""Id"", i.""ExpenseId"", i.""InstallmentNumber"", i.""Amount"", i.""BillMonthYear"", i.""IsPaid""
        FROM ""Installment"" i
        WHERE i.""ExpenseId"" = @ExpenseId AND i.""BillMonthYear"" = @BillMonthYear";

        public const string ToggleIsChecked = @"
        UPDATE ""Installment""
        SET ""IsChecked"" = CASE WHEN ""IsChecked"" = true THEN false ELSE true END
        WHERE ""Id"" = ANY(@InstallmentIds);";
    }
}