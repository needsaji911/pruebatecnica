# Code Review — Provider Assignment

## 1. Resumen general

El código tiene varios problemas en su diseño,  escalabilidad y seguridad.

No cuenta con asincronia real, ademas no cuenta con los lineamientos Solid, no genera transacciones y presenta riesgo de que el codigo presente inconsistencias en la selección de proveedores, con lo cual podria seleccionarse erroneamente un proveedor, no tener escalabilidad, dificultades para mantenimientos futuros y problemas de concurrencia.



## 2. Problemas identificados

### 2.1 Falta de asincronía real

El código no utiliza async/await, esto genera que no tenga escalabilidad y bloqueara el hilo, ademas de generar bajo rendimiento en el sistema.

### 2.2 No hay transacciones

No permite tener certeza de los datos al asignar proveedor debido a que tiene datos corruptos y pueden existir duplicidad en las asignaciones.

### 2.3 Problemas de concurrencia

No existe control para evitar que múltiples solicitudes asignen el mismo proveedor, puede sobrecargar al proveedor al no manejar una distribución de cargas para la asignación.


### 2.4 Lógica incorrecta de selección

El codigo no cuenta con un algoritmo claro para la asignación del proveedor, ya que no cuenta con criterios de selección para el usuario.

### 2.5 Falta de validaciones

No se percibe la validación de entradas, con lo cual podria generarse solicitudes erroneas y sobrecargar la base de datos con información sin calidad.



### 2.6 No cumple SOLID

El codigo como tal genera ambiguedad en la forma como esta escrito ya que combina la logica del negocio, con la logica de seleccion y el acceso a la información.
### 2.7 No hay DTOs

Hay la exposicion de entidades que generan problemas de seguridad para el cross scripting.

## 3. Riesgos técnicos

Existen multiples riesgos tecnicos, ya que no existira información confiable en las solicitudes, ademas se dificultaran las pruebas y el sistema no tengra escalabilidad.

## 4. Propuesta de solución

Para mejorar el codigo, sugiero:

1. Trabajar con Clean Architecture.
2. Trabajar bajo el modelo de capas (Domain, Application, Infrastructure)
3. Usar async/await
4. Implementar transacciones
5. Implementar algoritmo de selección
6. Uso de DTOs (ya que no se usan)

---

## 5. Código refactorizado

```csharp
public class ProviderOptimizerService : IProviderOptimizerService
{
    private readonly IProviderRepository _providerRepository;

    public ProviderOptimizerService(IProviderRepository providerRepository)
    {
        _providerRepository = providerRepository;
    }

    public async Task<ProviderDto> OptimizeAsync(OptimizeRequestDto request)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        var providers = await _providerRepository.GetAvailableAsync();

        if (!providers.Any())
            throw new Exception("No providers available");

        var bestProvider = providers
            .Select(p => new
            {
                Provider = p,
                Score = CalculateScore(p, request)
            })
            .OrderByDescending(x => x.Score)
            .First()
            .Provider;

        return new ProviderDto
        {
            Id = bestProvider.Id,
            Name = bestProvider.Name
        };
    }

    private double CalculateScore(Provider provider, OptimizeRequestDto request)
    {
        return (provider.Rating * 0.5) 
             + (1 / provider.Distance * 0.3)
             + (1 / provider.ETA * 0.2);
    }
}
```

---

## 6. Mejora de concurrencia

Se recomienda:

1. Control de concurrencia optimista (row version)
2. Manejo de retries
3. Uso de locks distribuidos (Redis)

---

## 7. Testing

Deberan complementarse las pruebas unitarias del algoritmo y las pruebas complementarias integradas a la base de datos.

---

## 8. Conclusión

El sistema se ve altamente comprometido por los problemas y riesgos antes descritos.

Por lo anterior se propone que se optimice el codigo para brindar, escalabilidad, fiablidad, seguridad y alineación con las reglas del negocio.