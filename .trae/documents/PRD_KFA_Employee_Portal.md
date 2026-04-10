## 1. Product Overview
KFA Employee Portal is a web-based enterprise HR portal that digitizes the full employee lifecycle from onboarding to exit.
It serves Employees, Line Managers, HR, Payroll, Audit/Compliance, and ISD/Admin with secure self-service, workflows, reporting, and auditability.

## 2. Core Features

### 2.1 User Roles
| Role | Registration Method | Core Permissions |
|------|---------------------|------------------|
| Employee (ESS) | HR/ISD provisions account during onboarding | View/update own profile (policy-gated), apply leave, view tasks/announcements, download own docs (payslip/P9/letters), view own training/performance items |
| Line Manager / Supervisor | HR/ISD assigns role + reporting line | Approve team workflows (leave, attendance exceptions, appraisals inputs where applicable), view team dashboards, view team documents per confidentiality rules |
| HR Officer | HR/ISD assigns role | Maintain employee records, manage documents, run HR workflows (contracts, transfers, exit, cases), generate operational reports |
| HR Manager | HR/ISD assigns role | Final approvals, policy oversight (leave/contract/performance/training), workforce dashboards |
| Payroll Officer | HR/ISD assigns role | Consume approved HR changes and exports; view payroll sync status; publish payslips/P9 for employee download |
| Training Coordinator | HR/ISD assigns role | Manage training requests/schedules/budgets/feedback; manage certification reminders |
| Auditor / Compliance | HR/ISD assigns role | View audit logs and compliance evidence; bulk retrieval for audit (with controls) |
| System Administrator (ISD) | ISD assigns role | Configure master data, access control, integrations, monitoring and operational settings |
| Executive User | HR/ISD assigns role | View strategic dashboards and KPI reports |

### 2.2 Feature Module
The employee portal requirements consist of the following main pages:
1. **Sign-in & Account Recovery**: login/logout, password reset, security controls.
2. **Dashboard (Role-based Home)**: alerts (contracts/probation/training/license/appraisal), quick actions, announcements, tasks.
3. **Employees**: employee directory, employee profile (bio, statutory IDs, org assignment), history/effective-dated changes.
4. **Workflows**: leave, attendance/shift/roster, contracts/casuals, performance/appraisals, training/certifications, transfers, exit, disciplinary/cases.
5. **Documents**: upload/categorize/version, access-controlled download, correspondence tracking, audit-safe retrieval.
6. **Reports & Analytics**: operational reports/filters, exports (PDF/Excel/CSV), executive dashboards, audit/compliance reporting.
7. **Administration**: org master data (branch/department/division/section/position/grade), policies/rules, roles/permissions, integration settings.

### 2.3 Page Details
| Page Name | Module Name | Feature description |
|-----------|-------------|---------------------|
| Sign-in & Account Recovery | Authentication | Authenticate users; enforce lockout policy; allow logout. |
| Sign-in & Account Recovery | Password recovery | Reset password via approved channel; allow users to change password. |
| Dashboard (Role-based Home) | Alerts & reminders | Show contract/probation/license/training/appraisal alerts with due dates and ownership. |
| Dashboard (Role-based Home) | Announcements | Publish and display HR circulars/notices by audience. |
| Dashboard (Role-based Home) | Tasks | Assign and track tasks with status, deadlines, and notifications. |
| Dashboard (Role-based Home) | My settings | Switch theme (light/dark); manage basic account security preferences. |
| Employees | Employee directory | Search/filter employees by org dimensions; open employee profile. |
| Employees | Employee profile | Maintain employee bio-data, contacts, next-of-kin, dependents, beneficiaries, education/work/certifications, photo. |
| Employees | Employment & org assignment | Maintain branch/department/division/section/position/reporting line; support effective-dated changes and history. |
| Workflows | Leave management | Apply/cancel/recall leave; compute balances/accrual/carry-forward; run multi-level approvals with delegation; maintain leave ledger/history. |
| Workflows | Attendance, shift & roster | Capture attendance and shifts; support auto-rotation and overrides; track overtime/lateness/absences and exceptions. |
| Workflows | Contracts & casuals | Record contract terms and expiries; generate renewal alerts; manage casual requisitions, rates/duration, and allowances with approvals. |
| Workflows | Performance & career | Configure appraisal templates (self/peer/supervisor); run cycles and approvals; store outcomes; track promotions and progression. |
| Workflows | Training & certifications | Raise/approve training requests; track planned/underway/completed; capture budgets and post-training feedback; remind on certification/license expiry. |
| Workflows | Transfers & exit | Process transfers with effective dates/entitlements; manage exit checklist and deactivation steps; support optional e-signature integration. |
| Workflows | Disciplinary & compliance cases | Record cases/milestones/outcomes; attach evidence; enforce confidentiality controls; provide aging/status views. |
| Documents | Employee file management | Upload/tag/categorize/version documents (contracts, letters, certificates, appraisals, disciplinary); enforce role-based visibility. |
| Documents | Downloads & audit retrieval | Allow controlled download (including payslip/P9 where published); record downloads; support bulk retrieval for audit users. |
| Reports & Analytics | Standard reports | Generate headcount, productivity, overtime, absenteeism, compliance, payroll export reports with dimensional filters. |
| Reports & Analytics | Exports & scheduling | Export reports to PDF/Excel/CSV; schedule exports where permitted; enforce role-based access. |
| Reports & Analytics | Audit logs | View immutable audit trails for authentication, approvals, data changes, downloads, and access grants. |
| Administration | Master data | Manage branches, departments, divisions, sections, positions, grades, holidays/calendars. |
| Administration | Policies & rule engine | Configure leave policies/accrual, approval routing rules, workflow validations, alert thresholds. |
| Administration | Roles & permissions | Manage RBAC roles and policy access; separate HR-confidential records from manager visibility. |
| Administration | Integrations | Configure ATS import, payroll export/sync status, notification channels (email/SMS), optional signing/survey integrations. |

## 3. Core Process
**Employee (ESS) Flow**: Sign in → view dashboard alerts/tasks/announcements → maintain own profile fields allowed by policy → apply for leave and track status → download own payslip/P9 and personal letters where available.

**Manager Flow**: Sign in → dashboard shows team alerts → review/approve/reject delegated requests (leave, attendance exceptions, training, workflow items assigned) → view team status dashboards.

**HR / HR Manager Flow**: Create/maintain employee records and org assignments → manage documents and correspondence → run workflows (contracts, transfers, exit, cases, appraisal cycles, training plans) → publish announcements → generate reports/exports → respond to audit requests.

**Audit / Compliance Flow**: Access audit logs and compliance evidence → retrieve required employee documents with controls → export evidence packages per authorization.

```mermaid
graph TD
  A["Sign-in & Account Recovery"] --> B["Dashboard (Role-based Home)"]
  B --> C["Employees"]
  B --> D["Workflows"]
  B --> E["Documents"]
  B --> F["Reports & Analytics"]
  B --> G["Administration"]
  C --> E
  D --> E
  D --> F
  G --> C
  G --> D
  G --> F
```
