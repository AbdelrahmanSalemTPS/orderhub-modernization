# OrderHub Migration Guide

## Migration Strategy

OrderHub modernization follows the **Strangler Fig** pattern. The legacy 1,800-line `OrderProcessor` remains in production while a .NET 8 replacement is introduced alongside it. Callers switch to `LegacyOrderProcessorAdapter`, preserving `string ProcessOrder(...)` while routing to the new pipeline.

Migration proceeds incrementally:

1. Deploy new libraries (`OrderHub.Application`, `OrderHub.Infrastructure`, `OrderHub.Compatibility`) without changing business outcomes.
2. Replace direct `new OrderProcessor()` usage in WebForms, Razor, and ASMX callers with the adapter via DI.
3. Before extracting each rule, write **characterization tests** against legacy behavior, locking in pricing, inventory checks, payment behavior, and failure messages.
4. Extract rules into Application layer components one feature at a time; keep tests green before shifting traffic.
5. Route traffic via **feature flags** between legacy and modern processors.

**Feature flag strategy:** per-environment rollout, per-school cohort rollout, optional percentage-based gradual rollout, and instant rollback to the legacy processor.

## Keeping the System Online

The adapter ensures **zero caller signature changes**. Callers continue to receive `"OK"` or `"FAIL: ..."` strings.

Both implementations run in parallel:

- `OrderHub:UseModernProcessor = true` routes through the modern async pipeline.
- `false` delegates to a registered legacy delegate for instant fallback.

Deploy new assemblies as side-by-side DLLs. No downtime beyond an IIS app-pool recycle. The sync `ProcessOrder` shim supports WebForms and ASMX; async `ProcessOrderAsync` is available for newer callers.

## Observability

Operationally safe migration requires **structured logging**, **metrics**, **error-rate and payment-failure monitoring** with cutover alerting, and **divergence tracking** when shadow mode compares legacy vs. modern outcomes (subtotal, failure code, SKU).

## Rollback Strategy

Rollback requires a single configuration change:

```json
{ "OrderHub": { "UseModernProcessor": false } }
```

Set in `web.config` appSettings or environment-specific config. The router immediately delegates to the legacy delegate—no caller redeployment. Monitor error rates and payment failures for 15 minutes after any cutover; revert config if anomalies appear.

## Risk to Leadership

**Primary risk:** Hidden business rules and undocumented dependencies inside the legacy 1,800-line `OrderProcessor` may surface under production load. Undiscovered logic can cause **pricing discrepancies**, **inventory inconsistencies**, **payment failures**, and **customer-impacting issues during August peak traffic**.

**Mitigation:** Run **shadow-mode comparison** for two weeks before full cutover. Execute both processors on every order; log and alert on divergences (subtotal, failure reason, SKU); always return the legacy result to the customer. Add a characterization test for every logged difference before enabling modern routing for that cohort.
