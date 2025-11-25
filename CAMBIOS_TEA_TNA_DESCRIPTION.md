# Cambios Implementados: TEA/TNA en Bancos, Banco Opcional y Description en Propiedades

## 📋 Resumen de Cambios

Se implementaron 6 grandes mejoras en la API de Urbania360:

1. ✅ **Nuevo campo `AnnualRateTna` en bancos** - Soporte para TNA además de TEA
2. ✅ **Banco opcional en simulaciones** - Con lógica inteligente de tasas
3. ✅ **`BankSummaryDto` en respuestas** - Info completa del banco en simulaciones
4. ✅ **Nuevo campo `Description` en propiedades** - Descripciones opcionales
5. ✅ **Migración EF aplicada** - Base de datos actualizada
6. ✅ **SQL para datos existentes** - Script generado para actualizar registros

---

## 1. ✅ Nuevo Campo `AnnualRateTna` en Bancos

### Entidad Bank

**Archivo**: `Urbania360.Domain/Entities/Bank.cs`

```csharp
/// <summary>
/// Tasa anual TEA del banco (Tasa Efectiva Anual)
/// </summary>
[Column(TypeName = "decimal(6,4)")]
public decimal? AnnualRateTea { get; set; }

/// <summary>
/// Tasa anual TNA del banco (Tasa Nominal Anual)
/// </summary>
[Column(TypeName = "decimal(6,4)")]
public decimal? AnnualRateTna { get; set; }  // NUEVO
```

### DTOs de Bank

**Archivo**: `Urbania360.Api/DTOs/Banks/BankRequest.cs`

```csharp
public class BankRequest
{
    public string Name { get; set; }
    public string? Description { get; set; }  // NUEVO
    
    [Range(0.0001, 0.5, ErrorMessage = "La tasa TEA debe estar entre 0.01% y 50%")]
    public decimal AnnualRateTea { get; set; }
    
    [Range(0.0001, 0.5, ErrorMessage = "La tasa TNA debe estar entre 0.01% y 50%")]
    public decimal AnnualRateTna { get; set; }  // NUEVO
    
    public DateTime? EffectiveFrom { get; set; }
}

public class BankResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }  // NUEVO
    public decimal AnnualRateTea { get; set; }
    public decimal AnnualRateTna { get; set; }  // NUEVO
    public DateTime? EffectiveFrom { get; set; }
}

public class BankSummaryDto  // NUEVO DTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal AnnualRateTea { get; set; }
    public decimal AnnualRateTna { get; set; }
}
```

---

## 2. ✅ Banco Opcional en Simulaciones

### Lógica de Tasas

**Archivo**: `Urbania360.Api/Controllers/SimulationsController.cs`

```csharp
// Determinar las tasas a usar según si se seleccionó banco o no
decimal? teaToUse = request.TEA;
decimal? tnaToUse = request.TNA;

if (bank != null)
{
    // Si hay banco seleccionado, usar las tasas del banco según RateType
    // (ignorar las tasas manuales del request)
    if (request.RateType == RateType.TEA)
    {
        teaToUse = bank.AnnualRateTea;
        tnaToUse = null;
    }
    else // RateType.TNA
    {
        tnaToUse = bank.AnnualRateTna;
        teaToUse = null;
    }
}
```

### Comportamiento

| Escenario | BankId | RateType | Tasa Usada |
|-----------|--------|----------|------------|
| **Sin banco** | `null` | TEA | `request.TEA` (manual) |
| **Sin banco** | `null` | TNA | `request.TNA` (manual) |
| **Con banco** | `1` (BCP) | TEA | `bank.AnnualRateTea` (8.50%) |
| **Con banco** | `1` (BCP) | TNA | `bank.AnnualRateTna` (8.17%) |

---

## 3. ✅ `BankSummaryDto` en Respuestas de Simulación

### SimulationResponse Actualizado

**Archivo**: `Urbania360.Api/DTOs/Simulations/SimulationResponse.cs`

**Antes:**
```csharp
public int? BankId { get; set; }
public string? BankName { get; set; }
```

**Después:**
```csharp
/// <summary>
/// Información del banco seleccionado (null si no se seleccionó banco)
/// </summary>
public BankSummaryDto? Bank { get; set; }
```

### Ejemplo de Respuesta

```json
{
  "id": "...",
  "clientName": "Juan Pérez",
  "bank": {
    "id": 1,
    "name": "BCP",
    "annualRateTea": 0.085,
    "annualRateTna": 0.0817
  },
  "principal": 100000,
  ...
}
```

---

## 4. ✅ Nuevo Campo `Description` en Propiedades

### Entidad Property

**Archivo**: `Urbania360.Domain/Entities/Property.cs`

```csharp
/// <summary>
/// Descripción detallada de la propiedad (opcional)
/// </summary>
[MaxLength(1000)]
public string? Description { get; set; }
```

### DTOs Actualizados

**PropertyCreateRequest** y **PropertyUpdateRequest:**
```csharp
[StringLength(1000, ErrorMessage = "La descripción no puede exceder 1000 caracteres")]
public string? Description { get; set; }
```

**PropertyResponse:**
```csharp
public string? Description { get; set; }
```

### Controller Actualizado

**Archivo**: `Urbania360.Api/Controllers/PropertiesController.cs`

```csharp
// En CreateProperty:
var property = new Property
{
    ...
    Description = request.Description,  // NUEVO
    ...
};

// En UpdateProperty:
property.Description = request.Description;  // NUEVO
```

---

## 5. ✅ Migración EF Aplicada

### Migración Generada

**Archivo**: `Urbania360.Infrastructure/Migrations/20251125085608_AddTnaAndPropertyDescription.cs`

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.AddColumn<string>(
        name: "Description",
        table: "Properties",
        type: "nvarchar(1000)",
        maxLength: 1000,
        nullable: true);

    migrationBuilder.AddColumn<decimal>(
        name: "AnnualRateTna",
        table: "Banks",
        type: "decimal(6,4)",
        precision: 6,
        scale: 4,
        nullable: true);
}
```

### Comandos Ejecutados

```bash
# Crear migración
dotnet ef migrations add AddTnaAndPropertyDescription --project Urbania360.Infrastructure --startup-project Urbania360.Api

# Aplicar migración
dotnet ef database update --project Urbania360.Infrastructure --startup-project Urbania360.Api
```

---

## 6. ✅ SQL para Actualizar Datos Existentes

### Script SQL

**Archivo**: `Scripts/UpdateExistingData.sql`

```sql
-- Actualizar bancos con TNA
UPDATE Banks SET AnnualRateTna = 0.0817 WHERE Name = 'BCP';
UPDATE Banks SET AnnualRateTna = 0.0854 WHERE Name = 'Interbank';
UPDATE Banks SET AnnualRateTna = 0.0880 WHERE Name = 'Scotiabank';

-- Actualizar propiedades con descripciones
UPDATE Properties 
SET Description = 'Hermosa casa de 2 pisos con acabados de primera...'
WHERE Code = 'P0001';
-- (ver script completo para todas las propiedades)
```

### ⚠️ IMPORTANTE: Ejecutar Script SQL

Después de desplegar, ejecuta el script `Scripts/UpdateExistingData.sql` en tu base de datos Azure SQL para actualizar los bancos y propiedades existentes con los nuevos valores.

---

## 📊 Seed Data Actualizado

### Bancos con TEA/TNA

**Archivo**: `Urbania360.Infrastructure/Data/AppDbInitializer.cs`

| Banco | TEA | TNA |
|-------|-----|-----|
| **BCP** | 8.50% | 8.17% |
| **Interbank** | 8.90% | 8.54% |
| **Scotiabank** | 9.20% | 8.80% |

### Propiedades con Description

| Código | Título | Descripción |
|--------|--------|-------------|
| P0001 | Casa moderna en San Borja | "Hermosa casa de 2 pisos con acabados de primera, 4 dormitorios..." |
| P0002 | Departamento en Miraflores | "Moderno departamento con vista al mar, 3 dormitorios..." |
| P0003 | Oficina en San Isidro | "Oficina prime en el centro financiero de Lima..." |
| P0004 | Terreno en Pachacamac | "Extenso terreno en zona de expansión urbana..." |

---

## 🔄 Impacto en Endpoints

### GET /api/v1/banks

```json
{
  "data": [
    {
      "id": 1,
      "name": "BCP",
      "description": "Banco de Crédito del Perú",
      "annualRateTea": 0.085,
      "annualRateTna": 0.0817,
      "effectiveFrom": "2025-11-21T19:27:52.773Z"
    }
  ]
}
```

### POST /api/v1/banks

```json
// Request
{
  "name": "BBVA",
  "description": "Banco BBVA Perú",
  "annualRateTea": 0.088,
  "annualRateTna": 0.0845,
  "effectiveFrom": "2025-11-25"
}
```

### GET /api/v1/properties/{id}

```json
{
  "id": "...",
  "code": "P0001",
  "title": "Casa moderna en San Borja",
  "description": "Hermosa casa de 2 pisos con acabados de primera...",
  "address": "Av. San Luis 1234",
  ...
}
```

### POST /api/v1/simulations (Con Banco)

```json
// Request
{
  "clientId": "...",
  "bankId": 1,          // Se usa tasa del banco
  "rateType": 1,        // TEA
  "tea": 0.10,          // Se ignora, se usa bank.AnnualRateTea
  "principal": 100000,
  ...
}

// Response
{
  "id": "...",
  "bank": {
    "id": 1,
    "name": "BCP",
    "annualRateTea": 0.085,
    "annualRateTna": 0.0817
  },
  "tea": 0.085,         // Tasa del banco
  "principal": 100000,
  ...
}
```

### POST /api/v1/simulations (Sin Banco)

```json
// Request
{
  "clientId": "...",
  "bankId": null,       // Sin banco
  "rateType": 1,        // TEA
  "tea": 0.10,          // Se usa esta tasa manual
  "principal": 100000,
  ...
}

// Response
{
  "id": "...",
  "bank": null,         // Sin banco asociado
  "tea": 0.10,          // Tasa manual
  "principal": 100000,
  ...
}
```

---

## 📁 Archivos Modificados (12 archivos)

### Domain Layer
1. ✅ `Urbania360.Domain/Entities/Bank.cs` - Agregado `AnnualRateTna`
2. ✅ `Urbania360.Domain/Entities/Property.cs` - Agregado `Description`

### Infrastructure Layer
3. ✅ `Urbania360.Infrastructure/Data/UrbaniaDbContext.cs` - Configuración de nuevos campos
4. ✅ `Urbania360.Infrastructure/Data/AppDbInitializer.cs` - Seed data actualizado
5. ✅ `Urbania360.Infrastructure/Migrations/20251125085608_AddTnaAndPropertyDescription.cs` - Nueva migración

### Api Layer
6. ✅ `Urbania360.Api/DTOs/Banks/BankRequest.cs` - DTOs actualizados + `BankSummaryDto`
7. ✅ `Urbania360.Api/DTOs/Properties/PropertyCreateRequest.cs` - Agregado `Description`
8. ✅ `Urbania360.Api/DTOs/Properties/PropertyUpdateRequest.cs` - Agregado `Description`
9. ✅ `Urbania360.Api/DTOs/Properties/PropertyResponse.cs` - Agregado `Description`
10. ✅ `Urbania360.Api/DTOs/Simulations/SimulationResponse.cs` - Cambiado a `BankSummaryDto`
11. ✅ `Urbania360.Api/Controllers/SimulationsController.cs` - Lógica de tasas por banco
12. ✅ `Urbania360.Api/Controllers/PropertiesController.cs` - Manejo de `Description`
13. ✅ `Urbania360.Api/Validators/PropertyCreateRequestValidator.cs` - Validación `Description`
14. ✅ `Urbania360.Api/Validators/PropertyUpdateRequestValidator.cs` - Validación `Description`
15. ✅ `Urbania360.Api/Mappings/MappingProfile.cs` - Mapeo `Bank -> BankSummaryDto`

### Scripts
16. ✅ `Scripts/UpdateExistingData.sql` - SQL para actualizar datos existentes

---

## ✅ Validación y Resultados

### Compilación
```bash
✅ dotnet build Urbania360.sln
Build succeeded in 3.7s
```

### Migración
```bash
✅ dotnet ef database update
Applying migration '20251125085608_AddTnaAndPropertyDescription'.
Done.
```

### Ejecución
```bash
✅ dotnet run (en Urbania360.Api)
Now listening on: http://localhost:5294
```

### Swagger
- ✅ Nuevos campos de banco documentados
- ✅ BankSummaryDto en respuestas de simulación
- ✅ Description en propiedades

---

## 🚀 Próximos Pasos

1. **Ejecutar SQL de datos existentes:**
   ```bash
   # En Azure SQL o tu cliente SQL preferido
   > Scripts/UpdateExistingData.sql
   ```

2. **Probar en Swagger:**
   - `GET /api/v1/banks` - Verificar que devuelve TNA
   - `POST /api/v1/simulations` - Con y sin banco
   - `GET /api/v1/properties/{id}` - Verificar Description

3. **Actualizar Frontend:**
   - Manejar `bank` como objeto en vez de `bankId` + `bankName`
   - Deshabilitar campos de tasa cuando se selecciona banco
   - Mostrar `description` en detalle de propiedades

---

## 📝 Notas para Frontend

### Cambio Breaking en SimulationResponse

**Antes:**
```typescript
interface SimulationResponse {
  bankId?: number;
  bankName?: string;
  // ...
}
```

**Después:**
```typescript
interface BankSummary {
  id: number;
  name: string;
  annualRateTea: number;
  annualRateTna: number;
}

interface SimulationResponse {
  bank?: BankSummary;  // Cambio de bankId/bankName a objeto bank
  // ...
}
```

### Lógica de Tasa en Frontend

Cuando el usuario selecciona un banco:
- Deshabilitar el input de TEA/TNA manual
- Mostrar la tasa del banco seleccionado (obtenida del endpoint GET /banks)
- El backend ignorará cualquier tasa enviada y usará la del banco

---

**Fecha de implementación**: 2025-11-25
**Versión**: 1.1.0
