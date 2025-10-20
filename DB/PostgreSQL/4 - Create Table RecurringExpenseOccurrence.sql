DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'RecurringExpenseOccurrence') THEN

        CREATE TABLE RecurringExpenseOccurrence (
		    Id SERIAL PRIMARY KEY,
		    RecurringExpenseId INT NOT NULL REFERENCES RecurringExpense(Id),
		    Month INT NOT NULL,
		    Year INT NOT NULL,
		    Value DECIMAL(10, 2) NOT NULL,
		    IsPaid BOOLEAN NOT NULL DEFAULT FALSE,
		    UNIQUE(RecurringExpenseId, Month, Year)
		);

    END IF;
END $$;
