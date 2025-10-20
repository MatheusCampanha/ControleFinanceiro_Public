namespace ControleFinanceiro.Infra.Data.Repositories.Queries
{
    public static class DatabaseRepositoryDicQueries
    {
        public const string CreateTable = @"
        CREATE TABLE IF NOT EXISTS Card (
            Id SERIAL PRIMARY KEY,
            Name TEXT NOT NULL,
            DueDate INTEGER NOT NULL,
            BestPurchaseDay INTEGER NOT NULL,
            IsActive BOOLEAN NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Category (
            Id SERIAL PRIMARY KEY,
            Name TEXT NOT NULL,
            IsActive BOOLEAN NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Expense (
            Id SERIAL PRIMARY KEY,
            Description TEXT NOT NULL,
            PurchaseDate TIMESTAMP NOT NULL,
            EndDate TIMESTAMP,
            TotalAmount NUMERIC(18,2) NOT NULL,
            InstallmentQty INTEGER,
            IsRecurring BOOLEAN NOT NULL,
            CategoryId INTEGER NOT NULL REFERENCES Category(Id),
            CardId INTEGER REFERENCES Card(Id),
            IsActive BOOLEAN NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Installment (
            Id SERIAL PRIMARY KEY,
            ExpenseId INTEGER NOT NULL REFERENCES Expense(Id),
            InstallmentNumber INTEGER NOT NULL,
            Amount NUMERIC(18,2) NOT NULL,
            BillMonthYear VARCHAR(7) NOT NULL,
            IsPaid BOOLEAN NOT NULL
        );
    ";

        public const string DeleteLocalData = @"
        TRUNCATE TABLE ""Installment"" RESTART IDENTITY CASCADE;
        TRUNCATE TABLE ""Expense"" RESTART IDENTITY CASCADE;
        TRUNCATE TABLE ""Category"" RESTART IDENTITY CASCADE;
        TRUNCATE TABLE ""Card"" RESTART IDENTITY CASCADE;
    ";
    }
}