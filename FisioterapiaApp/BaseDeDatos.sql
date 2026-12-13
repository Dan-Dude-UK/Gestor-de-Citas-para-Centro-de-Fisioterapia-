IF DB_ID('FisioterapiaDB') IS NULL CREATE DATABASE FisioterapiaDB;
GO
USE FisioterapiaDB;
GO
IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    CREATE TABLE [Pacientes] (
        [Id] int NOT NULL IDENTITY,
        [FechaRegistro] datetime2 NOT NULL,
        [Antecedentes] nvarchar(max) NOT NULL,
        [Nombre] nvarchar(max) NOT NULL,
        [Apellido] nvarchar(max) NOT NULL,
        [Edad] int NOT NULL,
        [Email] nvarchar(max) NOT NULL,
        [Telefono] nvarchar(max) NOT NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_Pacientes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    CREATE TABLE [Terapeutas] (
        [Id] int NOT NULL IDENTITY,
        [Especialidad] nvarchar(max) NOT NULL,
        [NumeroLicencia] nvarchar(max) NOT NULL,
        [Nombre] nvarchar(max) NOT NULL,
        [Apellido] nvarchar(max) NOT NULL,
        [Edad] int NOT NULL,
        [Email] nvarchar(max) NOT NULL,
        [Telefono] nvarchar(max) NOT NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_Terapeutas] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    CREATE TABLE [Terapias] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(max) NOT NULL,
        [Descripcion] nvarchar(max) NOT NULL,
        [DuracionMinutos] int NOT NULL,
        [Precio] decimal(10,2) NOT NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_Terapias] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    CREATE TABLE [Horarios] (
        [Id] int NOT NULL IDENTITY,
        [TerapeutaId] int NOT NULL,
        [Dia] int NOT NULL,
        [HoraInicio] time NOT NULL,
        [HoraFin] time NOT NULL,
        CONSTRAINT [PK_Horarios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Horarios_Terapeutas_TerapeutaId] FOREIGN KEY ([TerapeutaId]) REFERENCES [Terapeutas] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    CREATE TABLE [Tratamientos] (
        [Id] int NOT NULL IDENTITY,
        [PacienteId] int NOT NULL,
        [TerapeutaId] int NOT NULL,
        [Diagnostico] nvarchar(max) NOT NULL,
        [Objetivo] nvarchar(max) NOT NULL,
        [TotalSesiones] int NOT NULL,
        [FechaInicio] date NOT NULL,
        [Estado] int NOT NULL,
        CONSTRAINT [PK_Tratamientos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Tratamientos_Pacientes_PacienteId] FOREIGN KEY ([PacienteId]) REFERENCES [Pacientes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Tratamientos_Terapeutas_TerapeutaId] FOREIGN KEY ([TerapeutaId]) REFERENCES [Terapeutas] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    CREATE TABLE [Citas] (
        [Id] int NOT NULL IDENTITY,
        [PacienteId] int NOT NULL,
        [TerapeutaId] int NOT NULL,
        [TerapiaId] int NOT NULL,
        [TratamientoId] int NULL,
        [FechaHora] datetime2 NOT NULL,
        [DuracionMinutos] int NOT NULL,
        [Costo] decimal(10,2) NOT NULL,
        [Estado] int NOT NULL,
        [Notas] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Citas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Citas_Pacientes_PacienteId] FOREIGN KEY ([PacienteId]) REFERENCES [Pacientes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Citas_Terapeutas_TerapeutaId] FOREIGN KEY ([TerapeutaId]) REFERENCES [Terapeutas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Citas_Terapias_TerapiaId] FOREIGN KEY ([TerapiaId]) REFERENCES [Terapias] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Citas_Tratamientos_TratamientoId] FOREIGN KEY ([TratamientoId]) REFERENCES [Tratamientos] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    CREATE TABLE [Pagos] (
        [Id] int NOT NULL IDENTITY,
        [CitaId] int NOT NULL,
        [Monto] decimal(10,2) NOT NULL,
        [FechaPago] datetime2 NOT NULL,
        [Metodo] int NOT NULL,
        CONSTRAINT [PK_Pagos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Pagos_Citas_CitaId] FOREIGN KEY ([CitaId]) REFERENCES [Citas] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Antecedentes', N'Apellido', N'Edad', N'Email', N'FechaRegistro', N'Nombre', N'Telefono') AND [object_id] = OBJECT_ID(N'[Pacientes]'))
        SET IDENTITY_INSERT [Pacientes] ON;
    EXEC(N'INSERT INTO [Pacientes] ([Id], [Activo], [Antecedentes], [Apellido], [Edad], [Email], [FechaRegistro], [Nombre], [Telefono])
    VALUES (1, CAST(1 AS bit), N''Esguince de tobillo'', N''Gomez'', 29, N''ana@correo.example'', ''2026-12-01T00:00:00.0000000'', N''Ana'', N''809-555-0201''),
    (2, CAST(1 AS bit), N''Dolor lumbar cronico'', N''Rodriguez'', 52, N''luis@correo.example'', ''2026-12-01T00:00:00.0000000'', N''Luis'', N''809-555-0202'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Antecedentes', N'Apellido', N'Edad', N'Email', N'FechaRegistro', N'Nombre', N'Telefono') AND [object_id] = OBJECT_ID(N'[Pacientes]'))
        SET IDENTITY_INSERT [Pacientes] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Apellido', N'Edad', N'Email', N'Especialidad', N'Nombre', N'NumeroLicencia', N'Telefono') AND [object_id] = OBJECT_ID(N'[Terapeutas]'))
        SET IDENTITY_INSERT [Terapeutas] ON;
    EXEC(N'INSERT INTO [Terapeutas] ([Id], [Activo], [Apellido], [Edad], [Email], [Especialidad], [Nombre], [NumeroLicencia], [Telefono])
    VALUES (1, CAST(1 AS bit), N''Martinez'', 34, N''laura@fisio.example'', N''Traumatologia'', N''Laura'', N''FT-001'', N''809-555-0101''),
    (2, CAST(1 AS bit), N''Perez'', 41, N''carlos@fisio.example'', N''Deportiva'', N''Carlos'', N''FT-002'', N''809-555-0102'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Apellido', N'Edad', N'Email', N'Especialidad', N'Nombre', N'NumeroLicencia', N'Telefono') AND [object_id] = OBJECT_ID(N'[Terapeutas]'))
        SET IDENTITY_INSERT [Terapeutas] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Descripcion', N'DuracionMinutos', N'Nombre', N'Precio') AND [object_id] = OBJECT_ID(N'[Terapias]'))
        SET IDENTITY_INSERT [Terapias] ON;
    EXEC(N'INSERT INTO [Terapias] ([Id], [Activo], [Descripcion], [DuracionMinutos], [Nombre], [Precio])
    VALUES (1, CAST(1 AS bit), N''Movilizacion de articulaciones y tejidos blandos'', 45, N''Terapia manual'', 1500.0),
    (2, CAST(1 AS bit), N''Estimulacion electrica para dolor e inflamacion'', 30, N''Electroterapia'', 1000.0),
    (3, CAST(1 AS bit), N''Ejercicio terapeutico para lesiones deportivas'', 60, N''Rehabilitacion deportiva'', 2000.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Descripcion', N'DuracionMinutos', N'Nombre', N'Precio') AND [object_id] = OBJECT_ID(N'[Terapias]'))
        SET IDENTITY_INSERT [Terapias] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Dia', N'HoraFin', N'HoraInicio', N'TerapeutaId') AND [object_id] = OBJECT_ID(N'[Horarios]'))
        SET IDENTITY_INSERT [Horarios] ON;
    EXEC(N'INSERT INTO [Horarios] ([Id], [Dia], [HoraFin], [HoraInicio], [TerapeutaId])
    VALUES (1, 1, ''16:00:00'', ''08:00:00'', 1),
    (2, 2, ''16:00:00'', ''08:00:00'', 1),
    (3, 3, ''16:00:00'', ''08:00:00'', 1),
    (4, 4, ''16:00:00'', ''08:00:00'', 1),
    (5, 5, ''16:00:00'', ''08:00:00'', 1),
    (6, 1, ''18:00:00'', ''10:00:00'', 2),
    (7, 2, ''18:00:00'', ''10:00:00'', 2),
    (8, 3, ''18:00:00'', ''10:00:00'', 2),
    (9, 4, ''18:00:00'', ''10:00:00'', 2),
    (10, 5, ''18:00:00'', ''10:00:00'', 2)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Dia', N'HoraFin', N'HoraInicio', N'TerapeutaId') AND [object_id] = OBJECT_ID(N'[Horarios]'))
        SET IDENTITY_INSERT [Horarios] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    CREATE INDEX [IX_Citas_PacienteId] ON [Citas] ([PacienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    CREATE INDEX [IX_Citas_TerapeutaId] ON [Citas] ([TerapeutaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    CREATE INDEX [IX_Citas_TerapiaId] ON [Citas] ([TerapiaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    CREATE INDEX [IX_Citas_TratamientoId] ON [Citas] ([TratamientoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    CREATE INDEX [IX_Horarios_TerapeutaId] ON [Horarios] ([TerapeutaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    CREATE INDEX [IX_Pagos_CitaId] ON [Pagos] ([CitaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    CREATE INDEX [IX_Tratamientos_PacienteId] ON [Tratamientos] ([PacienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    CREATE INDEX [IX_Tratamientos_TerapeutaId] ON [Tratamientos] ([TerapeutaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213004045_Inicial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261213004045_Inicial', N'9.0.0');
END;

COMMIT;
GO

