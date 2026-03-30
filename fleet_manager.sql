-- =============================================
-- 📦 BASE DE DONNÉES :fleet_manager
-- =============================================

CREATE DATABASE IF NOT EXISTS fleet_manager
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE fleet_manager; -- Corrected from parc_auto

-- =============================================
-- 👤 TABLE : users
-- =============================================

CREATE TABLE IF NOT EXISTS users (
    user_id     INT             NOT NULL AUTO_INCREMENT,
    utilisateur VARCHAR(100)    NOT NULL UNIQUE,
    password    VARCHAR(64)     NOT NULL,  -- SHA-256 hash (64 chars hex)
    role        VARCHAR(50)     NOT NULL,
    PRIMARY KEY (user_id)
);

-- =============================================
-- 🚗 TABLE : vehicules
-- =============================================

CREATE TABLE IF NOT EXISTS vehicules (
    vehicule_id     INT             NOT NULL AUTO_INCREMENT,
    modele          VARCHAR(100)    NOT NULL,
    description     TEXT,
    kilometrage     INT             NOT NULL DEFAULT 0,
    prix_litre      DECIMAL(10, 2)  NOT NULL DEFAULT 0.00,
    immatriculation VARCHAR(20)     NOT NULL UNIQUE,
    PRIMARY KEY (vehicule_id)
);

-- =============================================
-- 📋 TABLE : historique
-- =============================================

CREATE TABLE IF NOT EXISTS historique (
    histo_id    INT             NOT NULL AUTO_INCREMENT,
    carburant   DECIMAL(10, 2)  NOT NULL DEFAULT 0.00,
    distance    INT             NOT NULL DEFAULT 0,
    vehicule_id INT             NOT NULL,
    date_saisie DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (histo_id),
    CONSTRAINT fk_historique_vehicule
        FOREIGN KEY (vehicule_id)
        REFERENCES vehicules (vehicule_id)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);

-- =============================================
-- 🔑 INDEX
-- =============================================

CREATE INDEX idx_historique_vehicule ON historique (vehicule_id);
CREATE INDEX idx_users_utilisateur    ON users (utilisateur);

