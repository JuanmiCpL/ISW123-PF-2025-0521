# CarWashApp — Sistema de Gestión de Turnos y Cobros (ISW-123)

Aplicación de escritorio desarrollada en **C# (.NET 8.0 - Windows Forms)** con persistencia en **SQL Server (`CarWashDB`)** para administrar el flujo operativo de un Car Wash: registro de vehículos, asignación de lavadores, control estricto de estados, facturación con descuentos automáticos y exportación asíncrona de cierre de caja.

---

## Arquitectura del Proyecto

```text
CarWashApp/
├── Datos/
│   ├── Modelos/          # Enums, record ComprobanteCobro, interfaz ICobrable, jerarquía ServicioLavado, Turno, Lavador (IEnumerable<T>) y RepositorioMemoria<T>
│   └── Dal/              # ConexionBD, LavadorDAL, TurnoDAL y CobroDAL (Microsoft.Data.SqlClient)
├── Servicios/            # GestorCarWash (reglas de negocio, eventos, lambdas, async) y ReglaCarWashException
├── Utilidades/           # ExtensionesCarWash, ColumnaAttribute y GeneradorReportes (Reflection + StringBuilder es-DO)
├── CarWash.cs            # Interfaz gráfica Windows Forms
└── BITACORA.md           # Registro cronológico de sesiones de desarrollo