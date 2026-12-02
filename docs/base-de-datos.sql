CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
    "ProductVersion" TEXT NOT NULL
);

BEGIN TRANSACTION;

CREATE TABLE "Usuarios" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Usuarios" PRIMARY KEY AUTOINCREMENT,
    "Nombre" TEXT NOT NULL,
    "Email" TEXT NOT NULL,
    "FechaAlta" TEXT NOT NULL
);

CREATE TABLE "Tareas" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Tareas" PRIMARY KEY AUTOINCREMENT,
    "Titulo" TEXT NOT NULL,
    "Descripcion" TEXT NOT NULL,
    "FechaCreacion" TEXT NOT NULL,
    "Estado" TEXT NOT NULL,
    "UsuarioAsignadoId" INTEGER NOT NULL,
    CONSTRAINT "CK_Tareas_Estado" CHECK (Estado IN ('Pendiente', 'En Progreso', 'Finalizada')),
    CONSTRAINT "FK_Tareas_Usuarios_UsuarioAsignadoId" FOREIGN KEY ("UsuarioAsignadoId") REFERENCES "Usuarios" ("Id") ON DELETE RESTRICT
);

CREATE UNIQUE INDEX "IX_Usuarios_Email" ON "Usuarios" ("Email");

CREATE INDEX "IX_Tareas_UsuarioAsignadoId" ON "Tareas" ("UsuarioAsignadoId");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261121000100_Inicial', '8.0.11');

COMMIT;

