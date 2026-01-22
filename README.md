# Central Package Management (CPM) Proof of Concept

## Purpose

This Proof of Concept (POC) demonstrates the real-world benefits of **NuGet Central Package Management (CPM)** compared to traditional dependency management in .NET solutions. 

**The Problem:** In large enterprise solutions with multiple projects, package version management becomes a significant challenge:
- Package versions are scattered across individual `.csproj` files
- Version drift occurs when different projects use different versions of the same package
- Upgrading packages requires touching multiple files
- Security patches require manual updates across many projects
- Onboarding new developers is harder due to inconsistent dependency patterns

**The Solution:** Central Package Management (CPM) centralizes all package version definitions in a single `Directory.Packages.props` file at the solution root, ensuring:
- Single source of truth for package versions
- Prevention of version drift by design
- Simplified upgrade and security patch processes
- Improved developer experience and maintainability

This POC provides a side-by-side comparison of the same business logic implemented with both approaches, making the benefits tangible and measurable.

---

## POC Structure

This repository contains two identical implementations of the same business logic, differing only in dependency management approach:

```
/cpm-poc
│
├── README.md (this file)
│
├── /without-cpm
│   ├── WithoutCpm.sln
│   ├── /SharedLibrary      (Order models, pricing, logging)
│   ├── /WebApi            (REST API for orders)
│   └── /Worker            (Background order processing)
│
└── /with-cpm
    ├── WithCpm.sln
    ├── Directory.Packages.props  (Central version management)
    ├── /SharedLibrary      (Identical business logic)
    ├── /WebApi            (Identical business logic)
    └── /Worker            (Identical business logic)
```

**Key Difference:** 
- **without-cpm**: Each `.csproj` file explicitly declares package versions (with intentional version drift)
- **with-cpm**: All package versions are defined in `Directory.Packages.props`, and `.csproj` files reference packages without versions

---

## Business Logic Overview

Both implementations contain identical business logic:

- **SharedLibrary**: 
  - `Order` and `OrderItem` models
  - `PricingService` for calculating order totals with tax
  - `ILoggerAdapter` abstraction for logging

- **WebApi**: 
  - REST endpoints to create and retrieve orders
  - Uses `SharedLibrary` for business logic

- **Worker**: 
  - Background service simulating order processing
  - Uses `SharedLibrary` for business logic

**Dependencies Used:**
- `Microsoft.Extensions.Logging` (v6.0.0)
- `Microsoft.Extensions.Configuration` (v6.0.0)
- `Newtonsoft.Json` (intentionally different versions in without-cpm)

---

## Scenario Walkthrough

### Scenario A: Dependency Governance

**What is being demonstrated:** How many places package versions are defined.

**WITHOUT CPM:**
- Open `without-cpm/SharedLibrary/SharedLibrary.csproj` → See `Version="6.0.0"` and `Version="13.0.1"`
- Open `without-cpm/WebApi/WebApi.csproj` → See `Version="6.0.0"` and `Version="13.0.3"`
- Open `without-cpm/Worker/Worker.csproj` → See `Version="6.0.0"` and `Version="12.0.3"`

**Result:** Package versions are defined in **3 separate files** (9 version declarations total).

**WITH CPM:**
- Open `with-cpm/Directory.Packages.props` → See all versions in **one place**
- Open any `.csproj` file → See package references **without versions**

**Result:** Package versions are defined in **1 central file** (3 version declarations total).

**Observation:** CPM reduces version declaration locations by 67% and eliminates duplication.

---

### Scenario B: Version Drift Demonstration

**What is being demonstrated:** How version drift occurs and how CPM prevents it.

**WITHOUT CPM:**
Inspect the `Newtonsoft.Json` versions:
- `SharedLibrary.csproj`: `Version="13.0.1"`
- `WebApi.csproj`: `Version="13.0.3"` ⚠️ **Different version**
- `Worker.csproj`: `Version="13.0.2"` ⚠️ **Different version**

**Result:** Three different versions of the same package exist in the solution. This can lead to:
- Runtime conflicts
- Unexpected behavior
- Increased bundle sizes
- Security vulnerabilities from outdated versions

**WITH CPM:**
- `Directory.Packages.props`: `Version="13.0.3"` (single definition)
- All projects consume the same version automatically

**Result:** Version drift is **impossible by design**. All projects use identical package versions.

**Observation:** CPM eliminates version drift risk entirely.

---

### Scenario C: Upgrade Effort Comparison

**What is being demonstrated:** Steps required to upgrade `Newtonsoft.Json` from 13.0.3 to 13.0.4.

**WITHOUT CPM:**
1. Open `SharedLibrary/SharedLibrary.csproj`
2. Find `<PackageReference Include="Newtonsoft.Json" Version="13.0.1" />`
3. Change to `Version="13.0.4"`
4. Open `WebApi/WebApi.csproj`
5. Find `<PackageReference Include="Newtonsoft.Json" Version="13.0.3" />`
6. Change to `Version="13.0.4"`
7. Open `Worker/Worker.csproj`
8. Find `<PackageReference Include="Newtonsoft.Json" Version="13.0.2" />`
9. Change to `Version="13.0.4"`
10. Verify all changes were made correctly
11. Risk: Might miss one project

**Result:** **3 files to edit**, **3 manual changes**, **high risk of human error**.

**WITH CPM:**
1. Open `Directory.Packages.props`
2. Find `<PackageVersion Include="Newtonsoft.Json" Version="13.0.3" />`
3. Change to `Version="13.0.4"`
4. Done.

**Result:** **1 file to edit**, **1 change**, **zero risk of missing projects**.

**Observation:** CPM reduces upgrade effort by 67% and eliminates the risk of inconsistent upgrades.

---

### Scenario D: Security Patch Simulation

**What is being demonstrated:** Response effort when a security advisory requires updating `Microsoft.Extensions.Logging`.

**Simulated Scenario:** A critical security vulnerability is discovered in `Microsoft.Extensions.Logging` v6.0.0, requiring an immediate upgrade to v6.0.1.

**WITHOUT CPM:**
1. Identify all projects using `Microsoft.Extensions.Logging`
   - Search across all `.csproj` files
   - Manually verify each occurrence
2. Update `SharedLibrary/SharedLibrary.csproj`
3. Update `WebApi/WebApi.csproj`
4. Update `Worker/Worker.csproj`
5. Verify no projects were missed
6. Risk: In a 50-project solution, this becomes a significant effort

**Result:** **3 files to update**, **time-consuming search**, **high risk of missing projects**.

**WITH CPM:**
1. Open `Directory.Packages.props`
2. Change `Microsoft.Extensions.Logging` from `Version="6.0.0"` to `Version="6.0.1"`
3. All projects automatically use the patched version

**Result:** **1 file to update**, **instant application to all projects**, **zero risk of missing projects**.

**Observation:** CPM enables rapid security response with minimal effort and maximum coverage.

---

### Scenario E: Build & Restore Stability

**What is being demonstrated:** Build predictability and restore clarity.

**WITHOUT CPM:**
- Build output may show warnings about version conflicts
- NuGet restore may resolve different versions for different projects
- Build behavior can be unpredictable if version drift exists
- Developers may see different package versions in different projects

**WITH CPM:**
- Build output is clean and predictable
- NuGet restore resolves consistent versions across all projects
- Build behavior is deterministic
- All developers see the same package versions

**Observation:** CPM provides predictable, stable builds with consistent package resolution.

---

### Scenario F: Developer Experience

**What is being demonstrated:** Code readability, maintainability, and onboarding ease.

**WITHOUT CPM:**
Open `without-cpm/WebApi/WebApi.csproj`:
```xml
<ItemGroup>
  <PackageReference Include="Microsoft.Extensions.Logging" Version="6.0.0" />
  <PackageReference Include="Microsoft.Extensions.Configuration" Version="6.0.0" />
  <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
</ItemGroup>
```

**Issues:**
- Version numbers clutter the project file
- Hard to see which packages are actually used
- Version numbers distract from project structure
- New developers must understand version management across multiple files

**WITH CPM:**
Open `with-cpm/WebApi/WebApi.csproj`:
```xml
<ItemGroup>
  <PackageReference Include="Microsoft.Extensions.Logging" />
  <PackageReference Include="Microsoft.Extensions.Configuration" />
  <PackageReference Include="Newtonsoft.Json" />
</ItemGroup>
```

**Benefits:**
- Clean, readable project files focused on dependencies, not versions
- Clear separation of concerns: versions in one place, dependencies in projects
- Easier onboarding: new developers see dependencies clearly
- Versions are managed centrally by architects/leads

**Observation:** CPM improves code readability and reduces cognitive load for developers.

---

## Comparison Table

| Aspect | Without CPM | With CPM | Improvement |
|--------|-------------|----------|-------------|
| **Version Governance** | Versions in 3+ files (9 declarations) | Versions in 1 file (3 declarations) | 67% reduction in locations |
| **Upgrade Effort** | 3 files to edit, 3 manual changes | 1 file to edit, 1 change | 67% reduction in effort |
| **Drift Risk** | High (intentional drift demonstrated) | Zero (prevented by design) | 100% risk elimination |
| **Security Response** | 3 files to update, search required | 1 file to update, instant | 67% faster response |
| **Maintenance Cost** | High (manual coordination) | Low (centralized management) | Significant reduction |
| **Developer Experience** | Cluttered project files | Clean, focused project files | Improved readability |
| **Onboarding Ease** | Must understand version patterns | Clear dependency structure | Easier learning curve |
| **Build Predictability** | Potential version conflicts | Deterministic builds | Improved stability |

---

## How to Run

### Prerequisites
- .NET 6.0 SDK or later
- **SDK-style projects:** CPM requires SDK-style project files (identified by `<Project Sdk="Microsoft.NET.Sdk">`). Legacy projects can be migrated using [Microsoft's Upgrade Assistant](https://github.com/dotnet/upgrade-assistant).
- Visual Studio 2022, VS Code, or Rider (optional)

### Build Both Solutions

**Without CPM:**
```bash
cd without-cpm
dotnet restore WithoutCpm.sln
dotnet build WithoutCpm.sln
```

**With CPM:**
```bash
cd with-cpm
dotnet restore WithCpm.sln
dotnet build WithCpm.sln
```

### Run the WebApi

**Without CPM:**
```bash
cd without-cpm/WebApi
dotnet run
```
Navigate to `https://localhost:5001/swagger` to view the API.

**With CPM:**
```bash
cd with-cpm/WebApi
dotnet run
```
Navigate to `https://localhost:5001/swagger` to view the API.

### Run the Worker

**Without CPM:**
```bash
cd without-cpm/Worker
dotnet run
```

**With CPM:**
```bash
cd with-cpm/Worker
dotnet run
```

### Test the API

**Create an Order:**
```bash
curl -X POST "https://localhost:5001/api/orders" \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "CUST-1234",
    "items": [
      {
        "productId": "PROD-001",
        "productName": "Sample Product",
        "quantity": 2,
        "unitPrice": 29.99
      }
    ]
  }'
```

**Get All Orders:**
```bash
curl "https://localhost:5001/api/orders"
```

---

## Executive Summary

### Why Central Package Management Should Be Adopted Enterprise-Wide

**The Challenge:**
Enterprise .NET solutions often contain dozens or hundreds of projects. Managing package versions across these projects using traditional methods creates significant operational overhead:
- **Version drift** leads to runtime conflicts and unpredictable behavior
- **Security patches** require manual updates across many files, increasing response time
- **Upgrades** are time-consuming and error-prone
- **Developer experience** suffers from cluttered project files and inconsistent patterns

**The Solution:**
Central Package Management (CPM) addresses these challenges by:
1. **Centralizing version governance** in a single `Directory.Packages.props` file
2. **Preventing version drift** by design through enforced version consistency
3. **Simplifying upgrades** by requiring changes in only one location
4. **Accelerating security response** by enabling instant patch application across all projects
5. **Improving developer experience** through cleaner, more readable project files

**Measurable Benefits:**
- **67% reduction** in version declaration locations
- **67% reduction** in upgrade effort
- **100% elimination** of version drift risk
- **67% faster** security patch response
- **Significant reduction** in maintenance costs

**Recommendation:**
Adopt Central Package Management as the standard dependency management approach for all new .NET solutions and migrate existing solutions during their next major upgrade cycle. The minimal migration effort (adding `Directory.Packages.props` and removing versions from `.csproj` files) is far outweighed by the long-term benefits in governance, security, and developer productivity.

**Bottom Line:**
CPM transforms package management from a distributed, error-prone process into a centralized, predictable, and maintainable system. For engineering leadership, this translates to reduced operational risk, faster security response, and improved team velocity.

---

## Additional Notes

- Both solutions implement identical business logic to ensure fair comparison
- The version drift in `without-cpm` is intentional to demonstrate the problem
- All code follows .NET best practices and is production-ready (excluding the in-memory storage for demo purposes)
- This POC focuses on dependency management comparison, not performance or advanced features
- **SDK-Style Projects:** This POC uses SDK-style projects (`.NET Core` and later). For legacy `.NET Framework` projects, migrate to SDK-style format first using [Microsoft's Upgrade Assistant](https://github.com/dotnet/upgrade-assistant) before adopting CPM.

---

## Questions or Feedback

For questions about this POC or Central Package Management, please refer to:
- [Microsoft Documentation: Central Package Management](https://learn.microsoft.com/nuget/consume-packages/central-package-management)
- [NuGet GitHub: CPM Discussion](https://github.com/NuGet/Home/discussions)

---

**Generated for:** Engineering Leadership (Manager, Director of Product Development)  
**Purpose:** Demonstrate the value of Central Package Management in enterprise .NET solutions  
**Date:** 2024

