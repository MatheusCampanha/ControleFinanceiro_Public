DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'RecurringExpense') THEN

        CREATE TABLE RecurringExpense (
		    Id SERIAL PRIMARY KEY,
		    Description TEXT COLLATE "pt-BR-x-icu" NOT NULL,
		    Value DECIMAL(10, 2) NOT NULL,
		    DateStart DATE NOT NULL,
		    DateEnd DATE NULL,
		    CategoryId INT NULL REFERENCES Category(Id),
		    CardId INT NULL REFERENCES Card(Id),
		    IsActive BOOLEAN NOT NULL DEFAULT TRUE
		);

    END IF;
END $$;