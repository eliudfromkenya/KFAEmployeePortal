# KFA Employee Portal – Software Requirements Specification (SRS)

## 1. Document Control
- **Project Name:** KFA Employee Portal
- **Organization:** Kenya Farmers Association (KFA)
- **Product Type:** Web-based enterprise HR portal
- **Technology Constraint:** ASP.NET Razor Pages on .NET 10.0, MySQL with Entity Framework Core (Pomelo)
- **Primary Stakeholders:** HR Department, Audit Team, ISD Department, Line Managers, Employees, Executive Management

## 2. Purpose
This SRS defines the full functional and non-functional requirements for a high-tech employee portal that digitizes end-to-end HR operations at KFA, based on meeting minutes and functionality reports, while extending capability with modern enterprise features.

## 3. Scope
The system will computerize employee lifecycle management from onboarding to exit, including documents, leave, attendance, appraisals, contracts, training, compliance, payroll integration, analytics, communications, workflows, and self-service.

Out-of-scope for initial release:
- Full recruitment campaign publishing to external job boards (ATS integration supported).
- Full survey engine storage at large scale (external survey tools integration preferred).
- External digital signature platform ownership (integration supported).

## 4. Business Goals
- Reduce manual HR paperwork and fragmented records.
- Improve data quality, traceability, and audit readiness.
- Accelerate HR and managerial decisions through real-time dashboards and analytics.
- Ensure timely alerts for contracts, probation, licenses, appraisals, and compliance deadlines.
- Provide secure self-service for employees and managers.

## 5. Stakeholders and User Classes
- **HR Officer:** Manages employee records, contracts, leave policies, disciplinary actions, and reports.
- **HR Manager:** Approves workflows, oversees performance, succession, and strategic workforce planning.
- **Line Manager/Supervisor:** Reviews appraisals, approvals, team attendance, leave, and task tracking.
- **Employee (ESS User):** Updates profile, applies leave, downloads payslips/P9, views tasks and announcements.
- **Payroll Officer:** Consumes approved HR data and exports for payroll systems.
- **Training Coordinator:** Manages training requests, schedules, budgets, and feedback.
- **Auditor/Compliance Officer:** Reviews logs, access changes, and policy compliance evidence.
- **System Administrator/ISD:** Configures master data, access control, integrations, and monitoring.
- **Executive User:** Consumes strategic dashboards and KPI reports.

## 6. Operating Environment
- **Frontend:** ASP.NET Razor Pages UI (responsive, Bootstrap-based).
- **Backend:** ASP.NET Core (.NET 10.0), C#.
- **Database:** MySQL 8+.
- **ORM:** EF Core with Pomelo provider.
- **Hosting:** On-premises or cloud-hosted Windows/Linux server with HTTPS.
- **Identity:** ASP.NET Core Identity with RBAC.
- **File Storage:** Secure object/file storage with metadata in MySQL.

## 7. Assumptions and Dependencies
- KFA provides master reference data (departments, divisions, sections, branches, grades, positions).
- Existing payroll and procurement systems expose at least file/API interfaces.
- ISD provides SMTP/notification channel and secure backup infrastructure.
- Organization approves data retention and privacy policies.

## 8. Functional Requirements

### 8.1 Employee Master Data Management
- **FR-001:** Create and maintain full employee bio-data and employment profile.
- **FR-002:** Capture identifiers: Payroll No, National ID, KRA PIN, NSSF, NHIF/health IDs.
- **FR-003:** Maintain contact details, next of kin, dependents, beneficiaries.
- **FR-004:** Maintain education, work history, certifications, and qualifications.
- **FR-005:** Store branch, department, division, section, position, reporting line.
- **FR-006:** Support employee photo upload and profile completion score.
- **FR-007:** Maintain salary details and employment type (permanent, contract, casual).
- **FR-008:** Support effective-dated changes and historical record preservation.

### 8.2 Onboarding and ATS Integration
- **FR-009:** Create onboarding checklists and progress tracking.
- **FR-010:** Import successful candidate data from ATS integration endpoint/file.
- **FR-011:** Create mandatory document checklist and digital employee file.
- **FR-012:** Generate employee number and system account upon onboarding completion.

### 8.3 Document Management
- **FR-013:** Upload, categorize, tag, and version employee documents.
- **FR-014:** Support document categories: contracts, letters, certificates, appraisals, disciplinary files.
- **FR-015:** Provide role-based document visibility and download controls.
- **FR-016:** Track all issued letters and correspondence with timestamps.
- **FR-017:** Provide secure bulk retrieval for audit users with watermarking option.

### 8.4 Attendance, Time, Shift, and Roster
- **FR-018:** Capture daily attendance and shift assignment per employee.
- **FR-019:** Support auto-shift rotation rules and manual overrides with approvals.
- **FR-020:** Track overtime, lateness, absenteeism, and exception reasons.
- **FR-021:** Support branch/section-specific calendars and holidays.

### 8.5 Leave Management
- **FR-022:** Support leave types, accrual policies, and carry-forward rules.
- **FR-023:** Employee self-service leave application and status tracking.
- **FR-024:** Multi-level leave approvals with delegation support.
- **FR-025:** Auto leave balance computation and real-time deduction.
- **FR-026:** Leave ledger, cancellation, recall, and leave history reporting.

### 8.6 Contract and Casual Workforce Management
- **FR-027:** Record contract details, term dates, renewal clauses.
- **FR-028:** Generate configurable expiry and renewal alerts.
- **FR-029:** Maintain casual requisition forms with duration, rates, and approvals.
- **FR-030:** Track casual allowances including disturbance/transfer allowance.

### 8.7 Performance and Career Management
- **FR-031:** Support supervisor, peer, and self-appraisal templates.
- **FR-032:** Support appraisal cycles, calibration, and score normalization.
- **FR-033:** Track promotions, grade changes, and career progression history.
- **FR-034:** Capture improvement plans and follow-up reviews.

### 8.8 Training and Certification Management
- **FR-035:** Raise and approve training requisitions.
- **FR-036:** Plan courses (planned, underway, completed), sponsors, and providers.
- **FR-037:** Capture training budgets and link spend to procurement/budget references.
- **FR-038:** Capture post-training feedback and impact assessments.
- **FR-039:** Generate reminders for training and certification/license expiry.

### 8.9 Payroll Integration
- **FR-040:** Export approved employee/payroll-impacting changes.
- **FR-041:** Share attendance, overtime, leave, and allowance data for payroll processing.
- **FR-042:** Maintain payroll synchronization status and exception logs.
- **FR-043:** Support employee access to payslips and P9 downloads.

### 8.10 Disciplinary, Compliance, and Cases
- **FR-044:** Record disciplinary cases with hearing milestones and outcomes.
- **FR-045:** Attach related evidence/documents and maintain confidentiality controls.
- **FR-046:** Track policy breaches, warnings, and sanctions history.
- **FR-047:** Generate compliance-ready reports and case aging dashboards.

### 8.11 Inventory and Welfare Allocations
- **FR-048:** Track staff allocations for uniforms, consumables, and assets.
- **FR-049:** Track staff house/housing allocations and occupancy status.
- **FR-050:** Track medical and welfare claims/events at employee level.

### 8.12 Branch Transfers and Handover
- **FR-051:** Process branch/department transfers with effective dates.
- **FR-052:** Capture transfer letters and associated entitlements.
- **FR-053:** Support digital handover checklist and optional e-signature integration.

### 8.13 Internal Communication and Tasks
- **FR-054:** Publish circulars, notices, and HR announcements.
- **FR-055:** Assign tasks with deadlines, owners, and progress tracking.
- **FR-056:** Notify users via in-app alerts and email.

### 8.14 Self-Service and Manager Portal
- **FR-057:** Employee self-service profile updates subject to approval policy.
- **FR-058:** Manager dashboard for team leave, attendance, appraisals, and alerts.
- **FR-059:** Successor mapping and key-role bench strength view.
- **FR-060:** Personal password change and account security options.

### 8.15 Reporting, Analytics, and Audit
- **FR-061:** Standard reports: headcount, productivity, overtime, absenteeism, compliance, payroll export.
- **FR-062:** Dimensional filtering by branch, department, division, section, gender, grade, employment type.
- **FR-063:** Audit logs for authentication, approvals, data changes, downloads, and access grants.
- **FR-064:** Schedule report exports (PDF/Excel/CSV) with role-based access.

### 8.16 Enriched Advanced Capabilities
- **FR-065:** Workforce analytics with attrition risk indicators and retention watchlists.
- **FR-066:** Policy rule engine for configurable workflows and validations.
- **FR-067:** Organization chart visualization with drag-and-drop simulation mode.
- **FR-068:** Multi-language support readiness and localization framework.
- **FR-069:** Mobile-first responsive UI and optional progressive web app behavior.
- **FR-070:** AI-assisted query suggestions for HR analytics (human-validated output).

## 9. Non-Functional Requirements
- **NFR-001 Availability:** 99.5% monthly uptime target.
- **NFR-002 Performance:** 95% of standard page requests under 3 seconds at expected load.
- **NFR-003 Scalability:** Support growth to 10,000+ employees with archival strategy.
- **NFR-004 Security:** TLS 1.2+, salted/hashed credentials, RBAC, CSRF/XSS/SQL injection protections.
- **NFR-005 Privacy:** Data minimization, purpose limitation, and retention controls.
- **NFR-006 Auditability:** Immutable audit trails for critical transactions.
- **NFR-007 Reliability:** Automated daily backup, point-in-time restore readiness.
- **NFR-008 Maintainability:** Modular architecture, test automation, coding standards.
- **NFR-009 Usability:** WCAG-aligned forms, guided flows, and clear validation messages.
- **NFR-010 Interoperability:** Standards-based APIs and import/export formats.

## 10. Security and Access Requirements
- Enforce role-based access control with least privilege.
- Separate HR confidential records from broader manager visibility.
- Require MFA readiness for privileged roles.
- Record login attempts, lockout policy, and suspicious activity alerts.
- Encrypt sensitive data in transit and at rest where applicable.
- Provide user-driven password changes and reset workflows.

## 11. External Interface Requirements
- **Payroll System:** API or scheduled secure file exchange.
- **ATS Platform:** Candidate-to-employee onboarding payload import.
- **Procurement/Budget Module:** Training and welfare financial linkage.
- **Email/SMS Gateway:** Workflow notifications and reminders.
- **Document Signature Platform:** Optional external signing integration.
- **Survey Platform:** Optional outbound links/embedded forms.

## 12. Data Requirements
- Master data entities include Organization, Branch, Department, Division, Section, Position, Grade.
- Core employee domain includes personal data, employment history, contracts, dependents, benefits.
- Transactional entities include leave, attendance, appraisals, training, transfers, disciplinary cases, tasks.
- Data must support historical snapshots and effective-dated records.
- Retention and archival rules must be configurable by record type.

## 13. Business Rules
- Approval hierarchy follows reporting structure unless delegated.
- Contract alerts trigger at configurable intervals before expiry.
- Leave balances cannot go negative unless explicitly allowed by policy.
- Promotions require approved appraisal outcomes and policy checks.
- Casual requisitions require approved rate cards and budget validation.

## 14. Acceptance Criteria (High-Level)
- End-to-end onboarding to active employee profile is fully digital.
- Leave, contract, appraisal, and training workflows operate with approvals and notifications.
- Required reports and exports are generated accurately by authorized users.
- Audit logs show full traceability for critical changes and approvals.
- Self-service users can securely access personal records and downloadable documents.

## 15. Risks and Mitigations
- **Data migration risk:** Use staged migration and reconciliation reports.
- **Adoption risk:** Provide role-based training and guided UI.
- **Integration risk:** Use retry policies, queueing, and exception monitoring.
- **Security risk:** Conduct regular vulnerability scanning and access reviews.

## 16. Release Strategy
- **Phase 1:** Employee master, documents, leave, contracts, ESS.
- **Phase 2:** Attendance, appraisals, training, payroll integration.
- **Phase 3:** Advanced analytics, succession, extended integrations, optimization.

## 17. Traceability Source Coverage
This SRS preserves and expands requirements derived from:
- Minutes of HR/ISD/Audit stakeholder meeting (digitization, records, alerts, appraisals, security).
- Employee portal functionality report (22+ modules, automation, reporting, self-service, tracking).
