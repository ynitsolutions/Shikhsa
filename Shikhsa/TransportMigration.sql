BEGIN TRANSACTION;
DROP INDEX [IX_StudentTransportAssignments_StudentId_AcademicYearId_EffectiveFrom_EffectiveTo] ON [StudentTransportAssignments];

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransportVehicles]') AND [c].[name] = N'PollutionExpiryDate');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [TransportVehicles] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [TransportVehicles] DROP COLUMN [PollutionExpiryDate];

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[StudentTransportAssignments]') AND [c].[name] = N'AgreedFee');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [StudentTransportAssignments] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [StudentTransportAssignments] DROP COLUMN [AgreedFee];

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[StudentTransportAssignments]') AND [c].[name] = N'AssignmentModeId');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [StudentTransportAssignments] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [StudentTransportAssignments] DROP COLUMN [AssignmentModeId];

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[StudentTransportAssignments]') AND [c].[name] = N'DirectionId');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [StudentTransportAssignments] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [StudentTransportAssignments] DROP COLUMN [DirectionId];

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[StudentTransportAssignments]') AND [c].[name] = N'DropStopId');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [StudentTransportAssignments] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [StudentTransportAssignments] DROP COLUMN [DropStopId];

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[StudentTransportAssignments]') AND [c].[name] = N'ZoneId');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [StudentTransportAssignments] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [StudentTransportAssignments] DROP COLUMN [ZoneId];

DECLARE @var6 sysname;
SELECT @var6 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[StudentTransportAssignments]') AND [c].[name] = N'PickupStopId');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [StudentTransportAssignments] DROP CONSTRAINT [' + @var6 + '];');
ALTER TABLE [StudentTransportAssignments] DROP COLUMN [PickupStopId];

DECLARE @var7 sysname;
SELECT @var7 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[StudentTransportAssignments]') AND [c].[name] = N'Remarks');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [StudentTransportAssignments] DROP CONSTRAINT [' + @var7 + '];');
ALTER TABLE [StudentTransportAssignments] DROP COLUMN [Remarks];

DECLARE @var8 sysname;
SELECT @var8 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[StudentTransportAssignments]') AND [c].[name] = N'RouteId');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [StudentTransportAssignments] DROP CONSTRAINT [' + @var8 + '];');
ALTER TABLE [StudentTransportAssignments] DROP COLUMN [RouteId];

EXEC sp_rename N'[TransportVehicles].[VehicleTypeId]', N'ManufacturingYear', 'COLUMN';

EXEC sp_rename N'[TransportVehicles].[Id]', N'VehicleId', 'COLUMN';

EXEC sp_rename N'[StudentTransportAssignments].[FeeConfigId]', N'TransportFeeConfigId', 'COLUMN';

DECLARE @var9 sysname;
SELECT @var9 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransportVehicles]') AND [c].[name] = N'VehicleName');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [TransportVehicles] DROP CONSTRAINT [' + @var9 + '];');
UPDATE [TransportVehicles] SET [VehicleName] = N'' WHERE [VehicleName] IS NULL;
ALTER TABLE [TransportVehicles] ALTER COLUMN [VehicleName] nvarchar(100) NOT NULL;
ALTER TABLE [TransportVehicles] ADD DEFAULT N'' FOR [VehicleName];

DECLARE @var10 sysname;
SELECT @var10 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransportVehicles]') AND [c].[name] = N'SeatingCapacity');
IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [TransportVehicles] DROP CONSTRAINT [' + @var10 + '];');
ALTER TABLE [TransportVehicles] ALTER COLUMN [SeatingCapacity] int NULL;

DECLARE @var11 sysname;
SELECT @var11 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransportVehicles]') AND [c].[name] = N'RegistrationNumber');
IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [TransportVehicles] DROP CONSTRAINT [' + @var11 + '];');
ALTER TABLE [TransportVehicles] ALTER COLUMN [RegistrationNumber] nvarchar(50) NULL;

DECLARE @var12 sysname;
SELECT @var12 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransportVehicles]') AND [c].[name] = N'PermitExpiryDate');
IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [TransportVehicles] DROP CONSTRAINT [' + @var12 + '];');
ALTER TABLE [TransportVehicles] ALTER COLUMN [PermitExpiryDate] datetime2 NULL;

DECLARE @var13 sysname;
SELECT @var13 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransportVehicles]') AND [c].[name] = N'InsuranceExpiryDate');
IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [TransportVehicles] DROP CONSTRAINT [' + @var13 + '];');
ALTER TABLE [TransportVehicles] ALTER COLUMN [InsuranceExpiryDate] datetime2 NULL;

DECLARE @var14 sysname;
SELECT @var14 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TransportVehicles]') AND [c].[name] = N'FitnessExpiryDate');
IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [TransportVehicles] DROP CONSTRAINT [' + @var14 + '];');
ALTER TABLE [TransportVehicles] ALTER COLUMN [FitnessExpiryDate] datetime2 NULL;

ALTER TABLE [TransportVehicles] ADD [InsuranceNumber] nvarchar(100) NULL;

ALTER TABLE [TransportVehicles] ADD [Make] nvarchar(100) NULL;

ALTER TABLE [TransportVehicles] ADD [Model] nvarchar(100) NULL;

ALTER TABLE [TransportVehicles] ADD [Remarks] nvarchar(500) NULL;

ALTER TABLE [TransportVehicles] ADD [VehicleType] nvarchar(50) NULL;

ALTER TABLE [TransportFeeConfigs] ADD [FeeHeadingId] bigint NULL;

ALTER TABLE [Tbl_StudentsRegistrations] ADD [DistanceFromSchool] decimal(18,2) NULL;

ALTER TABLE [Tbl_Students] ADD [DistanceFromSchool] decimal(18,2) NULL;

DECLARE @var15 sysname;
SELECT @var15 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[StudentTransportAssignments]') AND [c].[name] = N'VehicleId');
IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [StudentTransportAssignments] DROP CONSTRAINT [' + @var15 + '];');
ALTER TABLE [StudentTransportAssignments] ALTER COLUMN [VehicleId] int NOT NULL;

CREATE TABLE [TransportFeeConfigVehicles] (
    [Id] int NOT NULL IDENTITY,
    [TransportFeeConfigId] int NOT NULL,
    [VehicleId] int NOT NULL,
    [AddedDate] datetime2 NOT NULL,
    [UpdatedDate] datetime2 NULL,
    [AddedBy] nvarchar(max) NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_TransportFeeConfigVehicles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_TransportFeeConfigVehicles_TransportFeeConfigs_TransportFeeConfigId] FOREIGN KEY ([TransportFeeConfigId]) REFERENCES [TransportFeeConfigs] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_TransportFeeConfigVehicles_TransportVehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [TransportVehicles] ([VehicleId]) ON DELETE NO ACTION
);

CREATE INDEX [IX_TransportFeeConfigs_FeeHeadingId] ON [TransportFeeConfigs] ([FeeHeadingId]);

CREATE INDEX [IX_StudentTransportAssignments_AcademicYearId] ON [StudentTransportAssignments] ([AcademicYearId]);

CREATE INDEX [IX_StudentTransportAssignments_StudentId] ON [StudentTransportAssignments] ([StudentId]);

CREATE INDEX [IX_StudentTransportAssignments_TransportFeeConfigId] ON [StudentTransportAssignments] ([TransportFeeConfigId]);

CREATE INDEX [IX_StudentTransportAssignments_VehicleId] ON [StudentTransportAssignments] ([VehicleId]);

CREATE UNIQUE INDEX [IX_TransportFeeConfigVehicles_TransportFeeConfigId_VehicleId] ON [TransportFeeConfigVehicles] ([TransportFeeConfigId], [VehicleId]);

CREATE INDEX [IX_TransportFeeConfigVehicles_VehicleId] ON [TransportFeeConfigVehicles] ([VehicleId]);

ALTER TABLE [StudentTransportAssignments] ADD CONSTRAINT [FK_StudentTransportAssignments_Batches_AcademicYearId] FOREIGN KEY ([AcademicYearId]) REFERENCES [Batches] ([BatchId]) ON DELETE NO ACTION;

ALTER TABLE [StudentTransportAssignments] ADD CONSTRAINT [FK_StudentTransportAssignments_Tbl_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [Tbl_Students] ([StudentId]) ON DELETE NO ACTION;

ALTER TABLE [StudentTransportAssignments] ADD CONSTRAINT [FK_StudentTransportAssignments_TransportFeeConfigs_TransportFeeConfigId] FOREIGN KEY ([TransportFeeConfigId]) REFERENCES [TransportFeeConfigs] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [StudentTransportAssignments] ADD CONSTRAINT [FK_StudentTransportAssignments_TransportVehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [TransportVehicles] ([VehicleId]) ON DELETE NO ACTION;

ALTER TABLE [TransportFeeConfigs] ADD CONSTRAINT [FK_TransportFeeConfigs_FeeHeadings_FeeHeadingId] FOREIGN KEY ([FeeHeadingId]) REFERENCES [FeeHeadings] ([FeeHeadingId]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261125122438_AddTransportVehicleMasterAndMapping', N'9.0.16');

COMMIT;
GO

