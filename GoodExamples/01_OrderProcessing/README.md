# Good Example: Order Processing (Following Law of Demeter)

This example shows the proper refactoring that follows the Law of Demeter.

## Solution

Each class provides methods that hide its internal structure and delegates properly to collaborators.

## Benefits

1. **Loose Coupling**: Changes to internal structure don't ripple
2. **Better Encapsulation**: Each class manages its own data
3. **Easy to Test**: Mock only direct dependencies
4. **Clear Intent**: Method names express what, not how
5. **Maintainable**: Changes are localized

## Run

```bash
dotnet run
```
