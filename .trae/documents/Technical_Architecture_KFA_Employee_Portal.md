## 1.Architecture design
```mermaid
graph TD
  A["User Browser"] --> B["ASP.NET Core Razor Pages (Web App)"]
  B --> C["Application Layer (Use Cases)"]
  C --> D["Domain Layer (Entities + Rules)"]
  C --> E["Infrastructure Layer (EF Core + Integrations)"]
  E --> F["MySQL Database"]
  E --> G["File Storage (File system or Object Storage)"]
  E --> H["External Systems (Payroll / ATS / Email-SMS / E-Sign / Surveys)"]

  subgraph "Presentation Layer"
    B
  end

  subgraph "Core Application"
    C
    D
  end

  subgraph "Infrastructure"
    E
    F
    G
  end

  subgraph "External Services"
    H
  end
```

## 2.Technology Description
- Frontend: ASP.NET Core Razor Pages (.NET 10) + Bootstrap (responsive)
- Backend: ASP.NET Core (.NET 10), C#
- Database: MySQL 8+ via EF Core (Pomelo)
- AuthN/AuthZ: ASP.NET Core Identity + RBAC + policy-based authorization
- Reporting/Exports: Server-side generation to PDF/Excel/CSV (implementation-specific)

## 3.Route definitions
| Route | Purpose |
|-------|---------|
| /Account/Login | User login |
| /Account/ForgotPassword | Password reset initiation |
| / | Role-based dashboard home |
| /Employees | Employee directory + filters |
| /Employees/{id} | Employee profile (tabs/sections) |
| /Workflows/Leave | Leave apply/list/approvals |
| /Workflows/Attendance | Attendance and shift/roster management |
| /Workflows/Contracts | Contract and casual management |
| /Workflows/Performance | Appraisals and performance cycles |
| /Workflows/Training | Training requests/certifications |
| /Workflows/Transfers | Transfers management |
| /Workflows/Exit | Exit workflows |
| /Workflows/Cases | Disciplinary/compliance case management |
| /Documents | Document library (employee files, correspondence) |
| /Reports | Reports catalog + filters |
| /Reports/AuditLogs | Audit trails viewer |
| /Admin | Administration landing |
| /Admin/MasterData | Org structure and reference data |
| /Admin/Policies | Leave/workflow rules, alert thresholds |
| /Admin/Roles | Roles/permissions management |
| /Admin/Integrations | ATS/payroll/notification/signing config |
| /Settings | User preferences (including theme) |

## 4.API definitions (If it includes backend services)
Backend is implemented within the same ASP.NET Core web app. External integration endpoints are internal services; optional REST endpoints can be exposed if needed for ATS/Payroll.

### 4.1 Shared Types (illustrative)
```ts
export type UserRole =
  | "Employee"
  | "Supervisor"
  | "HROfficer"
  | "HRManager"
  | "PayrollOfficer"
  | "TrainingCoordinator"
  | "Auditor"
  | "Administrator"
  | "Executive";

export type WorkflowStatus =
  | "Draft"
  | "Submitted"
  | "Approved"
  | "Rejected"
  | "Recalled"
  | "Finalized";
```

## 5.Server architecture diagram (If it includes backend services)
```mermaid
graph TD
  A["Razor Pages (PageModel)"] --> B["Application Services (Use Cases)"]
  B --> C["Domain (Entities + Rules)"]
  B --> D["Repositories (Interfaces)"]
  D --> E["EF Core Repos (MySQL)"]
  B --> F["Integrations (Payroll/ATS/Notifications)"]
  B --> G["File Storage Adapter"]

  subgraph "Server"
    A
    B
    C
    D
    E
    F
    G
  end
```

## 6.Data model(if applicable)
### 6.1 Data model definition
```mermaid
erDiagram
  EMPLOYEE ||--o{ DOCUMENT_RECORD : has
  EMPLOYEE ||--o{ LEAVE_APPLICATION : submits
  EMPLOYEE ||--o{ ATTENDANCE_RECORD : records
  EMPLOYEE ||--o{ EMPLOYMENT_CONTRACT : holds
  EMPLOYEE ||--o{ TRAINING_REQUEST : requests
  EMPLOYEE ||--o{ DISCIPLINARY_CASE : involved_in
  EMPLOYEE ||--o{ TASK_ASSIGNMENT : owns

  EMPLOYEE {
    string Id
    string PayrollNo
    string FullName
    string NationalId
    string KRApin
    string EmploymentType
    string BranchId
    string DepartmentId
    string DivisionId
    string SectionId
    string PositionId
  }

  DOCUMENT_RECORD {
    string Id
    string EmployeeId
    string Category
    string FilePathOrObjectKey
    int Version
    string ConfidentialityLevel
    datetime CreatedAtUtc
  }

  LEAVE_APPLICATION {
    string Id
    string EmployeeId
    string LeaveType
    date StartDate
    date EndDate
    string Status
  }

  ATTENDANCE_RECORD {
    string Id
    string EmployeeId
    date WorkDate
    string ShiftCode
    string ExceptionReason
  }

  EMPLOYMENT_CONTRACT {
    string Id
    string EmployeeId
    date StartDate
    date EndDate
    string Status
  }

  TRAINING_REQUEST {
    string Id
    string EmployeeId
    string CourseName
    string Status
  }

  DISCIPLINARY_CASE {
    string Id
    string EmployeeId
    string CaseType
    string Status
  }

  TASK_ASSIGNMENT {
    string Id
    string OwnerEmployeeId
    string Title
    date DueDate
    string Status
  }
```

### 6.2 Data Definition Language
MySQL DDL is intentionally omitted here because the repo’s SDS indicates a full entity set and EF Core migrations are expected to be the source of truth for schema evolution.

## Theming (light/dark + palettes)
The docs describe Bootstrap-based responsive UI but do not specify palettes. Current repo CSS indicates a primary blue scheme (e.g., #1b6ec2 / #1861ac and link #0077cc).
For production readiness:
- Use CSS variables/tokens to define a **Light** and **Dark** theme.
- Persist user selection per account.
- Ensure contrast and accessibility (WCAG-aligned forms and validation states).

Suggested token set (initially derived from existing styles):
- Primary: #1b6ec2
- Primary-hover/border: #1861ac
- Link: #0077cc
- Focus ring: #258cfb
- Neutral border: #e5e5e5
