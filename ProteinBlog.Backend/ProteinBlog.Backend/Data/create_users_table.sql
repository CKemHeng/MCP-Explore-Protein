-- ========================================
-- ProteinBlog: Users Table Creation Script
-- Run this in your PostgreSQL database (ProteinBlogDb)
-- ========================================

CREATE TABLE IF NOT EXISTS "Users" (
    "Id"            SERIAL          PRIMARY KEY,
    "Username"      VARCHAR(100)    NOT NULL,
    "Email"         VARCHAR(200)    NOT NULL,
    "PasswordHash"  TEXT            NOT NULL,
    "CreatedAt"     TIMESTAMPTZ     NOT NULL DEFAULT NOW(),

    CONSTRAINT "UQ_Users_Username" UNIQUE ("Username"),
    CONSTRAINT "UQ_Users_Email"    UNIQUE ("Email")
);

-- Indexes for fast login lookups
CREATE INDEX IF NOT EXISTS "IX_Users_Username" ON "Users" ("Username");
CREATE INDEX IF NOT EXISTS "IX_Users_Email"    ON "Users" ("Email");

CREATE TABLE IF NOT EXISTS "RefreshTokens" (
    "Id"         SERIAL      PRIMARY KEY,
    "UserId"     INTEGER     NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "TokenHash"  TEXT        NOT NULL,
    "ExpiresAt"  TIMESTAMPTZ NOT NULL,
    "CreatedAt"  TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "RevokedAt"  TIMESTAMPTZ NULL,

    CONSTRAINT "UQ_RefreshTokens_TokenHash" UNIQUE ("TokenHash")
);

CREATE TABLE IF NOT EXISTS "LoginOtps" (
    "Id"        SERIAL      PRIMARY KEY,
    "UserId"    INTEGER     NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "CodeHash"  TEXT        NOT NULL,
    "ExpiresAt" TIMESTAMPTZ NOT NULL,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UsedAt"    TIMESTAMPTZ NULL
);

CREATE TABLE IF NOT EXISTS "CartItems" (
    "Id"          SERIAL       PRIMARY KEY,
    "UserId"      INTEGER      NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "ProductSlug" VARCHAR(120) NOT NULL,
    "Quantity"    INTEGER      NOT NULL,
    "CreatedAt"   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    "UpdatedAt"   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT "UQ_CartItems_User_Product" UNIQUE ("UserId", "ProductSlug"),
    CONSTRAINT "CK_CartItems_Quantity" CHECK ("Quantity" BETWEEN 1 AND 999)
);

CREATE INDEX IF NOT EXISTS "IX_LoginOtps_UserId_ExpiresAt" ON "LoginOtps" ("UserId", "ExpiresAt");
CREATE INDEX IF NOT EXISTS "IX_CartItems_UserId" ON "CartItems" ("UserId");
