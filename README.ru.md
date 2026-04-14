# Task4

Упрощённый вариант рефакторинга.

Что изменено:
- большой метод в `SubscriptionRenewalService` разбит на маленькие шаги;
- валидация вынесена в `RenewalValidator`;
- все расчёты вынесены в `RenewalPricingService`;
- создание `RenewalInvoice` вынесено в `RenewalInvoiceFactory`;
- `LegacyBillingGateway` не изменялся, но обёрнут в `BillingGatewayAdapter`;
- `LegacyRenewalAppConsumer` не изменялся.

Что не менялось:
- внешний вызов `SubscriptionRenewalService`;
- бизнес-логика расчётов;
- `LegacyBillingGateway`;
- `Program.cs` в consumer-проекте.
