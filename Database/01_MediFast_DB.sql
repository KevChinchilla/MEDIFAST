/* MediFast - Base de datos completa
   Crea la base, las tablas, los datos de prueba y los procedimientos.
   Se puede volver a ejecutar sin perder datos. */
USE master;
GO
IF DB_ID(N'MediFast') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE MediFast');
END
GO
USE MediFast;
GO

-- Tablas
IF OBJECT_ID('dbo.Roles','U') IS NULL
CREATE TABLE dbo.Roles(
    RolId TINYINT NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    Nombre NVARCHAR(30) NOT NULL CONSTRAINT UQ_Roles_Nombre UNIQUE,
    Descripcion NVARCHAR(150) NULL
);
GO

IF OBJECT_ID('dbo.Usuarios','U') IS NULL
CREATE TABLE dbo.Usuarios(
    UsuarioId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Usuarios PRIMARY KEY,
    Nombre NVARCHAR(80) NOT NULL,
    Apellidos NVARCHAR(120) NOT NULL,
    Correo NVARCHAR(150) NOT NULL CONSTRAINT UQ_Usuarios_Correo UNIQUE,
    ContrasenaHash NVARCHAR(256) NOT NULL,
    Telefono NVARCHAR(20) NULL,
    Activo BIT NOT NULL CONSTRAINT DF_Usuarios_Activo DEFAULT(1),
    IntentosFallidos TINYINT NOT NULL CONSTRAINT DF_Usuarios_Intentos DEFAULT(0),
    BloqueadoHasta DATETIME2(0) NULL,
    FechaRegistro DATETIME2(0) NOT NULL CONSTRAINT DF_Usuarios_FechaRegistro DEFAULT(SYSDATETIME()),
    FechaActualizacion DATETIME2(0) NULL,
    UltimoAcceso DATETIME2(0) NULL,
    CONSTRAINT CK_Usuarios_Correo CHECK (Correo LIKE '%_@_%._%'),
    CONSTRAINT CK_Usuarios_Intentos CHECK (IntentosFallidos BETWEEN 0 AND 10)
);
GO

IF OBJECT_ID('dbo.UsuariosRoles','U') IS NULL
CREATE TABLE dbo.UsuariosRoles(
    UsuarioId INT NOT NULL,
    RolId TINYINT NOT NULL,
    FechaAsignacion DATETIME2(0) NOT NULL CONSTRAINT DF_UsuariosRoles_Fecha DEFAULT(SYSDATETIME()),
    CONSTRAINT PK_UsuariosRoles PRIMARY KEY(UsuarioId,RolId),
    CONSTRAINT FK_UsuariosRoles_Usuarios FOREIGN KEY(UsuarioId) REFERENCES dbo.Usuarios(UsuarioId),
    CONSTRAINT FK_UsuariosRoles_Roles FOREIGN KEY(RolId) REFERENCES dbo.Roles(RolId)
);
GO

IF OBJECT_ID('dbo.Pacientes','U') IS NULL
CREATE TABLE dbo.Pacientes(
    PacienteId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Pacientes PRIMARY KEY,
    UsuarioId INT NOT NULL CONSTRAINT UQ_Pacientes_Usuario UNIQUE,
    TipoIdentificacion NVARCHAR(15) NOT NULL,
    Identificacion NVARCHAR(20) NOT NULL CONSTRAINT UQ_Pacientes_Identificacion UNIQUE,
    FechaNacimiento DATE NULL,
    ContactoEmergenciaNombre NVARCHAR(100) NULL,
    ContactoEmergenciaTelefono NVARCHAR(20) NULL,
    PreferenciaTextoAmpliado BIT NOT NULL CONSTRAINT DF_Pacientes_Texto DEFAULT(0),
    CONSTRAINT FK_Pacientes_Usuarios FOREIGN KEY(UsuarioId) REFERENCES dbo.Usuarios(UsuarioId),
    CONSTRAINT CK_Pacientes_TipoIdentificacion CHECK (TipoIdentificacion IN (N'Nacional',N'DIMEX',N'Pasaporte')),
    CONSTRAINT CK_Pacientes_FechaNacimiento CHECK (FechaNacimiento IS NULL OR FechaNacimiento <= CAST(SYSDATETIME() AS DATE))
);
GO

IF OBJECT_ID('dbo.Especialidades','U') IS NULL
CREATE TABLE dbo.Especialidades(
    EspecialidadId SMALLINT NOT NULL CONSTRAINT PK_Especialidades PRIMARY KEY,
    Nombre NVARCHAR(80) NOT NULL CONSTRAINT UQ_Especialidades_Nombre UNIQUE,
    Descripcion NVARCHAR(300) NULL,
    Activo BIT NOT NULL CONSTRAINT DF_Especialidades_Activo DEFAULT(1)
);
GO

IF OBJECT_ID('dbo.Medicos','U') IS NULL
CREATE TABLE dbo.Medicos(
    MedicoId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Medicos PRIMARY KEY,
    EspecialidadId SMALLINT NOT NULL,
    Nombre NVARCHAR(80) NOT NULL,
    Apellidos NVARCHAR(120) NOT NULL,
    CodigoProfesional NVARCHAR(20) NOT NULL CONSTRAINT UQ_Medicos_Codigo UNIQUE,
    CorreoContacto NVARCHAR(150) NULL,
    Biografia NVARCHAR(500) NULL,
    Activo BIT NOT NULL CONSTRAINT DF_Medicos_Activo DEFAULT(1),
    CONSTRAINT FK_Medicos_Especialidades FOREIGN KEY(EspecialidadId) REFERENCES dbo.Especialidades(EspecialidadId)
);
GO

IF OBJECT_ID('dbo.Clinicas','U') IS NULL
CREATE TABLE dbo.Clinicas(
    ClinicaId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Clinicas PRIMARY KEY,
    Nombre NVARCHAR(120) NOT NULL CONSTRAINT UQ_Clinicas_Nombre UNIQUE,
    Provincia NVARCHAR(30) NOT NULL,
    Canton NVARCHAR(60) NOT NULL,
    DireccionExacta NVARCHAR(250) NOT NULL,
    Telefono NVARCHAR(20) NULL,
    UrlMapa NVARCHAR(400) NULL,
    Activo BIT NOT NULL CONSTRAINT DF_Clinicas_Activo DEFAULT(1),
    CONSTRAINT CK_Clinicas_Provincia CHECK (Provincia IN (N'San José',N'Alajuela',N'Cartago',N'Heredia',N'Guanacaste',N'Puntarenas',N'Limón'))
);
GO

IF OBJECT_ID('dbo.Servicios','U') IS NULL
CREATE TABLE dbo.Servicios(
    ServicioId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Servicios PRIMARY KEY,
    EspecialidadId SMALLINT NULL,
    Nombre NVARCHAR(120) NOT NULL CONSTRAINT UQ_Servicios_Nombre UNIQUE,
    Descripcion NVARCHAR(500) NULL,
    DuracionMinutos SMALLINT NOT NULL,
    PrecioReferencia DECIMAL(10,2) NULL,
    Activo BIT NOT NULL CONSTRAINT DF_Servicios_Activo DEFAULT(1),
    CONSTRAINT FK_Servicios_Especialidades FOREIGN KEY(EspecialidadId) REFERENCES dbo.Especialidades(EspecialidadId),
    CONSTRAINT CK_Servicios_Duracion CHECK (DuracionMinutos BETWEEN 10 AND 240),
    CONSTRAINT CK_Servicios_Precio CHECK (PrecioReferencia IS NULL OR PrecioReferencia >= 0)
);
GO

IF OBJECT_ID('dbo.PaquetesMedicos','U') IS NULL
CREATE TABLE dbo.PaquetesMedicos(
    PaqueteId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PaquetesMedicos PRIMARY KEY,
    Nombre NVARCHAR(120) NOT NULL CONSTRAINT UQ_PaquetesMedicos_Nombre UNIQUE,
    Descripcion NVARCHAR(500) NULL,
    PrecioReferencia DECIMAL(10,2) NOT NULL,
    Activo BIT NOT NULL CONSTRAINT DF_Paquetes_Activo DEFAULT(1),
    CONSTRAINT CK_Paquetes_Precio CHECK (PrecioReferencia >= 0)
);
GO

IF OBJECT_ID('dbo.PaquetesServicios','U') IS NULL
CREATE TABLE dbo.PaquetesServicios(
    PaqueteId INT NOT NULL,
    ServicioId INT NOT NULL,
    Cantidad TINYINT NOT NULL CONSTRAINT DF_PaquetesServicios_Cantidad DEFAULT(1),
    CONSTRAINT PK_PaquetesServicios PRIMARY KEY(PaqueteId,ServicioId),
    CONSTRAINT FK_PS_Paquetes FOREIGN KEY(PaqueteId) REFERENCES dbo.PaquetesMedicos(PaqueteId),
    CONSTRAINT FK_PS_Servicios FOREIGN KEY(ServicioId) REFERENCES dbo.Servicios(ServicioId),
    CONSTRAINT CK_PS_Cantidad CHECK (Cantidad >= 1)
);
GO

IF OBJECT_ID('dbo.HorariosAtencion','U') IS NULL
CREATE TABLE dbo.HorariosAtencion(
    HorarioId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HorariosAtencion PRIMARY KEY,
    MedicoId INT NOT NULL,
    ClinicaId INT NOT NULL,
    DiaSemana TINYINT NOT NULL,
    HoraInicio TIME(0) NOT NULL,
    HoraFin TIME(0) NOT NULL,
    Activo BIT NOT NULL CONSTRAINT DF_Horarios_Activo DEFAULT(1),
    CONSTRAINT FK_Horarios_Medicos FOREIGN KEY(MedicoId) REFERENCES dbo.Medicos(MedicoId),
    CONSTRAINT FK_Horarios_Clinicas FOREIGN KEY(ClinicaId) REFERENCES dbo.Clinicas(ClinicaId),
    CONSTRAINT UQ_Horarios UNIQUE(MedicoId,DiaSemana,HoraInicio),
    CONSTRAINT CK_Horarios_Dia CHECK (DiaSemana BETWEEN 1 AND 7),
    CONSTRAINT CK_Horarios_Horas CHECK (HoraFin > HoraInicio)
);
GO

-- Cuenta de usuario del médico (para bases creadas antes de tener el rol Médico)
IF COL_LENGTH('dbo.Medicos','UsuarioId') IS NULL
    ALTER TABLE dbo.Medicos ADD UsuarioId INT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name='FK_Medicos_Usuarios')
    ALTER TABLE dbo.Medicos ADD CONSTRAINT FK_Medicos_Usuarios FOREIGN KEY(UsuarioId) REFERENCES dbo.Usuarios(UsuarioId);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UX_Medicos_Usuario')
    CREATE UNIQUE INDEX UX_Medicos_Usuario ON dbo.Medicos(UsuarioId) WHERE UsuarioId IS NOT NULL;
GO

-- Horarios que el médico bloquea (vacaciones, congresos, permisos)
IF OBJECT_ID('dbo.BloqueosHorario','U') IS NULL
CREATE TABLE dbo.BloqueosHorario(
    BloqueoId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_BloqueosHorario PRIMARY KEY,
    MedicoId INT NOT NULL,
    FechaHoraInicio DATETIME2(0) NOT NULL,
    FechaHoraFin DATETIME2(0) NOT NULL,
    Motivo NVARCHAR(150) NULL,
    Activo BIT NOT NULL CONSTRAINT DF_Bloqueos_Activo DEFAULT(1),
    UsuarioId INT NOT NULL,
    FechaCreacion DATETIME2(0) NOT NULL CONSTRAINT DF_Bloqueos_Fecha DEFAULT(SYSDATETIME()),
    CONSTRAINT FK_Bloqueos_Medicos FOREIGN KEY(MedicoId) REFERENCES dbo.Medicos(MedicoId),
    CONSTRAINT FK_Bloqueos_Usuarios FOREIGN KEY(UsuarioId) REFERENCES dbo.Usuarios(UsuarioId),
    CONSTRAINT CK_Bloqueos_Fechas CHECK (FechaHoraFin > FechaHoraInicio)
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Bloqueos_Medico_Inicio')
CREATE INDEX IX_Bloqueos_Medico_Inicio ON dbo.BloqueosHorario(MedicoId, FechaHoraInicio) WHERE Activo = 1;
GO

IF OBJECT_ID('dbo.EstadosCita','U') IS NULL
CREATE TABLE dbo.EstadosCita(
    EstadoCitaId TINYINT NOT NULL CONSTRAINT PK_EstadosCita PRIMARY KEY,
    Nombre NVARCHAR(30) NOT NULL CONSTRAINT UQ_EstadosCita_Nombre UNIQUE,
    EsActiva BIT NOT NULL
);
GO

IF OBJECT_ID('dbo.Citas','U') IS NULL
CREATE TABLE dbo.Citas(
    CitaId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Citas PRIMARY KEY,
    PacienteId INT NOT NULL,
    MedicoId INT NOT NULL,
    ClinicaId INT NOT NULL,
    ServicioId INT NOT NULL,
    EstadoCitaId TINYINT NOT NULL,
    FechaHoraInicio DATETIME2(0) NOT NULL,
    FechaHoraFin DATETIME2(0) NOT NULL,
    MotivoConsulta NVARCHAR(250) NULL,
    FechaCreacion DATETIME2(0) NOT NULL CONSTRAINT DF_Citas_FechaCreacion DEFAULT(SYSDATETIME()),
    FechaActualizacion DATETIME2(0) NULL,
    VersionFila ROWVERSION NOT NULL,
    CONSTRAINT FK_Citas_Pacientes FOREIGN KEY(PacienteId) REFERENCES dbo.Pacientes(PacienteId),
    CONSTRAINT FK_Citas_Medicos FOREIGN KEY(MedicoId) REFERENCES dbo.Medicos(MedicoId),
    CONSTRAINT FK_Citas_Clinicas FOREIGN KEY(ClinicaId) REFERENCES dbo.Clinicas(ClinicaId),
    CONSTRAINT FK_Citas_Servicios FOREIGN KEY(ServicioId) REFERENCES dbo.Servicios(ServicioId),
    CONSTRAINT FK_Citas_Estados FOREIGN KEY(EstadoCitaId) REFERENCES dbo.EstadosCita(EstadoCitaId),
    CONSTRAINT CK_Citas_Fechas CHECK (FechaHoraFin > FechaHoraInicio)
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UX_Citas_Medico_Inicio_Activa')
CREATE UNIQUE INDEX UX_Citas_Medico_Inicio_Activa ON dbo.Citas(MedicoId,FechaHoraInicio) WHERE EstadoCitaId IN (1,2);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UX_Citas_Paciente_Inicio_Activa')
CREATE UNIQUE INDEX UX_Citas_Paciente_Inicio_Activa ON dbo.Citas(PacienteId,FechaHoraInicio) WHERE EstadoCitaId IN (1,2);
GO

IF OBJECT_ID('dbo.HistorialEstadosCita','U') IS NULL
CREATE TABLE dbo.HistorialEstadosCita(
    HistorialId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HistorialEstadosCita PRIMARY KEY,
    CitaId INT NOT NULL,
    EstadoAnteriorId TINYINT NULL,
    EstadoNuevoId TINYINT NOT NULL,
    FechaHoraAnterior DATETIME2(0) NULL,
    FechaHoraNueva DATETIME2(0) NULL,
    UsuarioId INT NOT NULL,
    Observacion NVARCHAR(250) NULL,
    FechaCambio DATETIME2(0) NOT NULL CONSTRAINT DF_Historial_Fecha DEFAULT(SYSDATETIME()),
    CONSTRAINT FK_Historial_Citas FOREIGN KEY(CitaId) REFERENCES dbo.Citas(CitaId),
    CONSTRAINT FK_Historial_EstadoAnterior FOREIGN KEY(EstadoAnteriorId) REFERENCES dbo.EstadosCita(EstadoCitaId),
    CONSTRAINT FK_Historial_EstadoNuevo FOREIGN KEY(EstadoNuevoId) REFERENCES dbo.EstadosCita(EstadoCitaId),
    CONSTRAINT FK_Historial_Usuarios FOREIGN KEY(UsuarioId) REFERENCES dbo.Usuarios(UsuarioId)
);
GO

IF OBJECT_ID('dbo.SolicitudesRecuperacion','U') IS NULL
CREATE TABLE dbo.SolicitudesRecuperacion(
    SolicitudId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SolicitudesRecuperacion PRIMARY KEY,
    UsuarioId INT NOT NULL,
    TokenHash BINARY(32) NOT NULL CONSTRAINT UQ_Solicitudes_Token UNIQUE,
    FechaCreacion DATETIME2(0) NOT NULL CONSTRAINT DF_Solicitudes_Fecha DEFAULT(SYSDATETIME()),
    FechaExpiracion DATETIME2(0) NOT NULL,
    FechaUso DATETIME2(0) NULL,
    DireccionIp NVARCHAR(45) NULL,
    CONSTRAINT FK_Solicitudes_Usuarios FOREIGN KEY(UsuarioId) REFERENCES dbo.Usuarios(UsuarioId),
    CONSTRAINT CK_Solicitudes_Expiracion CHECK (FechaExpiracion > FechaCreacion)
);
GO

IF OBJECT_ID('dbo.Notificaciones','U') IS NULL
CREATE TABLE dbo.Notificaciones(
    NotificacionId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Notificaciones PRIMARY KEY,
    UsuarioId INT NOT NULL,
    CitaId INT NULL,
    Tipo NVARCHAR(30) NOT NULL,
    CorreoDestino NVARCHAR(150) NOT NULL,
    Asunto NVARCHAR(200) NOT NULL,
    Estado NVARCHAR(10) NOT NULL,
    Intentos TINYINT NOT NULL CONSTRAINT DF_Notificaciones_Intentos DEFAULT(0),
    FechaCreacion DATETIME2(0) NOT NULL CONSTRAINT DF_Notificaciones_Fecha DEFAULT(SYSDATETIME()),
    FechaEnvio DATETIME2(0) NULL,
    DetalleError NVARCHAR(500) NULL,
    CONSTRAINT FK_Notificaciones_Usuarios FOREIGN KEY(UsuarioId) REFERENCES dbo.Usuarios(UsuarioId),
    CONSTRAINT FK_Notificaciones_Citas FOREIGN KEY(CitaId) REFERENCES dbo.Citas(CitaId),
    CONSTRAINT CK_Notificaciones_Tipo CHECK (Tipo IN (N'ConfirmacionCita',N'ReprogramacionCita',N'CancelacionCita',N'RecuperacionContrasena',N'CambioContrasena',N'RecordatorioCita')),
    CONSTRAINT CK_Notificaciones_Estado CHECK (Estado IN (N'Pendiente',N'Enviada',N'Fallida'))
);
GO

IF OBJECT_ID('dbo.RegistroErrores','U') IS NULL
CREATE TABLE dbo.RegistroErrores(
    ErrorId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_RegistroErrores PRIMARY KEY,
    FechaHoraUtc DATETIME2(3) NOT NULL CONSTRAINT DF_Errores_Fecha DEFAULT(SYSUTCDATETIME()),
    Aplicacion NVARCHAR(10) NOT NULL,
    CorrelacionId UNIQUEIDENTIFIER NOT NULL,
    UsuarioId INT NULL,
    MetodoHttp NVARCHAR(10) NULL,
    Ruta NVARCHAR(300) NULL,
    CodigoEstado SMALLINT NULL,
    TipoExcepcion NVARCHAR(200) NOT NULL,
    Mensaje NVARCHAR(2000) NOT NULL,
    Detalle NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Errores_Usuarios FOREIGN KEY(UsuarioId) REFERENCES dbo.Usuarios(UsuarioId),
    CONSTRAINT CK_Errores_Aplicacion CHECK (Aplicacion IN (N'WEB',N'API'))
);
GO

-- Datos base
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RolId=1) INSERT dbo.Roles(RolId,Nombre,Descripcion) VALUES(1,N'Paciente',N'Usuario que gestiona sus propias citas.');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RolId=2) INSERT dbo.Roles(RolId,Nombre,Descripcion) VALUES(2,N'Administrador',N'Gestiona usuarios, catálogos y agenda.');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RolId=3) INSERT dbo.Roles(RolId,Nombre,Descripcion) VALUES(3,N'Medico',N'Consulta su agenda, registra asistencia y bloquea horarios.');
GO
IF NOT EXISTS (SELECT 1 FROM dbo.EstadosCita WHERE EstadoCitaId=1) INSERT dbo.EstadosCita VALUES(1,N'Agendada',1);
IF NOT EXISTS (SELECT 1 FROM dbo.EstadosCita WHERE EstadoCitaId=2) INSERT dbo.EstadosCita VALUES(2,N'Reprogramada',1);
IF NOT EXISTS (SELECT 1 FROM dbo.EstadosCita WHERE EstadoCitaId=3) INSERT dbo.EstadosCita VALUES(3,N'Cancelada',0);
IF NOT EXISTS (SELECT 1 FROM dbo.EstadosCita WHERE EstadoCitaId=4) INSERT dbo.EstadosCita VALUES(4,N'Atendida',0);
IF NOT EXISTS (SELECT 1 FROM dbo.EstadosCita WHERE EstadoCitaId=5) INSERT dbo.EstadosCita VALUES(5,N'No asistió',0);
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Especialidades WHERE EspecialidadId=1) INSERT dbo.Especialidades VALUES(1,N'Medicina General',N'Atención médica general y preventiva.',1);
IF NOT EXISTS (SELECT 1 FROM dbo.Especialidades WHERE EspecialidadId=2) INSERT dbo.Especialidades VALUES(2,N'Cardiología',N'Atención del sistema cardiovascular.',1);
IF NOT EXISTS (SELECT 1 FROM dbo.Especialidades WHERE EspecialidadId=3) INSERT dbo.Especialidades VALUES(3,N'Dermatología',N'Atención de piel, cabello y uñas.',1);
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Clinicas WHERE Nombre=N'MediFast San José') INSERT dbo.Clinicas(Nombre,Provincia,Canton,DireccionExacta,Telefono,UrlMapa,Activo) VALUES(N'MediFast San José',N'San José',N'San Pedro',N'100 metros norte de la iglesia, ubicación ficticia.',N'2200-1000',N'https://maps.google.com',1);
IF NOT EXISTS (SELECT 1 FROM dbo.Clinicas WHERE Nombre=N'MediFast Alajuela') INSERT dbo.Clinicas(Nombre,Provincia,Canton,DireccionExacta,Telefono,UrlMapa,Activo) VALUES(N'MediFast Alajuela',N'Alajuela',N'Alajuela',N'Centro de Alajuela, ubicación ficticia.',N'2400-2000',N'https://maps.google.com',1);
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Servicios WHERE Nombre=N'Consulta de medicina general') INSERT dbo.Servicios(EspecialidadId,Nombre,Descripcion,DuracionMinutos,PrecioReferencia,Activo) VALUES(1,N'Consulta de medicina general',N'Valoración general y orientación preventiva.',30,25000,1);
IF NOT EXISTS (SELECT 1 FROM dbo.Servicios WHERE Nombre=N'Consulta cardiológica') INSERT dbo.Servicios(EspecialidadId,Nombre,Descripcion,DuracionMinutos,PrecioReferencia,Activo) VALUES(2,N'Consulta cardiológica',N'Valoración especializada en cardiología.',45,45000,1);
IF NOT EXISTS (SELECT 1 FROM dbo.Servicios WHERE Nombre=N'Consulta dermatológica') INSERT dbo.Servicios(EspecialidadId,Nombre,Descripcion,DuracionMinutos,PrecioReferencia,Activo) VALUES(3,N'Consulta dermatológica',N'Valoración especializada de piel.',30,40000,1);
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Medicos WHERE CodigoProfesional=N'MED-1001') INSERT dbo.Medicos(EspecialidadId,Nombre,Apellidos,CodigoProfesional,CorreoContacto,Biografia,Activo) VALUES(1,N'Andrea',N'Vargas Mora',N'MED-1001',N'andrea.vargas@medifast.test',N'Médica general con enfoque preventivo y trato cercano.',1);
IF NOT EXISTS (SELECT 1 FROM dbo.Medicos WHERE CodigoProfesional=N'MED-2001') INSERT dbo.Medicos(EspecialidadId,Nombre,Apellidos,CodigoProfesional,CorreoContacto,Biografia,Activo) VALUES(2,N'Carlos',N'Jiménez Rojas',N'MED-2001',N'carlos.jimenez@medifast.test',N'Cardiólogo con experiencia en prevención cardiovascular.',1);
IF NOT EXISTS (SELECT 1 FROM dbo.Medicos WHERE CodigoProfesional=N'MED-3001') INSERT dbo.Medicos(EspecialidadId,Nombre,Apellidos,CodigoProfesional,CorreoContacto,Biografia,Activo) VALUES(3,N'María',N'Quesada Solano',N'MED-3001',N'maria.quesada@medifast.test',N'Dermatóloga enfocada en atención integral de la piel.',1);
GO
-- Horarios de lunes a viernes, 8:00 a 16:00 (DiaSemana: 1 = lunes)
-- Cada médico atiende en las dos clínicas: martes y jueves cambia de sede
IF NOT EXISTS (SELECT 1 FROM dbo.HorariosAtencion)
BEGIN
    DECLARE @d TINYINT=1;
    WHILE @d<=5
    BEGIN
        INSERT dbo.HorariosAtencion(MedicoId,ClinicaId,DiaSemana,HoraInicio,HoraFin,Activo)
        SELECT MedicoId,CASE WHEN (MedicoId%2=0 AND @d NOT IN (2,4)) OR (MedicoId%2=1 AND @d IN (2,4)) THEN 2 ELSE 1 END,@d,'08:00','16:00',1 FROM dbo.Medicos WHERE Activo=1;
        SET @d+=1;
    END
END
GO
IF NOT EXISTS (SELECT 1 FROM dbo.PaquetesMedicos WHERE Nombre=N'Chequeo preventivo')
BEGIN
    INSERT dbo.PaquetesMedicos(Nombre,Descripcion,PrecioReferencia,Activo) VALUES(N'Chequeo preventivo',N'Paquete académico de consulta general y seguimiento.',45000,1);
    DECLARE @PaqueteId INT=SCOPE_IDENTITY();
    INSERT dbo.PaquetesServicios(PaqueteId,ServicioId,Cantidad) SELECT @PaqueteId,ServicioId,1 FROM dbo.Servicios WHERE Nombre=N'Consulta de medicina general';
END
GO
-- Usuario administrador de prueba (clave Admin12345)
IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Correo=N'admin@medifast.cr')
BEGIN
    INSERT dbo.Usuarios(Nombre,Apellidos,Correo,ContrasenaHash,Telefono,Activo) VALUES(N'Administrador',N'MediFast',N'admin@medifast.cr',N'$2a$12$HBqBPxk1D05siZFnQlEwbuJwYDllvXd2U5j6tAKabj6zX30GXvTzS',N'2222-2222',1);
    DECLARE @AdminUsuarioId INT = CONVERT(INT, SCOPE_IDENTITY());
    INSERT dbo.UsuariosRoles(UsuarioId,RolId) VALUES(@AdminUsuarioId,2);
END
GO

-- Seguridad y usuarios
CREATE OR ALTER PROCEDURE dbo.sp_Usuario_Registrar
    @Nombre NVARCHAR(80), @Apellidos NVARCHAR(120), @Correo NVARCHAR(150), @Telefono NVARCHAR(20)=NULL,
    @ContrasenaHash NVARCHAR(256), @TipoIdentificacion NVARCHAR(15), @Identificacion NVARCHAR(20), @FechaNacimiento DATE=NULL
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    IF EXISTS(SELECT 1 FROM dbo.Usuarios WHERE Correo=@Correo) THROW 50101, 'Ya existe una cuenta con ese correo.',1;
    IF EXISTS(SELECT 1 FROM dbo.Pacientes WHERE Identificacion=@Identificacion) THROW 50102, 'Ya existe un paciente registrado con esa identificación.',1;
    BEGIN TRAN;
    INSERT dbo.Usuarios(Nombre,Apellidos,Correo,ContrasenaHash,Telefono,Activo) VALUES(@Nombre,@Apellidos,@Correo,@ContrasenaHash,@Telefono,1);
    DECLARE @UsuarioId INT=SCOPE_IDENTITY();
    INSERT dbo.UsuariosRoles(UsuarioId,RolId) VALUES(@UsuarioId,1);
    INSERT dbo.Pacientes(UsuarioId,TipoIdentificacion,Identificacion,FechaNacimiento) VALUES(@UsuarioId,@TipoIdentificacion,@Identificacion,@FechaNacimiento);
    COMMIT;
    SELECT @UsuarioId;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Usuario_ObtenerPorCorreo @Correo NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UsuarioId,p.PacienteId,u.Nombre,u.Apellidos,u.Correo,u.ContrasenaHash,u.Activo,u.IntentosFallidos,u.BloqueadoHasta,
           STRING_AGG(r.Nombre,N',') WITHIN GROUP (ORDER BY r.RolId) AS Roles
    FROM dbo.Usuarios u
    LEFT JOIN dbo.Pacientes p ON p.UsuarioId=u.UsuarioId
    LEFT JOIN dbo.UsuariosRoles ur ON ur.UsuarioId=u.UsuarioId
    LEFT JOIN dbo.Roles r ON r.RolId=ur.RolId
    WHERE u.Correo=@Correo
    GROUP BY u.UsuarioId,p.PacienteId,u.Nombre,u.Apellidos,u.Correo,u.ContrasenaHash,u.Activo,u.IntentosFallidos,u.BloqueadoHasta;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Usuario_RegistrarIntento @UsuarioId INT,@Exito BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF @Exito=1
        UPDATE dbo.Usuarios SET IntentosFallidos=0,BloqueadoHasta=NULL,UltimoAcceso=SYSDATETIME() WHERE UsuarioId=@UsuarioId;
    ELSE
    BEGIN
        IF EXISTS(SELECT 1 FROM dbo.Usuarios WHERE UsuarioId=@UsuarioId AND BloqueadoHasta>SYSDATETIME()) RETURN;
        UPDATE dbo.Usuarios
        SET IntentosFallidos=CASE WHEN IntentosFallidos<10 THEN IntentosFallidos+1 ELSE 10 END,
            BloqueadoHasta=CASE WHEN IntentosFallidos+1>=5 THEN DATEADD(MINUTE,15,SYSDATETIME()) ELSE NULL END
        WHERE UsuarioId=@UsuarioId;
    END
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Usuario_ObtenerHash @UsuarioId INT AS BEGIN SET NOCOUNT ON; SELECT ContrasenaHash FROM dbo.Usuarios WHERE UsuarioId=@UsuarioId AND Activo=1; END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Usuario_CambiarContrasena @UsuarioId INT,@ContrasenaHash NVARCHAR(256)
AS BEGIN SET NOCOUNT ON; UPDATE dbo.Usuarios SET ContrasenaHash=@ContrasenaHash,FechaActualizacion=SYSDATETIME(),IntentosFallidos=0,BloqueadoHasta=NULL WHERE UsuarioId=@UsuarioId; END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Usuario_ObtenerPerfil @UsuarioId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UsuarioId,u.Nombre,u.Apellidos,u.Correo,u.Telefono,p.TipoIdentificacion,p.Identificacion,p.FechaNacimiento,p.ContactoEmergenciaNombre,p.ContactoEmergenciaTelefono,ISNULL(p.PreferenciaTextoAmpliado,0) PreferenciaTextoAmpliado
    FROM dbo.Usuarios u LEFT JOIN dbo.Pacientes p ON p.UsuarioId=u.UsuarioId WHERE u.UsuarioId=@UsuarioId;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Usuario_ActualizarPerfil @UsuarioId INT,@Nombre NVARCHAR(80),@Apellidos NVARCHAR(120),@Telefono NVARCHAR(20)=NULL,@ContactoEmergenciaNombre NVARCHAR(100)=NULL,@ContactoEmergenciaTelefono NVARCHAR(20)=NULL,@PreferenciaTextoAmpliado BIT=0
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON; BEGIN TRAN;
    UPDATE dbo.Usuarios SET Nombre=@Nombre,Apellidos=@Apellidos,Telefono=@Telefono,FechaActualizacion=SYSDATETIME() WHERE UsuarioId=@UsuarioId;
    UPDATE dbo.Pacientes SET ContactoEmergenciaNombre=@ContactoEmergenciaNombre,ContactoEmergenciaTelefono=@ContactoEmergenciaTelefono,PreferenciaTextoAmpliado=@PreferenciaTextoAmpliado WHERE UsuarioId=@UsuarioId;
    COMMIT;
END
GO

-- Recuperación
CREATE OR ALTER PROCEDURE dbo.sp_Recuperacion_Crear @UsuarioId INT,@TokenHash BINARY(32),@FechaExpiracion DATETIME2(0),@DireccionIp NVARCHAR(45)=NULL
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON; BEGIN TRAN;
    UPDATE dbo.SolicitudesRecuperacion SET FechaUso=SYSDATETIME() WHERE UsuarioId=@UsuarioId AND FechaUso IS NULL;
    INSERT dbo.SolicitudesRecuperacion(UsuarioId,TokenHash,FechaExpiracion,DireccionIp) VALUES(@UsuarioId,@TokenHash,@FechaExpiracion,@DireccionIp);
    COMMIT;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Recuperacion_Obtener @TokenHash BINARY(32)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP(1) s.SolicitudId,s.UsuarioId,u.Correo,u.Nombre FROM dbo.SolicitudesRecuperacion s JOIN dbo.Usuarios u ON u.UsuarioId=s.UsuarioId
    WHERE s.TokenHash=@TokenHash AND s.FechaUso IS NULL AND s.FechaExpiracion>SYSDATETIME() AND u.Activo=1;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Recuperacion_Consumir @TokenHash BINARY(32),@ContrasenaHash NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @UsuarioId INT;
    SELECT @UsuarioId=UsuarioId FROM dbo.SolicitudesRecuperacion WITH(UPDLOCK,HOLDLOCK) WHERE TokenHash=@TokenHash AND FechaUso IS NULL AND FechaExpiracion>SYSDATETIME();
    IF @UsuarioId IS NULL THROW 50201,'El enlace no es válido o ya expiró.',1;
    BEGIN TRAN;
    UPDATE dbo.Usuarios SET ContrasenaHash=@ContrasenaHash,FechaActualizacion=SYSDATETIME(),IntentosFallidos=0,BloqueadoHasta=NULL WHERE UsuarioId=@UsuarioId;
    UPDATE dbo.SolicitudesRecuperacion SET FechaUso=SYSDATETIME() WHERE TokenHash=@TokenHash;
    COMMIT;
END
GO

-- Catálogos
CREATE OR ALTER PROCEDURE dbo.sp_Servicio_Listar AS BEGIN SET NOCOUNT ON; SELECT s.ServicioId,s.EspecialidadId,s.Nombre,s.Descripcion,s.DuracionMinutos,s.PrecioReferencia,e.Nombre Especialidad FROM dbo.Servicios s LEFT JOIN dbo.Especialidades e ON e.EspecialidadId=s.EspecialidadId WHERE s.Activo=1 ORDER BY s.Nombre; END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Clinica_Listar AS BEGIN SET NOCOUNT ON; SELECT ClinicaId,Nombre,Provincia,Canton,DireccionExacta,Telefono,UrlMapa FROM dbo.Clinicas WHERE Activo=1 ORDER BY Provincia,Nombre; END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Especialidad_Listar AS BEGIN SET NOCOUNT ON; SELECT EspecialidadId,Nombre,Descripcion FROM dbo.Especialidades WHERE Activo=1 ORDER BY Nombre; END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Medico_Listar @EspecialidadId SMALLINT=NULL,@ClinicaId INT=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SELECT DISTINCT m.MedicoId,m.EspecialidadId,CONCAT(m.Nombre,' ',m.Apellidos) NombreCompleto,m.CodigoProfesional,e.Nombre Especialidad,m.CorreoContacto,m.Biografia
 FROM dbo.Medicos m JOIN dbo.Especialidades e ON e.EspecialidadId=m.EspecialidadId
 WHERE m.Activo=1 AND e.Activo=1 AND (@EspecialidadId IS NULL OR m.EspecialidadId=@EspecialidadId)
   AND (@ClinicaId IS NULL OR EXISTS(SELECT 1 FROM dbo.HorariosAtencion h WHERE h.MedicoId=m.MedicoId AND h.ClinicaId=@ClinicaId AND h.Activo=1))
 ORDER BY NombreCompleto;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Horario_Listar @MedicoId INT=NULL,@ClinicaId INT=NULL
AS
BEGIN SET NOCOUNT ON;
 SELECT h.HorarioId,h.MedicoId,h.ClinicaId,h.DiaSemana,h.HoraInicio,h.HoraFin,CONCAT(m.Nombre,' ',m.Apellidos) Medico,c.Nombre Clinica
 FROM dbo.HorariosAtencion h JOIN dbo.Medicos m ON m.MedicoId=h.MedicoId JOIN dbo.Clinicas c ON c.ClinicaId=h.ClinicaId
 WHERE h.Activo=1 AND (@MedicoId IS NULL OR h.MedicoId=@MedicoId) AND (@ClinicaId IS NULL OR h.ClinicaId=@ClinicaId) ORDER BY h.DiaSemana,h.HoraInicio;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Disponibilidad_Consultar @MedicoId INT,@ClinicaId INT,@ServicioId INT,@Desde DATE,@Hasta DATE
AS
BEGIN
 SET NOCOUNT ON; SET DATEFIRST 1;
 IF DATEDIFF(DAY,@Desde,@Hasta)>31 OR @Hasta<@Desde THROW 50301,'Seleccione un rango de fechas de hasta 31 días.',1;
 DECLARE @Duracion INT=(SELECT DuracionMinutos FROM dbo.Servicios WHERE ServicioId=@ServicioId AND Activo=1);
 IF @Duracion IS NULL THROW 50302,'El servicio seleccionado ya no está disponible.',1;
 DECLARE @R TABLE(FechaHoraInicio DATETIME2(0),FechaHoraFin DATETIME2(0));
 DECLARE @Fecha DATE=@Desde,@Hora TIME(0),@FinHorario TIME(0),@Inicio DATETIME2(0),@Fin DATETIME2(0);
 WHILE @Fecha<=@Hasta
 BEGIN
   DECLARE cur CURSOR LOCAL FAST_FORWARD FOR SELECT HoraInicio,HoraFin FROM dbo.HorariosAtencion WHERE MedicoId=@MedicoId AND ClinicaId=@ClinicaId AND DiaSemana=DATEPART(WEEKDAY,@Fecha) AND Activo=1;
   OPEN cur; FETCH NEXT FROM cur INTO @Hora,@FinHorario;
   WHILE @@FETCH_STATUS=0
   BEGIN
      SET @Inicio=CAST(CONCAT(CONVERT(char(10),@Fecha,23),' ',CONVERT(char(8),@Hora,108)) AS DATETIME2(0));
      WHILE DATEADD(MINUTE,@Duracion,@Inicio) <= CAST(CONCAT(CONVERT(char(10),@Fecha,23),' ',CONVERT(char(8),@FinHorario,108)) AS DATETIME2(0))
      BEGIN
        SET @Fin=DATEADD(MINUTE,@Duracion,@Inicio);
        IF @Inicio>=DATEADD(HOUR,2,SYSDATETIME()) AND NOT EXISTS(SELECT 1 FROM dbo.Citas WHERE MedicoId=@MedicoId AND EstadoCitaId IN(1,2) AND FechaHoraInicio<@Fin AND FechaHoraFin>@Inicio)
           AND NOT EXISTS(SELECT 1 FROM dbo.BloqueosHorario WHERE MedicoId=@MedicoId AND Activo=1 AND FechaHoraInicio<@Fin AND FechaHoraFin>@Inicio)
          INSERT @R VALUES(@Inicio,@Fin);
        SET @Inicio=DATEADD(MINUTE,@Duracion,@Inicio);
      END
      FETCH NEXT FROM cur INTO @Hora,@FinHorario;
   END
   CLOSE cur; DEALLOCATE cur;
   SET @Fecha=DATEADD(DAY,1,@Fecha);
 END
 SELECT FechaHoraInicio,FechaHoraFin FROM @R ORDER BY FechaHoraInicio;
END
GO

-- Citas
CREATE OR ALTER PROCEDURE dbo.sp_Cita_Agendar @PacienteId INT,@UsuarioId INT,@MedicoId INT,@ClinicaId INT,@ServicioId INT,@FechaHoraInicio DATETIME2(0),@MotivoConsulta NVARCHAR(250)=NULL
AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON; SET DATEFIRST 1;
 IF NOT EXISTS(SELECT 1 FROM dbo.Pacientes p JOIN dbo.Usuarios u ON u.UsuarioId=p.UsuarioId WHERE p.PacienteId=@PacienteId AND u.Activo=1) THROW 50401,'Solo las cuentas de paciente pueden agendar citas.',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.Servicios WHERE ServicioId=@ServicioId AND Activo=1) THROW 50402,'El servicio seleccionado ya no está disponible.',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.Medicos WHERE MedicoId=@MedicoId AND Activo=1) THROW 50403,'El médico seleccionado ya no está disponible.',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.Clinicas WHERE ClinicaId=@ClinicaId AND Activo=1) THROW 50404,'La clínica seleccionada ya no está disponible.',1;
 DECLARE @EspServicio SMALLINT=(SELECT EspecialidadId FROM dbo.Servicios WHERE ServicioId=@ServicioId),@EspMedico SMALLINT=(SELECT EspecialidadId FROM dbo.Medicos WHERE MedicoId=@MedicoId);
 IF @EspServicio IS NOT NULL AND @EspServicio<>@EspMedico THROW 50405,'El médico seleccionado no corresponde a la especialidad del servicio.',1;
 IF @FechaHoraInicio<DATEADD(HOUR,2,SYSDATETIME()) THROW 50406,'La cita debe agendarse con al menos 2 horas de anticipación.',1;
 IF @FechaHoraInicio>DATEADD(DAY,90,SYSDATETIME()) THROW 50407,'La cita no puede agendarse con más de 90 días de anticipación.',1;
 DECLARE @Duracion INT=(SELECT DuracionMinutos FROM dbo.Servicios WHERE ServicioId=@ServicioId),@FechaHoraFin DATETIME2(0);
 SET @FechaHoraFin=DATEADD(MINUTE,@Duracion,@FechaHoraInicio);
 IF NOT EXISTS(SELECT 1 FROM dbo.HorariosAtencion WHERE MedicoId=@MedicoId AND ClinicaId=@ClinicaId AND Activo=1 AND DiaSemana=DATEPART(WEEKDAY,@FechaHoraInicio) AND CAST(@FechaHoraInicio AS TIME)>=HoraInicio AND CAST(@FechaHoraFin AS TIME)<=HoraFin) THROW 50408,'Ese horario no está disponible para agendar.',1;
 IF EXISTS(SELECT 1 FROM dbo.Citas WHERE MedicoId=@MedicoId AND EstadoCitaId IN(1,2) AND FechaHoraInicio<@FechaHoraFin AND FechaHoraFin>@FechaHoraInicio) THROW 50409,'Ese horario acaba de ocuparse. Elija otro espacio.',1;
 IF EXISTS(SELECT 1 FROM dbo.BloqueosHorario WHERE MedicoId=@MedicoId AND Activo=1 AND FechaHoraInicio<@FechaHoraFin AND FechaHoraFin>@FechaHoraInicio) THROW 50411,'El médico no atiende en ese horario. Elija otro espacio.',1;
 IF EXISTS(SELECT 1 FROM dbo.Citas WHERE PacienteId=@PacienteId AND EstadoCitaId IN(1,2) AND FechaHoraInicio<@FechaHoraFin AND FechaHoraFin>@FechaHoraInicio) THROW 50410,'Ya tiene otra cita a esa hora.',1;
 BEGIN TRAN;
 INSERT dbo.Citas(PacienteId,MedicoId,ClinicaId,ServicioId,EstadoCitaId,FechaHoraInicio,FechaHoraFin,MotivoConsulta) VALUES(@PacienteId,@MedicoId,@ClinicaId,@ServicioId,1,@FechaHoraInicio,@FechaHoraFin,@MotivoConsulta);
 DECLARE @CitaId INT=SCOPE_IDENTITY();
 INSERT dbo.HistorialEstadosCita(CitaId,EstadoAnteriorId,EstadoNuevoId,FechaHoraAnterior,FechaHoraNueva,UsuarioId,Observacion) VALUES(@CitaId,NULL,1,NULL,@FechaHoraInicio,@UsuarioId,N'Cita creada');
 COMMIT; SELECT @CitaId;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Cita_ListarPorPaciente @PacienteId INT
AS
BEGIN SET NOCOUNT ON;
 SELECT c.CitaId,c.FechaHoraInicio,c.FechaHoraFin,e.Nombre Estado,s.Nombre Servicio,cl.Nombre Clinica,CONCAT(m.Nombre,' ',m.Apellidos) Medico,c.MotivoConsulta
 FROM dbo.Citas c JOIN dbo.EstadosCita e ON e.EstadoCitaId=c.EstadoCitaId JOIN dbo.Servicios s ON s.ServicioId=c.ServicioId JOIN dbo.Clinicas cl ON cl.ClinicaId=c.ClinicaId JOIN dbo.Medicos m ON m.MedicoId=c.MedicoId
 WHERE c.PacienteId=@PacienteId ORDER BY c.FechaHoraInicio DESC;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Cita_Reprogramar @CitaId INT,@PacienteId INT=NULL,@UsuarioId INT,@NuevaFechaHoraInicio DATETIME2(0),@EsAdministrador BIT=0
AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON; SET DATEFIRST 1;
 DECLARE @P INT,@M INT,@Cl INT,@S INT,@Estado TINYINT,@Actual DATETIME2(0),@Dur INT,@NuevaFin DATETIME2(0);
 SELECT @P=PacienteId,@M=MedicoId,@Cl=ClinicaId,@S=ServicioId,@Estado=EstadoCitaId,@Actual=FechaHoraInicio FROM dbo.Citas WHERE CitaId=@CitaId;
 IF @P IS NULL OR (@EsAdministrador=0 AND @P<>@PacienteId) THROW 50501,'No encontramos esa cita en su cuenta.',1;
 IF @Estado NOT IN(1,2) THROW 50502,'Esta cita ya no puede modificarse porque fue cancelada o atendida.',1;
 IF @EsAdministrador=0 AND @Actual<=DATEADD(HOUR,2,SYSDATETIME()) THROW 50503,'Las citas solo pueden cambiarse hasta 2 horas antes.',1;
 IF @NuevaFechaHoraInicio<DATEADD(HOUR,2,SYSDATETIME()) OR @NuevaFechaHoraInicio>DATEADD(DAY,90,SYSDATETIME()) THROW 50504,'La nueva fecha no cumple la antelación permitida.',1;
 SET @Dur=(SELECT DuracionMinutos FROM dbo.Servicios WHERE ServicioId=@S); SET @NuevaFin=DATEADD(MINUTE,@Dur,@NuevaFechaHoraInicio);
 IF NOT EXISTS(SELECT 1 FROM dbo.HorariosAtencion WHERE MedicoId=@M AND ClinicaId=@Cl AND Activo=1 AND DiaSemana=DATEPART(WEEKDAY,@NuevaFechaHoraInicio) AND CAST(@NuevaFechaHoraInicio AS TIME)>=HoraInicio AND CAST(@NuevaFin AS TIME)<=HoraFin) THROW 50505,'Ese horario no está disponible para reprogramar.',1;
 IF EXISTS(SELECT 1 FROM dbo.Citas WHERE CitaId<>@CitaId AND MedicoId=@M AND EstadoCitaId IN(1,2) AND FechaHoraInicio<@NuevaFin AND FechaHoraFin>@NuevaFechaHoraInicio) THROW 50506,'Ese horario acaba de ocuparse.',1;
 IF EXISTS(SELECT 1 FROM dbo.BloqueosHorario WHERE MedicoId=@M AND Activo=1 AND FechaHoraInicio<@NuevaFin AND FechaHoraFin>@NuevaFechaHoraInicio) THROW 50507,'El médico no atiende en ese horario. Elija otro espacio.',1;
 IF EXISTS(SELECT 1 FROM dbo.Citas WHERE CitaId<>@CitaId AND PacienteId=@P AND EstadoCitaId IN(1,2) AND FechaHoraInicio<@NuevaFin AND FechaHoraFin>@NuevaFechaHoraInicio) THROW 50506,'Ya tiene otra cita a esa hora.',1;
 BEGIN TRAN;
 UPDATE dbo.Citas SET EstadoCitaId=2,FechaHoraInicio=@NuevaFechaHoraInicio,FechaHoraFin=@NuevaFin,FechaActualizacion=SYSDATETIME() WHERE CitaId=@CitaId;
 INSERT dbo.HistorialEstadosCita(CitaId,EstadoAnteriorId,EstadoNuevoId,FechaHoraAnterior,FechaHoraNueva,UsuarioId,Observacion) VALUES(@CitaId,@Estado,2,@Actual,@NuevaFechaHoraInicio,@UsuarioId,N'Reprogramación');
 COMMIT;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Cita_Cancelar @CitaId INT,@PacienteId INT=NULL,@UsuarioId INT,@Observacion NVARCHAR(250)=NULL,@EsAdministrador BIT=0
AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON;
 DECLARE @P INT,@Estado TINYINT,@Fecha DATETIME2(0);
 SELECT @P=PacienteId,@Estado=EstadoCitaId,@Fecha=FechaHoraInicio FROM dbo.Citas WHERE CitaId=@CitaId;
 IF @P IS NULL OR (@EsAdministrador=0 AND @P<>@PacienteId) THROW 50601,'No encontramos esa cita en su cuenta.',1;
 IF @Estado NOT IN(1,2) THROW 50602,'Esta cita ya no puede modificarse porque fue cancelada o atendida.',1;
 IF @EsAdministrador=0 AND @Fecha<=DATEADD(HOUR,2,SYSDATETIME()) THROW 50603,'Las citas solo pueden cancelarse hasta 2 horas antes.',1;
 BEGIN TRAN;
 UPDATE dbo.Citas SET EstadoCitaId=3,FechaActualizacion=SYSDATETIME() WHERE CitaId=@CitaId;
 INSERT dbo.HistorialEstadosCita(CitaId,EstadoAnteriorId,EstadoNuevoId,FechaHoraAnterior,FechaHoraNueva,UsuarioId,Observacion) VALUES(@CitaId,@Estado,3,@Fecha,@Fecha,@UsuarioId,@Observacion);
 COMMIT;
END
GO

-- Notificaciones y errores
CREATE OR ALTER PROCEDURE dbo.sp_Notificacion_Registrar @UsuarioId INT,@CitaId INT=NULL,@Tipo NVARCHAR(30),@CorreoDestino NVARCHAR(150),@Asunto NVARCHAR(200)
AS BEGIN SET NOCOUNT ON; INSERT dbo.Notificaciones(UsuarioId,CitaId,Tipo,CorreoDestino,Asunto,Estado,Intentos) VALUES(@UsuarioId,@CitaId,@Tipo,@CorreoDestino,@Asunto,N'Pendiente',0); SELECT CONVERT(BIGINT,SCOPE_IDENTITY()); END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Notificacion_ActualizarEstado @NotificacionId BIGINT,@Estado NVARCHAR(10),@DetalleError NVARCHAR(500)=NULL
AS BEGIN SET NOCOUNT ON; UPDATE dbo.Notificaciones SET Estado=@Estado,Intentos=CASE WHEN @Estado=N'Fallida' THEN 3 ELSE Intentos+1 END,FechaEnvio=CASE WHEN @Estado=N'Enviada' THEN SYSDATETIME() ELSE FechaEnvio END,DetalleError=@DetalleError WHERE NotificacionId=@NotificacionId; END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Error_Registrar @Aplicacion NVARCHAR(10),@CorrelacionId UNIQUEIDENTIFIER,@UsuarioId INT=NULL,@MetodoHttp NVARCHAR(10)=NULL,@Ruta NVARCHAR(300)=NULL,@CodigoEstado SMALLINT=NULL,@TipoExcepcion NVARCHAR(200),@Mensaje NVARCHAR(2000),@Detalle NVARCHAR(MAX)=NULL
AS BEGIN SET NOCOUNT ON; INSERT dbo.RegistroErrores(Aplicacion,CorrelacionId,UsuarioId,MetodoHttp,Ruta,CodigoEstado,TipoExcepcion,Mensaje,Detalle) VALUES(@Aplicacion,@CorrelacionId,@UsuarioId,@MetodoHttp,@Ruta,@CodigoEstado,@TipoExcepcion,@Mensaje,@Detalle); END
GO



-- Citas: detalle, historial y datos para correos

-- Detalle de una cita (el paciente solo ve las suyas)
CREATE OR ALTER PROCEDURE dbo.sp_Cita_ObtenerDetalle
    @CitaId INT, @PacienteId INT = NULL, @EsAdministrador BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.CitaId, c.PacienteId, c.MedicoId, c.ClinicaId, c.ServicioId,
           c.FechaHoraInicio, c.FechaHoraFin, e.Nombre AS Estado,
           s.Nombre AS Servicio, cl.Nombre AS Clinica,
           CONCAT(m.Nombre, ' ', m.Apellidos) AS Medico, c.MotivoConsulta,
           cl.DireccionExacta AS DireccionClinica, cl.Telefono AS TelefonoClinica,
           CONCAT(u.Nombre, ' ', u.Apellidos) AS Paciente, u.Correo AS CorreoPaciente,
           c.FechaCreacion
    FROM dbo.Citas c
    JOIN dbo.EstadosCita e ON e.EstadoCitaId = c.EstadoCitaId
    JOIN dbo.Servicios s ON s.ServicioId = c.ServicioId
    JOIN dbo.Clinicas cl ON cl.ClinicaId = c.ClinicaId
    JOIN dbo.Medicos m ON m.MedicoId = c.MedicoId
    JOIN dbo.Pacientes p ON p.PacienteId = c.PacienteId
    JOIN dbo.Usuarios u ON u.UsuarioId = p.UsuarioId
    WHERE c.CitaId = @CitaId AND (@EsAdministrador = 1 OR c.PacienteId = @PacienteId);
END
GO

-- Historial de cambios de una cita
CREATE OR ALTER PROCEDURE dbo.sp_Cita_ObtenerHistorial
    @CitaId INT, @PacienteId INT = NULL, @EsAdministrador BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Citas WHERE CitaId = @CitaId AND (@EsAdministrador = 1 OR PacienteId = @PacienteId))
        THROW 50501, 'No encontramos esa cita en su cuenta.', 1;

    SELECT h.HistorialId, ea.Nombre AS EstadoAnterior, en.Nombre AS EstadoNuevo,
           h.FechaHoraAnterior, h.FechaHoraNueva, h.Observacion, h.FechaCambio,
           CONCAT(u.Nombre, ' ', u.Apellidos) AS Usuario,
           CASE WHEN EXISTS (SELECT 1 FROM dbo.UsuariosRoles ur WHERE ur.UsuarioId = h.UsuarioId AND ur.RolId = 2) THEN N'Administrador'
                WHEN EXISTS (SELECT 1 FROM dbo.UsuariosRoles ur WHERE ur.UsuarioId = h.UsuarioId AND ur.RolId = 3) THEN N'Médico'
                ELSE N'Paciente' END AS RolUsuario
    FROM dbo.HistorialEstadosCita h
    LEFT JOIN dbo.EstadosCita ea ON ea.EstadoCitaId = h.EstadoAnteriorId
    JOIN dbo.EstadosCita en ON en.EstadoCitaId = h.EstadoNuevoId
    JOIN dbo.Usuarios u ON u.UsuarioId = h.UsuarioId
    WHERE h.CitaId = @CitaId
    ORDER BY h.FechaCambio, h.HistorialId;
END
GO

-- Datos para los correos de una cita (siempre se envían al paciente)
CREATE OR ALTER PROCEDURE dbo.sp_Cita_ObtenerDatosNotificacion @CitaId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.CitaId, u.UsuarioId, u.Correo, u.Nombre AS NombrePaciente,
           s.Nombre AS Servicio, CONCAT(m.Nombre, ' ', m.Apellidos) AS Medico,
           cl.Nombre AS Clinica, cl.DireccionExacta AS DireccionClinica, cl.Telefono AS TelefonoClinica,
           c.FechaHoraInicio, c.FechaHoraFin, e.Nombre AS Estado
    FROM dbo.Citas c
    JOIN dbo.Pacientes p ON p.PacienteId = c.PacienteId
    JOIN dbo.Usuarios u ON u.UsuarioId = p.UsuarioId
    JOIN dbo.Servicios s ON s.ServicioId = c.ServicioId
    JOIN dbo.Medicos m ON m.MedicoId = c.MedicoId
    JOIN dbo.Clinicas cl ON cl.ClinicaId = c.ClinicaId
    JOIN dbo.EstadosCita e ON e.EstadoCitaId = c.EstadoCitaId
    WHERE c.CitaId = @CitaId;
END
GO

-- Paquetes activos con sus servicios
CREATE OR ALTER PROCEDURE dbo.sp_Paquete_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.PaqueteId, p.Nombre, p.Descripcion, p.PrecioReferencia,
           (SELECT STRING_AGG(CONCAT(s.Nombre, CASE WHEN ps.Cantidad > 1 THEN CONCAT(' x', ps.Cantidad) ELSE '' END), N', ')
              FROM dbo.PaquetesServicios ps JOIN dbo.Servicios s ON s.ServicioId = ps.ServicioId
             WHERE ps.PaqueteId = p.PaqueteId) AS ServiciosIncluidos
    FROM dbo.PaquetesMedicos p
    WHERE p.Activo = 1
    ORDER BY p.Nombre;
END
GO

-- Administración: usuarios

CREATE OR ALTER PROCEDURE dbo.sp_Admin_Usuario_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UsuarioId, CONCAT(u.Nombre, ' ', u.Apellidos) AS NombreCompleto, u.Correo, u.Telefono, u.Activo,
           STRING_AGG(r.Nombre, N', ') WITHIN GROUP (ORDER BY r.RolId) AS Roles,
           CAST(MAX(CASE WHEN ur.RolId = 1 THEN 1 ELSE 0 END) AS BIT) AS EsPaciente,
           CAST(MAX(CASE WHEN ur.RolId = 2 THEN 1 ELSE 0 END) AS BIT) AS EsAdministrador,
           CAST(MAX(CASE WHEN ur.RolId = 3 THEN 1 ELSE 0 END) AS BIT) AS EsMedico,
           CAST(CASE WHEN p.PacienteId IS NULL THEN 0 ELSE 1 END AS BIT) AS TienePerfilPaciente,
           u.BloqueadoHasta, u.FechaRegistro, u.UltimoAcceso
    FROM dbo.Usuarios u
    LEFT JOIN dbo.UsuariosRoles ur ON ur.UsuarioId = u.UsuarioId
    LEFT JOIN dbo.Roles r ON r.RolId = ur.RolId
    LEFT JOIN dbo.Pacientes p ON p.UsuarioId = u.UsuarioId
    GROUP BY u.UsuarioId, u.Nombre, u.Apellidos, u.Correo, u.Telefono, u.Activo, p.PacienteId,
             u.BloqueadoHasta, u.FechaRegistro, u.UltimoAcceso
    ORDER BY u.FechaRegistro DESC;
END
GO

-- No se puede desactivar la propia cuenta ni dejar el sistema sin administradores
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Usuario_CambiarEstado
    @UsuarioId INT, @Activo BIT, @AdminUsuarioId INT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE UsuarioId = @UsuarioId)
        THROW 50700, 'El usuario no existe.', 1;
    IF @Activo = 0 AND @UsuarioId = @AdminUsuarioId
        THROW 50701, 'No es posible desactivar su propia cuenta ni retirar al último administrador.', 1;
    IF @Activo = 0
       AND EXISTS (SELECT 1 FROM dbo.UsuariosRoles WHERE UsuarioId = @UsuarioId AND RolId = 2)
       AND (SELECT COUNT(*) FROM dbo.UsuariosRoles ur JOIN dbo.Usuarios u ON u.UsuarioId = ur.UsuarioId
            WHERE ur.RolId = 2 AND u.Activo = 1) <= 1
        THROW 50702, 'No es posible desactivar su propia cuenta ni retirar al último administrador.', 1;

    UPDATE dbo.Usuarios
       SET Activo = @Activo,
           IntentosFallidos = CASE WHEN @Activo = 1 THEN 0 ELSE IntentosFallidos END,
           BloqueadoHasta = CASE WHEN @Activo = 1 THEN NULL ELSE BloqueadoHasta END,
           FechaActualizacion = SYSDATETIME()
     WHERE UsuarioId = @UsuarioId;
END
GO

-- @Asignar = 1 agrega el rol, 0 lo quita
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Usuario_AsignarRol
    @UsuarioId INT, @RolId TINYINT, @Asignar BIT, @AdminUsuarioId INT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE UsuarioId = @UsuarioId)
        THROW 50700, 'El usuario no existe.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RolId = @RolId)
        THROW 50706, 'El rol seleccionado no existe.', 1;
    IF @RolId = 3
        THROW 50707, 'El rol Médico se asigna desde Catálogos > Médicos con la opción «Cuenta».', 1;

    IF @Asignar = 1
    BEGIN
        -- Para ser paciente tiene que existir su registro en Pacientes
        IF @RolId = 1 AND NOT EXISTS (SELECT 1 FROM dbo.Pacientes WHERE UsuarioId = @UsuarioId)
            THROW 50705, 'El usuario no tiene perfil de paciente. Debe registrarse desde «Crear cuenta».', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.UsuariosRoles WHERE UsuarioId = @UsuarioId AND RolId = @RolId)
            INSERT dbo.UsuariosRoles(UsuarioId, RolId) VALUES (@UsuarioId, @RolId);
        RETURN;
    END

    IF @RolId = 2 AND @UsuarioId = @AdminUsuarioId
        THROW 50703, 'No es posible desactivar su propia cuenta ni retirar al último administrador.', 1;
    IF @RolId = 2 AND (SELECT COUNT(*) FROM dbo.UsuariosRoles ur JOIN dbo.Usuarios u ON u.UsuarioId = ur.UsuarioId
                       WHERE ur.RolId = 2 AND u.Activo = 1 AND ur.UsuarioId <> @UsuarioId) = 0
        THROW 50702, 'No es posible desactivar su propia cuenta ni retirar al último administrador.', 1;
    IF (SELECT COUNT(*) FROM dbo.UsuariosRoles WHERE UsuarioId = @UsuarioId AND RolId <> @RolId) = 0
        THROW 50704, 'El usuario debe conservar al menos un rol.', 1;

    DELETE dbo.UsuariosRoles WHERE UsuarioId = @UsuarioId AND RolId = @RolId;
END
GO

-- Administración: catálogos

-- Especialidades
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Especialidad_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT e.EspecialidadId, e.Nombre, e.Descripcion, e.Activo,
           (SELECT COUNT(*) FROM dbo.Medicos m WHERE m.EspecialidadId = e.EspecialidadId AND m.Activo = 1) AS MedicosActivos
    FROM dbo.Especialidades e ORDER BY e.Nombre;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Especialidad_Guardar
    @EspecialidadId SMALLINT = NULL, @Nombre NVARCHAR(80), @Descripcion NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    IF EXISTS (SELECT 1 FROM dbo.Especialidades WHERE Nombre = @Nombre AND (@EspecialidadId IS NULL OR EspecialidadId <> @EspecialidadId))
        THROW 50710, 'Ya existe un registro con ese nombre o código.', 1;
    IF @EspecialidadId IS NULL
    BEGIN
        BEGIN TRAN;
        -- La llave no es IDENTITY, se calcula el siguiente número
        DECLARE @NuevoId SMALLINT = (SELECT ISNULL(MAX(EspecialidadId), 0) + 1 FROM dbo.Especialidades WITH (UPDLOCK, HOLDLOCK));
        INSERT dbo.Especialidades(EspecialidadId, Nombre, Descripcion, Activo) VALUES (@NuevoId, @Nombre, @Descripcion, 1);
        COMMIT;
        SELECT CONVERT(INT, @NuevoId);
        RETURN;
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.Especialidades WHERE EspecialidadId = @EspecialidadId)
        THROW 50720, 'El registro no existe.', 1;
    UPDATE dbo.Especialidades SET Nombre = @Nombre, Descripcion = @Descripcion WHERE EspecialidadId = @EspecialidadId;
    SELECT CONVERT(INT, @EspecialidadId);
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Especialidad_CambiarEstado @EspecialidadId SMALLINT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Especialidades WHERE EspecialidadId = @EspecialidadId)
        THROW 50720, 'El registro no existe.', 1;
    IF @Activo = 0 AND (EXISTS (SELECT 1 FROM dbo.Medicos WHERE EspecialidadId = @EspecialidadId AND Activo = 1)
                     OR EXISTS (SELECT 1 FROM dbo.Servicios WHERE EspecialidadId = @EspecialidadId AND Activo = 1))
        THROW 50713, 'No se puede desactivar porque tiene médicos o servicios activos asociados.', 1;
    UPDATE dbo.Especialidades SET Activo = @Activo WHERE EspecialidadId = @EspecialidadId;
END
GO

-- Médicos
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Medico_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.MedicoId, m.EspecialidadId, m.Nombre, m.Apellidos, CONCAT(m.Nombre, ' ', m.Apellidos) AS NombreCompleto,
           m.CodigoProfesional, m.CorreoContacto, m.Biografia, m.Activo, e.Nombre AS Especialidad,
           (SELECT COUNT(*) FROM dbo.Citas c WHERE c.MedicoId = m.MedicoId AND c.EstadoCitaId IN (1,2) AND c.FechaHoraInicio >= SYSDATETIME()) AS CitasFuturas,
           m.UsuarioId, u.Correo AS CorreoCuenta
    FROM dbo.Medicos m JOIN dbo.Especialidades e ON e.EspecialidadId = m.EspecialidadId
    LEFT JOIN dbo.Usuarios u ON u.UsuarioId = m.UsuarioId
    ORDER BY m.Nombre, m.Apellidos;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Medico_Guardar
    @MedicoId INT = NULL, @EspecialidadId SMALLINT, @Nombre NVARCHAR(80), @Apellidos NVARCHAR(120),
    @CodigoProfesional NVARCHAR(20), @CorreoContacto NVARCHAR(150) = NULL, @Biografia NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Especialidades WHERE EspecialidadId = @EspecialidadId AND Activo = 1)
        THROW 50715, 'La especialidad seleccionada no existe o está inactiva.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Medicos WHERE CodigoProfesional = @CodigoProfesional AND (@MedicoId IS NULL OR MedicoId <> @MedicoId))
        THROW 50710, 'Ya existe un registro con ese nombre o código.', 1;
    IF @MedicoId IS NULL
    BEGIN
        INSERT dbo.Medicos(EspecialidadId, Nombre, Apellidos, CodigoProfesional, CorreoContacto, Biografia, Activo)
        VALUES (@EspecialidadId, @Nombre, @Apellidos, @CodigoProfesional, @CorreoContacto, @Biografia, 1);
        SELECT CONVERT(INT, SCOPE_IDENTITY());
        RETURN;
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.Medicos WHERE MedicoId = @MedicoId)
        THROW 50720, 'El registro no existe.', 1;
    -- Si tiene citas pendientes no se le cambia la especialidad
    IF EXISTS (SELECT 1 FROM dbo.Medicos WHERE MedicoId = @MedicoId AND EspecialidadId <> @EspecialidadId)
       AND EXISTS (SELECT 1 FROM dbo.Citas WHERE MedicoId = @MedicoId AND EstadoCitaId IN (1,2) AND FechaHoraInicio >= SYSDATETIME())
        THROW 50716, 'No se puede cambiar la especialidad porque el médico tiene citas activas futuras.', 1;
    UPDATE dbo.Medicos SET EspecialidadId = @EspecialidadId, Nombre = @Nombre, Apellidos = @Apellidos,
           CodigoProfesional = @CodigoProfesional, CorreoContacto = @CorreoContacto, Biografia = @Biografia
     WHERE MedicoId = @MedicoId;
    SELECT @MedicoId;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Medico_CambiarEstado @MedicoId INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Medicos WHERE MedicoId = @MedicoId)
        THROW 50720, 'El registro no existe.', 1;
    IF @Activo = 0 AND EXISTS (SELECT 1 FROM dbo.Citas WHERE MedicoId = @MedicoId AND EstadoCitaId IN (1,2) AND FechaHoraInicio >= SYSDATETIME())
        THROW 50711, 'No se puede desactivar porque tiene citas activas futuras. Reprográmelas o cancélelas primero.', 1;
    IF @Activo = 1 AND NOT EXISTS (SELECT 1 FROM dbo.Medicos m JOIN dbo.Especialidades e ON e.EspecialidadId = m.EspecialidadId WHERE m.MedicoId = @MedicoId AND e.Activo = 1)
        THROW 50715, 'La especialidad seleccionada no existe o está inactiva.', 1;
    UPDATE dbo.Medicos SET Activo = @Activo WHERE MedicoId = @MedicoId;
END
GO

-- Clínicas
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Clinica_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.ClinicaId, c.Nombre, c.Provincia, c.Canton, c.DireccionExacta, c.Telefono, c.UrlMapa, c.Activo,
           (SELECT COUNT(*) FROM dbo.Citas ci WHERE ci.ClinicaId = c.ClinicaId AND ci.EstadoCitaId IN (1,2) AND ci.FechaHoraInicio >= SYSDATETIME()) AS CitasFuturas
    FROM dbo.Clinicas c ORDER BY c.Provincia, c.Nombre;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Clinica_Guardar
    @ClinicaId INT = NULL, @Nombre NVARCHAR(120), @Provincia NVARCHAR(30), @Canton NVARCHAR(60),
    @DireccionExacta NVARCHAR(250), @Telefono NVARCHAR(20) = NULL, @UrlMapa NVARCHAR(400) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Provincia NOT IN (N'San José',N'Alajuela',N'Cartago',N'Heredia',N'Guanacaste',N'Puntarenas',N'Limón')
        THROW 50717, 'Seleccione una provincia válida.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Clinicas WHERE Nombre = @Nombre AND (@ClinicaId IS NULL OR ClinicaId <> @ClinicaId))
        THROW 50710, 'Ya existe un registro con ese nombre o código.', 1;
    IF @ClinicaId IS NULL
    BEGIN
        INSERT dbo.Clinicas(Nombre, Provincia, Canton, DireccionExacta, Telefono, UrlMapa, Activo)
        VALUES (@Nombre, @Provincia, @Canton, @DireccionExacta, @Telefono, @UrlMapa, 1);
        SELECT CONVERT(INT, SCOPE_IDENTITY());
        RETURN;
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.Clinicas WHERE ClinicaId = @ClinicaId)
        THROW 50720, 'El registro no existe.', 1;
    UPDATE dbo.Clinicas SET Nombre = @Nombre, Provincia = @Provincia, Canton = @Canton, DireccionExacta = @DireccionExacta,
           Telefono = @Telefono, UrlMapa = @UrlMapa
     WHERE ClinicaId = @ClinicaId;
    SELECT @ClinicaId;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Clinica_CambiarEstado @ClinicaId INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Clinicas WHERE ClinicaId = @ClinicaId)
        THROW 50720, 'El registro no existe.', 1;
    IF @Activo = 0 AND EXISTS (SELECT 1 FROM dbo.Citas WHERE ClinicaId = @ClinicaId AND EstadoCitaId IN (1,2) AND FechaHoraInicio >= SYSDATETIME())
        THROW 50711, 'No se puede desactivar porque tiene citas activas futuras. Reprográmelas o cancélelas primero.', 1;
    UPDATE dbo.Clinicas SET Activo = @Activo WHERE ClinicaId = @ClinicaId;
END
GO

-- Servicios
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Servicio_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.ServicioId, s.EspecialidadId, s.Nombre, s.Descripcion, s.DuracionMinutos, s.PrecioReferencia, s.Activo,
           e.Nombre AS Especialidad,
           (SELECT COUNT(*) FROM dbo.Citas c WHERE c.ServicioId = s.ServicioId AND c.EstadoCitaId IN (1,2) AND c.FechaHoraInicio >= SYSDATETIME()) AS CitasFuturas
    FROM dbo.Servicios s LEFT JOIN dbo.Especialidades e ON e.EspecialidadId = s.EspecialidadId
    ORDER BY s.Nombre;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Servicio_Guardar
    @ServicioId INT = NULL, @EspecialidadId SMALLINT = NULL, @Nombre NVARCHAR(120), @Descripcion NVARCHAR(500) = NULL,
    @DuracionMinutos SMALLINT, @PrecioReferencia DECIMAL(10,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    -- Duración de 10 a 240 min en múltiplos de 5
    IF @DuracionMinutos < 10 OR @DuracionMinutos > 240 OR @DuracionMinutos % 5 <> 0 OR (@PrecioReferencia IS NOT NULL AND @PrecioReferencia < 0)
        THROW 50714, 'Revise el precio o la duración.', 1;
    IF @EspecialidadId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Especialidades WHERE EspecialidadId = @EspecialidadId AND Activo = 1)
        THROW 50715, 'La especialidad seleccionada no existe o está inactiva.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Servicios WHERE Nombre = @Nombre AND (@ServicioId IS NULL OR ServicioId <> @ServicioId))
        THROW 50710, 'Ya existe un registro con ese nombre o código.', 1;
    IF @ServicioId IS NULL
    BEGIN
        INSERT dbo.Servicios(EspecialidadId, Nombre, Descripcion, DuracionMinutos, PrecioReferencia, Activo)
        VALUES (@EspecialidadId, @Nombre, @Descripcion, @DuracionMinutos, @PrecioReferencia, 1);
        SELECT CONVERT(INT, SCOPE_IDENTITY());
        RETURN;
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.Servicios WHERE ServicioId = @ServicioId)
        THROW 50720, 'El registro no existe.', 1;
    UPDATE dbo.Servicios SET EspecialidadId = @EspecialidadId, Nombre = @Nombre, Descripcion = @Descripcion,
           DuracionMinutos = @DuracionMinutos, PrecioReferencia = @PrecioReferencia
     WHERE ServicioId = @ServicioId;
    SELECT @ServicioId;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Servicio_CambiarEstado @ServicioId INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Servicios WHERE ServicioId = @ServicioId)
        THROW 50720, 'El registro no existe.', 1;
    IF @Activo = 0 AND EXISTS (SELECT 1 FROM dbo.Citas WHERE ServicioId = @ServicioId AND EstadoCitaId IN (1,2) AND FechaHoraInicio >= SYSDATETIME())
        THROW 50711, 'No se puede desactivar porque tiene citas activas futuras. Reprográmelas o cancélelas primero.', 1;
    UPDATE dbo.Servicios SET Activo = @Activo WHERE ServicioId = @ServicioId;
END
GO

-- Paquetes
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Paquete_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.PaqueteId, p.Nombre, p.Descripcion, p.PrecioReferencia, p.Activo,
           (SELECT STRING_AGG(CONVERT(NVARCHAR(10), ps.ServicioId), ',') FROM dbo.PaquetesServicios ps WHERE ps.PaqueteId = p.PaqueteId) AS ServiciosIds,
           (SELECT STRING_AGG(s.Nombre, N', ') FROM dbo.PaquetesServicios ps JOIN dbo.Servicios s ON s.ServicioId = ps.ServicioId WHERE ps.PaqueteId = p.PaqueteId) AS ServiciosIncluidos
    FROM dbo.PaquetesMedicos p ORDER BY p.Nombre;
END
GO
-- @ServiciosIds viene separado por comas, ej: '1,3'
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Paquete_Guardar
    @PaqueteId INT = NULL, @Nombre NVARCHAR(120), @Descripcion NVARCHAR(500) = NULL,
    @PrecioReferencia DECIMAL(10,2), @ServiciosIds NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    IF @PrecioReferencia < 0 THROW 50714, 'Revise el precio o la duración.', 1;
    IF EXISTS (SELECT 1 FROM dbo.PaquetesMedicos WHERE Nombre = @Nombre AND (@PaqueteId IS NULL OR PaqueteId <> @PaqueteId))
        THROW 50710, 'Ya existe un registro con ese nombre o código.', 1;
    IF @PaqueteId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.PaquetesMedicos WHERE PaqueteId = @PaqueteId)
        THROW 50720, 'El registro no existe.', 1;

    DECLARE @Servicios TABLE (ServicioId INT PRIMARY KEY);
    INSERT @Servicios(ServicioId)
    SELECT DISTINCT TRY_CONVERT(INT, value) FROM STRING_SPLIT(ISNULL(@ServiciosIds, ''), ',')
    WHERE TRY_CONVERT(INT, value) IS NOT NULL;
    IF EXISTS (SELECT 1 FROM @Servicios t WHERE NOT EXISTS (SELECT 1 FROM dbo.Servicios s WHERE s.ServicioId = t.ServicioId AND s.Activo = 1))
        THROW 50718, 'Alguno de los servicios seleccionados no existe o está inactivo.', 1;

    BEGIN TRAN;
    IF @PaqueteId IS NULL
    BEGIN
        INSERT dbo.PaquetesMedicos(Nombre, Descripcion, PrecioReferencia, Activo) VALUES (@Nombre, @Descripcion, @PrecioReferencia, 1);
        SET @PaqueteId = SCOPE_IDENTITY();
    END
    ELSE
        UPDATE dbo.PaquetesMedicos SET Nombre = @Nombre, Descripcion = @Descripcion, PrecioReferencia = @PrecioReferencia WHERE PaqueteId = @PaqueteId;

    DELETE dbo.PaquetesServicios WHERE PaqueteId = @PaqueteId AND ServicioId NOT IN (SELECT ServicioId FROM @Servicios);
    INSERT dbo.PaquetesServicios(PaqueteId, ServicioId, Cantidad)
    SELECT @PaqueteId, t.ServicioId, 1 FROM @Servicios t
    WHERE NOT EXISTS (SELECT 1 FROM dbo.PaquetesServicios ps WHERE ps.PaqueteId = @PaqueteId AND ps.ServicioId = t.ServicioId);
    COMMIT;
    SELECT @PaqueteId;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Paquete_CambiarEstado @PaqueteId INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.PaquetesMedicos WHERE PaqueteId = @PaqueteId)
        THROW 50720, 'El registro no existe.', 1;
    UPDATE dbo.PaquetesMedicos SET Activo = @Activo WHERE PaqueteId = @PaqueteId;
END
GO

-- Horarios
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Horario_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT h.HorarioId, h.MedicoId, h.ClinicaId, h.DiaSemana, h.HoraInicio, h.HoraFin, h.Activo,
           CONCAT(m.Nombre, ' ', m.Apellidos) AS Medico, c.Nombre AS Clinica
    FROM dbo.HorariosAtencion h
    JOIN dbo.Medicos m ON m.MedicoId = h.MedicoId
    JOIN dbo.Clinicas c ON c.ClinicaId = h.ClinicaId
    ORDER BY m.Nombre, m.Apellidos, h.DiaSemana, h.HoraInicio;
END
GO
-- Valida que no choque con otro horario del mismo médico
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Horario_Guardar
    @HorarioId INT = NULL, @MedicoId INT, @ClinicaId INT, @DiaSemana TINYINT, @HoraInicio TIME(0), @HoraFin TIME(0)
AS
BEGIN
    SET NOCOUNT ON;
    IF @DiaSemana NOT BETWEEN 1 AND 7 OR @HoraFin <= @HoraInicio
        THROW 50712, 'La franja se traslapa con otra o tiene horas inválidas.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Medicos WHERE MedicoId = @MedicoId AND Activo = 1)
        THROW 50719, 'El médico o la clínica seleccionados no existen o están inactivos.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Clinicas WHERE ClinicaId = @ClinicaId AND Activo = 1)
        THROW 50719, 'El médico o la clínica seleccionados no existen o están inactivos.', 1;
    IF EXISTS (SELECT 1 FROM dbo.HorariosAtencion
               WHERE MedicoId = @MedicoId AND DiaSemana = @DiaSemana AND Activo = 1
                 AND (@HorarioId IS NULL OR HorarioId <> @HorarioId)
                 AND HoraInicio < @HoraFin AND HoraFin > @HoraInicio)
        THROW 50712, 'El horario se traslapa con otra franja del mismo médico.', 1;
    -- UQ_Horarios también cuenta los horarios inactivos
    IF EXISTS (SELECT 1 FROM dbo.HorariosAtencion
               WHERE MedicoId = @MedicoId AND DiaSemana = @DiaSemana AND HoraInicio = @HoraInicio
                 AND (@HorarioId IS NULL OR HorarioId <> @HorarioId))
        THROW 50710, 'Ya existe una franja inactiva con esa hora de inicio para el médico. Actívela o edítela.', 1;

    IF @HorarioId IS NULL
    BEGIN
        INSERT dbo.HorariosAtencion(MedicoId, ClinicaId, DiaSemana, HoraInicio, HoraFin, Activo)
        VALUES (@MedicoId, @ClinicaId, @DiaSemana, @HoraInicio, @HoraFin, 1);
        SELECT CONVERT(INT, SCOPE_IDENTITY());
        RETURN;
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.HorariosAtencion WHERE HorarioId = @HorarioId)
        THROW 50720, 'El registro no existe.', 1;
    UPDATE dbo.HorariosAtencion SET MedicoId = @MedicoId, ClinicaId = @ClinicaId, DiaSemana = @DiaSemana,
           HoraInicio = @HoraInicio, HoraFin = @HoraFin
     WHERE HorarioId = @HorarioId;
    SELECT @HorarioId;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Horario_CambiarEstado @HorarioId INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON; SET DATEFIRST 1;
    DECLARE @MedicoId INT, @ClinicaId INT, @Dia TINYINT, @Inicio TIME(0), @Fin TIME(0);
    SELECT @MedicoId = MedicoId, @ClinicaId = ClinicaId, @Dia = DiaSemana, @Inicio = HoraInicio, @Fin = HoraFin
    FROM dbo.HorariosAtencion WHERE HorarioId = @HorarioId;
    IF @MedicoId IS NULL THROW 50720, 'El registro no existe.', 1;

    -- No se desactiva si hay citas pendientes en ese horario
    IF @Activo = 0 AND EXISTS (SELECT 1 FROM dbo.Citas
                               WHERE MedicoId = @MedicoId AND ClinicaId = @ClinicaId AND EstadoCitaId IN (1,2)
                                 AND FechaHoraInicio >= SYSDATETIME()
                                 AND DATEPART(WEEKDAY, FechaHoraInicio) = @Dia
                                 AND CAST(FechaHoraInicio AS TIME) >= @Inicio AND CAST(FechaHoraInicio AS TIME) < @Fin)
        THROW 50711, 'No se puede desactivar porque tiene citas activas futuras. Reprográmelas o cancélelas primero.', 1;
    IF @Activo = 1 AND EXISTS (SELECT 1 FROM dbo.HorariosAtencion
                               WHERE MedicoId = @MedicoId AND DiaSemana = @Dia AND Activo = 1 AND HorarioId <> @HorarioId
                                 AND HoraInicio < @Fin AND HoraFin > @Inicio)
        THROW 50712, 'El horario se traslapa con otra franja del mismo médico.', 1;
    UPDATE dbo.HorariosAtencion SET Activo = @Activo WHERE HorarioId = @HorarioId;
END
GO

-- Administración: citas

CREATE OR ALTER PROCEDURE dbo.sp_Admin_Cita_Listar
    @Desde DATE = NULL, @Hasta DATE = NULL, @ClinicaId INT = NULL, @MedicoId INT = NULL, @EstadoCitaId TINYINT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.CitaId, c.MedicoId, c.ClinicaId, c.ServicioId, c.FechaHoraInicio, c.FechaHoraFin, c.EstadoCitaId, e.Nombre AS Estado,
           s.Nombre AS Servicio, cl.Nombre AS Clinica, CONCAT(m.Nombre, ' ', m.Apellidos) AS Medico,
           CONCAT(u.Nombre, ' ', u.Apellidos) AS Paciente, u.Correo AS CorreoPaciente, c.MotivoConsulta
    FROM dbo.Citas c
    JOIN dbo.EstadosCita e ON e.EstadoCitaId = c.EstadoCitaId
    JOIN dbo.Servicios s ON s.ServicioId = c.ServicioId
    JOIN dbo.Clinicas cl ON cl.ClinicaId = c.ClinicaId
    JOIN dbo.Medicos m ON m.MedicoId = c.MedicoId
    JOIN dbo.Pacientes p ON p.PacienteId = c.PacienteId
    JOIN dbo.Usuarios u ON u.UsuarioId = p.UsuarioId
    WHERE (@Desde IS NULL OR c.FechaHoraInicio >= @Desde)
      AND (@Hasta IS NULL OR c.FechaHoraInicio < DATEADD(DAY, 1, CAST(@Hasta AS DATETIME2(0))))
      AND (@ClinicaId IS NULL OR c.ClinicaId = @ClinicaId)
      AND (@MedicoId IS NULL OR c.MedicoId = @MedicoId)
      AND (@EstadoCitaId IS NULL OR c.EstadoCitaId = @EstadoCitaId)
    ORDER BY c.FechaHoraInicio;
END
GO

-- Asistencia: 4 = Atendida, 5 = No asistió. Solo después de la hora de la cita
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Cita_CambiarEstado
    @CitaId INT, @EstadoCitaId TINYINT, @UsuarioId INT, @Observacion NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Estado TINYINT, @Inicio DATETIME2(0);
    SELECT @Estado = EstadoCitaId, @Inicio = FechaHoraInicio FROM dbo.Citas WHERE CitaId = @CitaId;
    IF @Estado IS NULL THROW 50801, 'No encontramos esa cita.', 1;
    IF @EstadoCitaId NOT IN (4, 5) THROW 50804, 'Solo puede registrar la cita como Atendida o No asistió.', 1;
    IF @Estado NOT IN (1, 2) THROW 50802, 'Esta cita ya no puede modificarse porque fue cancelada o atendida.', 1;
    IF @Inicio > SYSDATETIME() THROW 50803, 'Solo puede registrar la asistencia después de la hora de inicio de la cita.', 1;

    BEGIN TRAN;
    UPDATE dbo.Citas SET EstadoCitaId = @EstadoCitaId, FechaActualizacion = SYSDATETIME() WHERE CitaId = @CitaId;
    INSERT dbo.HistorialEstadosCita(CitaId, EstadoAnteriorId, EstadoNuevoId, FechaHoraAnterior, FechaHoraNueva, UsuarioId, Observacion)
    VALUES (@CitaId, @Estado, @EstadoCitaId, @Inicio, @Inicio, @UsuarioId, ISNULL(@Observacion, N'Registro de asistencia'));
    COMMIT;
END
GO

-- Panel y auditoría

CREATE OR ALTER PROCEDURE dbo.sp_Admin_Dashboard
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
      (SELECT COUNT(*) FROM dbo.Usuarios WHERE Activo = 1) AS UsuariosActivos,
      (SELECT COUNT(*) FROM dbo.Pacientes) AS Pacientes,
      (SELECT COUNT(*) FROM dbo.Citas WHERE EstadoCitaId IN (1,2) AND FechaHoraInicio >= SYSDATETIME()) AS CitasFuturas,
      (SELECT COUNT(*) FROM dbo.Citas WHERE EstadoCitaId IN (1,2) AND CAST(FechaHoraInicio AS DATE) = CAST(SYSDATETIME() AS DATE)) AS CitasHoy,
      (SELECT COUNT(*) FROM dbo.Medicos WHERE Activo = 1) AS MedicosActivos,
      (SELECT COUNT(*) FROM dbo.Clinicas WHERE Activo = 1) AS ClinicasActivas,
      (SELECT COUNT(*) FROM dbo.Notificaciones WHERE Estado = N'Fallida' AND FechaCreacion >= DATEADD(DAY, -7, SYSDATETIME())) AS NotificacionesFallidas7Dias,
      (SELECT COUNT(*) FROM dbo.RegistroErrores WHERE FechaHoraUtc >= DATEADD(DAY, -7, SYSUTCDATETIME())) AS ErroresUltimos7Dias;

    -- Citas por estado para el panel
    SELECT e.Nombre AS Estado, COUNT(c.CitaId) AS Cantidad
    FROM dbo.EstadosCita e LEFT JOIN dbo.Citas c ON c.EstadoCitaId = e.EstadoCitaId
    GROUP BY e.EstadoCitaId, e.Nombre ORDER BY e.EstadoCitaId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Admin_Notificacion_Listar @Top INT = 100
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Top) NotificacionId, CitaId, Tipo, CorreoDestino, Asunto, Estado, Intentos, FechaCreacion, FechaEnvio, DetalleError
    FROM dbo.Notificaciones ORDER BY NotificacionId DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Admin_Error_Listar @Top INT = 100
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Top) ErrorId, FechaHoraUtc, Aplicacion, CorrelacionId, UsuarioId, MetodoHttp, Ruta, CodigoEstado, TipoExcepcion, Mensaje
    FROM dbo.RegistroErrores ORDER BY ErrorId DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_EstadoCita_Listar
AS BEGIN SET NOCOUNT ON; SELECT EstadoCitaId, Nombre, EsActiva FROM dbo.EstadosCita ORDER BY EstadoCitaId; END
GO

-- Recordatorios: se agrega el tipo RecordatorioCita (sirve también para bases ya creadas)
IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Notificaciones_Tipo' AND parent_object_id = OBJECT_ID('dbo.Notificaciones'))
    ALTER TABLE dbo.Notificaciones DROP CONSTRAINT CK_Notificaciones_Tipo;
GO
ALTER TABLE dbo.Notificaciones WITH CHECK ADD CONSTRAINT CK_Notificaciones_Tipo
    CHECK (Tipo IN (N'ConfirmacionCita',N'ReprogramacionCita',N'CancelacionCita',N'RecuperacionContrasena',N'CambioContrasena',N'RecordatorioCita'));
GO

-- Citas de las próximas horas que todavía no tienen recordatorio
CREATE OR ALTER PROCEDURE dbo.sp_Cita_ListarParaRecordatorio @HorasAntes INT = 24
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.CitaId
    FROM dbo.Citas c
    JOIN dbo.Pacientes p ON p.PacienteId = c.PacienteId
    JOIN dbo.Usuarios u ON u.UsuarioId = p.UsuarioId AND u.Activo = 1
    WHERE c.EstadoCitaId IN (1, 2)
      AND c.FechaHoraInicio > SYSDATETIME()
      AND c.FechaHoraInicio <= DATEADD(HOUR, @HorasAntes, SYSDATETIME())
      AND NOT EXISTS (SELECT 1 FROM dbo.Notificaciones n WHERE n.CitaId = c.CitaId AND n.Tipo = N'RecordatorioCita')
    ORDER BY c.FechaHoraInicio;
END
GO

-- Médicos: cuentas, agenda y bloqueos de horario

-- Cuentas de prueba para los tres médicos (clave Medico12345)
DECLARE @Hash NVARCHAR(256) = N'$2a$12$CPhG2JYaYyD2SMjSlTRP2OHhrJYS8b/Ko4/JEqd8lVyZYM1ZW3WD.';
DECLARE @Cuentas TABLE(Codigo NVARCHAR(20), Correo NVARCHAR(150));
INSERT @Cuentas VALUES (N'MED-1001', N'andrea.vargas@medifast.cr'), (N'MED-2001', N'carlos.jimenez@medifast.cr'), (N'MED-3001', N'maria.quesada@medifast.cr');
INSERT dbo.Usuarios(Nombre, Apellidos, Correo, ContrasenaHash, Activo)
SELECT m.Nombre, m.Apellidos, c.Correo, @Hash, 1
FROM @Cuentas c JOIN dbo.Medicos m ON m.CodigoProfesional = c.Codigo
WHERE NOT EXISTS (SELECT 1 FROM dbo.Usuarios u WHERE u.Correo = c.Correo);
UPDATE m SET UsuarioId = u.UsuarioId
FROM dbo.Medicos m JOIN @Cuentas c ON c.Codigo = m.CodigoProfesional JOIN dbo.Usuarios u ON u.Correo = c.Correo
WHERE m.UsuarioId IS NULL AND NOT EXISTS (SELECT 1 FROM dbo.Medicos x WHERE x.UsuarioId = u.UsuarioId);
INSERT dbo.UsuariosRoles(UsuarioId, RolId)
SELECT m.UsuarioId, 3 FROM dbo.Medicos m
WHERE m.UsuarioId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.UsuariosRoles ur WHERE ur.UsuarioId = m.UsuarioId AND ur.RolId = 3);
GO

-- Datos del médico que inició sesión
CREATE OR ALTER PROCEDURE dbo.sp_Medico_ObtenerPorUsuario @UsuarioId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.MedicoId, m.EspecialidadId, CONCAT(m.Nombre, ' ', m.Apellidos) AS NombreCompleto, m.CodigoProfesional,
           e.Nombre AS Especialidad, m.Activo
    FROM dbo.Medicos m JOIN dbo.Especialidades e ON e.EspecialidadId = m.EspecialidadId
    WHERE m.UsuarioId = @UsuarioId;
END
GO

-- Citas del médico en un rango de fechas
CREATE OR ALTER PROCEDURE dbo.sp_Medico_Agenda
    @UsuarioId INT, @Desde DATE, @Hasta DATE, @EstadoCitaId TINYINT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @MedicoId INT = (SELECT MedicoId FROM dbo.Medicos WHERE UsuarioId = @UsuarioId AND Activo = 1);
    IF @MedicoId IS NULL THROW 50901, 'Su cuenta no está vinculada a un médico activo.', 1;
    IF @Hasta < @Desde OR DATEDIFF(DAY, @Desde, @Hasta) > 92 THROW 50909, 'Seleccione un rango de fechas de hasta 3 meses.', 1;
    SELECT c.CitaId, c.FechaHoraInicio, c.FechaHoraFin, c.EstadoCitaId, e.Nombre AS Estado,
           s.Nombre AS Servicio, cl.Nombre AS Clinica, CONCAT(u.Nombre, ' ', u.Apellidos) AS Paciente,
           u.Correo AS CorreoPaciente, u.Telefono AS TelefonoPaciente, c.MotivoConsulta
    FROM dbo.Citas c
    JOIN dbo.EstadosCita e ON e.EstadoCitaId = c.EstadoCitaId
    JOIN dbo.Servicios s ON s.ServicioId = c.ServicioId
    JOIN dbo.Clinicas cl ON cl.ClinicaId = c.ClinicaId
    JOIN dbo.Pacientes p ON p.PacienteId = c.PacienteId
    JOIN dbo.Usuarios u ON u.UsuarioId = p.UsuarioId
    WHERE c.MedicoId = @MedicoId
      AND c.FechaHoraInicio >= @Desde
      AND c.FechaHoraInicio < DATEADD(DAY, 1, CAST(@Hasta AS DATETIME2(0)))
      AND (@EstadoCitaId IS NULL OR c.EstadoCitaId = @EstadoCitaId)
    ORDER BY c.FechaHoraInicio;
END
GO

-- Franjas de atención del médico
CREATE OR ALTER PROCEDURE dbo.sp_Medico_Horario @UsuarioId INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @MedicoId INT = (SELECT MedicoId FROM dbo.Medicos WHERE UsuarioId = @UsuarioId AND Activo = 1);
    IF @MedicoId IS NULL THROW 50901, 'Su cuenta no está vinculada a un médico activo.', 1;
    SELECT h.HorarioId, h.ClinicaId, c.Nombre AS Clinica, h.DiaSemana, h.HoraInicio, h.HoraFin
    FROM dbo.HorariosAtencion h JOIN dbo.Clinicas c ON c.ClinicaId = h.ClinicaId
    WHERE h.MedicoId = @MedicoId AND h.Activo = 1 AND c.Activo = 1
    ORDER BY h.DiaSemana, h.HoraInicio;
END
GO

-- Bloqueos activos que se cruzan con el rango (sin rango: de hoy en adelante)
CREATE OR ALTER PROCEDURE dbo.sp_Medico_Bloqueo_Listar @UsuarioId INT, @Desde DATE = NULL, @Hasta DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @MedicoId INT = (SELECT MedicoId FROM dbo.Medicos WHERE UsuarioId = @UsuarioId AND Activo = 1);
    IF @MedicoId IS NULL THROW 50901, 'Su cuenta no está vinculada a un médico activo.', 1;
    DECLARE @Inicio DATETIME2(0) = CAST(ISNULL(@Desde, CAST(SYSDATETIME() AS DATE)) AS DATETIME2(0));
    SELECT BloqueoId, FechaHoraInicio, FechaHoraFin, Motivo, FechaCreacion
    FROM dbo.BloqueosHorario
    WHERE MedicoId = @MedicoId AND Activo = 1
      AND FechaHoraFin > @Inicio
      AND (@Hasta IS NULL OR FechaHoraInicio < DATEADD(DAY, 1, CAST(@Hasta AS DATETIME2(0))))
    ORDER BY FechaHoraInicio;
END
GO

-- No se puede bloquear un rango que ya tiene citas: primero se reprograman
CREATE OR ALTER PROCEDURE dbo.sp_Medico_Bloqueo_Crear
    @UsuarioId INT, @FechaHoraInicio DATETIME2(0), @FechaHoraFin DATETIME2(0), @Motivo NVARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @MedicoId INT = (SELECT MedicoId FROM dbo.Medicos WHERE UsuarioId = @UsuarioId AND Activo = 1);
    IF @MedicoId IS NULL THROW 50901, 'Su cuenta no está vinculada a un médico activo.', 1;
    IF @FechaHoraFin <= @FechaHoraInicio THROW 50902, 'La hora final debe ser posterior a la hora inicial.', 1;
    IF @FechaHoraInicio < SYSDATETIME() THROW 50903, 'Solo puede bloquear horarios futuros.', 1;
    IF DATEDIFF(MINUTE, @FechaHoraInicio, @FechaHoraFin) > 14 * 24 * 60 THROW 50904, 'Un bloqueo puede durar como máximo 14 días.', 1;
    IF EXISTS (SELECT 1 FROM dbo.BloqueosHorario WHERE MedicoId = @MedicoId AND Activo = 1 AND FechaHoraInicio < @FechaHoraFin AND FechaHoraFin > @FechaHoraInicio)
        THROW 50905, 'Ya tiene un bloqueo que se cruza con ese horario.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Citas WHERE MedicoId = @MedicoId AND EstadoCitaId IN (1,2) AND FechaHoraInicio < @FechaHoraFin AND FechaHoraFin > @FechaHoraInicio)
        THROW 50906, 'Tiene citas agendadas en ese horario. Pida al administrador que las reprograme antes de bloquearlo.', 1;
    INSERT dbo.BloqueosHorario(MedicoId, FechaHoraInicio, FechaHoraFin, Motivo, UsuarioId)
    VALUES (@MedicoId, @FechaHoraInicio, @FechaHoraFin, @Motivo, @UsuarioId);
    SELECT CONVERT(INT, SCOPE_IDENTITY());
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Medico_Bloqueo_Eliminar @UsuarioId INT, @BloqueoId INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @MedicoId INT = (SELECT MedicoId FROM dbo.Medicos WHERE UsuarioId = @UsuarioId AND Activo = 1);
    IF @MedicoId IS NULL THROW 50901, 'Su cuenta no está vinculada a un médico activo.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.BloqueosHorario WHERE BloqueoId = @BloqueoId AND MedicoId = @MedicoId AND Activo = 1)
        THROW 50907, 'No encontramos ese bloqueo en su agenda.', 1;
    UPDATE dbo.BloqueosHorario SET Activo = 0 WHERE BloqueoId = @BloqueoId;
END
GO

-- Asistencia de una cita propia: 4 = Atendida, 5 = No asistió
CREATE OR ALTER PROCEDURE dbo.sp_Medico_Cita_RegistrarAsistencia
    @UsuarioId INT, @CitaId INT, @EstadoCitaId TINYINT, @Observacion NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @MedicoId INT = (SELECT MedicoId FROM dbo.Medicos WHERE UsuarioId = @UsuarioId AND Activo = 1);
    IF @MedicoId IS NULL THROW 50901, 'Su cuenta no está vinculada a un médico activo.', 1;
    DECLARE @Estado TINYINT, @Inicio DATETIME2(0);
    SELECT @Estado = EstadoCitaId, @Inicio = FechaHoraInicio FROM dbo.Citas WHERE CitaId = @CitaId AND MedicoId = @MedicoId;
    IF @Estado IS NULL THROW 50908, 'No encontramos esa cita en su agenda.', 1;
    IF @EstadoCitaId NOT IN (4, 5) THROW 50804, 'Solo puede registrar la cita como Atendida o No asistió.', 1;
    IF @Estado NOT IN (1, 2) THROW 50802, 'Esta cita ya no puede modificarse porque fue cancelada o atendida.', 1;
    IF @Inicio > SYSDATETIME() THROW 50803, 'Solo puede registrar la asistencia después de la hora de inicio de la cita.', 1;
    BEGIN TRAN;
    UPDATE dbo.Citas SET EstadoCitaId = @EstadoCitaId, FechaActualizacion = SYSDATETIME() WHERE CitaId = @CitaId;
    INSERT dbo.HistorialEstadosCita(CitaId, EstadoAnteriorId, EstadoNuevoId, FechaHoraAnterior, FechaHoraNueva, UsuarioId, Observacion)
    VALUES (@CitaId, @Estado, @EstadoCitaId, @Inicio, @Inicio, @UsuarioId, ISNULL(@Observacion, N'Asistencia registrada por el médico'));
    COMMIT;
END
GO

-- Números del panel del médico
CREATE OR ALTER PROCEDURE dbo.sp_Medico_Resumen @UsuarioId INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @MedicoId INT = (SELECT MedicoId FROM dbo.Medicos WHERE UsuarioId = @UsuarioId AND Activo = 1);
    IF @MedicoId IS NULL THROW 50901, 'Su cuenta no está vinculada a un médico activo.', 1;
    DECLARE @Hoy DATE = CAST(SYSDATETIME() AS DATE);
    SELECT
      (SELECT COUNT(*) FROM dbo.Citas WHERE MedicoId = @MedicoId AND EstadoCitaId IN (1,2) AND CAST(FechaHoraInicio AS DATE) = @Hoy) AS CitasHoy,
      (SELECT COUNT(*) FROM dbo.Citas WHERE MedicoId = @MedicoId AND EstadoCitaId IN (1,2) AND FechaHoraInicio >= SYSDATETIME() AND FechaHoraInicio < DATEADD(DAY, 7, CAST(@Hoy AS DATETIME2(0)))) AS CitasProximos7Dias,
      (SELECT COUNT(*) FROM dbo.Citas WHERE MedicoId = @MedicoId AND EstadoCitaId IN (1,2) AND FechaHoraInicio <= SYSDATETIME()) AS PendientesAsistencia,
      (SELECT COUNT(*) FROM dbo.Citas WHERE MedicoId = @MedicoId AND EstadoCitaId = 4 AND YEAR(FechaHoraInicio) = YEAR(@Hoy) AND MONTH(FechaHoraInicio) = MONTH(@Hoy)) AS AtendidasMes,
      (SELECT COUNT(*) FROM dbo.BloqueosHorario WHERE MedicoId = @MedicoId AND Activo = 1 AND FechaHoraFin > SYSDATETIME()) AS BloqueosProximos;
END
GO

-- El administrador vincula un médico con una cuenta existente o le crea una
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Medico_VincularCuenta
    @MedicoId INT, @Correo NVARCHAR(150), @ContrasenaHash NVARCHAR(256) = NULL
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Nombre NVARCHAR(80), @Apellidos NVARCHAR(120), @Anterior INT, @UsuarioId INT, @Activo BIT;
    SELECT @Nombre = Nombre, @Apellidos = Apellidos, @Anterior = UsuarioId FROM dbo.Medicos WHERE MedicoId = @MedicoId;
    IF @Nombre IS NULL THROW 50720, 'El registro no existe.', 1;
    SELECT @UsuarioId = UsuarioId, @Activo = Activo FROM dbo.Usuarios WHERE Correo = @Correo;
    IF @UsuarioId IS NULL AND @ContrasenaHash IS NULL
        THROW 50721, 'No existe una cuenta con ese correo. Escriba una contraseña inicial para crearla.', 1;
    IF @UsuarioId IS NOT NULL AND @Activo = 0
        THROW 50722, 'Esa cuenta está desactivada. Actívela primero en Usuarios.', 1;
    IF @UsuarioId IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.Medicos WHERE UsuarioId = @UsuarioId AND MedicoId <> @MedicoId)
        THROW 50723, 'Esa cuenta ya está vinculada a otro médico.', 1;

    BEGIN TRAN;
    IF @UsuarioId IS NULL
    BEGIN
        INSERT dbo.Usuarios(Nombre, Apellidos, Correo, ContrasenaHash, Activo) VALUES (@Nombre, @Apellidos, @Correo, @ContrasenaHash, 1);
        SET @UsuarioId = CONVERT(INT, SCOPE_IDENTITY());
    END
    IF @Anterior IS NOT NULL AND @Anterior <> @UsuarioId
        DELETE dbo.UsuariosRoles WHERE UsuarioId = @Anterior AND RolId = 3;
    UPDATE dbo.Medicos SET UsuarioId = @UsuarioId WHERE MedicoId = @MedicoId;
    IF NOT EXISTS (SELECT 1 FROM dbo.UsuariosRoles WHERE UsuarioId = @UsuarioId AND RolId = 3)
        INSERT dbo.UsuariosRoles(UsuarioId, RolId) VALUES (@UsuarioId, 3);
    COMMIT;
    SELECT @UsuarioId;
END
GO

-- Quita la cuenta del médico. Si no le queda otro rol, la cuenta se desactiva
CREATE OR ALTER PROCEDURE dbo.sp_Admin_Medico_DesvincularCuenta @MedicoId INT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Medicos WHERE MedicoId = @MedicoId) THROW 50720, 'El registro no existe.', 1;
    DECLARE @UsuarioId INT = (SELECT UsuarioId FROM dbo.Medicos WHERE MedicoId = @MedicoId);
    IF @UsuarioId IS NULL THROW 50724, 'Este médico no tiene una cuenta vinculada.', 1;
    BEGIN TRAN;
    UPDATE dbo.Medicos SET UsuarioId = NULL WHERE MedicoId = @MedicoId;
    DELETE dbo.UsuariosRoles WHERE UsuarioId = @UsuarioId AND RolId = 3;
    IF NOT EXISTS (SELECT 1 FROM dbo.UsuariosRoles WHERE UsuarioId = @UsuarioId)
        UPDATE dbo.Usuarios SET Activo = 0, FechaActualizacion = SYSDATETIME() WHERE UsuarioId = @UsuarioId;
    COMMIT;
END
GO

PRINT 'Base de datos MediFast lista.';
PRINT 'Administrador de prueba: admin@medifast.cr / Admin12345';
PRINT N'Médicos de prueba: andrea.vargas@medifast.cr, carlos.jimenez@medifast.cr, maria.quesada@medifast.cr / Medico12345';
GO
