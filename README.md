# Задание 1. Анализ и планирование

## 1. Описание функциональности монолитного приложения

**Управление отоплением:**

* Пользователи могут удалённо включать и выключать отопление в своих домах через веб-интерфейс.
* Пользователи могут просматривать текущий статус системы отопления (включено / выключено).
* Система поддерживает привязку устройств отопления к конкретному дому и пользователю.
* Система синхронно обрабатывает команды управления и сохраняет актуальное состояние устройства в базе данных.

**Мониторинг температуры:**

* Пользователи могут просматривать текущую температуру в своих домах через веб-интерфейс.
* Система поддерживает получение показаний температуры с IoT-датчиков, установленных в комнатах (Living Room, Bedroom, Kitchen).
* Система поддерживает идентификацию датчиков по `sensorID` и привязку к местоположению (`location`).
* Система сохраняет показания датчиков в базе данных для последующего отображения.

## 2. Анализ архитектуры монолитного приложения

* **Язык программирования:** Go.
* **База данных:** PostgreSQL — единое реляционное хранилище для всех данных системы (сенсоры, показания температуры, состояние устройств).
* **Архитектура:** монолитная. Все компоненты системы — обработка HTTP-запросов, бизнес-логика управления отоплением, приём телеметрии с датчиков, работа с данными — находятся в рамках одного приложения и одного процесса.
* **Взаимодействие:** синхронное. Запросы обрабатываются последовательно: входящий HTTP-запрос блокирует поток до получения ответа от базы данных.
* **API:** REST HTTP. Ключевые эндпоинты — `POST /temperature` (приём показаний от датчиков), `GET /sensors` (получение списка датчиков с текущей температурой), `POST /sensors` (регистрация нового датчика).
* **Масштабируемость:** ограничена. Приложение можно масштабировать только целиком; нельзя независимо масштабировать, например, только компонент приёма телеметрии при росте числа датчиков.
* **Развёртывание:** требует полной остановки приложения. Любое изменение в любом компоненте влечёт полный редеплой.

## 3. Определение доменов и границы контекстов

**Домен «Управление устройствами» (Device Management)**
Отвечает за регистрацию и хранение данных об IoT-устройствах (датчиках). Включает создание сенсоров, привязку к комнатам и домам, хранение метаданных устройств. Ключевая сущность: `Sensor` (`sensorID`, `location`).

**Домен «Мониторинг температуры» (Temperature Monitoring)**
Отвечает за приём показаний температуры от датчиков и предоставление этих данных пользователю. Включает обработку входящих HTTP-запросов от IoT-устройств, хранение показаний и их отображение. Ключевая сущность: `TemperatureReading` (`sensorID`, `value`, `timestamp`).

**Домен «Управление отоплением» (Heating Control)**
Отвечает за обработку пользовательских команд включения и выключения отопления, а также за хранение и отображение текущего состояния системы. Ключевая сущность: `HeatingDevice` (`deviceID`, `status`, `houseID`).

**Домен «Управление пользователями» (User Management)**
Неявно присутствует в монолите: каждый пользователь имеет доступ только к устройствам своего дома. В текущей реализации граница этого домена не выделена явно.

## 4. Проблемы монолитного решения

* **Связность компонентов.** Изменение в логике приёма температуры требует полной остановки и перезапуска приложения, включая модуль управления отоплением, — даже если изменения его не касаются.
* **Ограниченная масштабируемость.** При росте числа датчиков и потока телеметрии нельзя масштабировать только компонент мониторинга — приходится масштабировать весь монолит целиком, что неэффективно по ресурсам.
* **Единая точка отказа.** Ошибка в одном домене (например, зависание при обработке показаний датчиков) приводит к недоступности всей системы, включая управление отоплением.
* **Затруднённое развитие.** Со временем границы между доменами размываются: бизнес-логика одного домена начинает напрямую обращаться к репозиторию другого, что увеличивает связность и усложняет тестирование.
* **Длинный цикл деплоя.** Любое изменение — даже исправление опечатки в одном домене — требует сборки, тестирования и деплоя всего приложения.

## 5. Визуализация контекста системы — диаграмма С4

Диаграмма контекста (C4 Level 1) показывает взаимодействие монолитного приложения WarmHouse с внешними акторами и системами.

[Посмотреть диаграмму](https://www.planttext.com?text=bLHDJnfH5DsJ-1zUMM42JDBIJLTMQggDrgdGT4a6cAWfp92PHzGqJGIgfg4fgN5jcpHDjq2aJ1M6lt3VF-gzT_YO5cpK1SxST-x7EVUyMN6buSXgkIJU64vvtQwwPYwTogLjIvg7SYco57cmRnLArQ8fzgIik4yqpJ4EahlxSg-QHx1J8AGbamMxh5LAXaMr4guiblRpMZgLq2dqUcjJAnkkD1rjLZjPGIGrq4t7jQqO5OkBA7m57sxK9-ZZ_owqLHrwz1wbitEuWJPSKGHwwbJWemy3Q2S5V8UHEiR3Be9RU5WNu6Ek3oF2mX0y_1q8y0G3VLMZH5N7Pu_wS0et6s1AZshXOKCTguPGPnpeGLyWj0UT1EOC2Op77p3mMzMIqMKYapb2ckNSgbsrYePp53j0LVTOrVmuX3ocKaUNnRkbYC2_82zMjYsxXDg6GM9h72G9dji9djz3LZxycZ130IwXmm9qUF3cb1DS1neXy4erXMhCX0goLMkXL74nRaJlWqcn4SAkyQNF1IbNrMWDrFCCWTIi6nVgX7iG0bMjaTpK0JV3rIdaSGWRgIPhzpuatzgXZBccvTgEIsk_29Nt5Y-fIU9isDa4ljLugpvj1R6e0yx3KPx8dp8VeaeztEX4eY6xhQrEmhwwn538MUhpBIei78gHOZsRrV-onxCyCwpOhjnrJAAe1u-PLvliys_i-POwHSe-JOebSKjVu08d-X6IbfIVCa5HaHQhVHoiuHw3UWlND2Vcd5LKQqnjnooDxt38n7Uybl7xNqhIYOJD24tih6Mougc-GOFW6BbLe_1smIpdsBOFNQxoSLASRS55Qmku1T-BEuf88xt8RB-SwJ7rS7YCVnnrwxswjGVH5lesSjRGJ1NJCMJLCMTTPyr23eEVP9Z9DKPMr6d4jp3qhVYVdTWZSuQWWT2sk8LiMXUFKuyU1eEic5OHF_1_0000)

Код диаграммы (PlantUML):

```plantuml
@startuml WarmHouse_C4_Context

!include https://raw.githubusercontent.com/plantuml-stdlib/C4-PlantUML/master/C4_Context.puml

Person(user, "Пользователь", "Владелец дома. Управляет отоплением и просматривает температуру через веб-интерфейс.")

System_Boundary(warmhouse_boundary, "WarmHouse") {
	System(monolith, "WarmHouse Monolith", "Go-приложение. Обрабатывает команды управления отоплением, принимает показания с датчиков, хранит состояние системы.")
}

System_Ext(sensors, "Датчики температуры", "IoT-устройства, установленные в комнатах дома. Отправляют показания температуры по HTTP.")

SystemDb_Ext(postgres, "PostgreSQL", "Реляционная БД. Хранит данные сенсоров, показания температуры и состояние устройств отопления.")

Rel(user, monolith, "Управляет отоплением, просматривает температуру", "HTTPS / REST API")
Rel_Back(user, monolith, "Возвращает статус отопления и показания температуры", "JSON")

Rel(sensors, monolith, "Отправляет показания температуры", "HTTP POST /temperature")

Rel(monolith, postgres, "Читает и записывает данные сенсоров и устройств", "SQL / TCP 5432")

@enduml
```

---

# Задание 2. Проектирование микросервисной архитектуры

## 1. Декомпозиция приложения на микросервисы

### As-Is — домены монолита WarmHouse

| Домен | Ответственность | Ключевые сущности |
|---|---|---|
| **Device Management** | Регистрация датчиков, привязка к комнате | `Sensor` (sensorID, location) |
| **Temperature Monitoring** | Приём и хранение показаний температуры | `TemperatureReading` (sensorID, value, timestamp) |
| **Heating Control** | Команды вкл/выкл отопления, хранение состояния | `HeatingDevice` (deviceID, status, houseID) |
| **User Management** | Изоляция данных по пользователю/дому (неявный) | — |

### To-Be — микросервисная архитектура SmartHouse

| Микросервис | Соответствующий домен (As-Is) | Ответственность |
|---|---|---|
| **ApiGateway** | Device Management + User Management | Единая точка входа. CRUD зданий, устройств и модулей. Публикует события об изменениях устройств. Агрегирует телеметрию и алерты через RabbitMQ request/response. |
| **TelemetryGateway** | Temperature Monitoring (ввод данных) | Принимает телеметрию от реальных IoT-устройств (HTTP). Синхронизирует реестр устройств по событиям. Публикует `TelemetryReceivedEvent`. |
| **DeviceSimulatorService** | — (новый, для тестирования) | Симулирует IoT-устройства. Периодически генерирует случайные показания в диапазоне [MinValue, MaxValue] и публикует `TelemetrySimulationReceivedEvent`. |
| **TelemetryService** | Temperature Monitoring (хранение/анализ) | Центральный сервис телеметрии. Принимает показания из RabbitMQ. Хранит историю. Проверяет пороговые значения. Публикует `TelemetryOutOfRangeEvent`. |
| **AlertService** | Heating Control → Alert Management | Получает события о нарушении порогов. Создаёт и хранит алерты. Уведомляет заинтересованных. |

### Принципы декомпозиции

* **Database per Service** — каждый микросервис владеет собственной схемой PostgreSQL; прямой доступ к БД других сервисов запрещён.
* **Event-Driven** — изменения состояния распространяются через события RabbitMQ; сервисы слабо связаны.
* **Single Responsibility** — каждый сервис решает ровно одну задачу своего домена.
* **Anti-Corruption Layer** — каждый сервис ведёт локальную копию нужных ему данных (GatewayDevice, SimulatedDevice, TelemetryDevice), синхронизируя их через события.

## 2. Взаимодействие между микросервисами и базами данных

### Синхронные взаимодействия (RabbitMQ request/response через MassTransit)

| Инициатор | Запрос | Обработчик |
|---|---|---|
| ApiGateway | `GetTelemetryRequest` | TelemetryService |
| ApiGateway | `GetAlertsRequest` | AlertService |

### Асинхронные события (publish/subscribe)

| Издатель | Событие | Подписчики |
|---|---|---|
| ApiGateway | `DeviceCreatedEvent` | TelemetryGateway, DeviceSimulatorService, TelemetryService |
| ApiGateway | `DeviceUpdatedEvent` | TelemetryGateway, DeviceSimulatorService, TelemetryService |
| ApiGateway | `DeviceDeletedEvent` | TelemetryGateway, DeviceSimulatorService, TelemetryService |
| ApiGateway | `DeviceActivateDeactivateEvent` | TelemetryGateway, DeviceSimulatorService, TelemetryService |
| TelemetryGateway | `TelemetryReceivedEvent` | TelemetryService |
| DeviceSimulatorService | `TelemetrySimulationReceivedEvent` | TelemetryService |
| TelemetryService | `TelemetryOutOfRangeEvent` | AlertService |

### Базы данных

| Микросервис | БД | Хранимые сущности |
|---|---|---|
| ApiGateway | PostgreSQL | `Building`, `Device`, `Module` |
| TelemetryGateway | PostgreSQL | `GatewayDevice` |
| DeviceSimulatorService | PostgreSQL | `SimulatedDevice` |
| TelemetryService | PostgreSQL | `TelemetryDevice`, `TelemetryReading` |
| AlertService | PostgreSQL | `Alert` |

## 3. Диаграмма контейнеров (C4 Level 2 — Containers)

Диаграмма показывает все контейнеры системы (микросервисы, базы данных, брокер сообщений) и взаимодействие между ними.

Исходный файл: [architecture/Container/C4_Container_Overall_PlantUML.puml](architecture/Container/C4_Container_Overall_PlantUML.puml)

```plantuml
@startuml SmartHouse_C4_Container
!include https://raw.githubusercontent.com/plantuml-stdlib/C4-PlantUML/master/C4_Container.puml

LAYOUT_WITH_LEGEND()
title C4 Container Diagram — SmartHouse (To-Be)

Person(admin, "Администратор / Пользователь", "Управляет устройствами, просматривает телеметрию и алерты через REST API.")
System_Ext(iot_real, "IoT-устройства", "Физические датчики. Отправляют показания по HTTP.")
System_Ext(monitoring, "Prometheus / Grafana / Loki", "Мониторинг и логи.")

System_Boundary(smarthome, "SmartHouse Platform") {
	Container(api_gateway, "ApiGateway", ".NET ASP.NET Core", "Точка входа. CRUD устройств. Агрегирует данные из других сервисов.")
	ContainerDb(db_api, "PostgreSQL (ApiGateway)", "PostgreSQL", "Building, Device, Module")
	Container(telemetry_gateway, "TelemetryGateway", ".NET ASP.NET Core", "Принимает телеметрию от реальных IoT. Публикует TelemetryReceivedEvent.")
	ContainerDb(db_gw, "PostgreSQL (TelemetryGateway)", "PostgreSQL", "GatewayDevice")
	Container(device_sim, "DeviceSimulatorService", ".NET Worker", "Симулирует IoT. Публикует TelemetrySimulationReceivedEvent.")
	ContainerDb(db_sim, "PostgreSQL (DeviceSimulator)", "PostgreSQL", "SimulatedDevice")
	Container(telemetry_svc, "TelemetryService", ".NET ASP.NET Core", "Хранит историю телеметрии. Проверяет пороги. Публикует TelemetryOutOfRangeEvent.")
	ContainerDb(db_tel, "PostgreSQL (TelemetryService)", "PostgreSQL", "TelemetryDevice, TelemetryReading")
	Container(alert_svc, "AlertService", ".NET ASP.NET Core", "Создаёт алерты при нарушении порогов. Уведомляет.")
	ContainerDb(db_alert, "PostgreSQL (AlertService)", "PostgreSQL", "Alert")
	Container(rmq, "RabbitMQ", "RabbitMQ 3", "Асинхронный брокер сообщений.")
}

Rel(admin, api_gateway, "REST API", "HTTPS/JSON")
Rel(iot_real, telemetry_gateway, "POST /telemetry", "HTTP/JSON")
Rel(api_gateway, db_api, "SQL", "TCP 5432")
Rel(api_gateway, rmq, "Device* events, request/response", "AMQP")
Rel(telemetry_gateway, db_gw, "SQL", "TCP 5432")
Rel(telemetry_gateway, rmq, "TelemetryReceivedEvent, Device* sub", "AMQP")
Rel(device_sim, db_sim, "SQL", "TCP 5432")
Rel(device_sim, rmq, "TelemetrySimulationReceivedEvent, Device* sub", "AMQP")
Rel(telemetry_svc, db_tel, "SQL", "TCP 5432")
Rel(telemetry_svc, rmq, "TelemetryOutOfRangeEvent, GetTelemetryResponse", "AMQP")
Rel(alert_svc, db_alert, "SQL", "TCP 5432")
Rel(alert_svc, rmq, "TelemetryOutOfRangeEvent sub, GetAlertsResponse", "AMQP")
@enduml
```

## 4. Диаграммы компонентов (C4 Level 3 — Components)

### ApiGateway

Исходный файл: [architecture/Component/C4_Component_ApiGateway_PlantUML.puml](architecture/Component/C4_Component_ApiGateway_PlantUML.puml)

Ключевые компоненты:
* **REST API** — маршрутизация HTTP-запросов к контроллерам.
* **BuildingController / DeviceController / ModuleController** — CRUD-логика. `DeviceController` публикует `Device*` события при изменениях.
* **RabbitMQ RequestClient** — синхронные request/response запросы к TelemetryService и AlertService для агрегации данных на клиента.
* **ApplicationDbContext (EF Core)** — ORM-доступ к `Building`, `Device`, `Module`.

### TelemetryGateway

Исходный файл: [architecture/Component/C4_Component_TelemetryGateway_PlantUML.puml](architecture/Component/C4_Component_TelemetryGateway_PlantUML.puml)

Ключевые компоненты:
* **Gateway API** — принимает `POST /telemetry` от реальных IoT-устройств, проверяет наличие устройства в реестре, публикует `TelemetryReceivedEvent`.
* **Device\*Consumer (4 шт.)** — синхронизируют локальную копию `GatewayDevice` по событиям из ApiGateway.
* **ApplicationDbContext** — управляет `GatewayDevice`.

### DeviceSimulatorService

Исходный файл: [architecture/Component/C4_Component_DeviceSimulatorService_PlantUML.puml](architecture/Component/C4_Component_DeviceSimulatorService_PlantUML.puml)

Ключевые компоненты:
* **SimulationWorker** — фоновый сервис. По таймеру для каждого активного `SimulatedDevice` генерирует случайное значение в диапазоне [MinValue, MaxValue] и публикует `TelemetrySimulationReceivedEvent`.
* **Device\*Consumer (4 шт.)** — синхронизируют `SimulatedDevice` по событиям из ApiGateway.
* **ApplicationDbContext** — управляет `SimulatedDevice`.

### TelemetryService

Исходный файл: [architecture/Component/C4_Component_TelemetryService_PlantUML.puml](architecture/Component/C4_Component_TelemetryService_PlantUML.puml)

Ключевые компоненты:
* **Telemetry API** — REST-эндпоинты для чтения истории; обрабатывает `GetTelemetryRequest` от ApiGateway.
* **TelemetryReceivedConsumer / TelemetrySimulationReceivedConsumer** — принимают показания, сохраняют `TelemetryReading`, проверяют пороговые значения и публикуют `TelemetryOutOfRangeEvent` при нарушении.
* **Device\*Consumer (4 шт.)** — синхронизируют `TelemetryDevice` (включая пороги).
* **ApplicationDbContext** — управляет `TelemetryDevice` и `TelemetryReading`.

### AlertService

Исходный файл: [architecture/Component/C4_Component_AlertService_PlantUML.puml](architecture/Component/C4_Component_AlertService_PlantUML.puml)

Ключевые компоненты:
* **Alert API** — возвращает историю алертов; обрабатывает `GetAlertsRequest` от ApiGateway.
* **TelemetryOutOfRangeConsumer** — создаёт `Alert` и вызывает `NotificationService`.
* **NotificationService** — отправляет уведомления (e-mail / push) о нарушении порогов.
* **ApplicationDbContext** — управляет `Alert`.

## 5. Диаграммы кода (C4 Level 4 — Code)

### 5.1 Диаграмма последовательности — критический путь обработки телеметрии

Описывает полный цикл: от публикации симулированного показания до создания алерта.

Исходный файл: [architecture/Code/C4_Code_TelemetryFlow_Sequence.puml](architecture/Code/C4_Code_TelemetryFlow_Sequence.puml)

```plantuml
@startuml TelemetryFlow_Sequence
title Последовательность обработки телеметрии (C4 Code Level)

participant "SimulationWorker\n(DeviceSimulatorService)" as Worker
participant "RabbitMQ" as RMQ
participant "TelemetrySimulation\nReceivedConsumer\n(TelemetryService)" as SimConsumer
participant "ApplicationDbContext\n(TelemetryService)" as DbTel
database "PostgreSQL\n(TelemetryService)" as PG_Tel
participant "TelemetryOutOfRange\nConsumer\n(AlertService)" as AlertConsumer
participant "ApplicationDbContext\n(AlertService)" as DbAlert
database "PostgreSQL\n(AlertService)" as PG_Alert
participant "NotificationService\n(AlertService)" as NotifSvc

Worker -> Worker : Таймер — генерирует value ∈ [MinValue, MaxValue]
Worker -> RMQ : TelemetrySimulationReceivedEvent { DeviceId, Value, Timestamp }
RMQ -> SimConsumer : доставка события
SimConsumer -> DbTel : SELECT TelemetryDevice WHERE DeviceId = ?
DbTel -> PG_Tel : SQL query
PG_Tel --> SimConsumer : TelemetryDevice { MinValue, MaxValue, Status }

alt Устройство активно
	SimConsumer -> DbTel : INSERT TelemetryReading
	DbTel -> PG_Tel : SQL insert
	alt value < MinValue || value > MaxValue
		SimConsumer -> RMQ : TelemetryOutOfRangeEvent { DeviceId, Value, MinValue, MaxValue }
		RMQ -> AlertConsumer : доставка события
		AlertConsumer -> DbAlert : INSERT Alert
		DbAlert -> PG_Alert : SQL insert
		AlertConsumer -> NotifSvc : SendNotification(alert)
	end
end
@enduml
```

### 5.2 UML-диаграмма классов — основные доменные сущности

Показывает ключевые сущности To-Be системы, их атрибуты и зависимости через shared-контракты событий.

Исходный файл: [architecture/Code/C4_Code_ClassDiagram.puml](architecture/Code/C4_Code_ClassDiagram.puml)

---

# Задание 3. Разработка ER-диаграммы

## 1. Идентификация сущностей

На основе спроектированных микросервисов определены следующие ключевые сущности:

| Сущность | Микросервис (БД) | Описание |
|---|---|---|
| **Building** | ApiGateway | Здание/дом, к которому привязаны устройства. |
| **Module** | ApiGateway | Логический модуль (группа устройств) внутри здания. |
| **Device** | ApiGateway | IoT-устройство (датчик/актуатор). Главная сущность системы. |
| **GatewayDevice** | TelemetryGateway | Локальная копия Device для проверки входящей телеметрии. |
| **SimulatedDevice** | DeviceSimulatorService | Локальная копия Device для генерации симулированных данных. |
| **TelemetryDevice** | TelemetryService | Локальная копия Device с пороговыми значениями для анализа телеметрии. |
| **TelemetryReading** | TelemetryService | Одно измерение телеметрии от устройства (значение + временная метка). |
| **Alert** | AlertService | Алерт, созданный при выходе значения телеметрии за пороговые границы. |

## 2. Атрибуты сущностей

### Building
| Атрибут | Тип | Описание |
|---|---|---|
| `Id` | int PK | Уникальный идентификатор здания |
| `Name` | string | Название здания |
| `Type` | BuildingType | Тип здания (дом, квартира, офис) |

### Module
| Атрибут | Тип | Описание |
|---|---|---|
| `Id` | int PK | Уникальный идентификатор модуля |
| `Name` | string | Название модуля |
| `Description` | string | Описание |
| `SerialNumber` | string | Серийный номер |
| `Status` | DeviceStatus | Статус (активен / неактивен) |
| `BuildingId` | int FK | Здание, к которому принадлежит модуль |

### Device
| Атрибут | Тип | Описание |
|---|---|---|
| `Id` | int PK | Уникальный идентификатор устройства |
| `Name` | string | Название устройства |
| `Description` | string | Описание |
| `SerialNumber` | string | Серийный номер устройства |
| `LocationAddress` | string | Физический адрес расположения |
| `Status` | DeviceStatus | Статус (активен / неактивен) |
| `Type` | DeviceType | Тип устройства (датчик температуры, влажности и т.д.) |
| `Unit` | UnitType | Единица измерения (°C, %, Па) |
| `MinValue` | float | Нижний порог нормального значения |
| `MaxValue` | float | Верхний порог нормального значения |
| `ModuleId` | int FK | Модуль, к которому принадлежит устройство |
| `BuildingId` | int FK | Здание, к которому принадлежит устройство |

### TelemetryReading
| Атрибут | Тип | Описание |
|---|---|---|
| `Id` | int PK | Уникальный идентификатор записи |
| `TelemetryDeviceId` | int FK | Устройство-источник показания |
| `Value` | float | Значение измерения |
| `Timestamp` | datetime | Время получения показания |

### Alert
| Атрибут | Тип | Описание |
|---|---|---|
| `Id` | int PK | Уникальный идентификатор алерта |
| `DeviceId` | int | Ссылка на Device в ApiGateway (логическая, не FK) |
| `Value` | float | Зафиксированное значение, вызвавшее алерт |
| `MinValue` | float | Нижний порог на момент алерта |
| `MaxValue` | float | Верхний порог на момент алерта |
| `CreatedAt` | datetime | Время создания алерта |

## 3. Связи между сущностями

| Связь | Тип | Описание |
|---|---|---|
| `Building` → `Module` | 1:N | Одно здание содержит несколько модулей; каждый модуль принадлежит одному зданию. |
| `Building` → `Device` | 1:N | Одно здание содержит несколько устройств; каждое устройство принадлежит одному зданию. |
| `Module` → `Device` | 1:N | Один модуль объединяет несколько устройств; каждое устройство входит в один модуль. |
| `TelemetryDevice` → `TelemetryReading` | 1:N | Одно устройство генерирует множество записей телеметрии. |
| `Device` → `GatewayDevice` | 1:1 (логическая) | Локальная копия в TelemetryGateway; синхронизируется через `DeviceCreatedEvent`. |
| `Device` → `SimulatedDevice` | 1:1 (логическая) | Локальная копия в DeviceSimulatorService; синхронизируется через `DeviceCreatedEvent`. |
| `Device` → `TelemetryDevice` | 1:1 (логическая) | Локальная копия в TelemetryService; синхронизируется через `DeviceCreatedEvent`. |
| `TelemetryReading` → `Alert` | N:1 (логическая) | Показание, вышедшее за пределы порога, порождает алерт. Связь через `TelemetryOutOfRangeEvent`. |

> **Примечание.** Логические (cross-service) связи не реализованы как FK на уровне БД — каждый микросервис владеет собственной изолированной схемой PostgreSQL. Согласованность обеспечивается через события RabbitMQ (паттерн «Database per Service»).

## 4. ER-диаграмма (PlantUML)

### Сводная ER-диаграмма (все микросервисы)

Исходный файл: [architecture/ER/ER_Overall_PlantUML.puml](architecture/ER/ER_Overall_PlantUML.puml)

```plantuml
@startuml SmartHouse_ER_Overall
title ER-диаграмма — SmartHouse (сводная)
skinparam linetype ortho

package "ApiGateway DB" {
	entity Building {
		* Id : int <<PK>>
		--
		* Name : string
		* Type : BuildingType
	}
	entity Module {
		* Id : int <<PK>>
		--
		* Name : string
		SerialNumber : string
		* Status : DeviceStatus
		* BuildingId : int <<FK>>
	}
	entity Device {
		* Id : int <<PK>>
		--
		* Name : string
		* SerialNumber : string
		* Status : DeviceStatus
		* Type : DeviceType
		* Unit : UnitType
		* MinValue : float
		* MaxValue : float
		* ModuleId : int <<FK>>
		* BuildingId : int <<FK>>
	}
	Building ||--o{ Module : "содержит"
	Building ||--o{ Device : "содержит"
	Module ||--o{ Device : "объединяет"
}

package "TelemetryService DB" {
	entity TelemetryDevice {
		* Id : int <<PK>>
		--
		* DeviceId : int
		* Unit : UnitType
		* Status : DeviceStatus
		* MinValue : float
		* MaxValue : float
	}
	entity TelemetryReading {
		* Id : int <<PK>>
		--
		* TelemetryDeviceId : int <<FK>>
		* Value : float
		* Timestamp : datetime
	}
	TelemetryDevice ||--o{ TelemetryReading : "генерирует"
}

package "AlertService DB" {
	entity Alert {
		* Id : int <<PK>>
		--
		* DeviceId : int
		* Value : float
		* MinValue : float
		* MaxValue : float
		* CreatedAt : datetime
	}
}

package "TelemetryGateway DB" {
	entity GatewayDevice {
		* Id : int <<PK>>
		--
		* DeviceId : int
		* Status : DeviceStatus
	}
}

package "DeviceSimulator DB" {
	entity SimulatedDevice {
		* Id : int <<PK>>
		--
		* DeviceId : int
		* Status : DeviceStatus
		* MinValue : float
		* MaxValue : float
	}
}

Device ..> TelemetryDevice  : "DeviceCreatedEvent (логическая)"
Device ..> GatewayDevice    : "DeviceCreatedEvent (логическая)"
Device ..> SimulatedDevice  : "DeviceCreatedEvent (логическая)"
TelemetryReading ..> Alert  : "TelemetryOutOfRangeEvent (логическая)"
@enduml
```

### ER-диаграммы по сервисам

| Сервис | Файл |
|---|---|
| ApiGateway | [architecture/ER/ER_ApiGateway_PlantUML.puml](architecture/ER/ER_ApiGateway_PlantUML.puml) |
| TelemetryGateway | [architecture/ER/ER_TelemetryGateway_PlantUML.puml](architecture/ER/ER_TelemetryGateway_PlantUML.puml) |
| DeviceSimulatorService | [architecture/ER/ER_DeviceSimulatorService_PlantUML.puml](architecture/ER/ER_DeviceSimulatorService_PlantUML.puml) |
| TelemetryService | [architecture/ER/ER_TelemetryService_PlantUML.puml](architecture/ER/ER_TelemetryService_PlantUML.puml) |
| AlertService | [architecture/ER/ER_AlertService_PlantUML.puml](architecture/ER/ER_AlertService_PlantUML.puml) |

---

# Задание 4. Создание и документирование API

## 1. Выбор типов API

В системе SmartHouse используются два типа API:

| Тип | Применение | Инструмент документирования |
|---|---|---|
| **REST API (OpenAPI 3.0)** | Синхронное взаимодействие: клиент → ApiGateway, IoT-устройство → TelemetryGateway | Swagger / OpenAPI 3.0 |
| **AsyncAPI 2.6** | Асинхронное взаимодействие между микросервисами через RabbitMQ (publish/subscribe + request/response) | AsyncAPI |

**Обоснование:**
- REST подходит для клиентских запросов (CRUD устройств, получение телеметрии и алертов) — клиенту нужен немедленный ответ.
- AsyncAPI описывает event-driven взаимодействие внутри системы: события не требуют немедленного ответа, потребители могут быть добавлены без изменения издателя.

## 2. Ссылки на файлы документации

| Сервис | Тип | Файл |
|---|---|---|
| ApiGateway | OpenAPI 3.0 | [docs/api/openapi-apigateway.yaml](docs/api/openapi-apigateway.yaml) |
| TelemetryGateway | OpenAPI 3.0 | [docs/api/openapi-telemetrygateway.yaml](docs/api/openapi-telemetrygateway.yaml) |
| Все сервисы (события) | AsyncAPI 2.6 | [docs/api/asyncapi-events.yaml](docs/api/asyncapi-events.yaml) |

> Для просмотра OpenAPI: [Swagger Editor](https://editor.swagger.io/) → File → Import URL или вставить содержимое файла.
> Для просмотра AsyncAPI: [AsyncAPI Studio](https://studio.asyncapi.com/) → вставить содержимое файла.

## 3. Интерактивная документация (Swagger UI)

После запуска `docker compose up --build -d` Swagger UI доступен в браузере:

| Сервис | HTTP | HTTPS |
|---|---|---|
| **ApiGateway** | http://localhost:5000/swagger | https://localhost:5443/swagger |
| **TelemetryGateway** | http://localhost:5001/swagger | https://localhost:5444/swagger |

> Сертификат — ASP.NET Core dev-cert (`dotnet dev-certs https --trust`). При первом открытии HTTPS браузер может показать предупреждение — нужно добавить исключение.

## 4. REST API — ApiGateway

**Базовый URL:** `http://localhost:5000`

### 3.1 Управление устройствами (ключевые эндпоинты)

#### `GET /api/v1/devices` — Получить список устройств

**Ответ `200 OK`:**
```json
[
  {
	"id": 1,
	"name": "Датчик температуры — Гостиная",
	"serialNumber": "SN-001",
	"locationAddress": "192.168.1.101",
	"status": 1,
	"type": 0,
	"unit": 0,
	"minValue": 18.0,
	"maxValue": 26.0
  }
]
```

| Код | Описание |
|---|---|
| `200` | Список устройств |
| `500` | Внутренняя ошибка сервера |

---

#### `POST /api/v1/device` — Создать устройство

Создаёт устройство в БД ApiGateway со статусом `Inactive`. После сохранения публикует `DeviceCreatedEvent` в RabbitMQ — все подписчики (TelemetryGateway, DeviceSimulatorService, TelemetryService) синхронизируют свои локальные копии.

**Тело запроса:**
```json
{
  "name": "Датчик температуры — Гостиная",
  "description": "Основной датчик",
  "serialNumber": "SN-001",
  "locationAddress": "192.168.1.101",
  "type": 0,
  "unit": 0,
  "minValue": 18.0,
  "maxValue": 26.0
}
```

| Код | Описание |
|---|---|
| `200` | Устройство создано |
| `400` | Некорректные данные |
| `500` | Внутренняя ошибка сервера |

---

#### `POST /api/v1/device/{id}/activate` — Активировать устройство

Устанавливает статус `Active` и публикует `DeviceActivateDeactivateEvent`. После этого TelemetryGateway начнёт принимать телеметрию от реального устройства, DeviceSimulatorService — генерировать симулированные показания.

**Параметры пути:** `id` — идентификатор устройства.

| Код | Описание |
|---|---|
| `200` | Устройство активировано |
| `404` | Устройство не найдено |
| `500` | Внутренняя ошибка сервера |

---

#### `DELETE /api/v1/device/{id}` — Удалить устройство

Удаляет устройство и публикует `DeviceDeletedEvent`. Все подписчики удаляют свои локальные копии. В TelemetryService также удаляется история показаний.

| Код | Описание |
|---|---|
| `200` | Устройство удалено |
| `404` | Устройство не найдено |
| `500` | Внутренняя ошибка сервера |

### 3.2 Телеметрия и алерты

#### `GET /api/v1/telemetry/{deviceId}/latest` — Последнее показание

ApiGateway делает request/response запрос `GetTelemetryDeviceLatestReadingRequest` к TelemetryService через RabbitMQ и возвращает результат клиенту.

**Ответ `200 OK`:**
```json
{
  "deviceId": 1,
  "value": 23.7
}
```

| Код | Описание |
|---|---|
| `200` | Последнее показание |
| `404` | Устройство не найдено |

---

#### `GET /api/v1/alerts` — Список алертов

ApiGateway делает request/response запрос `GetAllAlertsRequest` к AlertService через RabbitMQ.

**Ответ `200 OK`:**
```json
[
  {
	"id": 1,
	"deviceId": 1,
	"value": 31.5,
	"minValue": 18.0,
	"maxValue": 26.0
  }
]
```

| Код | Описание |
|---|---|
| `200` | Список алертов |
| `500` | Внутренняя ошибка сервера |

## 4. REST API — TelemetryGateway

**Базовый URL:** `http://localhost:5002`

#### `POST /telemetry` — Принять показание от IoT-устройства

Единственный HTTP-эндпоинт сервиса. Физическое IoT-устройство отправляет своё текущее показание. TelemetryGateway проверяет наличие устройства в реестре и публикует `TelemetryReceivedEvent`.

**Тело запроса:**
```json
{
  "deviceId": 1,
  "name": "Датчик температуры — Гостиная",
  "locationAddress": "192.168.1.101",
  "type": 0,
  "unit": 0,
  "status": 1,
  "value": 23.7,
  "minValue": 18.0,
  "maxValue": 26.0
}
```

**Ответ `200 OK`:** показание принято, событие опубликовано в RabbitMQ.

| Код | Описание |
|---|---|
| `200` | Показание принято |
| `404` | Устройство не зарегистрировано в реестре TelemetryGateway |
| `400` | Некорректные данные |
| `500` | Внутренняя ошибка сервера |

## 5. AsyncAPI — события RabbitMQ

Асинхронное взаимодействие описано в [docs/api/asyncapi-events.yaml](docs/api/asyncapi-events.yaml).

### 5.1 Publish/Subscribe события

| Канал | Издатель | Подписчики | Описание |
|---|---|---|---|
| `smarthouse.device.created` | ApiGateway | TelemetryGateway, DeviceSimulator, TelemetryService | Новое устройство зарегистрировано |
| `smarthouse.device.updated` | ApiGateway | TelemetryGateway, DeviceSimulator, TelemetryService | Атрибуты устройства изменены |
| `smarthouse.device.deleted` | ApiGateway | TelemetryGateway, DeviceSimulator, TelemetryService | Устройство удалено |
| `smarthouse.device.activate-deactivate` | ApiGateway | TelemetryGateway, DeviceSimulator, TelemetryService | Статус устройства изменён |
| `smarthouse.telemetry.received` | TelemetryGateway | TelemetryService | Показание от реального IoT |
| `smarthouse.telemetry.simulation-received` | DeviceSimulator | TelemetryService | Симулированное показание |
| `smarthouse.telemetry.out-of-range` | TelemetryService | AlertService | Показание вышло за пороговые значения |

**Пример события `TelemetryOutOfRangeEvent`:**
```json
{
  "deviceId": 1,
  "value": 31.5,
  "minValue": 18.0,
  "maxValue": 26.0
}
```

### 5.2 Request/Response через RabbitMQ (MassTransit)

| Запрос | Инициатор | Обработчик | HTTP-эндпоинт ApiGateway |
|---|---|---|---|
| `GetAllTelemetryDevicesRequest` | ApiGateway | TelemetryService | `GET /api/v1/telemetry` |
| `GetTelemetryDeviceReadingsRequest` | ApiGateway | TelemetryService | `GET /api/v1/telemetry/{deviceId}/readings` |
| `GetTelemetryDeviceLatestReadingRequest` | ApiGateway | TelemetryService | `GET /api/v1/telemetry/{deviceId}/latest` |
| `GetAllAlertsRequest` | ApiGateway | AlertService | `GET /api/v1/alerts` |

---

# Задание 5. Создание Dockerfile

## 1. Реализация temperature-api

Роль `temperature-api` в SmartHouse выполняют два существующих сервиса:

| Роль | Сервис | Описание |
|---|---|---|
| Регистрация датчиков (`POST /sensors`, `GET /sensors`) | **ApiGateway** | CRUD устройств: `POST /api/v1/device`, `GET /api/v1/devices` |
| Генерация случайных показаний температуры | **DeviceSimulatorService** | `DeviceSimulationWorker` каждую итерацию прибавляет `±1` к текущему значению (случайный `double * 2 - 1`) и публикует `TelemetrySimulationReceivedEvent` |
| Получение последнего значения (`/temperature?location=`) | **ApiGateway → TelemetryService** | `GET /api/v1/telemetry/{deviceId}/latest` — возвращает последнее сохранённое показание датчика |

### DeviceSimulatorService — генерация случайных значений

```csharp
// Workers/DeviceSimulationWorker.cs
device.Value += (float)(_random.NextDouble() * 2 - 1); // случайное отклонение ±1

await publishEndpoint.Publish(new TelemetrySimulationReceivedEvent
{
	DeviceId = device.Id,
	Value = device.Value,   // каждый вызов — новое значение
	...
});
```

### Соответствие эндпоинтов Postman-коллекции

| Действие в коллекции | Эндпоинт SmartHouse | Метод |
|---|---|---|
| **Create Sensor** | `POST /api/v1/device` (ApiGateway, порт 5000) | Создаёт устройство, публикует `DeviceCreatedEvent` |
| **Get All Sensors** | `GET /api/v1/devices` (ApiGateway, порт 5000) | Возвращает список всех зарегистрированных устройств |
| **Get Temperature** | `GET /api/v1/telemetry/{deviceId}/latest` (ApiGateway, порт 5000) | Возвращает последнее случайное показание от симулятора |

## 2. Dockerfile

Каждый сервис упакован в Docker. Пример `Dockerfile` для ApiGateway:

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Services/ApiGateway/ApiGateway.csproj", "Services/ApiGateway/"]
COPY ["Shared/Shared.csproj", "Shared/"]
RUN dotnet restore "Services/ApiGateway/ApiGateway.csproj"
COPY . .
RUN dotnet publish "Services/ApiGateway/ApiGateway.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ApiGateway.dll"]
```

Файлы Dockerfile: [ApiGateway](src/Services/ApiGateway/Dockerfile) · [TelemetryGateway](src/Services/TelemetryGateway/Dockerfile) · [TelemetryService](src/Services/TelemetryService/Dockerfile) · [AlertService](src/Services/AlertService/Dockerfile) · [DeviceSimulatorService](src/Services/DeviceSimulatorService/Dockerfile)

## 3. Добавление сервисов в docker-compose

Файл: [docker-compose.yml](docker-compose.yml)

### 3.1 Все микросервисы уже добавлены в docker-compose

```yaml
apigateway:
  build:
	context: ./src
	dockerfile: Services/ApiGateway/Dockerfile
  ports:
	- "5000:80"         # порт по умолчанию — 5000 (HTTP)
  depends_on:
	- apigateway-db
	- rabbitmq

devicesimulatorservice:
  build:
	context: ./src
	dockerfile: Services/DeviceSimulatorService/Dockerfile
  depends_on:
	- devicesim-db
	- rabbitmq
```

## 4. Запуск и проверка

### Перед первым запуском — dev-сертификат для HTTPS

```powershell
dotnet dev-certs https -ep "$env:USERPROFILE\.aspnet\https\aspnetapp.pfx" -p devcert --format Pfx
dotnet dev-certs https --trust
```

### Собрать и запустить все сервисы

```bash
# Первый запуск / после изменения кода
docker compose up --build -d

# Запуск без пересборки (если код не менялся)
docker compose up -d

# Пересобрать только конкретный сервис
docker compose build --no-cache apigateway
docker compose up -d apigateway
```

### Остановить и удалить всё (включая volumes / БД)

```bash
# Остановить все контейнеры (данные сохраняются)
docker compose down

# Остановить и удалить все volumes (полный сброс БД)
docker compose down -v

# Удалить также все образы проекта
docker compose down -v --rmi local
```

### Проверить состояние

```bash
# Статус всех контейнеров
docker compose ps -a

# Логи конкретного сервиса (live)
docker compose logs apigateway -f --tail=50

# Логи всех сервисов
docker compose logs --tail=20 -f
```

### Проверка API

```bash
# Create Sensor
curl -X POST http://localhost:5000/api/v1/device \
  -H "Content-Type: application/json" \
  -d '{"name":"Sensor 1","serialNumber":"SN-001","locationAddress":"room1","type":0,"unit":0,"minValue":18,"maxValue":26}'

# Get All Sensors
curl http://localhost:5000/api/v1/devices

# Get latest temperature (после активации устройства и старта симулятора)
curl http://localhost:5000/api/v1/telemetry/1/latest
```