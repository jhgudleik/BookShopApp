# 📚 BookShopApp — Управление книжным магазином на WPF + Dapper + SQL Server

## ✨ Демо

![BookShopApp](BookShopApp.gif)

Простое, но мощное приложение для управления ассортиментом, продажами и отчётами книжного магазина. Использует **WPF** для интерфейса, **Dapper** для работы с базой данных и **SQL Server** в качестве хранилища.

---

## ✨ Возможности

### 🔹 Вкладка **"Книги"**
- **Поиск** по названию, автору, жанру (в реальном времени)
- **Просмотр** всех книг в таблице с деталями:
  - Название, автор, издательство, страницы, жанр, год, цена закупки, цена продажи, количество
- **Управление**:
  - ✅ Добавить новую книгу
  - ✏️ Редактировать существующую
  - ❌ Удалить
  - 💰 Продать (с автоматическим списанием и записью в журнал продаж)
  - 🗑️ Списать (с указанием причины)
  - ⏳ Отложить (забронировать для клиента с датой истечения)

### 🔹 Вкладка **"Отчёты"**
- **Период** (день/неделя/месяц/год) для фильтрации
- **Новинки** — книги, выпущенные за указанный период
- **Бестселлеры** — самые продаваемые книги за период
- **Популярные авторы** — авторы с наибольшим количеством продаж
- **Популярные жанры** — наиболее востребованные жанры

> Все отчёты обновляются мгновенно при выборе периода и нажатии кнопки.

---

## 🛠️ Технологии

| Компонент       | Используемая технология       |
|----------------|-------------------------------|
| UI Framework   | WPF (XAML + MVVM)             |
| ORM            | Dapper                        |
| База данных    | SQL Server (LocalDB / Express)|
| Язык           | C# (.NET 6+)                  |
| Управление     | Команды (ICommand)            |

---

## 📁 Структура проекта

```
BookShopApp/
├─ Models/
│  ├─ Book.cs                    # Модель книги
│  ├─ Hold.cs
│  ├─ Sale.cs
│  └─ WriteOff.cs
├─ Repositories/
│  └─ BookRepository.cs         # Доступ к БД через Dapper
├─ Views/
│  ├─ MainWindow.xaml           # Главное окно с вкладками
│  └─ RelayCommand.cs
├─ ViewModels/
│  └─ MainViewModel.cs          # Логика управления данными и командами
├─ App.xaml
└─ App.xaml.cs
```

---

## 🚀 Установка и запуск

### 1. Создайте базу данных

Создайте базу данных `BookShop_DB` и выполните скрипт:

```sql
-- BookShop_DB.sql
CREATE DATABASE BookShop_DB;
GO

USE BookShop_DB;

CREATE TABLE Books (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(255) NOT NULL,
    Author NVARCHAR(255) NOT NULL,
    Publisher NVARCHAR(255),
    Pages INT,
    Genre NVARCHAR(100),
    Year INT,
    CostPrice DECIMAL(10,2),
    SalePrice DECIMAL(10,2),
    Quantity INT DEFAULT 0
);

CREATE TABLE Sales (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BookId INT FOREIGN KEY REFERENCES Books(Id),
    Quantity INT NOT NULL,
    TotalPrice DECIMAL(10,2),
    SaleDate DATETIME DEFAULT GETDATE()
);

CREATE TABLE WriteOffs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BookId INT FOREIGN KEY REFERENCES Books(Id),
    Quantity INT NOT NULL,
    Reason NVARCHAR(500),
    WriteOffDate DATETIME DEFAULT GETDATE()
);

CREATE TABLE Holds (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BookId INT FOREIGN KEY REFERENCES Books(Id),
    Quantity INT NOT NULL,
    CustomerName NVARCHAR(255),
    ExpiryDate DATETIME
);
```

> 💡 Используйте **SQL Server Management Studio** или **Visual Studio** для выполнения скрипта.

### 2. Настройте строку подключения

Откройте `BookRepository.cs` и убедитесь, что строка подключения корректна:

```csharp
private readonly string _connectionString = @"Server=LAPTOP-B72E3NHP\SQLEXPRESS; Database=BookShop_DB; Integrated Security=True; TrustServerCertificate=True;";
```

> Если используете другой сервер — измените `LAPTOP-B72E3NHP\SQLEXPRESS` на ваш.

### 3. Запустите приложение

- Откройте `BookShopApp.sln` в **Visual Studio 2022**
- Установите .NET 6+ (если не установлено)
- Нажмите **F5**

---

## 📌 Требования

- **Visual Studio 2022** (Community/Professional/Enterprise)
- **.NET 6.0 или выше**
- **SQL Server 2016+** (Express бесплатно)
- **Windows 10/11**

---

## 💡 Примечания

- Приложение не включает аутентификацию — предназначено для внутреннего использования.
- Все операции (продажа, списание, отложение) атомарны и проверяют наличие достаточного количества.
- Отчёты не используют сложные агрегации — оптимизированы для небольших магазинов.
- Для масштабирования рекомендуется добавить **логирование**, **UI-статусы** и **документацию API**.

---

## 📬 Обратная связь

Если нашли баг или хотите улучшить функционал — создайте **Issue** или отправьте **Pull Request**!

> 💬 *«Книги — это окна в другие миры. Пусть ваш магазин открывает их всем.»*