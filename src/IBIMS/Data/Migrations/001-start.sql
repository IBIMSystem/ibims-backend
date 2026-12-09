CREATE DATABASE ibims_database;

CREATE TABLE ibims_database.audit(
    "Id" SERIAL AUTO_INCREMENT,
    "Action" ENUM('Created', 'Updated', 'Deleted') NOT NULL,
    "Target" INT NOT NULL,
    "TargetValues" TEXT
);