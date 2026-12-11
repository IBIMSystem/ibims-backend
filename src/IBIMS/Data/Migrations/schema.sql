USE rainer_winkler;

CREATE TABLE pictures(
    "Id" SERIAL PRIMARY KEY,
    "Location" TEXT NOT NULL,

    CONSTRAINT uc_picture_location UNIQUE("Id", "Location")
);

CREATE TABLE departments(
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,

    CONSTRAINT uc_department_name UNIQUE("Id", "Name")
);

CREATE TABLE categories(
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "DepartmentId" INT NOT NULL,

    CONSTRAINT fk_category_department FOREIGN KEY ("DepartmentId") REFERENCES departments("Id") ON DELETE CASCADE,
    CONSTRAINT uc_category_name UNIQUE("Id", "Name")
);

CREATE TABLE items(
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "ProductNumber" VARCHAR(100) NOT NULL,
    "RoomNumber" VARCHAR(30),
    "PlaceNumber" VARCHAR(30),
    "ObtainingDate" DATETIME NOT NULL,
    "State" enum('Broken', 'InStock', 'NotToBeFound', 'NotAvailable') NOT NULL DEFAULT "InStock",
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DepartmentId" INT NOT NULL,
    "CategoryId" INT NOT NULL,
    "PictureId" INT NOT NULL,

    CONSTRAINT fk_item_department FOREIGN KEY ("DepartmentId") REFERENCES departments("Id") ON DELETE CASCADE,
    CONSTRAINT fk_item_category FOREIGN KEY ("CategoryId") REFERENCES categories("Id") ON DELETE CASCADE,
    CONSTRAINT fk_item_picture FOREIGN KEY ("PictureId") REFERENCES pictures("Id"),
    CONSTRAINT uc_item_productnumber UNIQUE ("Id", "ProductNumber")
);

CREATE TABLE users(
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(80) NOT NULL,
    "Email" VARCHAR(100) NOT NULL,
    "PasswordHash" VARCHAR(255) NOT NULL,
    "Role" enum('Administrator', 'User') NOT NULL DEFAULT "User",
    "DepartmentId" INT NOT NULL,
    "PictureId" INT NOT NULL,

    CONSTRAINT fk_user_department FOREIGN KEY ("DepartmentId") REFERENCES departments("Id") ON DELETE CASCADE,
    CONSTRAINT fk_user_picture FOREIGN KEY ("PictureId") REFERENCES pictures("Id")
    CONSTRAINT uc_user_email UNIQUE("Id", "Email")
);

CREATE TABLE sessions(
    "Id" SERIAL PRIMARY KEY,
    "Token" CHAR(64) NOT NULL,
    "LoginTime" DATETIME NOT NULL,
    "LogoutTime" DATETIME NOT NULL,
    "UserId" INT NOT NULL,

    CONSTRAINT fk_session_user FOREIGN KEY ("UserId") REFERENCES users("Id") ON DELETE CASCADE
);

CREATE TABLE login_attempts(
    "Id" SERIAL PRIMARY KEY,
    "AttemptTime" DATETIME NOT NULL,
    "UserId" INT NOT NULL,

    CONSTRAINT fk_login_attempt_user FOREIGN KEY ("UserId") REFERENCES users("Id") ON DELETE CASCADE
);

CREATE TABLE audits(
    "Id" SERIAL PRIMARY KEY,
    "Action" enum('Created', 'Updated', 'Deleted') NOT NULL;
    "TargetId" INT NOT NULL,
    "TargetValues" TEXT NOT NULL,
    "UserId" INT NOT NULL,

    CONSTRAINT fk_audit_target FOREIGN KEY ("TargetId") REFERENCES items("Id") ON DELETE CASCADE,
    CONSTRAINT fk_audit_user FOREIGN KEY ("UserId") REFERENCES users("Id") ON DELETE CASCADE
);