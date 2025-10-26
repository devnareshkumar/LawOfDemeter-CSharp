# Law of Demeter - C# Code Examples

This repository contains comprehensive C# code examples demonstrating the **Law of Demeter** (Principle of Least Knowledge) design principle.

## 📚 What's Inside

This repository is organized into clear "Bad Example" and "Good Example" folders, showing violations of the Law of Demeter and their proper refactorings.

### Structure

```
LawOfDemeter/
├── README.md
├── BadExamples/
│   ├── 01_OrderProcessing/
│   ├── 02_VehicleManagement/
│   ├── 03_PaymentProcessing/
│   └── 04_EmployeeManagement/
└── GoodExamples/
    ├── 01_OrderProcessing/
    ├── 02_VehicleManagement/
    ├── 03_PaymentProcessing/
    └── 04_EmployeeManagement/
```

## 🎯 Law of Demeter - Quick Summary

The Law of Demeter states: **"Only talk to your immediate friends, not to strangers."**

A method should only call methods on:
- Itself (same object)
- Objects passed as parameters
- Objects it creates
- Its direct fields/properties

### The Problem: Train Wreck Code
```csharp
// ❌ BAD: Violates Law of Demeter
var zipCode = order.GetCustomer().GetAddress().GetZipCode();
```

### The Solution: Proper Delegation
```csharp
// ✅ GOOD: Follows Law of Demeter
var zipCode = order.GetDeliveryZipCode();
```

## 🚀 How to Run

1. Clone this repository
2. Open the solution in Visual Studio 2019+ or VS Code
3. Navigate to any example folder (BadExamples or GoodExamples)
4. Run the console application: `dotnet run`

## 📖 Examples Included

### 1. Order Processing System
Demonstrates LoD in e-commerce order processing with customer and shipping data.

### 2. Vehicle Management System
Shows how a Driver interacts with a Car without knowing engine internals.

### 3. Payment Processing
Illustrates secure payment handling while respecting encapsulation.

### 4. Employee Management System
Demonstrates proper delegation in HR/organizational hierarchies.

## 🔗 Related Articles

- [Law of Demeter Article on C# Corner](#)
- [SOLID Principles in C#](#)
- [DRY Principle in C#](#)
- [KISS Principle in C#](#)

## 📝 License

This code is provided for educational purposes. Feel free to use and modify.

## 👨‍💻 Author

Created as part of the C# Design Principles series.
