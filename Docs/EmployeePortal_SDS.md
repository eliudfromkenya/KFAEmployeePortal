# KFA Employee Portal – Software Design Specification (SDS)

## 1. Document Control
- **Project Name:** KFA Employee Portal
- **Design Target:** ASP.NET Razor Pages (.NET 10.0), MySQL 8+, EF Core (Pomelo)
- **Architecture Style:** Layered + Clean Architecture principles
- **Primary Quality Attributes:** Security, maintainability, auditability, scalability

## 2. Design Goals
- Provide a modular design where each module has a single responsibility.
- Enable strong separation of concerns across UI, application, domain, and infrastructure.
- Ensure enterprise-grade workflow, reporting, and compliance capabilities.
- Make the system integration-ready for payroll, ATS, notifications, and external signing/survey tools.

## 3. High-Level Architecture

### 3.1 Logical Layers
1. **Presentation Layer**
   - ASP.NET Razor Pages, page models, view components, client-side validation.
2. **Application Layer**
   - Use cases, commands/queries, DTOs, validation, workflow orchestration.
3. **Domain Layer**
   - Entities, value objects, domain services, domain events, business rules.
4. **Infrastructure Layer**
   - EF Core repositories, MySQL persistence, file storage adapters, external integrations.
5. **Cross-Cutting Layer**
   - Logging, security, caching, auditing, notifications, exception handling.

### 3.2 Design Principles
- Dependency inversion from outer layers to abstractions in inner layers.
- No direct data access from Razor pages.
- Each aggregate root handled by dedicated service/repository abstraction.
- All write operations pass through validation and authorization policies.

## 4. Solution Structure (Recommended)
- `KFAEmployeePortal.Web` (Razor UI, DI composition root, middleware)
- `KFAEmployeePortal.Application` (use cases, interfaces, validators)
- `KFAEmployeePortal.Domain` (entities, enums, domain rules)
- `KFAEmployeePortal.Infrastructure` (EF Core, repositories, integrations)
- `KFAEmployeePortal.Tests.Unit` (application/domain tests)
- `KFAEmployeePortal.Tests.Integration` (database/integration tests)

If implemented as single project initially, keep folder-level boundaries equivalent to the above for smooth extraction later.

## 5. Module Design

### 5.1 Identity and Access
- ASP.NET Core Identity with role claims and policy-based authorization.
- Roles: Employee, Supervisor, HROfficer, HRManager, PayrollOfficer, Auditor, Administrator, Executive.
- Features:
  - Login, logout, password change, reset flows.
  - Optional MFA for privileged roles.
  - Fine-grained policies for document access and sensitive data.

### 5.2 Employee Profile Module
- Responsibilities:
  - Employee master records, contacts, statutory identifiers, dependents, qualifications.
  - Hierarchy mapping: Branch > Department > Division > Section > Position.
  - Effective-dated updates and historical snapshots.
- Core Services:
  - `EmployeeProfileService`
  - `EmploymentHistoryService`
  - `HierarchyAssignmentService`

### 5.3 Document Management Module
- Secure storage abstraction:
  - `IDocumentStorage` with implementations for file system/object storage.
- Metadata model includes category, owner, confidentiality level, checksum, version.
- Operations:
  - Upload, version, preview, download, retention handling.
  - Role-based access and document event logging.

### 5.4 Leave and Attendance Module
- Leave:
  - Policy engine for leave types, accrual, carry-forward, encashment rules.
  - Multi-level approval with delegation support.
- Attendance:
  - Shift schedules, auto-rotation, overtime, lateness, absences.
  - Exceptions and manager correction workflows.

### 5.5 Contract and Casual Management Module
- Contract records with renewal conditions and reminder rules.
- Casual requisition flow with rates, duration, approvals, and allowances.
- Contract/casual dashboards for HR visibility and risk flags.

### 5.6 Performance and Promotion Module
- Configurable appraisal templates (self/peer/supervisor).
- Score calculation pipeline with calibration options.
- Promotion recommendations with policy validation and approval trails.

### 5.7 Training and Certification Module
- Training request lifecycle: draft → review → approve → complete.
- Budget linkage interface to procurement/finance identifiers.
- Post-training feedback capture and competency impact tracking.
- Expiry reminders for certifications and licenses.

### 5.8 Payroll Integration Module
- Outbound integration contracts for payroll-impacting data:
  - Employee changes
  - Leave results
  - Attendance/overtime summaries
  - Allowances and deductions
- Supports:
  - API push where available
  - Secure file export fallback
- Includes sync status tracking and retry/error queue.

### 5.9 Disciplinary and Compliance Module
- Case management with confidentiality tiers.
- Hearing schedules, outcomes, sanctions, closure status.
- Compliance evidence repository linked to employee records.

### 5.10 Inventory/Welfare Allocation Module
- Track uniforms, assets, consumables issued to staff.
- Track housing allocations and occupancy events.
- Track medical/welfare support events and approvals.

### 5.11 Transfers and Exit Module
- Transfer process with effective dates, entitlements, and document updates.
- Exit checklist (handover, clearance, final dues, deactivation).
- Integrates with optional e-signature provider.

### 5.12 Communication and Task Module
- Publish circulars/announcements by audience segments.
- Create and assign tasks with due dates and status trails.
- In-app and email notifications.

### 5.13 Reporting and Analytics Module
- Standard operational reports and executive dashboards.
- Ad-hoc filtering by organization dimensions.
- Scheduled reports and secure exports (PDF/Excel/CSV).
- Advanced analytics extension:
  - Attrition risk scoring
  - Succession bench heatmap
  - Workforce trend projections

## 6. Domain Model (Core Aggregates)
- **Employee** (aggregate root)
- **EmploymentContract**
- **LeaveApplication**
- **AttendanceRecord**
- **AppraisalCycle/AppraisalSubmission**
- **TrainingRequest/TrainingEnrollment**
- **DisciplinaryCase**
- **DocumentRecord**
- **TaskAssignment**
- **TransferRequest**
- **ExitProcess**
- **AuditLogEntry**

All entities should include:
- `Id` (GUID/long as selected standard)
- `CreatedAtUtc`, `CreatedBy`
- `LastModifiedAtUtc`, `LastModifiedBy`
- Soft delete flag where business-appropriate

## 7. Database Design (MySQL + EF Core Pomelo)

### 7.1 Key Tables (Illustrative)
- `Employees`
- `EmployeeContacts`
- `EmployeeDependents`
- `EmployeeQualifications`
- `EmploymentContracts`
- `LeavePolicies`
- `LeaveBalances`
- `LeaveApplications`
- `AttendanceRecords`
- `ShiftSchedules`
- `AppraisalTemplates`
- `AppraisalSubmissions`
- `TrainingRequests`
- `TrainingFeedback`
- `DisciplinaryCases`
- `DocumentRecords`
- `AssetAllocations`
- `TransferRequests`
- `ExitProcesses`
- `TaskAssignments`
- `Notifications`
- `AuditLogs`

### 7.2 Relational and Indexing Strategy
- Use foreign keys with explicit delete behavior (`Restrict` for critical records).
- Add indexes for high-frequency query paths:
  - Employee number, ID numbers, branch/department filters
  - Contract expiry date, leave date ranges
  - Audit timestamps, case status
- Use unique constraints for business-critical identifiers.
- Partition/archive large audit and attendance tables as data grows.

### 7.3 EF Core Patterns
- Use `IEntityTypeConfiguration<T>` per entity.
- Use migrations with controlled release scripts.
- Use concurrency tokens (`RowVersion`/timestamp equivalent) for conflict detection.
- Apply global query filters for soft-delete and tenant/branch scope where needed.

## 8. UI/UX Design (Razor Pages)

### 8.1 Navigation
- Dashboard-based navigation:
  - Employee
  - Leave
  - Attendance
  - Contracts
  - Performance
  - Training
  - Compliance
  - Reports
  - Administration

### 8.2 UX Standards
- Mobile-first responsive forms.
- Wizard-style onboarding and transfer/exit checklists.
- Inline validation and server-side validation parity.
- Role-aware widgets and quick actions.

### 8.3 Accessibility
- Keyboard navigation support.
- Semantic labels and accessible form controls.
- Color contrast and status text alternatives.

## 9. Workflows and State Models

### 9.1 Leave Workflow
- Draft → Submitted → Supervisor Approved → HR Approved → Finalized
- Rejected and Recalled branches supported.

### 9.2 Contract Renewal Workflow
- Active → ExpiringSoon → RenewalPending → Renewed or Expired

### 9.3 Appraisal Workflow
- CycleCreated → SelfAssessment → PeerInput → SupervisorReview → Calibration → Finalized

### 9.4 Exit Workflow
- Initiated → ClearanceInProgress → AssetReturnVerified → FinalApproval → Closed

## 10. Integration Design

### 10.1 Integration Methods
- REST APIs (preferred)
- SFTP/secure file exchange (fallback)
- Message queue adapter (optional for asynchronous integrations)

### 10.2 Interface Contracts
- `IPayrollExportService`
- `IAtsImportService`
- `IProcurementBudgetLinkService`
- `INotificationGateway`
- `IElectronicSignatureService`

### 10.3 Reliability
- Retry with exponential backoff for transient failures.
- Dead-letter/error queue for failed outbound payloads.
- Idempotency keys to prevent duplicate processing.

## 11. Security Design
- Use ASP.NET Data Protection and secure key management.
- Hash passwords via Identity defaults (PBKDF2/updated standard from framework).
- CSRF protection in all form posts.
- Input validation + output encoding to mitigate XSS.
- Parameterized queries via EF Core to mitigate injection.
- Sensitive operations require elevated policy checks and are fully audited.

## 12. Logging, Monitoring, and Audit
- Structured application logs with correlation IDs.
- Domain audit logs for CRUD on sensitive entities.
- Security event logs for login attempts, lockouts, role changes.
- Operational telemetry:
  - Request duration
  - Error rate
  - Integration success/failure ratios

## 13. Performance and Scalability Design
- Use pagination and server-side filtering for large datasets.
- Use caching for static/reference data (departments, grades, leave types).
- Optimize N+1 query risks with explicit includes/projections.
- Use background jobs for heavy report generation and notification batches.

## 14. Exception Handling Strategy
- Centralized exception middleware for user-safe responses.
- Domain/application exceptions translated to actionable UI feedback.
- Integration errors persisted with retry actions and support trace IDs.

## 15. Deployment and Configuration
- Environment-specific configuration via `appsettings.{Environment}.json` and secrets manager.
- Required settings:
  - Database connection string (MySQL)
  - Storage provider settings
  - SMTP/SMS settings
  - External integration endpoints and credentials
- CI/CD pipeline should include:
  - Build
  - Unit tests
  - Integration tests
  - Migration validation
  - Security checks

## 16. Testing Strategy

### 16.1 Unit Testing
- Test domain rules and application services with mock dependencies.
- Follow AAA pattern per test.
- Include edge cases for policy and workflow transitions.

### 16.2 Integration Testing
- Use test MySQL instance/containers for EF Core integration tests.
- Validate repository mappings, migrations, and transactional behavior.
- Validate integration adapters with stub endpoints.

### 16.3 End-to-End Testing
- UI automation for critical user journeys:
  - Onboarding
  - Leave apply/approve
  - Contract renewal
  - Appraisal completion
  - Payslip/P9 download

## 17. Data Migration Strategy
- Prepare staging tables for import from legacy records.
- Execute cleansing rules for duplicates and malformed identifiers.
- Reconcile employee count and key totals pre/post migration.
- Preserve historical records and mark source provenance.

## 18. Backup, Recovery, and Retention
- Daily full backups + periodic differential/incremental backups.
- Document storage backups synchronized with metadata snapshots.
- Quarterly restore drills to validate recovery objectives.
- Retention schedules by record type (contracts, audit logs, disciplinary files).

## 19. Future Extensibility
- Multi-tenant support readiness.
- AI-assisted HR chatbot for policy guidance and FAQ.
- Biometric attendance integration.
- OpenAPI surface for third-party ecosystem integration.

## 20. Traceability to SRS
Each module and workflow in this SDS maps directly to corresponding SRS requirements FR-001 through FR-070 and NFR-001 through NFR-010, ensuring full functional retention and expanded high-value capabilities.
