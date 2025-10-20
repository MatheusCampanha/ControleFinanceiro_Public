DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'SingleExpense') THEN

        CREATE TABLE SingleExpense (
		    Id SERIAL PRIMARY KEY,
		    CategoryId INT NULL REFERENCES Category(Id),
		    CardId INT NULL REFERENCES Card(Id),
		    Description TEXT COLLATE "pt-BR-x-icu" NOT NULL,
		    Value DECIMAL(10, 2) NOT NULL,
		    Date DATE NOT NULL
		);

    END IF;
END $$;