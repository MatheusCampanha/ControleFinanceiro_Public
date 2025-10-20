DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'Category') THEN

       CREATE TABLE Category (
		    Id SERIAL PRIMARY KEY,
		    Name TEXT COLLATE "pt-BR-x-icu" NOT NULL,
		    IsActive BOOLEAN NOT NULL DEFAULT TRUE
		);

    END IF;
END $$;