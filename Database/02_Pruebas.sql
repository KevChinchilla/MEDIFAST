/* MediFast - Pruebas de la base de datos
   Ejecutar después de 01_MediFast_DB.sql.
   Crea datos de prueba, revisa los procedimientos y al final borra esos datos.
   Todas las filas deben salir OK. */
USE MediFast;
GO
-- Si falta el 01 actualizado no se ejecuta nada
IF OBJECT_ID('dbo.sp_Medico_Agenda', 'P') IS NULL
BEGIN
    RAISERROR(N'Primero ejecute 01_MediFast_DB.sql completo.', 16, 1);
    SET NOEXEC ON;
END
GO
SET NOCOUNT ON;
SET DATEFIRST 1;

IF OBJECT_ID('tempdb..#R') IS NOT NULL DROP TABLE #R;
CREATE TABLE #R (Id INT IDENTITY(1,1), Prueba NVARCHAR(200), Esperado NVARCHAR(100), Obtenido NVARCHAR(400), Resultado AS (CASE WHEN Esperado = Obtenido THEN N'OK' ELSE N'FALLA' END));

DECLARE @Sufijo NVARCHAR(8) = LEFT(REPLACE(CONVERT(NVARCHAR(36), NEWID()), '-', ''), 8);
DECLARE @AdminId INT = (SELECT TOP 1 u.UsuarioId FROM dbo.Usuarios u JOIN dbo.UsuariosRoles ur ON ur.UsuarioId = u.UsuarioId AND ur.RolId = 2 WHERE u.Activo = 1 ORDER BY u.UsuarioId);
DECLARE @Ids TABLE (Id INT);
DECLARE @EspId INT, @MedicoId INT, @ServicioId INT, @ClinicaId INT, @HorarioId INT, @PaqueteId INT,
        @UsuarioPacienteId INT, @PacienteId INT, @CitaId INT, @CitaPasadaId INT, @Slot DATETIME2(0), @Dia TINYINT, @Manana DATE,
        @UsuarioMedicoId INT, @BloqueoId INT, @CitaMedicoId INT, @CitaMedicoPasadaId INT;
DECLARE @CorreoMedico NVARCHAR(150) = CONCAT(N'medico.', @Sufijo, N'@medifast.test');
DECLARE @Correo NVARCHAR(150) = CONCAT(N'prueba.', @Sufijo, N'@medifast.test');
SET @ClinicaId = (SELECT TOP 1 ClinicaId FROM dbo.Clinicas WHERE Activo = 1 ORDER BY ClinicaId);
SET @Manana = DATEADD(DAY, 1, CAST(SYSDATETIME() AS DATE));
SET @Dia = DATEPART(WEEKDAY, @Manana);

-- 1. Usuarios
BEGIN TRY EXEC dbo.sp_Admin_Usuario_CambiarEstado @UsuarioId = @AdminId, @Activo = 0, @AdminUsuarioId = @AdminId;
      INSERT #R VALUES (N'No desactivar la propia cuenta', N'50701', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'No desactivar la propia cuenta', N'50701', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

BEGIN TRY EXEC dbo.sp_Admin_Usuario_AsignarRol @UsuarioId = @AdminId, @RolId = 2, @Asignar = 0, @AdminUsuarioId = @AdminId;
      INSERT #R VALUES (N'No retirarse a sí mismo el rol Administrador', N'50703', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'No retirarse a sí mismo el rol Administrador', N'50703', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

-- Paciente de prueba
DELETE @Ids;
INSERT @Ids EXEC dbo.sp_Usuario_Registrar @Nombre = N'Prueba', @Apellidos = N'Avance Tres', @Correo = @Correo, @Telefono = N'8888-0000',
     @ContrasenaHash = N'$2a$12$HBqBPxk1D05siZFnQlEwbuJwYDllvXd2U5j6tAKabj6zX30GXvTzS', @TipoIdentificacion = N'Pasaporte', @Identificacion = @Sufijo;
SELECT @UsuarioPacienteId = Id FROM @Ids;
SELECT @PacienteId = PacienteId FROM dbo.Pacientes WHERE UsuarioId = @UsuarioPacienteId;
INSERT #R VALUES (N'Registrar paciente de prueba', N'creado', CASE WHEN @PacienteId IS NOT NULL THEN N'creado' ELSE N'no creado' END);

BEGIN TRY EXEC dbo.sp_Admin_Usuario_AsignarRol @UsuarioId = @UsuarioPacienteId, @RolId = 1, @Asignar = 0, @AdminUsuarioId = @AdminId;
      INSERT #R VALUES (N'El usuario conserva al menos un rol', N'50704', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'El usuario conserva al menos un rol', N'50704', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

EXEC dbo.sp_Admin_Usuario_CambiarEstado @UsuarioId = @UsuarioPacienteId, @Activo = 0, @AdminUsuarioId = @AdminId;
INSERT #R SELECT N'Desactivar otra cuenta', N'0', CONVERT(NVARCHAR(5), CONVERT(INT, Activo)) FROM dbo.Usuarios WHERE UsuarioId = @UsuarioPacienteId;
EXEC dbo.sp_Admin_Usuario_CambiarEstado @UsuarioId = @UsuarioPacienteId, @Activo = 1, @AdminUsuarioId = @AdminId;

-- 2. Catálogos
DELETE @Ids;
DECLARE @NombreEspNueva NVARCHAR(80) = CONCAT(N'Esp prueba ', @Sufijo);
INSERT @Ids EXEC dbo.sp_Admin_Especialidad_Guardar @Nombre = @NombreEspNueva, @Descripcion = N'Prueba automática';
SELECT @EspId = Id FROM @Ids;
INSERT #R VALUES (N'Crear especialidad (llave SMALLINT calculada)', N'creada', CASE WHEN @EspId IS NOT NULL THEN N'creada' ELSE N'no creada' END);

BEGIN TRY DECLARE @NombreEsp NVARCHAR(80) = (SELECT Nombre FROM dbo.Especialidades WHERE EspecialidadId = @EspId);
      EXEC dbo.sp_Admin_Especialidad_Guardar @Nombre = @NombreEsp;
      INSERT #R VALUES (N'Especialidad duplicada (MSG-ADV-19)', N'50710', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'Especialidad duplicada (MSG-ADV-19)', N'50710', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

DELETE @Ids;
DECLARE @Codigo NVARCHAR(20) = CONCAT(N'PRB-', @Sufijo);
INSERT @Ids EXEC dbo.sp_Admin_Medico_Guardar @EspecialidadId = @EspId, @Nombre = N'Médico', @Apellidos = N'De Prueba', @CodigoProfesional = @Codigo;
SELECT @MedicoId = Id FROM @Ids;
INSERT #R VALUES (N'Crear médico', N'creado', CASE WHEN @MedicoId IS NOT NULL THEN N'creado' ELSE N'no creado' END);

BEGIN TRY EXEC dbo.sp_Admin_Especialidad_CambiarEstado @EspecialidadId = @EspId, @Activo = 0;
      INSERT #R VALUES (N'No desactivar especialidad con médicos activos', N'50713', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'No desactivar especialidad con médicos activos', N'50713', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

BEGIN TRY DECLARE @NombreSrv NVARCHAR(120) = CONCAT(N'Servicio prueba ', @Sufijo);
      EXEC dbo.sp_Admin_Servicio_Guardar @EspecialidadId = @EspId, @Nombre = @NombreSrv, @DuracionMinutos = 33, @PrecioReferencia = 1000;
      INSERT #R VALUES (N'Duración que no es múltiplo de 5 (V-14)', N'50714', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'Duración que no es múltiplo de 5 (V-14)', N'50714', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

DELETE @Ids;
INSERT @Ids EXEC dbo.sp_Admin_Servicio_Guardar @EspecialidadId = @EspId, @Nombre = @NombreSrv, @DuracionMinutos = 30, @PrecioReferencia = 1000;
SELECT @ServicioId = Id FROM @Ids;
INSERT #R VALUES (N'Crear servicio válido', N'creado', CASE WHEN @ServicioId IS NOT NULL THEN N'creado' ELSE N'no creado' END);

DELETE @Ids;
INSERT @Ids EXEC dbo.sp_Admin_Horario_Guardar @MedicoId = @MedicoId, @ClinicaId = @ClinicaId, @DiaSemana = @Dia, @HoraInicio = '08:00', @HoraFin = '16:00';
SELECT @HorarioId = Id FROM @Ids;
INSERT #R VALUES (N'Crear franja de horario', N'creado', CASE WHEN @HorarioId IS NOT NULL THEN N'creado' ELSE N'no creado' END);

BEGIN TRY EXEC dbo.sp_Admin_Horario_Guardar @MedicoId = @MedicoId, @ClinicaId = @ClinicaId, @DiaSemana = @Dia, @HoraInicio = '15:00', @HoraFin = '18:00';
      INSERT #R VALUES (N'Franja traslapada del mismo médico (V-15)', N'50712', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'Franja traslapada del mismo médico (V-15)', N'50712', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

BEGIN TRY EXEC dbo.sp_Admin_Horario_Guardar @MedicoId = @MedicoId, @ClinicaId = @ClinicaId, @DiaSemana = @Dia, @HoraInicio = '18:00', @HoraFin = '17:00';
      INSERT #R VALUES (N'Hora de fin anterior a la de inicio', N'50712', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'Hora de fin anterior a la de inicio', N'50712', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

DELETE @Ids;
DECLARE @NombrePaq NVARCHAR(120) = CONCAT(N'Paquete prueba ', @Sufijo), @Lista NVARCHAR(50) = CONVERT(NVARCHAR(10), @ServicioId);
INSERT @Ids EXEC dbo.sp_Admin_Paquete_Guardar @Nombre = @NombrePaq, @PrecioReferencia = 5000, @ServiciosIds = @Lista;
SELECT @PaqueteId = Id FROM @Ids;
INSERT #R SELECT N'Crear paquete con servicios incluidos', N'1', CONVERT(NVARCHAR(5), COUNT(*)) FROM dbo.PaquetesServicios WHERE PaqueteId = @PaqueteId;

-- 3. Citas, historial y notificación
DECLARE @Espacios TABLE (FechaHoraInicio DATETIME2(0), FechaHoraFin DATETIME2(0));
INSERT @Espacios EXEC dbo.sp_Disponibilidad_Consultar @MedicoId = @MedicoId, @ClinicaId = @ClinicaId, @ServicioId = @ServicioId, @Desde = @Manana, @Hasta = @Manana;
INSERT #R SELECT N'Disponibilidad: 16 espacios de 30 min (08:00-16:00)', N'16', CONVERT(NVARCHAR(5), COUNT(*)) FROM @Espacios;
SELECT TOP 1 @Slot = FechaHoraInicio FROM @Espacios ORDER BY FechaHoraInicio;

DELETE @Ids;
INSERT @Ids EXEC dbo.sp_Cita_Agendar @PacienteId = @PacienteId, @UsuarioId = @UsuarioPacienteId, @MedicoId = @MedicoId, @ClinicaId = @ClinicaId, @ServicioId = @ServicioId, @FechaHoraInicio = @Slot, @MotivoConsulta = N'Prueba';
SELECT @CitaId = Id FROM @Ids;
INSERT #R VALUES (N'Agendar cita en espacio disponible', N'creada', CASE WHEN @CitaId IS NOT NULL THEN N'creada' ELSE N'no creada' END);

DECLARE @Recordar TABLE (CitaId INT);
INSERT @Recordar EXEC dbo.sp_Cita_ListarParaRecordatorio @HorasAntes = 48;
INSERT #R SELECT N'La cita aparece para recordatorio (48 h)', N'1', CONVERT(NVARCHAR(5), COUNT(*)) FROM @Recordar WHERE CitaId = @CitaId;
INSERT dbo.Notificaciones(UsuarioId, CitaId, Tipo, CorreoDestino, Asunto, Estado) VALUES (@UsuarioPacienteId, @CitaId, N'RecordatorioCita', @Correo, N'Prueba', N'Enviada');
DELETE @Recordar;
INSERT @Recordar EXEC dbo.sp_Cita_ListarParaRecordatorio @HorasAntes = 48;
INSERT #R SELECT N'Una cita no recibe dos recordatorios', N'0', CONVERT(NVARCHAR(5), COUNT(*)) FROM @Recordar WHERE CitaId = @CitaId;

BEGIN TRY EXEC dbo.sp_Cita_Agendar @PacienteId = @PacienteId, @UsuarioId = @UsuarioPacienteId, @MedicoId = @MedicoId, @ClinicaId = @ClinicaId, @ServicioId = @ServicioId, @FechaHoraInicio = @Slot;
      INSERT #R VALUES (N'Mismo horario ocupado (RN-07)', N'50409', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'Mismo horario ocupado (RN-07)', N'50409', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

DECLARE @Historial TABLE (HistorialId BIGINT, EstadoAnterior NVARCHAR(30), EstadoNuevo NVARCHAR(30), FechaHoraAnterior DATETIME2(0), FechaHoraNueva DATETIME2(0), Observacion NVARCHAR(250), FechaCambio DATETIME2(0), Usuario NVARCHAR(210), RolUsuario NVARCHAR(20));
INSERT @Historial EXEC dbo.sp_Cita_ObtenerHistorial @CitaId = @CitaId, @PacienteId = @PacienteId, @EsAdministrador = 0;
INSERT #R SELECT N'Historial registra la creación (RN-10)', N'1', CONVERT(NVARCHAR(5), COUNT(*)) FROM @Historial;

BEGIN TRY EXEC dbo.sp_Cita_ObtenerHistorial @CitaId = @CitaId, @PacienteId = -1, @EsAdministrador = 0;
      INSERT #R VALUES (N'Historial de cita ajena se trata como inexistente (RN-05)', N'50501', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'Historial de cita ajena se trata como inexistente (RN-05)', N'50501', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

DECLARE @Notif TABLE (CitaId INT, UsuarioId INT, Correo NVARCHAR(150), NombrePaciente NVARCHAR(80), Servicio NVARCHAR(120), Medico NVARCHAR(210), Clinica NVARCHAR(120), DireccionClinica NVARCHAR(250), TelefonoClinica NVARCHAR(20), FechaHoraInicio DATETIME2(0), FechaHoraFin DATETIME2(0), Estado NVARCHAR(30));
INSERT @Notif EXEC dbo.sp_Cita_ObtenerDatosNotificacion @CitaId = @CitaId;
INSERT #R SELECT N'El correo de la cita va al paciente', @Correo, ISNULL(MAX(Correo), N'(vacío)') FROM @Notif;

BEGIN TRY EXEC dbo.sp_Admin_Cita_CambiarEstado @CitaId = @CitaId, @EstadoCitaId = 4, @UsuarioId = @AdminId;
      INSERT #R VALUES (N'Asistencia antes de la hora de inicio (MSG-ADV-18)', N'50803', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'Asistencia antes de la hora de inicio (MSG-ADV-18)', N'50803', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

BEGIN TRY EXEC dbo.sp_Admin_Medico_CambiarEstado @MedicoId = @MedicoId, @Activo = 0;
      INSERT #R VALUES (N'No desactivar médico con citas futuras (RN-12)', N'50711', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'No desactivar médico con citas futuras (RN-12)', N'50711', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

BEGIN TRY EXEC dbo.sp_Admin_Horario_CambiarEstado @HorarioId = @HorarioId, @Activo = 0;
      INSERT #R VALUES (N'No desactivar franja con citas futuras (RN-12)', N'50711', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'No desactivar franja con citas futuras (RN-12)', N'50711', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

EXEC dbo.sp_Cita_Cancelar @CitaId = @CitaId, @PacienteId = @PacienteId, @UsuarioId = @UsuarioPacienteId, @Observacion = N'Prueba de cancelación', @EsAdministrador = 0;
INSERT #R SELECT N'Cancelar cita: estado Cancelada', N'3', CONVERT(NVARCHAR(5), EstadoCitaId) FROM dbo.Citas WHERE CitaId = @CitaId;
INSERT #R SELECT N'Cancelar cita: historial con 2 registros', N'2', CONVERT(NVARCHAR(5), COUNT(*)) FROM dbo.HistorialEstadosCita WHERE CitaId = @CitaId;

-- 4. Médico: cuenta, bloqueos y asistencia
BEGIN TRY EXEC dbo.sp_Admin_Medico_VincularCuenta @MedicoId = @MedicoId, @Correo = @CorreoMedico;
      INSERT #R VALUES (N'Vincular un correo sin cuenta y sin contraseña', N'50721', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'Vincular un correo sin cuenta y sin contraseña', N'50721', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

DELETE @Ids;
INSERT @Ids EXEC dbo.sp_Admin_Medico_VincularCuenta @MedicoId = @MedicoId, @Correo = @CorreoMedico,
     @ContrasenaHash = N'$2a$12$CPhG2JYaYyD2SMjSlTRP2OHhrJYS8b/Ko4/JEqd8lVyZYM1ZW3WD.';
SELECT @UsuarioMedicoId = Id FROM @Ids;
INSERT #R SELECT N'Crear la cuenta del médico con rol Médico', N'1', CONVERT(NVARCHAR(5), COUNT(*)) FROM dbo.UsuariosRoles WHERE UsuarioId = @UsuarioMedicoId AND RolId = 3;

BEGIN TRY EXEC dbo.sp_Admin_Usuario_AsignarRol @UsuarioId = @UsuarioPacienteId, @RolId = 3, @Asignar = 1, @AdminUsuarioId = @AdminId;
      INSERT #R VALUES (N'El rol Médico no se asigna desde Usuarios', N'50707', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'El rol Médico no se asigna desde Usuarios', N'50707', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

DECLARE @CuentaMedico TABLE (MedicoId INT, EspecialidadId SMALLINT, NombreCompleto NVARCHAR(210), CodigoProfesional NVARCHAR(20), Especialidad NVARCHAR(80), Activo BIT);
INSERT @CuentaMedico EXEC dbo.sp_Medico_ObtenerPorUsuario @UsuarioId = @UsuarioMedicoId;
INSERT #R SELECT N'La cuenta abre el médico correcto', N'correcto', CASE WHEN MAX(MedicoId) = @MedicoId THEN N'correcto' ELSE ISNULL(CONVERT(NVARCHAR(10), MAX(MedicoId)), N'(vacío)') END FROM @CuentaMedico;

DECLARE @Ocho DATETIME2(0) = DATEADD(HOUR, 8, CAST(@Manana AS DATETIME2(0)));
DECLARE @Diez DATETIME2(0) = DATEADD(HOUR, 2, @Ocho);

BEGIN TRY EXEC dbo.sp_Medico_Bloqueo_Crear @UsuarioId = @UsuarioMedicoId, @FechaHoraInicio = @Diez, @FechaHoraFin = @Ocho;
      INSERT #R VALUES (N'Bloqueo con la hora final antes de la inicial', N'50902', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'Bloqueo con la hora final antes de la inicial', N'50902', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

BEGIN TRY DECLARE @Ayer DATETIME2(0) = DATEADD(DAY, -1, SYSDATETIME());
      EXEC dbo.sp_Medico_Bloqueo_Crear @UsuarioId = @UsuarioMedicoId, @FechaHoraInicio = @Ayer, @FechaHoraFin = @Ocho;
      INSERT #R VALUES (N'No se bloquea un horario pasado', N'50903', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'No se bloquea un horario pasado', N'50903', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

BEGIN TRY DECLARE @Lejos DATETIME2(0) = DATEADD(DAY, 20, @Ocho);
      EXEC dbo.sp_Medico_Bloqueo_Crear @UsuarioId = @UsuarioMedicoId, @FechaHoraInicio = @Ocho, @FechaHoraFin = @Lejos;
      INSERT #R VALUES (N'Un bloqueo dura como máximo 14 días', N'50904', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'Un bloqueo dura como máximo 14 días', N'50904', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

DELETE @Ids;
INSERT @Ids EXEC dbo.sp_Medico_Bloqueo_Crear @UsuarioId = @UsuarioMedicoId, @FechaHoraInicio = @Ocho, @FechaHoraFin = @Diez, @Motivo = N'Prueba';
SELECT @BloqueoId = Id FROM @Ids;
INSERT #R VALUES (N'Bloquear de 08:00 a 10:00', N'creado', CASE WHEN @BloqueoId IS NOT NULL THEN N'creado' ELSE N'no creado' END);

DELETE @Espacios;
INSERT @Espacios EXEC dbo.sp_Disponibilidad_Consultar @MedicoId = @MedicoId, @ClinicaId = @ClinicaId, @ServicioId = @ServicioId, @Desde = @Manana, @Hasta = @Manana;
INSERT #R SELECT N'Disponibilidad no ofrece lo bloqueado (12 espacios)', N'12', CONVERT(NVARCHAR(5), COUNT(*)) FROM @Espacios;

BEGIN TRY DECLARE @Nueve DATETIME2(0) = DATEADD(HOUR, 1, @Ocho), @Once DATETIME2(0) = DATEADD(HOUR, 3, @Ocho);
      EXEC dbo.sp_Medico_Bloqueo_Crear @UsuarioId = @UsuarioMedicoId, @FechaHoraInicio = @Nueve, @FechaHoraFin = @Once;
      INSERT #R VALUES (N'Bloqueo que se cruza con otro', N'50905', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'Bloqueo que se cruza con otro', N'50905', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

BEGIN TRY EXEC dbo.sp_Cita_Agendar @PacienteId = @PacienteId, @UsuarioId = @UsuarioPacienteId, @MedicoId = @MedicoId, @ClinicaId = @ClinicaId, @ServicioId = @ServicioId, @FechaHoraInicio = @Ocho;
      INSERT #R VALUES (N'Agendar dentro de un bloqueo', N'50411', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'Agendar dentro de un bloqueo', N'50411', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

DECLARE @Doce DATETIME2(0) = DATEADD(HOUR, 4, @Ocho);
DELETE @Ids;
INSERT @Ids EXEC dbo.sp_Cita_Agendar @PacienteId = @PacienteId, @UsuarioId = @UsuarioPacienteId, @MedicoId = @MedicoId, @ClinicaId = @ClinicaId, @ServicioId = @ServicioId, @FechaHoraInicio = @Doce;
SELECT @CitaMedicoId = Id FROM @Ids;

BEGIN TRY DECLARE @OchoYMedia DATETIME2(0) = DATEADD(MINUTE, 30, @Ocho);
      EXEC dbo.sp_Cita_Reprogramar @CitaId = @CitaMedicoId, @PacienteId = @PacienteId, @UsuarioId = @UsuarioPacienteId, @NuevaFechaHoraInicio = @OchoYMedia;
      INSERT #R VALUES (N'Reprogramar dentro de un bloqueo', N'50507', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'Reprogramar dentro de un bloqueo', N'50507', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

BEGIN TRY DECLARE @DoceMedia DATETIME2(0) = DATEADD(MINUTE, 30, @Doce), @OnceMedia DATETIME2(0) = DATEADD(MINUTE, -30, @Doce);
      EXEC dbo.sp_Medico_Bloqueo_Crear @UsuarioId = @UsuarioMedicoId, @FechaHoraInicio = @OnceMedia, @FechaHoraFin = @DoceMedia;
      INSERT #R VALUES (N'No se bloquea un rango con citas', N'50906', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'No se bloquea un rango con citas', N'50906', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

DECLARE @Agenda TABLE (CitaId INT, FechaHoraInicio DATETIME2(0), FechaHoraFin DATETIME2(0), EstadoCitaId TINYINT, Estado NVARCHAR(30), Servicio NVARCHAR(120), Clinica NVARCHAR(120), Paciente NVARCHAR(210), CorreoPaciente NVARCHAR(150), TelefonoPaciente NVARCHAR(20), MotivoConsulta NVARCHAR(250));
INSERT @Agenda EXEC dbo.sp_Medico_Agenda @UsuarioId = @UsuarioMedicoId, @Desde = @Manana, @Hasta = @Manana;
INSERT #R SELECT N'Agenda del médico muestra sus citas del día', N'2', CONVERT(NVARCHAR(5), COUNT(*)) FROM @Agenda;
INSERT #R SELECT N'Agenda del médico incluye el teléfono del paciente', N'8888-0000', ISNULL(MAX(TelefonoPaciente), N'(vacío)') FROM @Agenda WHERE CitaId = @CitaMedicoId;

EXEC dbo.sp_Cita_Cancelar @CitaId = @CitaMedicoId, @PacienteId = @PacienteId, @UsuarioId = @UsuarioPacienteId, @Observacion = N'Prueba', @EsAdministrador = 0;

BEGIN TRY EXEC dbo.sp_Medico_Cita_RegistrarAsistencia @UsuarioId = @UsuarioMedicoId, @CitaId = -1, @EstadoCitaId = 4;
      INSERT #R VALUES (N'Asistencia de una cita que no es suya', N'50908', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'Asistencia de una cita que no es suya', N'50908', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

INSERT dbo.Citas(PacienteId, MedicoId, ClinicaId, ServicioId, EstadoCitaId, FechaHoraInicio, FechaHoraFin)
VALUES (@PacienteId, @MedicoId, @ClinicaId, @ServicioId, 1, DATEADD(HOUR, -6, SYSDATETIME()), DATEADD(MINUTE, -330, SYSDATETIME()));
SET @CitaMedicoPasadaId = SCOPE_IDENTITY();
EXEC dbo.sp_Medico_Cita_RegistrarAsistencia @UsuarioId = @UsuarioMedicoId, @CitaId = @CitaMedicoPasadaId, @EstadoCitaId = 5;
INSERT #R SELECT N'El médico registra No asistió en su cita', N'5', CONVERT(NVARCHAR(5), EstadoCitaId) FROM dbo.Citas WHERE CitaId = @CitaMedicoPasadaId;
DELETE @Historial;
INSERT @Historial EXEC dbo.sp_Cita_ObtenerHistorial @CitaId = @CitaMedicoPasadaId, @EsAdministrador = 1;
INSERT #R SELECT N'El historial muestra que lo hizo el médico', N'Médico', ISNULL(MAX(RolUsuario), N'(vacío)') FROM @Historial;

BEGIN TRY DECLARE @Resumen TABLE (CitasHoy INT, CitasProximos7Dias INT, PendientesAsistencia INT, AtendidasMes INT, BloqueosProximos INT);
      INSERT @Resumen EXEC dbo.sp_Medico_Resumen @UsuarioId = @UsuarioMedicoId;
      DECLARE @Franjas TABLE (HorarioId INT, ClinicaId INT, Clinica NVARCHAR(120), DiaSemana TINYINT, HoraInicio TIME(0), HoraFin TIME(0));
      INSERT @Franjas EXEC dbo.sp_Medico_Horario @UsuarioId = @UsuarioMedicoId;
      INSERT #R SELECT N'Resumen del médico cuenta su bloqueo', N'1', CONVERT(NVARCHAR(5), MAX(BloqueosProximos)) FROM @Resumen;
      INSERT #R SELECT N'Horario del médico devuelve su franja', N'1', CONVERT(NVARCHAR(5), COUNT(*)) FROM @Franjas; END TRY
BEGIN CATCH INSERT #R VALUES (N'Resumen del médico cuenta su bloqueo', N'1', ERROR_MESSAGE());
      INSERT #R VALUES (N'Horario del médico devuelve su franja', N'1', ERROR_MESSAGE()); END CATCH;

BEGIN TRY EXEC dbo.sp_Medico_Bloqueo_Eliminar @UsuarioId = @UsuarioMedicoId, @BloqueoId = -1;
      INSERT #R VALUES (N'Quitar un bloqueo que no existe', N'50907', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'Quitar un bloqueo que no existe', N'50907', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

EXEC dbo.sp_Medico_Bloqueo_Eliminar @UsuarioId = @UsuarioMedicoId, @BloqueoId = @BloqueoId;
DELETE @Espacios;
INSERT @Espacios EXEC dbo.sp_Disponibilidad_Consultar @MedicoId = @MedicoId, @ClinicaId = @ClinicaId, @ServicioId = @ServicioId, @Desde = @Manana, @Hasta = @Manana;
INSERT #R SELECT N'Al quitar el bloqueo vuelven los 16 espacios', N'16', CONVERT(NVARCHAR(5), COUNT(*)) FROM @Espacios;

EXEC dbo.sp_Admin_Medico_DesvincularCuenta @MedicoId = @MedicoId;
INSERT #R SELECT N'Quitar la cuenta desactiva al usuario sin otros roles', N'0', CONVERT(NVARCHAR(5), CONVERT(INT, Activo)) FROM dbo.Usuarios WHERE UsuarioId = @UsuarioMedicoId;

-- Cita en el pasado para poder probar la asistencia
INSERT dbo.Citas(PacienteId, MedicoId, ClinicaId, ServicioId, EstadoCitaId, FechaHoraInicio, FechaHoraFin)
VALUES (@PacienteId, @MedicoId, @ClinicaId, @ServicioId, 1, DATEADD(HOUR, -3, SYSDATETIME()), DATEADD(MINUTE, -150, SYSDATETIME()));
SET @CitaPasadaId = SCOPE_IDENTITY();
EXEC dbo.sp_Admin_Cita_CambiarEstado @CitaId = @CitaPasadaId, @EstadoCitaId = 4, @UsuarioId = @AdminId, @Observacion = N'Asistió';
INSERT #R SELECT N'Registrar asistencia como Atendida', N'4', CONVERT(NVARCHAR(5), EstadoCitaId) FROM dbo.Citas WHERE CitaId = @CitaPasadaId;

BEGIN TRY EXEC dbo.sp_Admin_Cita_CambiarEstado @CitaId = @CitaPasadaId, @EstadoCitaId = 5, @UsuarioId = @AdminId;
      INSERT #R VALUES (N'No cambiar una cita ya atendida', N'50802', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'No cambiar una cita ya atendida', N'50802', CONVERT(NVARCHAR(10), ERROR_NUMBER())); END CATCH;

-- Ya sin citas pendientes sí se puede desactivar
EXEC dbo.sp_Admin_Medico_CambiarEstado @MedicoId = @MedicoId, @Activo = 0;
INSERT #R SELECT N'Desactivar médico sin citas futuras', N'0', CONVERT(NVARCHAR(5), CONVERT(INT, Activo)) FROM dbo.Medicos WHERE MedicoId = @MedicoId;

-- 5. Listados de administración
DECLARE @Cuenta INT;
BEGIN TRY EXEC dbo.sp_Admin_Dashboard; EXEC dbo.sp_Admin_Usuario_Listar; EXEC dbo.sp_Admin_Cita_Listar @Desde = @Manana;
      EXEC dbo.sp_Admin_Notificacion_Listar @Top = 5; EXEC dbo.sp_Admin_Error_Listar @Top = 5; EXEC dbo.sp_EstadoCita_Listar;
      EXEC dbo.sp_Admin_Especialidad_Listar; EXEC dbo.sp_Admin_Medico_Listar; EXEC dbo.sp_Admin_Clinica_Listar;
      EXEC dbo.sp_Admin_Servicio_Listar; EXEC dbo.sp_Admin_Paquete_Listar; EXEC dbo.sp_Admin_Horario_Listar; EXEC dbo.sp_Paquete_Listar;
      INSERT #R VALUES (N'Listados de administración ejecutan sin error', N'sin error', N'sin error'); END TRY
BEGIN CATCH INSERT #R VALUES (N'Listados de administración ejecutan sin error', N'sin error', ERROR_MESSAGE()); END CATCH;

-- Limpieza: borra solo lo que creó esta prueba
DELETE dbo.Notificaciones WHERE UsuarioId = @UsuarioPacienteId;
DELETE dbo.HistorialEstadosCita WHERE CitaId IN (SELECT CitaId FROM dbo.Citas WHERE PacienteId = @PacienteId);
DELETE dbo.Citas WHERE PacienteId = @PacienteId;
DELETE dbo.PaquetesServicios WHERE PaqueteId = @PaqueteId;
DELETE dbo.PaquetesMedicos WHERE PaqueteId = @PaqueteId;
DELETE dbo.BloqueosHorario WHERE MedicoId = @MedicoId;
DELETE dbo.HorariosAtencion WHERE MedicoId = @MedicoId;
DELETE dbo.Servicios WHERE ServicioId = @ServicioId;
DELETE dbo.Medicos WHERE MedicoId = @MedicoId;
DELETE dbo.Especialidades WHERE EspecialidadId = @EspId;
DELETE dbo.Pacientes WHERE PacienteId = @PacienteId;
DELETE dbo.UsuariosRoles WHERE UsuarioId = @UsuarioPacienteId;
DELETE dbo.SolicitudesRecuperacion WHERE UsuarioId = @UsuarioPacienteId;
DELETE dbo.Usuarios WHERE UsuarioId = @UsuarioPacienteId;
DELETE dbo.UsuariosRoles WHERE UsuarioId = @UsuarioMedicoId;
DELETE dbo.Usuarios WHERE UsuarioId = @UsuarioMedicoId;

SELECT Id, Prueba, Esperado, Obtenido, Resultado FROM #R ORDER BY Id;
SELECT COUNT(*) AS TotalPruebas, SUM(CASE WHEN Resultado = N'OK' THEN 1 ELSE 0 END) AS Aprobadas,
       SUM(CASE WHEN Resultado = N'FALLA' THEN 1 ELSE 0 END) AS Fallidas FROM #R;
GO
SET NOEXEC OFF;
GO
