## 2026-12-10
1h
Hice: Creé el repositorio público ISW123-PF-2025-0521, configuré la solución de Windows Forms en Visual Studio con la 
estructura de carpetas (Datos/Modelos, Datos/Dal, Servicios, Utilidades) y ejecuté el script SQL de la base de datos 
CarWashDB con las tablas Lavadores, Turnos y Cobros.
Problema: Al crear el proyecto inicialmente quedó fuera de la carpeta clonada del repositorio y Git intentaba rastrear
archivos temporales de .vs y obj.
Cómo lo resolví: Moví los archivos de la solución dentro de la carpeta del repositorio y agregué un archivo .gitignore
desde Visual Studio para excluir .vs/, bin/ y obj/.
Commit: "Estructura inicial del proyecto, script BD y gitignore"

## 2026-12-10
25 min
Hice: Implementé la capa Datos/Modelos con los enums (TipoVehiculo, EstadoTurno), el record inmutable ComprobanteCobro,
la interfaz ICobrable, la jerarquía abstracta ServicioLavado (LavadoSencillo y LavadoCompleto), la clase Lavador
implementando IEnumerable<Turno> y el genérico RepositorioMemoria<T>.
Problema: Necesitaba garantizar que ningún vehículo se registrara sin placa o con precio base menor o igual a cero,
además de mantener el repositorio genérico en memoria sincronizado con la base de datos.
Cómo lo resolví: Agregué validaciones con ArgumentException y ArgumentOutOfRangeException en los setters de
ServicioLavado y restringí el genérico con where T : class para manejar búsquedas seguras por clave.
Commit: "Crear capa Modelos, jerarquía de servicios y repositorio genérico"

## 2026-12-10
40 min
Hice: Implementé la capa de acceso a datos en Datos/Dal con las clases ConexionBD, LavadorDAL, TurnoDAL y CobroDAL
usando Microsoft.Data.SqlClient y consultas asíncronas con parámetros SQL.
Problema: Necesitaba reconstruir las clases hijas correctas (LavadoSencillo o LavadoCompleto) al leer los turnos desde
SQL Server sin bloquear la interfaz de usuario.
Cómo lo resolví: Utilicé métodos async/await (ExecuteReaderAsync y ExecuteNonQueryAsync) y evalué la columna
TipoServicio para instanciar la subclase correspondiente de ServicioLavado.
Commit: "Implementar capa DAL para conexión asíncrona con CarWashDB"

## 2026-12-10
30 min
Hice: Implementé la capa Utilidades con la clase estática ExtensionesCarWash (búsqueda sin importar mayúsculas
y cálculo de descuento), el atributo personalizado ColumnaAttribute, el generador dinámico GeneradorReportes usando
Reflection, StringBuilder y formato cultural es-DO, y decoré el record ComprobanteCobro con los atributos de columna.
Problema: Apareció el error de compilación CS8863 debido a una declaración duplicada del record ComprobanteCobro dentro
de la carpeta Utilidades.
Cómo lo resolví: Eliminé el archivo duplicado en Utilidades y mantuve únicamente la declaración
en Datos/Modelos/ComprobanteCobro.cs con sus respectivos atributos [property: Columna].
Commit: "Implementar Utilidades con Reflection, StringBuilder es-DO y métodos de extensión"

## 2026-12-10
1h
Hice: Implementé la capa Servicios con la excepción personalizada ReglaCarWashException y la clase principal
GestorCarWash (reglas de negocio, expresiones switch con patrones, evento propio EstadoTurnoCambiado, filtros con
delegados Func<Turno, bool> y exportación asíncrona con progreso y cancelación).
Problema: Necesitaba controlar el flujo estricto de estados de cada turno y evitar que un lavador recibiera más de dos
vehículos activos simultáneamente sin bloquear la interfaz al consultar SQL Server.
Cómo lo resolví: Implementé validaciones de dominio lanzando ReglaCarWashException antes de persistir en SQL Server
y sincronizar los repositorios en memoria de forma asíncrona.
Commit: "Implementar capa Servicios con reglas de negocio, eventos, excepciones y async"

## 2026-12-10
3h
Hice: Diseñé y enlacé la interfaz gráfica principal en Windows Forms (CarWash.cs), conectando los controles de registro,
búsqueda dinámica con lambdas, flujo de estados, cobros con reporte por Reflection, dos suscriptores al evento
EstadoTurnoCambiado y exportación asíncrona con barra de progreso y cancelación.
Problema: Al ejecutar la aplicación surgió la excepción "Microsoft.Data.SqlClient is not supported on this platform" debido
a que la compilación en Any CPU no copiaba las librerías nativas de Windows para SQL Server.
Cómo lo resolví: Configuré PlatformTarget en x64 y RuntimeIdentifier en win-x64 dentro de CarWashApp.csproj y recompilé la
solución completa.
Commit: "Implementar interfaz Windows Forms y configurar plataforma x64 para SQL Server"