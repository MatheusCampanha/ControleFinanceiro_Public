DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'card') THEN

        CREATE TABLE public.card (
            id SERIAL PRIMARY KEY,
            name VARCHAR(150) COLLATE "pt-BR-x-icu" NOT NULL,
			due_date int NOT NULL,
			best_buy_date int NOT NULL,
			is_active boolean NOT NULL
        );

    END IF;
END $$;