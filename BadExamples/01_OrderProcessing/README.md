# Bad Example: Order Processing (Violating Law of Demeter)

This example shows a common violation where OrderService reaches deep into object hierarchies.

## Problem

The OrderService class knows too much about the internal structure of Order, Customer, Address, and ContactInfo.

## Issues

1. **Tight Coupling**: Changes to any intermediate class break this code
2. **Poor Encapsulation**: Internal structure is exposed
3. **Hard to Test**: Requires mocking multiple layers of objects
4. **Code Duplication**: Same chains repeated in multiple methods

## Run

```bash
dotnet run
```
