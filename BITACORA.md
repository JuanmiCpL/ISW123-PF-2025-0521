## 2026-12-10
1 h 15 min
Hice: Creé el repositorio público ISW123-PF-2025-0521, configuré la solución de Windows Forms en Visual Studio con la estructura de carpetas (Datos/Modelos, Datos/Dal, Servicios, Utilidades) y ejecuté el script SQL de la base de datos CarWashDB con las tablas Lavadores, Turnos y Cobros.
Problema: Al crear el proyecto inicialmente quedó fuera de la carpeta clonada del repositorio y Git intentaba rastrear archivos temporales de .vs y obj.
Cómo lo resolví: Moví los archivos de la solución dentro de la carpeta del repositorio y agregué un archivo .gitignore desde Visual Studio para excluir .vs/, bin/ y obj/.
Commit: "Estructura inicial del proyecto, script BD y gitignore"

## 2026-12-10
1 h 30 min
Hice: Implementé la capa Datos/Modelos con los enums (TipoVehiculo, EstadoTurno), el record inmutable ComprobanteCobro, la interfaz ICobrable, la jerarquía abstracta ServicioLavado (LavadoSencillo y LavadoCompleto), la clase Lavador implementando IEnumerable<Turno> y el genérico RepositorioMemoria<T>.
Problema: Necesitaba garantizar que ningún vehículo se registrara sin placa o con precio base menor o igual a cero, además de mantener el repositorio genérico en memoria sincronizado con la base de datos.
Cómo lo resolví: Agregué validaciones con ArgumentException y ArgumentOutOfRangeException en los setters de ServicioLavado y restringí el genérico con where T : class para manejar búsquedas seguras por clave.
Commit: "Crear capa Modelos, jerarquía de servicios y repositorio genérico"