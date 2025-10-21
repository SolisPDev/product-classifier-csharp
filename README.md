# 🏷️ Product Classifier - Clasificador Automático de Productos

Aplicación de consola en C# .NET que clasifica productos automáticamente asignando identificadores únicos basados en su categoría, con sistema de previsualización, aplicación y reversión de cambios.

## 🎯 Características

- ✅ **Clasificación automática** - Genera identificadores únicos por categoría
- ✅ **Previsualización** - Ver cambios antes de aplicarlos
- ✅ **Aplicación controlada** - Confirmación antes de modificar datos
- ✅ **Reversión completa** - Deshacer clasificación con un clic
- ✅ **Estadísticas en tiempo real** - Monitoreo del estado de clasificación
- ✅ **Sistema de logging** - Registro detallado de todas las operaciones
- ✅ **Identificadores inteligentes** - Prefijos basados en categoría + numeración secuencial
- ✅ **Interfaz visual clara** - Menú interactivo con colores y símbolos

## 🛠️ Tecnologías Utilizadas

- **C# .NET 6/8** - Lenguaje y framework
- **Microsoft.Data.SqlClient** - Conexión a SQL Server
- **SQL Server** - Base de datos
- **Visual Studio 2022** - IDE

## 📋 Requisitos Previos

- Visual Studio 2022 o superior
- .NET 6.0 SDK o superior
- SQL Server (LocalDB, Express o cualquier edición)
- Base de datos con tabla de productos

## 🚀 Instalación y Configuración

### 1. Clonar el repositorio
```bash
git clone https://github.com/TU-USUARIO/product-classifier-csharp.git
cd product-classifier-csharp
```

### 2. Configurar la base de datos

Ejecuta este script en SQL Server:
```sql
USE PortfolioDB;
GO

-- Agregar columna Identificador si no existe
ALTER TABLE Productos
ADD Identificador NVARCHAR(20) NULL;
GO
```

### 3. Configurar la cadena de conexión

Edita `Program.cs` línea 11:
```csharp
static string connectionString = "Server=localhost;Database=PortfolioDB;Integrated Security=true;TrustServerCertificate=true;";
```

### 4. Ejecutar
```bash
dotnet restore
dotnet build
dotnet run
```

O presiona **F5** en Visual Studio.

## 📖 Uso

### Menú Principal
```
┌─────────────────────────────────────────────┐
│              MENÚ PRINCIPAL                 │
├─────────────────────────────────────────────┤
│  1. 👁  Previsualizar clasificación         │
│  2. ✓  Aplicar clasificación                │
│  3. ↺  Revertir clasificación               │
│  4. 📊 Ver estadísticas                     │
│  5. 🚪 Salir                                │
└─────────────────────────────────────────────┘
```

### 1. Previsualizar Clasificación

Muestra cómo quedarían los identificadores SIN aplicar cambios:
```
═══ Electrónica ═══
  PROD001 - Laptop Dell Inspiron → [ELEC-001]
  PROD004 - Monitor Samsung 24 → [ELEC-002]

═══ Accesorios ═══
  PROD002 - Mouse Logitech → [ACCE-001]
  PROD003 - Teclado Mecánico → [ACCE-002]
```

### 2. Aplicar Clasificación

Asigna los identificadores a los productos en la base de datos. Requiere confirmación.

### 3. Revertir Clasificación

Elimina TODOS los identificadores. Útil para reclasificar productos. Requiere confirmación.

### 4. Ver Estadísticas

Muestra resumen completo:
- Total de productos
- Productos clasificados vs sin clasificar
- Desglose por categoría

## 🔤 Lógica de Generación de Identificadores

### Formato: `[PREFIJO]-[NÚMERO]`

**Prefijo (4 caracteres):**
- Extraído de las primeras 4 letras de la categoría en mayúsculas
- Espacios removidos
- Ejemplos:
  - "Electrónica" → `ELEC`
  - "Accesorios" → `ACCE`
  - "Herramientas" → `HERR`
  - "Sin Categoría" → `PROD`

**Número (3 dígitos):**
- Secuencial dentro de cada categoría
- Con ceros a la izquierda: 001, 002, 003...

### Ejemplos Completos

| Categoría | Producto | Identificador |
|-----------|----------|---------------|
| Electrónica | Laptop | `ELEC-001` |
| Electrónica | Monitor | `ELEC-002` |
| Accesorios | Mouse | `ACCE-001` |
| Herramientas | Destornillador | `HERR-001` |

## 📄 Sistema de Logging

El sistema genera `clasificacion_log.txt` con:
```
[2025-10-21 15:30:00] === INICIO DE CLASIFICACIÓN ===
[2025-10-21 15:30:15] CLASIFICADO: PROD001 → ELEC-001
[2025-10-21 15:30:15] CLASIFICADO: PROD002 → ACCE-001
[2025-10-21 15:30:20] RESUMEN: 5 clasificados, 0 errores
[2025-10-21 15:30:25] === FIN DE CLASIFICACIÓN ===
```

## 🎨 Capturas de Pantalla

### Menú Principal
![Menu](https://github.com/SolisPDev/product-classifier-csharp/blob/main/menu.jpg)

### Previsualización
![Preview](https://github.com/SolisPDev/product-classifier-csharp/blob/main/preview.jpg)

### Clasificación Aplicada
![Applied](https://github.com/SolisPDev/product-classifier-csharp/blob/main/clasifica.jpg)

### Estadísticas
![Stats](https://github.com/SolisPDev/product-classifier-csharp/blob/main/estadistica.jpg)

## 💡 Casos de Uso

### Escenario 1: Primera Clasificación
1. Importas 100 productos nuevos
2. Usas **Opción 1** para previsualizar
3. Aplicas con **Opción 2**
4. Verificas con **Opción 4**

### Escenario 2: Reclasificación
1. Cambias categorías de algunos productos
2. Usas **Opción 3** para revertir
3. Usas **Opción 2** para reclasificar

### Escenario 3: Auditoría
1. Usas **Opción 4** para ver estado
2. Revisas `clasificacion_log.txt` para detalles

## 🔧 Personalización

### Cambiar Formato de Identificador

Modifica el método `GenerarPrefijo()`:
```csharp
static string GenerarPrefijo(string categoria)
{
    // Tu lógica personalizada aquí
    return "TU-PREFIJO";
}
```

### Cambiar Longitud del Número

En el método `AplicarClasificacion()`, modifica:
```csharp
string identificador = $"{prefijo}-{contador:D3}";  // D3 = 3 dígitos
```

## 🐛 Solución de Problemas

### "No hay productos sin clasificar"
- Verifica que la columna `Identificador` tenga valores NULL
- Usa **Opción 3** para revertir clasificación existente

### Error de conexión
- Verifica que SQL Server esté corriendo
- Confirma la cadena de conexión
- Verifica permisos en la base de datos

### Identificadores duplicados
- Usa **Opción 3** para limpiar
- Vuelve a aplicar con **Opción 2**

## 📚 Conceptos Demostrados

Este proyecto muestra:

- ✅ **Operaciones CRUD** completas en SQL Server
- ✅ **Diccionarios y agrupación** de datos en C#
- ✅ **Menús interactivos** en aplicaciones de consola
- ✅ **Confirmaciones de usuario** antes de operaciones críticas
- ✅ **Logging profesional** para auditoría
- ✅ **Separación de responsabilidades** en métodos
- ✅ **Manejo de NULL** en bases de datos
- ✅ **Formateo de strings** con interpolación
- ✅ **Clases auxiliares** para estructurar datos

## 🚀 Futuras Mejoras

- [ ] Soporte para múltiples formatos de prefijo
- [ ] Exportar clasificación a Excel/CSV
- [ ] Interfaz gráfica (WPF)
- [ ] Clasificación por múltiples criterios
- [ ] API REST para clasificación remota
- [ ] Historial de cambios con versionado

## 👨‍💻 Autor

**Tu Nombre**
- LinkedIn: [Antonio Solis Perales](https://linkedin.com/in/antoniosolisp)
- GitHub: [SolisPDev](https://github.com/SolisPDev)
- Email: solispantonio@horizondevs.net

## 📄 Licencia

Este proyecto está bajo la Licencia MIT.

## 🙏 Agradecimientos

Proyecto desarrollado como parte de mi portafolio profesional de transición hacia tecnologías modernas C# .NET.

---

⭐ Si este proyecto te resultó útil, ¡no olvides darle una estrella!
```

Guarda el archivo (Ctrl + S)

---

### **Crear archivo .gitignore**

1. Clic derecho en el proyecto → **Add** → **New Item**
2. **Text File** → Nombre: `.gitignore`
3. Copia este contenido:
```
## Visual Studio
.vs/
bin/
obj/
*.user
*.suo

## Archivos de log
*.log
clasificacion_log.txt