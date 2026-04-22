-- ============================================================
-- Minimális módosítás: szerepkor oszlop hozzáadása
-- ============================================================

USE `poharnyi`;

-- szerepkor oszlop hozzáadása (csak ha még nem létezik)
ALTER TABLE `userdata`
  ADD COLUMN `szerepkor` VARCHAR(10) NOT NULL DEFAULT 'USER'
  AFTER `password`;

-- Alapértelmezett admin fiók létrehozása (ha még nem létezik)
INSERT INTO `userdata` (`username`, `email`, `password`, `szerepkor`)
SELECT 'admin', 'admin@gmail.com',
       '$2a$11$RSHpGl68pf8mfexCfUhQauYnA8uefTi0GmwEuAjugDx2XERHZtQ4C',
       'ADMIN'

