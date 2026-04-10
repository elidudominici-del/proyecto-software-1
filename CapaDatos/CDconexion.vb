Imports System.Data.SqlClient

' ================================================================
' CAPA DE DATOS - ConexionDB.vb
' Base de datos: GestorAcademico
' Tablas: Aulas, Asistencia, Capacidad, Departamentos,
'         Estudiantes, Inscripciones, Maestros, Materiales,
'         Notas, Periodos, Roles, Secciones, Usuarios
' ================================================================
Public Class ConexionDB

    ' ============================================================
    ' CONEXIÓN BASE
    ' ============================================================
    Private Shared CadenaConexion As String = "Server=.\SQLEXPRESS;Database=GestorAcademico;Integrated Security=True;"

    Public Shared Function ObtenerConexion() As SqlConnection
        Dim conexion As New SqlConnection(CadenaConexion)
        conexion.Open()
        Return conexion
    End Function

    Public Shared Function ProbarConexion() As Boolean
        Try
            Using conexion As SqlConnection = ObtenerConexion()
                Return conexion.State = ConnectionState.Open
            End Using
        Catch
            Return False
        End Try
    End Function

    ' ============================================================
    ' OPERACIONES GENERALES
    ' ============================================================

    Public Shared Function EjecutarConsulta(sql As String,
                                            ParamArray parametros() As SqlParameter) As DataTable
        Dim tabla As New DataTable()
        Try
            Using conexion As SqlConnection = ObtenerConexion()
                Using cmd As New SqlCommand(sql, conexion)
                    If parametros IsNot Nothing Then
                        cmd.Parameters.AddRange(parametros)
                    End If
                    Dim adaptador As New SqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error al consultar: " & ex.Message)
        End Try
        Return tabla
    End Function

    Public Shared Function EjecutarComando(sql As String,
                                           ParamArray parametros() As SqlParameter) As Integer
        Dim filasAfectadas As Integer = 0
        Try
            Using conexion As SqlConnection = ObtenerConexion()
                Using cmd As New SqlCommand(sql, conexion)
                    If parametros IsNot Nothing Then
                        cmd.Parameters.AddRange(parametros)
                    End If
                    filasAfectadas = cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error al ejecutar: " & ex.Message)
        End Try
        Return filasAfectadas
    End Function

    Public Shared Function EjecutarEscalar(sql As String,
                                           ParamArray parametros() As SqlParameter) As Object
        Dim resultado As Object = Nothing
        Try
            Using conexion As SqlConnection = ObtenerConexion()
                Using cmd As New SqlCommand(sql, conexion)
                    If parametros IsNot Nothing Then
                        cmd.Parameters.AddRange(parametros)
                    End If
                    resultado = cmd.ExecuteScalar()
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error escalar: " & ex.Message)
        End Try
        Return resultado
    End Function

    ' ============================================================
    ' TABLA: AULAS
    ' Columnas: AulaID, Nombre, Capacidad, Ubicacion, Activo
    ' ============================================================

    Public Shared Function ObtenerAulas() As DataTable
        Return EjecutarConsulta(
            "SELECT AulaID, Nombre, Capacidad, Ubicacion, " &
            "CASE WHEN Activo = 1 THEN 'Sí' ELSE 'No' END AS Activo " &
            "FROM Aulas ORDER BY Nombre")
    End Function

    Public Shared Function ObtenerAulasPorID(aulaID As Integer) As DataTable
        Return EjecutarConsulta(
            "SELECT AulaID, Nombre, Capacidad, Ubicacion, Activo " &
            "FROM Aulas WHERE AulaID = @id",
            New SqlParameter("@id", aulaID))
    End Function

    Public Shared Function AgregarAula(nombre As String, capacidad As Integer,
                                        ubicacion As Object, activo As Boolean) As Integer
        Return EjecutarComando(
            "INSERT INTO Aulas (Nombre, Capacidad, Ubicacion, Activo) " &
            "VALUES (@nom, @cap, @ubi, @act)",
            New SqlParameter("@nom", nombre),
            New SqlParameter("@cap", capacidad),
            New SqlParameter("@ubi", If(ubicacion Is Nothing OrElse ubicacion.ToString() = "",
                                        DBNull.Value, ubicacion)),
            New SqlParameter("@act", If(activo, 1, 0)))
    End Function

    Public Shared Function ActualizarAula(aulaID As Integer, nombre As String,
                                           capacidad As Integer, ubicacion As Object,
                                           activo As Boolean) As Integer
        Return EjecutarComando(
            "UPDATE Aulas SET Nombre=@nom, Capacidad=@cap, " &
            "Ubicacion=@ubi, Activo=@act WHERE AulaID=@id",
            New SqlParameter("@nom", nombre),
            New SqlParameter("@cap", capacidad),
            New SqlParameter("@ubi", If(ubicacion Is Nothing OrElse ubicacion.ToString() = "",
                                        DBNull.Value, ubicacion)),
            New SqlParameter("@act", If(activo, 1, 0)),
            New SqlParameter("@id", aulaID))
    End Function

    Public Shared Function EliminarAula(aulaID As Integer) As Integer
        Return EjecutarComando(
            "DELETE FROM Aulas WHERE AulaID = @id",
            New SqlParameter("@id", aulaID))
    End Function

    ' ============================================================
    ' TABLA: ASISTENCIA
    ' Columnas: AsistenciaID, InscripcionID, Fecha, Estado,
    '           Observacion, HoraEntrada, Justificacion
    ' ============================================================

    Public Shared Function ObtenerAsistencia() As DataTable
        Return EjecutarConsulta(
            "SELECT a.AsistenciaID, a.InscripcionID, " &
            "e.Nombres + ' ' + e.Apellidos AS Estudiante, " &
            "a.Fecha, a.Estado, a.HoraEntrada, " &
            "a.Observacion, a.Justificacion " &
            "FROM Asistencia a " &
            "INNER JOIN Inscripciones i ON a.InscripcionID = i.InscripcionID " &
            "INNER JOIN Estudiantes e ON i.EstudianteID = e.EstudianteID " &
            "ORDER BY a.Fecha DESC")
    End Function

    Public Shared Function ObtenerAsistenciaPorInscripcion(inscripcionID As Integer) As DataTable
        Return EjecutarConsulta(
            "SELECT AsistenciaID, InscripcionID, Fecha, Estado, " &
            "HoraEntrada, Observacion, Justificacion " &
            "FROM Asistencia WHERE InscripcionID = @id " &
            "ORDER BY Fecha DESC",
            New SqlParameter("@id", inscripcionID))
    End Function

    Public Shared Function AgregarAsistencia(inscripcionID As Integer, fecha As DateTime,
                                              estado As String, horaEntrada As Object,
                                              observacion As Object,
                                              justificacion As Object) As Integer
        Return EjecutarComando(
            "INSERT INTO Asistencia (InscripcionID, Fecha, Estado, " &
            "HoraEntrada, Observacion, Justificacion) " &
            "VALUES (@ins, @fec, @est, @hora, @obs, @jus)",
            New SqlParameter("@ins", inscripcionID),
            New SqlParameter("@fec", fecha.Date),
            New SqlParameter("@est", estado),
            New SqlParameter("@hora", If(horaEntrada Is Nothing, DBNull.Value, horaEntrada)),
            New SqlParameter("@obs", If(observacion Is Nothing OrElse observacion.ToString() = "",
                                        DBNull.Value, observacion)),
            New SqlParameter("@jus", If(justificacion Is Nothing OrElse justificacion.ToString() = "",
                                        DBNull.Value, justificacion)))
    End Function

    Public Shared Function ActualizarAsistencia(asistenciaID As Integer,
                                                 inscripcionID As Integer,
                                                 fecha As DateTime, estado As String,
                                                 horaEntrada As Object,
                                                 observacion As Object,
                                                 justificacion As Object) As Integer
        Return EjecutarComando(
            "UPDATE Asistencia SET InscripcionID=@ins, Fecha=@fec, Estado=@est, " &
            "HoraEntrada=@hora, Observacion=@obs, Justificacion=@jus " &
            "WHERE AsistenciaID=@id",
            New SqlParameter("@ins", inscripcionID),
            New SqlParameter("@fec", fecha.Date),
            New SqlParameter("@est", estado),
            New SqlParameter("@hora", If(horaEntrada Is Nothing, DBNull.Value, horaEntrada)),
            New SqlParameter("@obs", If(observacion Is Nothing OrElse observacion.ToString() = "",
                                        DBNull.Value, observacion)),
            New SqlParameter("@jus", If(justificacion Is Nothing OrElse justificacion.ToString() = "",
                                        DBNull.Value, justificacion)),
            New SqlParameter("@id", asistenciaID))
    End Function

    Public Shared Function EliminarAsistencia(asistenciaID As Integer) As Integer
        Return EjecutarComando(
            "DELETE FROM Asistencia WHERE AsistenciaID = @id",
            New SqlParameter("@id", asistenciaID))
    End Function

    ' ============================================================
    ' TABLA: CAPACIDAD
    ' Columnas: CapacidadID, Cantidad, Descripcion
    ' ============================================================

    Public Shared Function ObtenerCapacidades() As DataTable
        Return EjecutarConsulta(
            "SELECT CapacidadID, Cantidad, Descripcion FROM Capacidad ORDER BY Cantidad")
    End Function

    Public Shared Function AgregarCapacidad(cantidad As Integer,
                                             descripcion As Object) As Integer
        Return EjecutarComando(
            "INSERT INTO Capacidad (Cantidad, Descripcion) VALUES (@can, @des)",
            New SqlParameter("@can", cantidad),
            New SqlParameter("@des", If(descripcion Is Nothing OrElse descripcion.ToString() = "",
                                        DBNull.Value, descripcion)))
    End Function

    Public Shared Function ActualizarCapacidad(capacidadID As Integer, cantidad As Integer,
                                                descripcion As Object) As Integer
        Return EjecutarComando(
            "UPDATE Capacidad SET Cantidad=@can, Descripcion=@des WHERE CapacidadID=@id",
            New SqlParameter("@can", cantidad),
            New SqlParameter("@des", If(descripcion Is Nothing OrElse descripcion.ToString() = "",
                                        DBNull.Value, descripcion)),
            New SqlParameter("@id", capacidadID))
    End Function

    Public Shared Function EliminarCapacidad(capacidadID As Integer) As Integer
        Return EjecutarComando(
            "DELETE FROM Capacidad WHERE CapacidadID = @id",
            New SqlParameter("@id", capacidadID))
    End Function

    ' ============================================================
    ' TABLA: DEPARTAMENTOS
    ' Columnas: DepartamentoID, Nombre, Descripcion
    ' ============================================================

    Public Shared Function ObtenerDepartamentos() As DataTable
        Return EjecutarConsulta(
            "SELECT DepartamentoID, Nombre, Descripcion FROM Departamentos ORDER BY Nombre")
    End Function

    Public Shared Function AgregarDepartamento(nombre As String,
                                                descripcion As Object) As Integer
        Return EjecutarComando(
            "INSERT INTO Departamentos (Nombre, Descripcion) VALUES (@nom, @des)",
            New SqlParameter("@nom", nombre),
            New SqlParameter("@des", If(descripcion Is Nothing OrElse descripcion.ToString() = "",
                                        DBNull.Value, descripcion)))
    End Function

    Public Shared Function ActualizarDepartamento(departamentoID As Integer,
                                                   nombre As String,
                                                   descripcion As Object) As Integer
        Return EjecutarComando(
            "UPDATE Departamentos SET Nombre=@nom, Descripcion=@des WHERE DepartamentoID=@id",
            New SqlParameter("@nom", nombre),
            New SqlParameter("@des", If(descripcion Is Nothing OrElse descripcion.ToString() = "",
                                        DBNull.Value, descripcion)),
            New SqlParameter("@id", departamentoID))
    End Function

    Public Shared Function EliminarDepartamento(departamentoID As Integer) As Integer
        Return EjecutarComando(
            "DELETE FROM Departamentos WHERE DepartamentoID = @id",
            New SqlParameter("@id", departamentoID))
    End Function

    ' ============================================================
    ' TABLA: ESTUDIANTES
    ' Columnas: EstudianteID, Matricula, Nombres, Apellidos,
    '           FechaNacimiento, Genero, Telefono, Email,
    '           Direccion, Activo, Edad
    ' ============================================================

    Public Shared Function ObtenerEstudiantes() As DataTable
        Return EjecutarConsulta(
            "SELECT EstudianteID, Matricula, Nombres, Apellidos, " &
            "FechaNacimiento, Genero, Telefono, Email, Direccion, Activo, Edad " &
            "FROM Estudiantes ORDER BY Apellidos, Nombres")
    End Function

    Public Shared Function ObtenerEstudiantePorID(estudianteID As Integer) As DataTable
        Return EjecutarConsulta(
            "SELECT EstudianteID, Matricula, Nombres, Apellidos, " &
            "FechaNacimiento, Genero, Telefono, Email, Direccion, Activo, Edad " &
            "FROM Estudiantes WHERE EstudianteID = @id",
            New SqlParameter("@id", estudianteID))
    End Function

    Public Shared Function ObtenerEstudiantesActivos() As DataTable
        Return EjecutarConsulta(
            "SELECT EstudianteID, Matricula, " &
            "Nombres + ' ' + Apellidos AS NombreCompleto " &
            "FROM Estudiantes WHERE Activo = 1 ORDER BY Apellidos, Nombres")
    End Function

    Public Shared Function AgregarEstudiante(matricula As String, nombres As String,
                                              apellidos As String, fechaNacimiento As Object,
                                              genero As Object, telefono As Object,
                                              email As Object, direccion As Object,
                                              activo As Boolean, edad As Object) As Integer
        Return EjecutarComando(
            "INSERT INTO Estudiantes (Matricula, Nombres, Apellidos, FechaNacimiento, " &
            "Genero, Telefono, Email, Direccion, Activo, Edad) " &
            "VALUES (@mat, @nom, @ape, @fnac, @gen, @tel, @email, @dir, @act, @edad)",
            New SqlParameter("@mat", matricula),
            New SqlParameter("@nom", nombres),
            New SqlParameter("@ape", apellidos),
            New SqlParameter("@fnac", If(fechaNacimiento Is Nothing, DBNull.Value, fechaNacimiento)),
            New SqlParameter("@gen", If(genero Is Nothing OrElse genero.ToString() = "",
                                        DBNull.Value, genero)),
            New SqlParameter("@tel", If(telefono Is Nothing OrElse telefono.ToString() = "",
                                        DBNull.Value, telefono)),
            New SqlParameter("@email", If(email Is Nothing OrElse email.ToString() = "",
                                          DBNull.Value, email)),
            New SqlParameter("@dir", If(direccion Is Nothing OrElse direccion.ToString() = "",
                                        DBNull.Value, direccion)),
            New SqlParameter("@act", If(activo, 1, 0)),
            New SqlParameter("@edad", If(edad Is Nothing, DBNull.Value, edad)))
    End Function

    Public Shared Function ActualizarEstudiante(estudianteID As Integer, matricula As String,
                                                 nombres As String, apellidos As String,
                                                 fechaNacimiento As Object, genero As Object,
                                                 telefono As Object, email As Object,
                                                 direccion As Object, activo As Boolean,
                                                 edad As Object) As Integer
        Return EjecutarComando(
            "UPDATE Estudiantes SET Matricula=@mat, Nombres=@nom, Apellidos=@ape, " &
            "FechaNacimiento=@fnac, Genero=@gen, Telefono=@tel, Email=@email, " &
            "Direccion=@dir, Activo=@act, Edad=@edad WHERE EstudianteID=@id",
            New SqlParameter("@mat", matricula),
            New SqlParameter("@nom", nombres),
            New SqlParameter("@ape", apellidos),
            New SqlParameter("@fnac", If(fechaNacimiento Is Nothing, DBNull.Value, fechaNacimiento)),
            New SqlParameter("@gen", If(genero Is Nothing OrElse genero.ToString() = "",
                                        DBNull.Value, genero)),
            New SqlParameter("@tel", If(telefono Is Nothing OrElse telefono.ToString() = "",
                                        DBNull.Value, telefono)),
            New SqlParameter("@email", If(email Is Nothing OrElse email.ToString() = "",
                                          DBNull.Value, email)),
            New SqlParameter("@dir", If(direccion Is Nothing OrElse direccion.ToString() = "",
                                        DBNull.Value, direccion)),
            New SqlParameter("@act", If(activo, 1, 0)),
            New SqlParameter("@edad", If(edad Is Nothing, DBNull.Value, edad)),
            New SqlParameter("@id", estudianteID))
    End Function

    Public Shared Function EliminarEstudiante(estudianteID As Integer) As Integer
        Return EjecutarComando(
            "DELETE FROM Estudiantes WHERE EstudianteID = @id",
            New SqlParameter("@id", estudianteID))
    End Function

    ' ============================================================
    ' TABLA: INSCRIPCIONES
    ' Columnas: InscripcionID, EstudianteID, SeccionID,
    '           FechaInscripcion, Estado, PromedioFinal
    ' ============================================================

    Public Shared Function ObtenerInscripciones() As DataTable
        Return EjecutarConsulta(
            "SELECT i.InscripcionID, i.EstudianteID, " &
            "e.Nombres + ' ' + e.Apellidos AS Estudiante, " &
            "i.SeccionID, s.Nombre AS Seccion, " &
            "i.FechaInscripcion, i.Estado, i.PromedioFinal " &
            "FROM Inscripciones i " &
            "INNER JOIN Estudiantes e ON i.EstudianteID = e.EstudianteID " &
            "INNER JOIN Secciones s ON i.SeccionID = s.SeccionID " &
            "ORDER BY i.FechaInscripcion DESC")
    End Function

    Public Shared Function ObtenerInscripcionesPorEstudiante(estudianteID As Integer) As DataTable
        Return EjecutarConsulta(
            "SELECT i.InscripcionID, i.SeccionID, s.Nombre AS Seccion, " &
            "i.FechaInscripcion, i.Estado, i.PromedioFinal " &
            "FROM Inscripciones i " &
            "INNER JOIN Secciones s ON i.SeccionID = s.SeccionID " &
            "WHERE i.EstudianteID = @id ORDER BY i.FechaInscripcion DESC",
            New SqlParameter("@id", estudianteID))
    End Function

    Public Shared Function ObtenerInscripcionesParaCombo() As DataTable
        Return EjecutarConsulta(
            "SELECT i.InscripcionID, " &
            "e.Nombres + ' ' + e.Apellidos AS NombreCompleto " &
            "FROM Inscripciones i " &
            "INNER JOIN Estudiantes e ON i.EstudianteID = e.EstudianteID " &
            "WHERE e.Activo = 1 ORDER BY e.Apellidos, e.Nombres")
    End Function

    Public Shared Function AgregarInscripcion(estudianteID As Integer, seccionID As Integer,
                                               fechaInscripcion As DateTime,
                                               estado As String) As Integer
        Return EjecutarComando(
            "INSERT INTO Inscripciones (EstudianteID, SeccionID, FechaInscripcion, Estado) " &
            "VALUES (@est, @sec, @fec, @edo)",
            New SqlParameter("@est", estudianteID),
            New SqlParameter("@sec", seccionID),
            New SqlParameter("@fec", fechaInscripcion.Date),
            New SqlParameter("@edo", estado))
    End Function

    Public Shared Function ActualizarInscripcion(inscripcionID As Integer,
                                                  estudianteID As Integer,
                                                  seccionID As Integer,
                                                  estado As String,
                                                  promedioFinal As Object) As Integer
        Return EjecutarComando(
            "UPDATE Inscripciones SET EstudianteID=@est, SeccionID=@sec, " &
            "Estado=@edo, PromedioFinal=@prom WHERE InscripcionID=@id",
            New SqlParameter("@est", estudianteID),
            New SqlParameter("@sec", seccionID),
            New SqlParameter("@edo", estado),
            New SqlParameter("@prom", If(promedioFinal Is Nothing, DBNull.Value, promedioFinal)),
            New SqlParameter("@id", inscripcionID))
    End Function

    Public Shared Function EliminarInscripcion(inscripcionID As Integer) As Integer
        Return EjecutarComando(
            "DELETE FROM Inscripciones WHERE InscripcionID = @id",
            New SqlParameter("@id", inscripcionID))
    End Function

    ' ============================================================
    ' TABLA: MAESTROS
    ' Columnas: MaestroID, Cedula, Nombres, Apellidos,
    '           Especialidad, Telefono, Email,
    '           FechaIngreso, DepartamentoID, Activo
    ' ============================================================

    Public Shared Function ObtenerMaestros() As DataTable
        Return EjecutarConsulta(
            "SELECT m.MaestroID, m.Cedula, m.Nombres, m.Apellidos, " &
            "m.Especialidad, m.Telefono, m.Email, m.FechaIngreso, " &
            "m.DepartamentoID, d.Nombre AS Departamento, " &
            "CASE WHEN m.Activo = 1 THEN 'Sí' ELSE 'No' END AS Activo " &
            "FROM Maestros m " &
            "LEFT JOIN Departamentos d ON m.DepartamentoID = d.DepartamentoID " &
            "ORDER BY m.Apellidos, m.Nombres")
    End Function

    Public Shared Function ObtenerMaestrosParaCombo() As DataTable
        Return EjecutarConsulta(
            "SELECT MaestroID, Nombres + ' ' + Apellidos AS NombreCompleto " &
            "FROM Maestros WHERE Activo = 1 ORDER BY Apellidos, Nombres")
    End Function

    Public Shared Function AgregarMaestro(cedula As String, nombres As String,
                                           apellidos As String, especialidad As Object,
                                           telefono As Object, email As Object,
                                           fechaIngreso As Object,
                                           departamentoID As Object,
                                           activo As Boolean) As Integer
        Return EjecutarComando(
            "INSERT INTO Maestros (Cedula, Nombres, Apellidos, Especialidad, " &
            "Telefono, Email, FechaIngreso, DepartamentoID, Activo) " &
            "VALUES (@ced, @nom, @ape, @esp, @tel, @email, @fing, @dep, @act)",
            New SqlParameter("@ced", cedula),
            New SqlParameter("@nom", nombres),
            New SqlParameter("@ape", apellidos),
            New SqlParameter("@esp", If(especialidad Is Nothing OrElse especialidad.ToString() = "",
                                        DBNull.Value, especialidad)),
            New SqlParameter("@tel", If(telefono Is Nothing OrElse telefono.ToString() = "",
                                        DBNull.Value, telefono)),
            New SqlParameter("@email", If(email Is Nothing OrElse email.ToString() = "",
                                          DBNull.Value, email)),
            New SqlParameter("@fing", If(fechaIngreso Is Nothing, DBNull.Value, fechaIngreso)),
            New SqlParameter("@dep", If(departamentoID Is Nothing, DBNull.Value, departamentoID)),
            New SqlParameter("@act", If(activo, 1, 0)))
    End Function

    Public Shared Function ActualizarMaestro(maestroID As Integer, cedula As String,
                                              nombres As String, apellidos As String,
                                              especialidad As Object, telefono As Object,
                                              email As Object, fechaIngreso As Object,
                                              departamentoID As Object,
                                              activo As Boolean) As Integer
        Return EjecutarComando(
            "UPDATE Maestros SET Cedula=@ced, Nombres=@nom, Apellidos=@ape, " &
            "Especialidad=@esp, Telefono=@tel, Email=@email, " &
            "FechaIngreso=@fing, DepartamentoID=@dep, Activo=@act " &
            "WHERE MaestroID=@id",
            New SqlParameter("@ced", cedula),
            New SqlParameter("@nom", nombres),
            New SqlParameter("@ape", apellidos),
            New SqlParameter("@esp", If(especialidad Is Nothing OrElse especialidad.ToString() = "",
                                        DBNull.Value, especialidad)),
            New SqlParameter("@tel", If(telefono Is Nothing OrElse telefono.ToString() = "",
                                        DBNull.Value, telefono)),
            New SqlParameter("@email", If(email Is Nothing OrElse email.ToString() = "",
                                          DBNull.Value, email)),
            New SqlParameter("@fing", If(fechaIngreso Is Nothing, DBNull.Value, fechaIngreso)),
            New SqlParameter("@dep", If(departamentoID Is Nothing, DBNull.Value, departamentoID)),
            New SqlParameter("@act", If(activo, 1, 0)),
            New SqlParameter("@id", maestroID))
    End Function

    Public Shared Function EliminarMaestro(maestroID As Integer) As Integer
        Return EjecutarComando(
            "DELETE FROM Maestros WHERE MaestroID = @id",
            New SqlParameter("@id", maestroID))
    End Function

    ' ============================================================
    ' TABLA: MATERIALES
    ' Columnas: MaterialID, Nombre, Codigo, Creditos, DepartamentoID
    ' ============================================================

    Public Shared Function ObtenerMateriales() As DataTable
        Return EjecutarConsulta(
            "SELECT m.MaterialID, m.Nombre, m.Codigo, m.Creditos, " &
            "m.DepartamentoID, d.Nombre AS Departamento " &
            "FROM Materiales m " &
            "LEFT JOIN Departamentos d ON m.DepartamentoID = d.DepartamentoID " &
            "ORDER BY m.Nombre")
    End Function

    Public Shared Function ObtenerMaterialesParaCombo() As DataTable
        Return EjecutarConsulta(
            "SELECT MaterialID, Nombre + ' (' + Codigo + ')' AS Material " &
            "FROM Materiales ORDER BY Nombre")
    End Function

    Public Shared Function AgregarMaterial(nombre As String, codigo As String,
                                            creditos As Integer,
                                            departamentoID As Object) As Integer
        Return EjecutarComando(
            "INSERT INTO Materiales (Nombre, Codigo, Creditos, DepartamentoID) " &
            "VALUES (@nom, @cod, @cre, @dep)",
            New SqlParameter("@nom", nombre),
            New SqlParameter("@cod", codigo),
            New SqlParameter("@cre", creditos),
            New SqlParameter("@dep", If(departamentoID Is Nothing, DBNull.Value, departamentoID)))
    End Function

    Public Shared Function ActualizarMaterial(materialID As Integer, nombre As String,
                                               codigo As String, creditos As Integer,
                                               departamentoID As Object) As Integer
        Return EjecutarComando(
            "UPDATE Materiales SET Nombre=@nom, Codigo=@cod, " &
            "Creditos=@cre, DepartamentoID=@dep WHERE MaterialID=@id",
            New SqlParameter("@nom", nombre),
            New SqlParameter("@cod", codigo),
            New SqlParameter("@cre", creditos),
            New SqlParameter("@dep", If(departamentoID Is Nothing, DBNull.Value, departamentoID)),
            New SqlParameter("@id", materialID))
    End Function

    Public Shared Function EliminarMaterial(materialID As Integer) As Integer
        Return EjecutarComando(
            "DELETE FROM Materiales WHERE MaterialID = @id",
            New SqlParameter("@id", materialID))
    End Function

    ' ============================================================
    ' TABLA: NOTAS
    ' Columnas: NotaID, InscripcionID, Tipo, Valor,
    '           Observacion, FechaRegistro, RegistradoPor
    ' ============================================================

    Public Shared Function ObtenerNotas() As DataTable
        Return EjecutarConsulta(
            "SELECT n.NotaID, n.InscripcionID, " &
            "e.Nombres + ' ' + e.Apellidos AS Estudiante, " &
            "s.Nombre AS Seccion, n.Tipo, n.Valor, " &
            "n.Observacion, n.FechaRegistro, n.RegistradoPor " &
            "FROM Notas n " &
            "INNER JOIN Inscripciones i ON n.InscripcionID = i.InscripcionID " &
            "INNER JOIN Estudiantes e ON i.EstudianteID = e.EstudianteID " &
            "INNER JOIN Secciones s ON i.SeccionID = s.SeccionID " &
            "ORDER BY n.FechaRegistro DESC")
    End Function

    Public Shared Function ObtenerNotasPorInscripcion(inscripcionID As Integer) As DataTable
        Return EjecutarConsulta(
            "SELECT NotaID, InscripcionID, Tipo, Valor, " &
            "Observacion, FechaRegistro, RegistradoPor " &
            "FROM Notas WHERE InscripcionID = @id ORDER BY FechaRegistro DESC",
            New SqlParameter("@id", inscripcionID))
    End Function

    Public Shared Function AgregarNota(inscripcionID As Integer, tipo As String,
                                        valor As Decimal, observacion As Object,
                                        registradoPor As String) As Integer
        Return EjecutarComando(
            "INSERT INTO Notas (InscripcionID, Tipo, Valor, Observacion, " &
            "FechaRegistro, RegistradoPor) " &
            "VALUES (@ins, @tip, @val, @obs, GETDATE(), @reg)",
            New SqlParameter("@ins", inscripcionID),
            New SqlParameter("@tip", tipo),
            New SqlParameter("@val", valor),
            New SqlParameter("@obs", If(observacion Is Nothing OrElse observacion.ToString() = "",
                                        DBNull.Value, observacion)),
            New SqlParameter("@reg", registradoPor))
    End Function

    Public Shared Function ActualizarNota(notaID As Integer, tipo As String,
                                           valor As Decimal, observacion As Object,
                                           registradoPor As String) As Integer
        Return EjecutarComando(
            "UPDATE Notas SET Tipo=@tip, Valor=@val, Observacion=@obs, " &
            "FechaRegistro=GETDATE(), RegistradoPor=@reg WHERE NotaID=@id",
            New SqlParameter("@tip", tipo),
            New SqlParameter("@val", valor),
            New SqlParameter("@obs", If(observacion Is Nothing OrElse observacion.ToString() = "",
                                        DBNull.Value, observacion)),
            New SqlParameter("@reg", registradoPor),
            New SqlParameter("@id", notaID))
    End Function

    Public Shared Function EliminarNota(notaID As Integer) As Integer
        Return EjecutarComando(
            "DELETE FROM Notas WHERE NotaID = @id",
            New SqlParameter("@id", notaID))
    End Function

    ' ============================================================
    ' TABLA: PERIODOS
    ' Columnas: PeriodoID, Nombre, FechaInicio, FechaFin, Activo
    ' ============================================================

    Public Shared Function ObtenerPeriodos() As DataTable
        Return EjecutarConsulta(
            "SELECT PeriodoID, Nombre, FechaInicio, FechaFin, " &
            "CASE WHEN Activo = 1 THEN 'Sí' ELSE 'No' END AS Activo " &
            "FROM Periodos ORDER BY FechaInicio DESC")
    End Function

    Public Shared Function ObtenerPeriodoActivo() As DataTable
        Return EjecutarConsulta(
            "SELECT PeriodoID, Nombre, FechaInicio, FechaFin " &
            "FROM Periodos WHERE Activo = 1")
    End Function

    Public Shared Function ObtenerPeriodosParaCombo() As DataTable
        Return EjecutarConsulta(
            "SELECT PeriodoID, Nombre FROM Periodos ORDER BY FechaInicio DESC")
    End Function

    Public Shared Function AgregarPeriodo(nombre As String, fechaInicio As DateTime,
                                           fechaFin As DateTime, activo As Boolean) As Integer
        Return EjecutarComando(
            "INSERT INTO Periodos (Nombre, FechaInicio, FechaFin, Activo) " &
            "VALUES (@nom, @ini, @fin, @act)",
            New SqlParameter("@nom", nombre),
            New SqlParameter("@ini", fechaInicio.Date),
            New SqlParameter("@fin", fechaFin.Date),
            New SqlParameter("@act", If(activo, 1, 0)))
    End Function

    Public Shared Function ActualizarPeriodo(periodoID As Integer, nombre As String,
                                              fechaInicio As DateTime, fechaFin As DateTime,
                                              activo As Boolean) As Integer
        Return EjecutarComando(
            "UPDATE Periodos SET Nombre=@nom, FechaInicio=@ini, " &
            "FechaFin=@fin, Activo=@act WHERE PeriodoID=@id",
            New SqlParameter("@nom", nombre),
            New SqlParameter("@ini", fechaInicio.Date),
            New SqlParameter("@fin", fechaFin.Date),
            New SqlParameter("@act", If(activo, 1, 0)),
            New SqlParameter("@id", periodoID))
    End Function

    Public Shared Function EliminarPeriodo(periodoID As Integer) As Integer
        Return EjecutarComando(
            "DELETE FROM Periodos WHERE PeriodoID = @id",
            New SqlParameter("@id", periodoID))
    End Function

    ' ============================================================
    ' TABLA: ROLES
    ' Columnas: RolID, Nombre, Descripcion
    ' ============================================================

    Public Shared Function ObtenerRoles() As DataTable
        Return EjecutarConsulta(
            "SELECT RolID, Nombre, Descripcion FROM Roles ORDER BY RolID")
    End Function

    Public Shared Function ObtenerRolesParaCombo() As DataTable
        Return EjecutarConsulta(
            "SELECT RolID, Nombre FROM Roles ORDER BY Nombre")
    End Function

    Public Shared Function AgregarRol(nombre As String, descripcion As Object) As Integer
        Return EjecutarComando(
            "INSERT INTO Roles (Nombre, Descripcion) VALUES (@nom, @des)",
            New SqlParameter("@nom", nombre),
            New SqlParameter("@des", If(descripcion Is Nothing OrElse descripcion.ToString() = "",
                                        DBNull.Value, descripcion)))
    End Function

    Public Shared Function ActualizarRol(rolID As Integer, nombre As String,
                                          descripcion As Object) As Integer
        Return EjecutarComando(
            "UPDATE Roles SET Nombre=@nom, Descripcion=@des WHERE RolID=@id",
            New SqlParameter("@nom", nombre),
            New SqlParameter("@des", If(descripcion Is Nothing OrElse descripcion.ToString() = "",
                                        DBNull.Value, descripcion)),
            New SqlParameter("@id", rolID))
    End Function

    Public Shared Function EliminarRol(rolID As Integer) As Integer
        Return EjecutarComando(
            "DELETE FROM Roles WHERE RolID = @id",
            New SqlParameter("@id", rolID))
    End Function

    ' ============================================================
    ' TABLA: SECCIONES
    ' Columnas: SeccionID, Nombre, MaterialID, MaestroID,
    '           AulaID, PeriodoID, Capacidad, Activo
    ' ============================================================

    Public Shared Function ObtenerSecciones() As DataTable
        Return EjecutarConsulta(
            "SELECT s.SeccionID, s.Nombre, " &
            "m.Nombre AS Material, " &
            "ma.Nombres + ' ' + ma.Apellidos AS Maestro, " &
            "a.Nombre AS Aula, " &
            "p.Nombre AS Periodo, " &
            "s.Capacidad, " &
            "CASE WHEN s.Activo = 1 THEN 'Sí' ELSE 'No' END AS Activo " &
            "FROM Secciones s " &
            "LEFT JOIN Materiales m ON s.MaterialID = m.MaterialID " &
            "LEFT JOIN Maestros ma ON s.MaestroID = ma.MaestroID " &
            "LEFT JOIN Aulas a ON s.AulaID = a.AulaID " &
            "LEFT JOIN Periodos p ON s.PeriodoID = p.PeriodoID " &
            "ORDER BY s.Nombre")
    End Function

    Public Shared Function ObtenerSeccionesParaCombo() As DataTable
        Return EjecutarConsulta(
            "SELECT SeccionID, Nombre FROM Secciones WHERE Activo = 1 ORDER BY Nombre")
    End Function

    Public Shared Function AgregarSeccion(nombre As String, materialID As Integer,
                                           maestroID As Integer, aulaID As Integer,
                                           periodoID As Integer, capacidad As Integer,
                                           activo As Boolean) As Integer
        Return EjecutarComando(
            "INSERT INTO Secciones (Nombre, MaterialID, MaestroID, AulaID, " &
            "PeriodoID, Capacidad, Activo) " &
            "VALUES (@nom, @mat, @mae, @aul, @per, @cap, @act)",
            New SqlParameter("@nom", nombre),
            New SqlParameter("@mat", materialID),
            New SqlParameter("@mae", maestroID),
            New SqlParameter("@aul", aulaID),
            New SqlParameter("@per", periodoID),
            New SqlParameter("@cap", capacidad),
            New SqlParameter("@act", If(activo, 1, 0)))
    End Function

    Public Shared Function ActualizarSeccion(seccionID As Integer, nombre As String,
                                              materialID As Integer, maestroID As Integer,
                                              aulaID As Integer, periodoID As Integer,
                                              capacidad As Integer, activo As Boolean) As Integer
        Return EjecutarComando(
            "UPDATE Secciones SET Nombre=@nom, MaterialID=@mat, MaestroID=@mae, " &
            "AulaID=@aul, PeriodoID=@per, Capacidad=@cap, Activo=@act " &
            "WHERE SeccionID=@id",
            New SqlParameter("@nom", nombre),
            New SqlParameter("@mat", materialID),
            New SqlParameter("@mae", maestroID),
            New SqlParameter("@aul", aulaID),
            New SqlParameter("@per", periodoID),
            New SqlParameter("@cap", capacidad),
            New SqlParameter("@act", If(activo, 1, 0)),
            New SqlParameter("@id", seccionID))
    End Function

    Public Shared Function EliminarSeccion(seccionID As Integer) As Integer
        Return EjecutarComando(
            "DELETE FROM Secciones WHERE SeccionID = @id",
            New SqlParameter("@id", seccionID))
    End Function

    ' ============================================================
    ' TABLA: USUARIOS
    ' Columnas: UsuarioID, NombreUsuario, Contrasena, RolID,
    '           Email, Activo, FechaCreacion, UltimoAcceso
    ' ============================================================

    Public Shared Function ObtenerUsuarios() As DataTable
        Return EjecutarConsulta(
            "SELECT u.UsuarioID, u.NombreUsuario, u.RolID, " &
            "r.Nombre AS Rol, u.Email, " &
            "CASE WHEN u.Activo = 1 THEN 'Sí' ELSE 'No' END AS Activo, " &
            "u.FechaCreacion, u.UltimoAcceso " &
            "FROM Usuarios u " &
            "LEFT JOIN Roles r ON u.RolID = r.RolID " &
            "ORDER BY u.NombreUsuario")
    End Function

    Public Shared Function ValidarUsuario(nombreUsuario As String,
                                          contrasena As String) As DataTable
        Return EjecutarConsulta(
            "SELECT u.UsuarioID, u.NombreUsuario, u.RolID, r.Nombre AS Rol, u.Email " &
            "FROM Usuarios u " &
            "LEFT JOIN Roles r ON u.RolID = r.RolID " &
            "WHERE u.NombreUsuario=@usr AND u.Contrasena=@pwd AND u.Activo=1",
            New SqlParameter("@usr", nombreUsuario),
            New SqlParameter("@pwd", contrasena))
    End Function

    Public Shared Function RegistrarUltimoAcceso(usuarioID As Integer) As Integer
        Return EjecutarComando(
            "UPDATE Usuarios SET UltimoAcceso=GETDATE() WHERE UsuarioID=@id",
            New SqlParameter("@id", usuarioID))
    End Function

    Public Shared Function AgregarUsuario(nombreUsuario As String, contrasena As String,
                                           rolID As Integer, email As Object,
                                           activo As Boolean) As Integer
        Return EjecutarComando(
            "INSERT INTO Usuarios (NombreUsuario, Contrasena, RolID, Email, " &
            "Activo, FechaCreacion) " &
            "VALUES (@usr, @pwd, @rol, @email, @act, GETDATE())",
            New SqlParameter("@usr", nombreUsuario),
            New SqlParameter("@pwd", contrasena),
            New SqlParameter("@rol", rolID),
            New SqlParameter("@email", If(email Is Nothing OrElse email.ToString() = "",
                                          DBNull.Value, email)),
            New SqlParameter("@act", If(activo, 1, 0)))
    End Function

    Public Shared Function ActualizarUsuario(usuarioID As Integer, nombreUsuario As String,
                                              contrasena As String, rolID As Integer,
                                              email As Object, activo As Boolean) As Integer
        Return EjecutarComando(
            "UPDATE Usuarios SET NombreUsuario=@usr, Contrasena=@pwd, " &
            "RolID=@rol, Email=@email, Activo=@act WHERE UsuarioID=@id",
            New SqlParameter("@usr", nombreUsuario),
            New SqlParameter("@pwd", contrasena),
            New SqlParameter("@rol", rolID),
            New SqlParameter("@email", If(email Is Nothing OrElse email.ToString() = "",
                                          DBNull.Value, email)),
            New SqlParameter("@act", If(activo, 1, 0)),
            New SqlParameter("@id", usuarioID))
    End Function

    Public Shared Function EliminarUsuario(usuarioID As Integer) As Integer
        Return EjecutarComando(
            "DELETE FROM Usuarios WHERE UsuarioID = @id",
            New SqlParameter("@id", usuarioID))
    End Function

End Class