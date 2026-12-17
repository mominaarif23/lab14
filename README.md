# Lab 14 — Factory Design Pattern (C# Console App)

A C# (.NET 9.0) console application implementing the **Factory Design Pattern** for notification delivery (`Email` and `SMS`) without exposing concrete instantiation logic to the client.

> **Note:** This lab is a standalone C# console application (not an ASP.NET Core Web API and does not use a database, Swagger, or HTTP endpoints).

---

## Requirements

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or higher

---

## Setup Steps

1. **Clone the repository:**
   ```bash
   git clone https://github.com/mominaarif23/lab14.git
   cd lab14
   ```

2. **Restore and build:**
   ```bash
   dotnet restore
   dotnet build
   ```

---

## Run Command

```bash
dotnet run --project FactoryDP/FactoryDP.csproj
```

---

## Project Structure

```
FactoryDP/
├── Factories/
│   └── NotificationFactory.cs    # Static factory creating INotification instances
├── Interfaces/
│   └── INotification.cs          # Common notification contract
├── Notifications/
│   ├── EmailNotification.cs      # Email channel implementation
│   └── SmsNotification.cs        # SMS channel implementation
├── Program.cs                    # Client entry point
└── FactoryDP.csproj
```

---

## Expected Console Output

```text
Email sent: Your order has shipped!
SMS sent: Your verification code is 4829.
Error: Unsupported channel: push (Parameter 'channel')
```
