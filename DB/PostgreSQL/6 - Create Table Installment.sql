DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'Installment') THEN

        CREATE TABLE Installment (
		    Id SERIAL PRIMARY KEY,
		    CategoryId INT NOT NULL REFERENCES Category(Id),
		    CardId INT NULL REFERENCES Card(Id),
		    Description TEXT COLLATE "pt-BR-x-icu" NOT NULL,
		    TotalValue DECIMAL(10, 2) NOT NULL,
		    InstallmentCount INT NOT NULL,
		    DatePurchase DATE NOT NULL,
		    DateEnd DATE NOT NULL,
		    IsActive BOOLEAN NOT NULL DEFAULT TRUE
		);

    END IF;
END $$;