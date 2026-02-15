# Структура проекта, БД и моделей.

## Модели

### AbstractModel
- id: Guid

### MeasurementUnit
- name: String
- baseUnit: MeasurementUnit
- factor: Decimal

### Category
- name: String

### Storage
- name: String
- address: String

### Company
- name: String
- address: String
- inn: String
- account: String
- corrAccount: String
- bik: String
- ownership: String
- phone: String

### Emploee
- name: String
- phone: String
- description: String

### Client
- name: String
- phone: String
- description: String
- inn: String

### OperationType
- name: String

### Nomenclature
- name: String
- category: Category
- company: Company
- measurementUnit: MeasurementUnit

### Transaction
- emploee: Emploee
- company: Company
- nomenclature: Nomenclature
- operationType: OperationType
- measurementUnit: MeasurementUnit
- quantity: Decimal
- price: Decimal
- date: DateTimeOffset
- storage: Storage
- discount: Decimal
- ticketNumber: String
- description: String

### Settings
- company: Company
- data: JsonString