# LogiMarket 360 — Gestión de Pedidos, Inventario y Entregas (.NET 8, WinForms)

Solución en 5 proyectos con **Clean Architecture** y **23 patrones GoF** (más Repository, Unit of Work, Outbox, CQRS básico).
Cada interfaz, clase, enum y record está en **su propio archivo**, y cada archivo empieza con un comentario que indica
**qué patrón (o rol) usa y por qué**.

> ⚠️ **Estado de verificación:** el código se escribió en un entorno sin SDK de .NET ni acceso a NuGet, por lo que
> **no pude compilarlo ni ejecutar las pruebas allí**. Está revisado a mano, pero haz primero `dotnet build`
> y pásame cualquier error del compilador para corregirlo.

## Estructura

```
LogiMarket360.sln
src/
  LogiMarket.Domain          Entidades, reglas, State, Strategy, Composite, Iterator, Visitor,
                             Abstract Factory, Builder, Prototype, Memento, Template Method
  LogiMarket.Application     Puertos (interfaces), casos de uso, Facade, Command, Chain, Observer, Outbox,
                             Proxy, Decorator, Factory Method, Interpreter, Bridge, Flyweight, Mediator, Singleton
  LogiMarket.Infrastructure  EF Core + SQLite, repositorios, Unit of Work, Adapter, notificadores, salidas, DI
  LogiMarket.WinForms        12 pantallas + Acceso (composition root)
tests/LogiMarket.Tests       ~90 casos de prueba xUnit (83 métodos, varios con datos de teoría) (unitarias + integración con SQLite temporal)
scripts/                     generar-migracion.ps1, ejecutar-pruebas.ps1
```

Dependencias: `WinForms → Application, Infrastructure(solo DI) → Domain`; `Infrastructure → Application → Domain`.
Domain y Application **no** referencian EF Core, SQLite ni WinForms.

## Primeros pasos

```powershell
dotnet restore
dotnet build
.\scripts\generar-migracion.ps1     # UNA vez: crea la migración InitialCreate
dotnet test
dotnet run --project src/LogiMarket.WinForms
```

* La BD (`%LocalAppData%\LogiMarket360\logimarket.db`) se crea sola al iniciar: aplica migraciones y luego una
  **semilla idempotente**. Mientras no generes la migración usa `EnsureCreated` como respaldo (mismo esquema).
* Comprobantes TXT: `%LocalAppData%\LogiMarket360\comprobantes`.
* Usuarios de demostración (ficticios): `admin/Admin123*`, `ventas/Ventas123*`, `bodega/Bodega123*`, `consulta/Consulta123*`.
* Datos semilla: P01 Mouse 20.00 (stock 8), P02 Teclado 30.00 (5), P03 Memoria 10.00 (20), P04, P05; KIT_OFICINA
  (P01+P02) y KIT_TELETRABAJO (KIT_OFICINA+P03 = 60.00); clientes Ana (VIP), Luis, Carmen.

## Reglas implementadas

`total = subtotal − descuento + tarifa` (decimal, `AwayFromZero`, sin IVA). Descuento: VIP 10 %, MAYORISTA 15 % con
≥ 10 unidades físicas (gana por prioridad, no se acumulan). Entrega: ESTÁNDAR 5.00/3 días, EXPRÉS 12.00/1 día.
Estados: BORRADOR → VALIDADO → PAGADO → DESPACHADO → ENTREGADO (CANCELADO solo desde BORRADOR/VALIDADO).
Devolución total: DEFECTO ≤ 30 días, ARREPENTIMIENTO ≤ 7 días y sin uso; reembolso = subtotal − descuento (sin tarifa).

## Dónde está cada patrón

| Patrón | Archivos principales | Por qué |
|---|---|---|
| Singleton | `Application/Metricas/MetricasSesion.cs` (+ `AddSingleton`) | Un único contador de sesión thread-safe |
| Factory Method | `Application/Notificaciones/CreadorNotificador.cs`, `Infrastructure/Notificaciones/CreadorNotificador{Email,Sms}.cs` | Nadie hace `new` de un notificador fuera del creador |
| Abstract Factory | `Domain/Entrega/*` | Familias ESTÁNDAR/EXPRÉS (tarifa+plazo+etiqueta) sin mezclar |
| Builder | `Domain/Pedidos/PedidoBuilder.cs` | Pedido válido solo si está completo |
| Prototype | `Domain/Borrador/PedidoBorrador.cs`, `LineaBorrador.cs` | Plantillas con clon profundo |
| Adapter | `Infrastructure/Pagos/PasarelaLegadaAdapter.cs` | Integra API legada incompatible sin tocarla |
| Bridge | `Application/Reportes/Comprobante*.cs`, `ISalidaDocumento`, `Infrastructure/Salidas/*` | 2 comprobantes × 2 salidas |
| Composite | `Domain/Catalogo/*` | Kits anidados con precio/peso recursivos y detección de ciclos |
| Decorator | `Application/Pagos/AuditoriaPagoDecorator.cs` | Auditoría INICIO/FIN/ERROR del cobro |
| Facade | `Application/Comandos/ConfirmacionPedidoFacade.cs` | Una operación coordina validar→cobrar→persistir→publicar |
| Flyweight | `Application/Catalogo/CatalogoVisualFlyweightFactory.cs` | Metadatos compartidos en 1.000+ filas |
| Proxy | `Application/Pagos/PagoAutorizadoProxy.cs` | Control de rol antes del cobro |
| Chain of Responsibility | `Application/Validacion/*` | Cliente → líneas → stock → condiciones |
| Command | `Application/Comandos/*Command.cs`, `InvocadorComandos.cs` | Botones y pruebas usan el mismo comando |
| Interpreter | `Application/Consultas/Interprete/*` | Filtros `ESTADO = PAGADO AND TOTAL >= 50` sin SQL concatenado |
| Iterator | `Domain/Catalogo/Iteracion/*` | Recorre componentes físicos de kits |
| Mediator | `Application/Mediacion/*`, `WinForms/Vistas/VistaBase.cs` | Las pantallas no se conocen entre sí |
| Memento | `Domain/Borrador/MementoBorrador.cs`, `HistorialBorrador.cs` | Deshacer/rehacer (máx. 5), bloqueo al confirmar |
| Observer | `Application/Eventos/*` | Notificación, métricas y auditoría reaccionan al evento |
| State | `Domain/Pedidos/Estados/*` | Cada estado define sus transiciones |
| Strategy | `Domain/Descuentos/*` | Políticas de descuento intercambiables con prioridad |
| Template Method | `Domain/Devoluciones/ProcesoDevolucionBase.cs` | Algoritmo fijo, variantes DEFECTO/ARREPENTIMIENTO |
| Visitor | `Domain/Catalogo/Visitantes/*` | Desglose físico y peso logístico sin tocar el catálogo |

Arquitectura: **Repository** (`Infrastructure/Repositorios`), **Unit of Work** (`Persistencia/UnitOfWork.cs` sobre
DbContext + transacción), **Transactional Outbox** (`EventoOutbox`, `ProcesadorOutbox`), **CQRS básico**
(`Application/Comandos` vs `Application/Consultas`).

## Decisiones de diseño a destacar

* **Cobro consistente:** se valida y cobra *fuera* de la transacción; luego una única transacción descuenta stock,
  registra pago, cambia estado y guarda el Outbox. Si falla (concurrencia/duplicado) se **compensa con reembolso
  simulado** y se reintenta ante conflictos transitorios. Hay índices únicos (clave de idempotencia, referencia,
  pedido por pago, devolución por pedido) y token de concurrencia `Version` en Producto/Pedido.
* **Seguridad real:** los permisos se verifican en Application (`IAutorizador`) y en el Proxy de pago; los botones
  deshabilitados son solo ayuda visual. Contraseñas con PBKDF2-SHA256 + sal.
* **Auditoría independiente:** `RegistradorAuditoria` usa `IDbContextFactory` (otra conexión) para sobrevivir a rollbacks.
* **Pantalla Demostración (solo ADMIN):** cambia proveedor de pago, fuerza fallo de cobro/Outbox y mide el Flyweight;
  solo afecta a pasarelas y notificadores *simulados*.
* **Snapshots:** cada línea guarda SKU/cantidad/precio de sus componentes; cambiar el catálogo no altera pedidos viejos.

## Limitaciones conocidas

* Migración inicial no incluida (hay que generarla con el script; ver arriba).
* Sin factura tributaria: los comprobantes son internos de demostración.
* Concurrencia validada para SQLite local; el reintento ante `SQLITE_BUSY` cubre el caso típico pero no es un
  sustituto de un motor cliente-servidor.
