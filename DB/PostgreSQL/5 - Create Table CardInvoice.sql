DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'CardInvoice') THEN

        CREATE TABLE CardInvoice (
		    Id SERIAL PRIMARY KEY,
		    CardId INT NOT NULL REFERENCES Card(Id),
		    Month INT NOT NULL,
		    Year INT NOT NULL,
		    TotalValue DECIMAL(10, 2) NOT NULL,
		    IsPaid BOOLEAN NOT NULL DEFAULT FALSE,
		    UNIQUE(CardId, Month, Year)
		);

    END IF;
END $$;
